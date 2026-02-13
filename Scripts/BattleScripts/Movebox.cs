using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using Hashtable = ExitGames.Client.Photon.Hashtable;

// Photonの同期機能とObserverインターフェースを実装
public class Movebox : MonoBehaviourPun, IPunObservable
{
    [Header("移動の動作設定")]
    [Tooltip("移動するポイントの座標リスト")]
    public List<Vector2> points = new List<Vector2>();

    [Tooltip("オブジェクトの移動速度")]
    public float moveSpeed = 5f;

    [Tooltip("ポイントをなぞるように表示するプレハブ")]
    public GameObject prefabToInstantiate;

    [Tooltip("PrefabのY座標をずらすためのオフセット")]
    public float prefabYOffset = 0f;

    [Header("同期・制御設定")]
    [Tooltip("プレハブ生成後の待機時間 (秒)")]
    public float waitAfterSpawn = 0.5f;
    [Tooltip("次のポイントへの移動前の待機時間 (秒)")]
    public float waitBeforeNextMove = 0.5f;
    [Tooltip("最初の移動前の待機時間 (秒)")]
    public float initialWait = 1.5f;

    private int currentPointIndex = 0;
    private Vector3 initialPosition; // ゲームオーバー時のリセット用初期位置
    private Coroutine moveCoroutine;
    public PlayerManager playerManager; // PlayerManagerへの参照

    // ネットワーク同期用変数
    private Vector3 networkTargetPosition;
    private float networkStartTime;
    private float networkDuration;
    private int networkCurrentIndex; 
    
    // ★修正・追加: 非マスタークライアント側が使用する補間の開始位置
    private Vector3 networkStartPosition; 

    void Start()
    {
        // PlayerManagerの参照を取得 (シーン内のどこかに存在すると仮定)
        playerManager = FindObjectOfType<PlayerManager>();
        
        if (playerManager == null)
        {
            Debug.LogError("PlayerManagerが見つかりません。ゲームオーバー同期が機能しません。", this);
        }

        initialPosition = transform.position;

        // マスタークライアントのみが移動ロジックとPrefab生成を実行
        if (PhotonNetwork.IsMasterClient)
        {
            if (points.Count > 0)
            {
                // 初期位置をリストの最初の要素として扱う
                points.Insert(0, initialPosition); 
                currentPointIndex = 1; // 最初の移動はpoints[0] (初期位置) から points[1] へ
                moveCoroutine = StartCoroutine(MoveBetweenPoints());
            }
        }
        else
        {
            // 非マスタークライアントは最初のネットワーク同期を待つ
            networkTargetPosition = transform.position;
        }
    }
    
    void Update()
    {
        // ----------------------------------------------------
        // ゲームオーバー制御
        // ----------------------------------------------------
        if (playerManager != null && playerManager.IsGameOver())
        {
            // ゲームオーバー時は移動を停止し、初期位置に戻す
            if (moveCoroutine != null)
            {
                StopCoroutine(moveCoroutine);
                moveCoroutine = null;
            }
            
            // 全クライアントで初期位置に戻す（同期された動きではないため、ローカルで実行）
            transform.position = initialPosition;
            return;
        }
        
        // ゲームオーバー状態から復帰した場合の再開処理 (マスタークライアントのみ)
        if (playerManager != null && !playerManager.IsGameOver() && moveCoroutine == null && PhotonNetwork.IsMasterClient && points.Count > 1)
        {
            // マスタークライアントの場合、移動を再開する
            // 初期状態に戻るため、indexもリセット
            currentPointIndex = 1; 
            transform.position = initialPosition;
            moveCoroutine = StartCoroutine(MoveBetweenPoints());
        }
        // ----------------------------------------------------
        
        // ----------------------------------------------------
        // 非マスタークライアントの同期位置補間 (★修正箇所)
        // ----------------------------------------------------
        if (!photonView.IsMine && points.Count > 0)
        {
            // マスター側が移動開始してからどれだけ時間が経過したか
            float timeSinceStart = (float)PhotonNetwork.Time - networkStartTime;
            
            // 補間率 (0.0 から 1.0)
            float t = networkDuration > 0 ? timeSinceStart / networkDuration : 1f;

            if (t < 1f)
            {
                // 移動中: networkStartPosition から networkTargetPosition へ線形補間
                transform.position = Vector3.Lerp(networkStartPosition, networkTargetPosition, t);
            }
            else
            {
                // 移動完了: 目標位置に固定
                transform.position = networkTargetPosition;
            }
        }
    }

    /// <summary>
    /// ポイント間を移動するコルーチン (マスタークライアントのみ実行)
    /// </summary>
    IEnumerator MoveBetweenPoints()
    {
        // 初回の待機
        yield return new WaitForSeconds(initialWait); 

        while (currentPointIndex < points.Count)
        {
            // 移動開始前の準備
            Vector3 startPosition = (Vector3)points[currentPointIndex - 1];
            Vector3 targetPosition = (Vector3)points[currentPointIndex];
            
            float distance = Vector3.Distance(startPosition, targetPosition);
            float duration = distance / moveSpeed;
            float elapsedTime = 0f;
            
            // ★同期用変数の更新 (Master Client)
            networkTargetPosition = targetPosition;
            networkDuration = duration;
            networkStartTime = (float)PhotonNetwork.Time; // 移動開始時刻
            
            // プレハブを生成 (すべてのクライアントでローカルに実行)
            photonView.RPC("RPC_SpawnPrefabsOnPath", RpcTarget.All, startPosition, targetPosition, 9, prefabYOffset);
            
            yield return new WaitForSeconds(waitAfterSpawn);

            while (elapsedTime < duration)
            {
                if (playerManager != null && playerManager.IsGameOver())
                {
                    yield break;
                }

                // 線形補間を使って滑らかに移動
                float t = elapsedTime / duration;
                transform.position = Vector3.Lerp(startPosition, targetPosition, t);
                
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // 完全に到着したことを確認
            transform.position = targetPosition;
            
            // 次のポイントへ
            currentPointIndex++;

            if (currentPointIndex >= points.Count)
            {
                moveCoroutine = null;
                yield break;
            }
            
            // 少し待ってから次の移動を開始
            yield return new WaitForSeconds(waitBeforeNextMove);
            
            // 待機中にゲームオーバーになったら即座に停止
            if (playerManager != null && playerManager.IsGameOver())
            {
                yield break;
            }
        }
    }

    /// <summary>
    /// ポイント間のパス上にプレハブを配置するRPC (すべてのクライアントで実行)
    /// </summary>
    [PunRPC]
    private void RPC_SpawnPrefabsOnPath(Vector3 start, Vector3 end, int count, float yOffset)
    {
        if (prefabToInstantiate == null) return;
        
        for (int i = 0; i < count; i++)
        {
            // 0から1までの補間値
            float t = (float)(i + 1) / (count + 1);
            
            // パス上の位置を計算
            Vector3 spawnPosition = Vector3.Lerp(start, end, t);

            // y座標にオフセットを適用
            spawnPosition.y += yOffset;

            // プレハブを生成 (ローカルで実行)
            Instantiate(prefabToInstantiate, spawnPosition, Quaternion.identity);
        }
    }
    
    /// <summary>
    /// ネットワーク同期処理 (★修正箇所)
    /// </summary>
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            // マスタークライアント (送信側)
            stream.SendNext(transform.position); // 現在の正確な位置 (主に初期補正用)
            stream.SendNext((Vector3)points[currentPointIndex - 1]); // ★送信: 移動開始点 (P_start)
            stream.SendNext(networkTargetPosition); // 目標位置 (P_end)
            stream.SendNext(networkDuration); // 移動にかかる時間
            stream.SendNext(networkStartTime); // 移動開始時刻
            stream.SendNext(currentPointIndex); // 現在のポイントインデックス
        }
        else
        {
            // 非マスタークライアント (受信側)
            Vector3 receivedPosition = (Vector3)stream.ReceiveNext(); 
            networkStartPosition = (Vector3)stream.ReceiveNext(); // ★受信: 移動開始点
            networkTargetPosition = (Vector3)stream.ReceiveNext();
            networkDuration = (float)stream.ReceiveNext();
            networkStartTime = (float)stream.ReceiveNext();
            networkCurrentIndex = (int)stream.ReceiveNext();
            
            // 初回受信時の位置合わせ (移動開始点P_0に移動するなど、大きなズレ防止に使う)
            if (networkCurrentIndex == 1 && transform.position != receivedPosition)
            {
                transform.position = receivedPosition;
            }
        }
    }
}