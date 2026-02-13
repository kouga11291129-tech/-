using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class KeyObject : MonoBehaviourPunCallbacks
{
    private KeyManager keyManager;
    private bool isOnePlayer;

    void Start()
    {
        keyManager = FindObjectOfType<KeyManager>();
        // PlayerPrefsから一人用モードかどうかを取得
        isOnePlayer = (PlayerPrefs.GetInt("IsOnePlayer", 0) == 1);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap"))
        {
            // 既に回収中や追従中の鍵を複数回トリガーしないようにガード
            if (keyManager != null && keyManager.collectedKeys.Contains(this.gameObject))
            {
                return;
            }

            if (isOnePlayer)
            {
                TriggerTrap();
            }
            else
            {
                // RPCをマスタークライアントにのみ送信し、TriggerTrapを要求する
                photonView.RPC("RPC_TriggerTrap", RpcTarget.MasterClient);
            }
        }
    }

    [PunRPC]
    private void RPC_TriggerTrap()
    {
        // このRPCはマスタークライアントのみで実行される
        if (PhotonNetwork.IsMasterClient)
        {
            TriggerTrap();
        }
    }

    private void TriggerTrap()
    {
        // 1. IsTriggerをtrueに設定
        Collider2D myCollider = GetComponent<Collider2D>();
        if (myCollider != null)
        {
            myCollider.isTrigger = true;
        }

        // 2. 鍵の状態をローカルで変更 (親の解除、Rotation/Scaleの変更)
        // ★★★ 修正・追加箇所 ★★★
        TransformChange(); 
        // ★★★ 修正・追加箇所はここまで ★★★

        // 3. すべてのクライアントにコライダーの状態とTransformの変更を同期するRPCを呼び出す
        photonView.RPC("RPC_SyncIsTrigger", RpcTarget.All, true);
        
        // ★★★ 修正・追加箇所 ★★★
        // 親の解除とTransformの変更を全クライアントに同期
        photonView.RPC("RPC_SyncTransform", RpcTarget.All);
        // ★★★ 修正・追加箇所はここまで ★★★

        // 4. KeyManagerのメソッドを呼び出す（追従開始）
        keyManager.StartKeyFollow(this.gameObject);
        SoundSEManager.Instance.PlayGetkeySound();
    }
    
    // ★追加: ローカルでTransformを変更するメソッド
    private void TransformChange()
    {
        // 親を解除 (そうではないようにする)
        transform.SetParent(null);

        // Rotationを全て0にリセット
        transform.rotation = Quaternion.identity; 
        
        // Scaleを2, 2, 1に変更
        transform.localScale = new Vector3(2f, 2f, 1f); 
    }


    // 全クライアントにIsTriggerの状態を同期するためのRPC
    [PunRPC]
    private void RPC_SyncIsTrigger(bool isTriggerState)
    {
        Collider2D myCollider = GetComponent<Collider2D>();
        if (myCollider != null)
        {
            myCollider.isTrigger = isTriggerState;
        }
    }

    // ★追加: 全クライアントにTransformの変更を同期するためのRPC
    [PunRPC]
    private void RPC_SyncTransform()
    {
        // 既にマスター側で TransformChange() が呼ばれているため、
        // 非マスター側はRPCを受け取った時点で TransformChange() を実行する
        TransformChange(); 
    }
}