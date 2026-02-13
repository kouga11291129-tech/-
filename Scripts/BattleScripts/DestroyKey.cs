using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun; // Photonの機能を使うために必要

// Photonの同期機能を使うため、MonoBehaviourPunCallbacksを継承
public class DestroyKey : MonoBehaviourPunCallbacks
{
    // === インスペクターで設定する項目 ===
    [Header("非表示にするオブジェクト")]
    public List<GameObject> targetObjectsToHide = new List<GameObject>(); // public List<GameObject>

    void Start()
    {
        // 特に初期処理なし
    }

    void Update()
    {
        // 特に毎フレームの処理なし
    }

    /// <summary>
    /// 全てのターゲットオブジェクトを非表示にし、その状態を全クライアントに同期します。
    /// </summary>
    public void DestroyKeyStart()
    {
        // マスタークライアントのみがRPCを呼び出す責任を持ちます
        if (PhotonNetwork.IsMasterClient)
        {
            // 全クライアントに非表示にするRPCを呼び出す
            photonView.RPC("RPC_SetObjectsInactive", RpcTarget.All);
        }
        else
        {
            // シングルプレイの場合や非マスタークライアントがローカルでテストする場合
            // ローカルで直接処理を呼び出します（ただし、マルチプレイの設計では推奨されない）
            // マルチプレイではマスタークライアントからのRPCを待つべき
            // 安全のため、ここではマスタークライアントと同じ処理をローカルで実行させます。
            SetObjectsInactiveLocal();
        }
    }

    /// <summary>
    /// RPCで呼ばれ、全クライアントで実行されます。
    /// </summary>
    [PunRPC]
    private void RPC_SetObjectsInactive()
    {
        // 全クライアントで非表示処理を実行
        SetObjectsInactiveLocal();
    }

    /// <summary>
    /// オブジェクトを非表示にするローカル処理
    /// </summary>
    private void SetObjectsInactiveLocal()
    {
        foreach (GameObject obj in targetObjectsToHide)
        {
            if (obj != null)
            {
                obj.SetActive(false);
                Debug.Log($"オブジェクトを非表示にしました: {obj.name}");
            }
        }
    }
}