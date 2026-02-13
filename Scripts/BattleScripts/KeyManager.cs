using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;

public class KeyManager : MonoBehaviourPunCallbacks
{
    public int totalKeysToCollect = 5;
    private int keysCollected = 0;

    public Image[] keyImages;
    public GameObject gateObject;

    public GameObject player;
    public List<GameObject> collectedKeys = new List<GameObject>();

    public float followSpeed = 5f;
    public float followDistance = 0.75f;
    
    private bool isOnePlayer;

    void Start()
    {
        isOnePlayer = (PlayerPrefs.GetInt("IsOnePlayer", 0) == 1);
    }

    // KeyObjectから鍵が回収されたときに呼ばれるメソッド
    public void StartKeyFollow(GameObject collectedKey)
    {
        // 鍵の回収イベントをマスタークライアントに通知する
        // 鍵のPhotonView IDを取得してマスタークライアントに送信
        VibrationMng.ShortVibration();
        int keyViewID = collectedKey.GetComponent<PhotonView>().ViewID;
        photonView.RPC("RPC_PlayerCollectedKey", RpcTarget.MasterClient, keyViewID);
    }

    private void Update()
    {
        // 鍵が1つ以上存在する場合に追従処理を実行
        if (collectedKeys.Count > 0)
        {
            // 1番目の鍵の追従処理
            FollowTarget(collectedKeys[0], player.transform);

            // 2番目以降の鍵の追従処理
            for (int i = 1; i < collectedKeys.Count; i++)
            {
                FollowTarget(collectedKeys[i], collectedKeys[i - 1].transform);
            }
        }
    }

    // ターゲットを追跡するメソッド
    private void FollowTarget(GameObject follower, Transform target)
    {
        // 目標位置（ターゲットの現在位置から、追従したい距離分後ろ）
        Vector3 targetPosition = target.position - (target.right * followDistance);

        // 現在位置から目標位置に向かって移動
        follower.transform.position = Vector3.Lerp(
            follower.transform.position,
            targetPosition,
            Time.deltaTime * followSpeed
        );

        // ターゲットの向きに合わせる
        follower.transform.rotation = Quaternion.Lerp(
            follower.transform.rotation,
            target.rotation,
            Time.deltaTime * followSpeed
        );
    }
    
    // 非マスタークライアントからマスタークライアントへ鍵の回収を通知するRPC
    [PunRPC]
    private void RPC_PlayerCollectedKey(int collectedKeyViewID)
    {
        // この処理はマスタークライアントのみが実行します
        if (!PhotonNetwork.IsMasterClient) return;
        
        PhotonView collectedKeyView = PhotonView.Find(collectedKeyViewID);
        if (collectedKeyView != null && collectedKeys.Count < totalKeysToCollect)
        {
            keysCollected++;
            
            // 全クライアントに鍵のビューIDと数を同期するRPCを呼び出します
            photonView.RPC("RPC_UpdateKeysCollected", RpcTarget.All, keysCollected, collectedKeyViewID);
        }
    }

    // 全員に鍵の数とUIを同期するためのRPC
    [PunRPC]
    private void RPC_UpdateKeysCollected(int newKeysCollected, int collectedKeyViewID)
    {
        keysCollected = newKeysCollected;
        
        // UIの更新も全クライアントで行う
        // keysCollectedは1から始まるため、インデックスは0から始まるように調整
        if (keysCollected - 1 >= 0 && keysCollected - 1 < keyImages.Length)
        {
            keyImages[keysCollected - 1].color = Color.red;
        }

        // 鍵を追跡リストに追加する（すべてのクライアントで実行）
        PhotonView collectedKeyView = PhotonView.Find(collectedKeyViewID);
        if (collectedKeyView != null && !collectedKeys.Contains(collectedKeyView.gameObject))
        {
            collectedKeys.Add(collectedKeyView.gameObject);
        }

        if (keysCollected >= totalKeysToCollect)
        {
            if (isOnePlayer)
            {
                OpenGate();
            }
            else if (PhotonNetwork.IsMasterClient)
            {
                photonView.RPC("RPC_OpenGate", RpcTarget.All);
            }
        }
    }

    [PunRPC]
    private void RPC_OpenGate()
    {
        OpenGate();
    }

    private void OpenGate()
    {
        if (gateObject != null)
        {
            StartCoroutine(MoveGateDown(2f, 30f));
        }
    }

    private IEnumerator MoveGateDown(float duration, float distance)
    {
        Vector3 startPosition = gateObject.transform.position;
        Vector3 endPosition = startPosition + Vector3.down * distance;
        float timeElapsed = 0f;

        while (timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;
            float t = timeElapsed / duration;
            gateObject.transform.position = Vector3.Lerp(startPosition, endPosition, t);
            yield return null;
        }

        // 完全に目標位置に移動
        gateObject.transform.position = endPosition;
    }
}
