using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun; // Photonを使うために必要

// IPunObservableを実装し、OnPhotonSerializeViewで同期を行う
public class MoveBlockManager : MonoBehaviourPunCallbacks, IPunObservable
{
    [Header("移動設定")]
    public bool isHorizontal = true;
    public float distance = 3f;
    public float speed = 1f;

    [Header("ガイド表示")]
    public GameObject markerPrefab;
    public int markerCount = 9;

    private Vector3 startPos;
    private List<GameObject> markers = new List<GameObject>();

    // ▼▼▼ ネットワーク同期用変数 ▼▼▼
    // 他のクライアントから受信したターゲット位置
    private Vector3 networkPosition;
    // 補間に使う時間
    private float lagSmoothing = 0.1f;
    // ▲▲▲ ネットワーク同期用変数 ▲▲▲

    void Start()
    {
        startPos = transform.position;

        // マーカー配置（Start処理は同期と無関係なので変更なし）
        for (int i = 0; i < markerCount; i++)
        {
            float t = (float)i / (markerCount - 1);
            Vector3 offset = isHorizontal
                ? Vector3.right * distance * t
                : Vector3.up * distance * t;

            Vector3 markerPos = startPos + offset;
            GameObject marker = Instantiate(markerPrefab, markerPos, Quaternion.identity);
            markers.Add(marker);
        }

        // 非マスタークライアントはこのスクリプトのUpdate()による自己移動を停止
        if (!PhotonNetwork.IsMasterClient)
        {
            // Update関数内の自己位置更新を無効化するために、enabledをfalseにするか、
            // Update内でIsMasterClientをチェックするロジックを使う。
            // 今回はUpdate内でチェックします。
            networkPosition = startPos;
        }
    }

    void Update()
    {
        // ▼▼▼ 同期ロジック ▼▼▼
        if (PhotonNetwork.IsMasterClient)
        {
            // マスタークライアントのみがブロックの位置を計算して動かす責任を持つ
            MoveBlockLocal();
        }
        else
        {
            // 非マスタークライアントは、受信した位置に向けて滑らかに移動させる
            transform.position = Vector3.Lerp(transform.position, networkPosition, Time.deltaTime / lagSmoothing);
        }
        // ▲▲▲ 同期ロジック ▲▲▲
    }
    
    // ブロックの位置をローカルで計算する共通メソッド
    private void MoveBlockLocal()
    {
        // Time.time の代わりに、ゲーム内の絶対時間である PhotonNetwork.Time を使用し、同期の基準とする
        float time = (float)PhotonNetwork.Time;
        float offset = Mathf.PingPong(time * speed, distance);

        if (isHorizontal)
        {
            transform.position = new Vector3(startPos.x + offset, startPos.y, startPos.z);
        }
        else
        {
            transform.position = new Vector3(startPos.x, startPos.y + offset, startPos.z);
        }
    }


    // IPunObservableインターフェースの実装
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            // ▼▼▼ データ送信 (マスタークライアントの責任) ▼▼▼
            // マスタークライアントは自身の正確な位置を送信する
            stream.SendNext(transform.position);
        }
        else
        {
            // ▼▼▼ データ受信 (非マスタークライアントの責任) ▼▼▼
            // 受信した位置をネットワーク位置として保存
            networkPosition = (Vector3)stream.ReceiveNext();

            // 受信したデータのタイムスタンプ差分を利用して補間のラグを計算
            float lag = Mathf.Abs((float)(PhotonNetwork.Time - info.SentServerTime));
            lagSmoothing = lag * 2f; // 遅延が大きければ補間時間も長くする
        }
    }

    // 点線ガイド表示（Gizmosはネットワーク同期とは無関係）
    void OnDrawGizmos()
    {
        // プレイ中で、かつStart()が呼ばれている場合のみ（startPosが設定されているか）
        if (Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            Vector3 currentStartPos = startPos;

            int segments = 20;
            float step = distance / segments;

            for (int i = 0; i < segments; i += 2)
            {
                Vector3 p1, p2;

                if (isHorizontal)
                {
                    p1 = currentStartPos + Vector3.right * (i * step);
                    p2 = currentStartPos + Vector3.right * ((i + 1) * step);
                }
                else
                {
                    p1 = currentStartPos + Vector3.up * (i * step);
                    p2 = currentStartPos + Vector3.up * ((i + 1) * step);
                }

                Gizmos.DrawLine(p1, p2);
            }
        }
        else
        {
            // エディタ上で表示するためのロジック（オプション）
            // isPlayingでない場合、現在のTransformの位置をstartPosとして仮定
            Gizmos.color = Color.cyan;
            Vector3 previewStartPos = transform.position;
            Vector3 endPos = previewStartPos + (isHorizontal ? Vector3.right : Vector3.up) * distance;
            Gizmos.DrawLine(previewStartPos, endPos);
        }
    }
}