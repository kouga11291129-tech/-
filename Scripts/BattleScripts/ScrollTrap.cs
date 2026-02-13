using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun; 

// IPunObservableを実装し、OnPhotonSerializeViewで同期を行う
public class ScrollTrap : MonoBehaviourPunCallbacks, IPunObservable
{
    [Header("移動設定")]
    [Tooltip("トラップの移動速度（正の値）")]
    public float moveSpeed = 0.5f;
    private float originalMoveSpeed;

    [Header("移動座標 (2D)")]
    [Tooltip("トラップが移動を開始するワールド座標")]
    public Vector3 startPoint; // ★修正: 開始位置 (Inspector指定)
    [Tooltip("トラップが停止するワールド座標")]
    public Vector3 stopPoint;  // ★修正: 終了位置 (Inspector指定)

    // 内部的な目標位置（常に stopPoint を指す）
    private Vector3 targetPosition; 

    // ネットワーク同期用変数
    private Vector3 networkPosition;
    private float lagSmoothing = 0.1f;
    
    // PlayerManagerへの参照
    private PlayerManager playerManager; 

    void Start()
    {
        originalMoveSpeed = moveSpeed;
        
        // ★修正: 初期位置を startPoint に設定し、目標位置を stopPoint に設定する
        transform.position = startPoint;
        targetPosition = stopPoint;
        
        // Z座標は2Dに合わせて0に固定するか、Start時点のZを保持する
        transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
        targetPosition = new Vector3(targetPosition.x, targetPosition.y, 0f);
        
        playerManager = FindObjectOfType<PlayerManager>();
        if (playerManager == null)
        {
            Debug.LogError("PlayerManagerが見つかりません。ScrollTrapの動作は保証されません。", this);
        }
        
        if (!photonView.IsMine) // 非所有者（非マスタークライアント）は初期位置を同期位置として設定
        {
             networkPosition = transform.position;
        }
    }

    void Update()
    {
        // ネットワークの所有者（通常はマスタークライアント）のみが移動を計算する
        if (photonView.IsMine)
        {
            UpdateOwnerMovement();
        }
        else
        {
            // 非所有者は受信した位置に向けて滑らかに移動させる
            transform.position = Vector3.Lerp(transform.position, networkPosition, Time.deltaTime / lagSmoothing);
        }
    }
    
    /// <summary>
    /// 所有者側で実行される移動計算と状態制御ロジック
    /// </summary>
    private void UpdateOwnerMovement()
    {
        // ゲーム状態による速度制御 (元のロジックを維持)
        if (playerManager != null)
        {
            if (playerManager.GameClearManager != null && playerManager.GameClearManager.resultImage.activeSelf)
            {
                moveSpeed = 0f;
            }
            else if (playerManager.IsGameOver())
            {
                // GameOver時は ResetTrap() で初期位置に戻し、停止
                ResetTrap(); 
            }
            else
            {
                // ゲームプレイ中はトラップを動かす（停止中でない限り）
                StartTrap();
            }
        }
        
        // 停止中でない場合のみ移動を計算
        if (moveSpeed > 0f)
        {
            // ターゲット位置へ向けて線形に移動
            // 2Dなので、Vector3.forward/upなどは使わず、ターゲット座標へ向かう
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            // ★停止条件: ターゲットに到達したかチェック
            if (transform.position == targetPosition)
            {
                Debug.Log($"トラップが目標位置に到達したため停止しました: {targetPosition}");
                moveSpeed = 0f; // 速度をゼロにして停止
            }
        }
    }

    // IPunObservableインターフェースの実装
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            // データ送信 (所有者側)
            stream.SendNext(transform.position);
            stream.SendNext(moveSpeed); 
        }
        else
        {
            // データ受信 (非所有者側)
            networkPosition = (Vector3)stream.ReceiveNext();
            moveSpeed = (float)stream.ReceiveNext(); 

            float lag = Mathf.Abs((float)(PhotonNetwork.Time - info.SentServerTime));
            lagSmoothing = lag * 2f; 
        }
    }

    /// <summary>
    /// トラップを初期位置に戻し、停止する。
    /// </summary>
    public void ResetTrap()
    {
        if (photonView.IsMine)
        {
            transform.position = startPoint;
            moveSpeed = 0f; 
        }
    }
    
    /// <summary>
    /// トラップの移動を再開する。
    /// </summary>
    public void StartTrap()
    {
        if (photonView.IsMine)
        {
            // ターゲットに到達済みでなければ、移動を再開
            if (transform.position != targetPosition)
            {
                moveSpeed = originalMoveSpeed;
            }
        }
    }
}