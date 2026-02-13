using UnityEngine;
using Photon.Pun; // ★ Photonの機能を追加


// ★ 変更点: IPunInstantiateMagicCallbackインターフェースを実装
public class MovingObject : MonoBehaviour, IPunInstantiateMagicCallback
{
    private float moveSpeed;
    private float destroyXPosition;

    // ★ 変更点: PhotonViewを追加
    private PhotonView photonView;

    void Awake()
    {
        // ★ 変更点: PhotonViewを取得
        photonView = GetComponent<PhotonView>();
        SoundSEManager.Instance.PlayBallSound();

    }

    // ★ 変更点: PhotonNetwork.Instantiateで生成された時に自動で呼ばれるメソッド
    public void OnPhotonInstantiate(PhotonMessageInfo info)
    {
        // DangerManagerから送られてきた初期化データを受け取る
        object[] data = info.photonView.InstantiationData;
        this.moveSpeed = (float)data[0];
        // this.destroyXPosition = (float)data[1];
    }

    void Update()
    {
        // ★ 変更点: オーナー（マスタークライアント）のみが移動と破棄の処理を行う
        if (photonView.IsMine)
        {
            // 右方向にまっすぐ移動させる
            transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);

            // // 指定されたX座標を超えたら自身をネットワーク経由で破壊する
            // if (transform.position.x < destroyXPosition)
            // {
            //     // ★ 変更点: DestroyをPhotonNetwork.Destroyに変更
            //     PhotonNetwork.Destroy(this.gameObject);
            // }
        }
    }

    // ここでTagのGroundに触れたらDestroyする
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")|| collision.gameObject.CompareTag("Trap"))
        {
            PhotonNetwork.Destroy(this.gameObject);
        }
        

    }
}   