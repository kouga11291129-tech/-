using UnityEngine;
using Photon.Pun; // Photonの機能を使うために追加

public class BlackBoxManager : MonoBehaviour
{
    [Header("射出する弾の設定")]
    [Tooltip("射出する弾のプレハブ")]
    [SerializeField] private GameObject bulletPrefab;

    [Tooltip("射出する弾の数")]
    [SerializeField] private int bulletCount = 5;

    [Tooltip("弾が広がる幅")]
    [SerializeField] private float spreadWidth = 10f;

    [Tooltip("弾の移動速度")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("射出パターンの設定")]
    [Tooltip("チェックを入れるとX軸に広がり、Y軸方向に移動します")]
    [SerializeField] private bool spreadOnXAxis = false;
    private PhotonView photonView;

    void Start()
    {
        photonView = GetComponent<PhotonView>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // マスタークライアントのみが弾を生成・自身を破棄するよう制御します
        if ((!PhotonNetwork.IsMasterClient || PlayerPrefs.GetInt("IsOnePlayer", 0) == 1) && collision.gameObject.CompareTag("Trap"))
        {
            photonView.RPC("RequestSpawnAndDestroy", RpcTarget.MasterClient);


        }
    }

    [PunRPC]
    private void RequestSpawnAndDestroy()
    {
        // この中身はマスタークライアントのPCでのみ実行される
        Debug.Log("マスタークライアントがリクエストを受信。弾を生成します。");

        // 弾を生成する（PhotonNetwork.Instantiateが全プレイヤーに同期してくれる）
        SpawnBullets();

        // 自身をネットワーク経由で破棄する（全プレイヤーから消える）
        PhotonNetwork.Destroy(gameObject);
    }

    private void SpawnBullets()
    {
        if (bulletCount <= 0 || bulletPrefab == null) return;

        // 弾が1つの場合の処理
        if (bulletCount == 1)
        {
            InstantiateAndInitializeBullet(transform.position);
            return;
        }

        // 複数の弾を生成する場合のループ
        for (int i = 0; i < bulletCount; i++)
        {
            float interval = spreadWidth / (bulletCount - 1);
            float offset = (i * interval) - (spreadWidth / 2);

            Vector3 spawnPos = spreadOnXAxis ?
            transform.position + new Vector3(offset, 0, 0) :
            transform.position + new Vector3(0, offset, 0);

            InstantiateAndInitializeBullet(spawnPos);
        }
    }

    private void InstantiateAndInitializeBullet(Vector3 position)
    {
        // パターンに応じて移動方向と回転を決定します
        Vector2 moveDirection = spreadOnXAxis ? Vector2.up : Vector2.right;
        Quaternion rotation = spreadOnXAxis ? Quaternion.Euler(0, 0, 90) : Quaternion.identity;

        // 弾の初期化に必要なデータを配列に格納します
        object[] instantiationData = new object[] { moveDirection, moveSpeed };

        // PhotonNetwork.Instantiate を使用して、全プレイヤーに弾を生成します
        // 第1引数は "Resources" フォルダ内にあるプレハブの名前（文字列）である必要があります
        Debug.Log("bulletPrefab.name: " + bulletPrefab.name);
        PhotonNetwork.Instantiate(bulletPrefab.name, position, rotation, 0, instantiationData);
    }
}



// IPunInstantiateMagicCallback を実装して、生成時のデータを受け取れるようにします
// public class BulletRuntimeMover : MonoBehaviour, IPunInstantiateMagicCallback
// {
//     private Vector2 moveDirection;
//     private float speed;
//     private bool isInitialized = false;

//     /// <summary>
//     /// PhotonNetwork.Instantiateでオブジェクトが生成された時に、全クライアントで自動的に呼ばれます。
//     /// </summary>
//     public void OnPhotonInstantiate(PhotonMessageInfo info)
//     {
//         // BlackBoxManagerから送られてきた初期化データを取得します
//         object[] data = info.photonView.InstantiationData;
        
//         // データを正しい型に変換して取り出します
//         Vector2 direction = (Vector2)data[0];
//         float moveSpeed = (float)data[1];

//         // 受け取ったデータを使って、移動設定を初期化します
//         InitializeMovement(direction, moveSpeed);
//     }

//     // 移動設定を初期化するためのメソッド
//     public void InitializeMovement(Vector2 direction, float moveSpeed)
//     {
//         moveDirection = direction.normalized;
//         speed = moveSpeed;
//         isInitialized = true;
//     }

//     void Update()
//     {
//         // 初期化が完了していなければ何もしません
//         if (!isInitialized) return;

//         // 設定された方向に移動し続けます
//         transform.Translate(moveDirection * speed * Time.deltaTime);
//     }
// }