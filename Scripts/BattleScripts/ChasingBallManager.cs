using UnityEngine;
using Photon.Pun;

// 必要なコンポーネントを自動で追加する
[RequireComponent(typeof(PhotonView))]
[RequireComponent(typeof(PhotonTransformView))]
public class ChasingBallManager : MonoBehaviour
{
    [Tooltip("ボールがプレイヤーを追跡する速度")]
    public float moveSpeed = 5f;

    private Transform targetPlayer; // 追跡対象のプレイヤー
    private PhotonView photonView;
    private AttackPrefab attackPrefab;

    // Awake is called when the script instance is being loaded
    void Awake()
    {
        // 自身のPhotonViewコンポーネントを取得

    }

    // Start is called before the first frame update
    void Start()
    {
        photonView = GetComponent<PhotonView>();
        SoundSEManager.Instance.PlayBallSound();
        attackPrefab = FindObjectOfType<AttackPrefab>();
        // マスタークライアントだけが追跡対象のプレイヤーを探す
        if (PhotonNetwork.IsMasterClient || PlayerPrefs.GetInt("IsOnePlayer", 0) == 1)
        {
            FindAndSetTarget();
            StartCoroutine(DestroyAfterSeconds(5f));
        }
    }

    // マスタークライアントが最も近いプレイヤーを探して、全プレイヤーに通知するメソッド
    void FindAndSetTarget()
    {
        if (!photonView.IsMine) return;
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        Transform closestPlayer = null;
        float minDistance = Mathf.Infinity;

        // シーン内の全プレイヤーから最も近いプレイヤーを探す
        foreach (GameObject player in players)
        {
            float distance = Vector3.Distance(transform.position, player.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestPlayer = player.transform;
            }
        }

        if (closestPlayer != null)
        {
            Debug.Log("最も近いプレイヤーを発見: " + closestPlayer.name);
            // 見つけたプレイヤーのViewIDを全プレイヤーにRPCで送信
            int targetViewID = closestPlayer.GetComponent<PhotonView>().ViewID;
            photonView.RPC("SetTarget", RpcTarget.All, targetViewID);
        }
        else
        {
            Debug.LogError("エラー: シーン内に'Player'タグを持つオブジェクトが見つかりません。");
        }
    }

    // 全てのクライアントで追跡対象を設定するためのRPC
    [PunRPC]
    void SetTarget(int viewID)
    {
        PhotonView targetView = PhotonView.Find(viewID);
        if (targetView != null)
        {
            targetPlayer = targetView.transform;
            Debug.Log("追跡対象を設定しました。");
        }
    }

    // Update is called once per frame
    void Update()
    {
        // 動きの計算はマスタークライアントだけが行う
        // 他のプレイヤーの画面ではPhotonTransformViewが自動で位置を同期してくれる
        if (PhotonNetwork.IsMasterClient && targetPlayer != null)
        {
            // プレイヤーの方向を計算
            Vector3 directionToPlayer = (targetPlayer.position - transform.position).normalized;

            // その方向に向かって移動
            transform.position += directionToPlayer * moveSpeed * Time.deltaTime;
        }
    }

    // 他のColliderと衝突した時に呼び出されるメソッド (3Dに変更)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // マスタークライアントだけが衝突判定と破棄の命令を行う
        if (PhotonNetwork.IsMasterClient)
        {
            // 衝突した相手のタグが"Ground"だった場合

            if (collision.gameObject.CompareTag("Ground"))
            {
                if (attackPrefab != null) return;
                Debug.Log("Groundに接触したため、ネットワーク経由で自身を破棄します。");
                // ネットワーク上の全プレイヤーからこのオブジェクトを削除する
                PhotonNetwork.Destroy(gameObject);
            }
            if (collision.gameObject.CompareTag("Player"))
            {
                // ネットワーク上の全プレイヤーからこのオブジェクトを削除する
                PhotonNetwork.Destroy(gameObject);
                Debug.Log("Playerに接触したため、ネットワーク経由で自身を破棄します。");

            }
            if (collision.gameObject.CompareTag("Trap"))
            {
                // ネットワーク上の全プレイヤーからこのオブジェクトを削除する
                PhotonNetwork.Destroy(gameObject);
                Debug.Log("Trapに接触したため、ネットワーク経由で自身を破棄します。");

            }

        }
    }
    private System.Collections.IEnumerator DestroyAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (photonView.IsMine)
        {
            Debug.Log("時間経過により、ネットワーク経由で自身を破棄します。");
            PhotonNetwork.Destroy(gameObject);
        }
    }
}