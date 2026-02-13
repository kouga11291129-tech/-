using UnityEngine;
using Photon.Pun; // PUNを使用するために必要

// IPunObservableインターフェースを実装して同期処理を可能にする
public class BoundBall : MonoBehaviourPun, IPunObservable
{
    // Y軸のサインカーブ設定
    public float amplitude = 5f; // サインカーブの振幅
    public float speed = 1f;     // サインカーブの速度

    // X軸の往復運動設定
    public float moveSpeedX = 5f;  // X軸の移動速度
    public float rangeX = 10f;     // 初期位置からのX軸の往復範囲 (片側)

    // プレイヤーが跳ね返る力
    public float bounceForce = 10f;

    // プライベート変数
    private float startY;         // オブジェクトの初期y座標
    private float startX;         // オブジェクトの初期x座標
    private int directionX = 1;   // X軸の進行方向 (1:右, -1:左)

    // ネットワーク同期用プライベート変数
    private Vector3 m_NetworkPosition; // ネットワークから受信した目標位置
    private float m_NetworkTime = 0f; // ネットワークから受信した時刻
    private float m_Lag = 0f;         // 受信側で使うラグ（補間に使用）

    void Start()
    {
        // 初期y座標とx座標を保存
        startY = transform.position.y;
        startX = transform.position.x;
        
        // ネットワーク同期用の初期位置を設定
        m_NetworkPosition = transform.position;

        // X軸の初期方向を決定（初回 Update で正しい位置になるように）
        // 厳密には、startXから少しずれた位置に配置されることがあるため、
        // 最初の方向を計算するか、または初期位置をクランプする必要があります。
        // ここではシンプルに、インスタンス化された位置のX座標に基づいて初期方向を計算します。
        directionX = (transform.position.x >= startX) ? 1 : -1;
    }

    void Update()
    {
        if (photonView.IsMine)
        {
            // (1) クライアントマスター (IsMine) の処理
            
            // X軸の動きを計算
            float newX = transform.position.x + moveSpeedX * directionX * Time.deltaTime;
            
            // X軸の範囲チェック
            if (newX > startX + rangeX || newX < startX - rangeX)
            {
                directionX *= -1; // 進行方向を反転
                newX = Mathf.Clamp(newX, startX - rangeX, startX + rangeX); // 範囲内にクランプ
            }
            
            // Y軸の動きを計算 (サインカーブ)
            float newY = startY + amplitude * Mathf.Sin(Time.time * speed);
            
            // オブジェクトの位置を更新
            transform.position = new Vector2(newX, newY);
        }
        else
        {
            // (2) 非クライアントマスター (Remote) の処理
            
            // 受信した目標位置に向けて線形補間 (Lerp) を行うことで動きをスムーズにする
            
            // 受信データの遅延を考慮した補間
            float newLag = Time.time - m_NetworkTime;
            // 極端なラグを避けるためにクランプ（任意）
            // if (newLag < 0) newLag = 0; 

            // 補間率: 速度を調整したい場合は Time.deltaTime に乗算
            float t = Time.deltaTime * 10f; // 例: 10倍速で目標に追いつく
            
            // 現在位置から目標位置 (m_NetworkPosition) へ補間
            transform.position = Vector3.Lerp(transform.position, m_NetworkPosition, t);
        }
    }
    
    /// <summary>
    /// ネットワーク同期処理
    /// </summary>
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            // クライアントマスター（書き込み側）
            // 自分の正確な位置、X軸の方向、現在の時刻を送る
            stream.SendNext(transform.position);
            stream.SendNext(directionX);
            stream.SendNext(Time.time);
        }
        else
        {
            // 非クライアントマスター（受信側）
            // 受信したデータを受信側の目標として設定
            m_NetworkPosition = (Vector3)stream.ReceiveNext();
            directionX = (int)stream.ReceiveNext(); // 方向を同期（理論上は不要だが安全のため）
            m_NetworkTime = (float)stream.ReceiveNext();

            // 受信時刻から現在の遅延（ラグ）を計算
            m_Lag = Time.time - m_NetworkTime;

            // 受信した情報に基づいて、即座に位置を補間開始できるように m_NetworkPosition に少し補正をかけることもできますが、
            // シンプルな Lerp 補間を使う場合は m_NetworkPosition のみを使用します。
            
            // この場合、Update() 内の Lerp でスムーズな同期が実現されます。
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 衝突判定は、すべてのクライアントでローカルに行う
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            
            if (playerRb != null)
            {
                playerRb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
            }
        }
    }
}