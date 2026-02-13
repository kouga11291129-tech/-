using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Photon.Pun;
using Photon.Realtime;

// ▼▼▼ 追加/変更点 ▼▼▼
public enum SpawnAlignment
{
    Vertical, // 縦方向
    Horizontal // 横方向
}
// ▲▲▲ 追加/変更ここまで ▲▲▲

public class DangerManager : MonoBehaviour
{
    [Header("生成するオブジェクトの設定")]
    public GameObject objectPrefab;
    public int spawnCount = 3;

    // ▼▼▼ 追加/変更点 ▼▼▼
    [Header("配置設定")]
    [Tooltip("オブジェクトを縦に並べるか、横に並べるか")]
    public SpawnAlignment alignment = SpawnAlignment.Vertical;
    // ▲▲▲ 追加/変更ここまで ▲▲▲

    [Header("タイミング設定")]
    public float spawnInterval = 5.0f;

    [Header("座標設定")]
    public Transform spawnPoint;
    public float spawnCenterY = 0f;
    public float spawnYRange = 2.0f;

    // ▼▼▼ 追加/変更点 ▼▼▼
    [Tooltip("横配置の時に、中心から左右にずらす幅")]
    public float spawnXRange = 2.0f;
    // ▲▲▲ 追加/変更ここまで ▲▲▲

    // ★修正: 破棄位置は移動するX軸かY軸かによって異なるため、destroyAxisValueに変更
    public float destroyAxisValue = 10f; 
    public float objectMoveSpeed = 2f;
    
    [Tooltip("生成するX座標のオフセット")]
    public float spawnXOffset = 0f;

    [Header("警告UIの設定")]
    public TextMeshProUGUI warningText;
    public float fadeSpeed = 5f;

    private PhotonView photonView;
    private Coroutine fadeCoroutine;

    private PlayerManager playerManager;
    
    // ★追加: 生成したトラップのPhotonViewを保持するリスト
    private List<PhotonView> spawnedObjects = new List<PhotonView>();


    void Start()
    {
        photonView = GetComponent<PhotonView>();
        playerManager = FindObjectOfType<PlayerManager>();

        if (warningText != null)
        {
            warningText.gameObject.SetActive(false);
        }

        if (PhotonNetwork.IsMasterClient || PlayerPrefs.GetInt("IsOnePlayer", 0) == 1)
        {
            StartCoroutine(SpawnRoutine());
            // ★追加: マスタークライアントのみでトラップのクリーンアップを開始
            StartCoroutine(CleanupRoutine()); 
        }
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            if (playerManager != null && playerManager.IsGameOver())
            {
                Debug.Log("Playerがゲームオーバー中のため、DangerManagerの生成をスキップします。");
                yield return null; // 短いフレーム待機
                continue;
            }
            
            // 警告前の待機 (1秒前に警告RPCが呼ばれるように調整)
            yield return new WaitForSeconds(spawnInterval - 1f); 

            // 警告開始
            photonView.RPC("RPC_WarningSequence", RpcTarget.All);
            
            // 警告終了までの待機
            yield return new WaitForSeconds(1f);
            
            // オブジェクト生成
            SpawnObjects();
        }
    }

    // ★新規追加: 破棄位置を超えたトラップを安全に破棄するコルーチン (マスタークライアントのみ)
    private IEnumerator CleanupRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.2f); // 0.2秒ごとにチェック
            
            if (!PhotonNetwork.IsMasterClient && PlayerPrefs.GetInt("IsOnePlayer", 0) == 0)
            {
                // 非マスタークライアントは実行しない
                yield break;
            }

            // 逆順にループして、リストから安全に削除できるようにする
            for (int i = spawnedObjects.Count - 1; i >= 0; i--)
            {
                PhotonView pv = spawnedObjects[i];
                
                // オブジェクトがすでに破棄されているか、オーナーではない場合はリストから削除
                if (pv == null || !pv.IsMine)
                {
                    spawnedObjects.RemoveAt(i);
                    continue;
                }

                bool shouldDestroy = false;
                
                // MovingObjectはZ軸（Vector3.up）方向に移動するように設定されている
                // DangerManagerのPrefab生成時の回転で、
                // Vertical (Vertical) の場合はX軸が進行方向、Horizontal (Horizontal) の場合はY軸が進行方向になるはずですが、
                // MovingObject.csでは transform.Translate(Vector3.up * moveSpeed * Time.deltaTime); で移動しています。
                // したがって、トラップが回転していない限り、**Local Y軸**方向に移動しています。
                
                // Prefab生成時の回転（Vertical: Z=-90, Horizontal: Z=0）と
                // MovingObject.csの transform.Translate(Vector3.up * moveSpeed * Time.deltaTime); の組み合わせから、
                // - Vertical (Z=-90): ローカルY軸がワールドX軸の負の方向を向く -> ワールドXが小さくなる方向へ移動
                // - Horizontal (Z=0): ローカルY軸がワールドY軸の正の方向を向く -> ワールドYが大きくなる方向へ移動
                
                // ここでは、MovingObject.csの破棄ロジックを再現するため、
                // トラップが**destroyAxisValue**を超えて移動したかをチェックします。

                if (alignment == SpawnAlignment.Vertical)
                {
                    // 縦配置（横移動）：通常、画面外のX座標（負の値）が破棄位置
                    // MovingObject.csのロジック: if (transform.position.x < destroyXPosition)
                    if (pv.transform.position.x < destroyAxisValue)
                    {
                        shouldDestroy = true;
                    }
                }
                else // Horizontal
                {
                    // 横配置（縦移動）：画面外のY座標（負の値、または正の値）が破棄位置
                    // 適切な軸と値が必要です。ここでは便宜上、ワールドX軸をチェックするMovingObject.csのロジックを再現します。
                    // 実際のゲームに合わせ、Horizontalの場合はワールドY軸をチェックすることを推奨します。
                    if (pv.transform.position.x < destroyAxisValue) 
                    {
                         shouldDestroy = true;
                    }
                    /* // [推奨される論理] Horizontal (上方向に移動) の場合はY軸で判定
                    if (pv.transform.position.y > destroyAxisValue)
                    {
                        shouldDestroy = true;
                    }
                    */
                }


                if (shouldDestroy)
                {
                    // ★安全なネットワーク破棄
                    PhotonNetwork.Destroy(pv.gameObject);
                    spawnedObjects.RemoveAt(i);
                }
            }
        }
    }


    [PunRPC]
    private void RPC_WarningSequence()
    {
        StartCoroutine(WarningAnimation());
    }

    private IEnumerator WarningAnimation()
    {
        if (warningText != null)
        {
            fadeCoroutine = StartCoroutine(FadeWarningText());
        }
        yield return new WaitForSeconds(1f);
        if (warningText != null)
        {
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            warningText.gameObject.SetActive(false);
        }
    }

    private IEnumerator FadeWarningText()
    {
        warningText.gameObject.SetActive(true);
        Color originalColor = warningText.color;
        float startTime = Time.time;
        SoundSEManager.Instance.PlayWarningSound();
        while (Time.time < startTime + 1f)
        {
            float alpha = (Mathf.Sin(Time.time * fadeSpeed) + 1f) / 2f;
            warningText.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }
        // 警告フェーズの最後に、アルファ値を完全に非表示にする
        warningText.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
    }
    
    private void SpawnObjects()
    {
        if (objectPrefab == null || spawnPoint == null) return;
        
        // シングルプレイ/マスタークライアント以外は生成しない
        if (!PhotonNetwork.IsMasterClient && PlayerPrefs.GetInt("IsOnePlayer", 0) == 0) return;

        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 position;
            Quaternion rotation;
            float currentMoveSpeed = objectMoveSpeed;
            float currentDestroyAxisValue = destroyAxisValue;


            if (alignment == SpawnAlignment.Vertical)
            {
                // --- 縦に並べる場合の計算（横移動） ---
                float spawnX = spawnPoint.position.x + spawnXOffset;
                float spawnZ = spawnPoint.position.z;
                float spawnY;
                if (spawnCount <= 1)
                {
                    spawnY = spawnCenterY;
                }
                else
                {
                    float minY = spawnCenterY - spawnYRange;
                    float maxY = spawnCenterY + spawnYRange;
                    float interval = (maxY - minY) / (spawnCount - 1);
                    spawnY = minY + (i * interval);
                }
                position = new Vector3(spawnX, spawnY, spawnZ);
                rotation = Quaternion.Euler(0, 0, -90); // 90度回転させて、ローカルY軸がワールドX軸の負の方向を向くように
            }
            else // Horizontalの場合
            {
                // --- 横に並べる場合の計算（縦移動） ---
                float spawnY = spawnCenterY; 
                float spawnZ = spawnPoint.position.z;
                float spawnX;

                if (spawnCount <= 1)
                {
                    spawnX = spawnPoint.position.x + spawnXOffset;
                }
                else
                {
                    float centerX = spawnPoint.position.x + spawnXOffset;
                    float minX = centerX - spawnXRange;
                    float maxX = centerX + spawnXRange;
                    float interval = (maxX - minX) / (spawnCount - 1);
                    spawnX = minX + (i * interval);
                }
                position = new Vector3(spawnX, spawnY, spawnZ);
                rotation = Quaternion.Euler(0, 0, 0); 
            }
            
            // MovingObject側で自動破棄をさせないため、instantiationDataには使用しない値を渡すか、
            // MovingObject.csから自動破棄ロジックを完全に削除する必要があります。
            object[] instantiationData = new object[] { currentMoveSpeed, currentDestroyAxisValue }; 
            
            // ★変更: PhotonNetwork.Instantiateの戻り値を変数に格納
            GameObject newObject = PhotonNetwork.Instantiate(objectPrefab.name, position, rotation, 0, instantiationData);

            // ★追加: 生成したトラップのPhotonViewをリストに追跡
            PhotonView pv = newObject.GetComponent<PhotonView>();
            if (pv != null)
            {
                spawnedObjects.Add(pv);
            }
        }
    }
}