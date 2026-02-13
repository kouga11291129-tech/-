using UnityEngine;
using System.Collections;
using Photon.Pun;

[RequireComponent(typeof(Rigidbody2D), typeof(PhotonView), typeof(Collider2D))]
public class ProjectileMover : MonoBehaviour
{
    [Header("設定")]
    [SerializeField] private float rotationTorque = 200f;
    [SerializeField] private GameObject explosionPrefab; 

    private Rigidbody2D rb;
    private PhotonView photonView;
    private Collider2D col;
    private bool hasExploded = false; 

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        photonView = GetComponent<PhotonView>();
        col = GetComponent<Collider2D>();
        
        rb.isKinematic = true;
        col.enabled = false;
    }

    [PunRPC]
    public void Launch(Vector2 direction, float force)
    {
        
        gameObject.tag = "Trap";

        rb.isKinematic = false;
        rb.AddForce(direction * force, ForceMode2D.Impulse);
        rb.AddTorque(rotationTorque);
        
        StartCoroutine(EnableCollisionAfterDelay(0.07f));

        if (photonView.IsMine)
        {
            StartCoroutine(DestroyAfterTime(1.3f));
        }
    }
    
    private IEnumerator EnableCollisionAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (this != null && col != null) 
        {
            col.enabled = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (photonView.IsMine && !hasExploded)
        {
            // 多重実行を防ぐために、すぐにフラグを立てる
            hasExploded = true;

            // ▼▼▼ 追加: 衝突した相手のTagが"Box"だった場合の処理 ▼▼▼
            if (collision.gameObject.CompareTag("Box"))
            {
                // BoxにPhotonViewが付いているか確認
                PhotonView boxPhotonView = collision.gameObject.GetComponent<PhotonView>();
                if (boxPhotonView != null)
                {
                    // マスタークライアントに、BoxのViewIDを送って破壊を依頼する
                    this.photonView.RPC("RequestDestroyObject", RpcTarget.MasterClient, boxPhotonView.ViewID);
                }
            }
            else if (collision.gameObject.CompareTag("Boss"))
            {
                BossManager bossmanager = FindObjectOfType<BossManager>();
                if (!bossmanager.Isreduce)
                {
                    bossmanager.ReduceBossHp(5);
                }
                
            }
            else if (collision.gameObject.CompareTag("Trap2"))
            {
                PhotonNetwork.Destroy(collision.gameObject);
            }

            // 自分自身の爆発処理は常に行う
            Explode();
        }
    }

    // ▼▼▼ 追加: オブジェクト破壊をマスタークライアントに依頼するためのRPC ▼▼▼
    [PunRPC]
    private void RequestDestroyObject(int viewID)
    {
        // このRPCはマスタークライアントだけが受信して実行する
        GameObject objectToDestroy = PhotonView.Find(viewID)?.gameObject;
        if (objectToDestroy != null)
        {
            PhotonNetwork.Destroy(objectToDestroy);
            SoundSEManager.Instance.PlayBreakBoxSound();
        }
    }

    private void Explode()
    {
        if (explosionPrefab != null)
        {
            PhotonNetwork.Instantiate(explosionPrefab.name, transform.position, Quaternion.identity);
            SoundSEManager.Instance.PlayBreakObjectSound();
        }
        PhotonNetwork.Destroy(gameObject);
    }

    private IEnumerator DestroyAfterTime(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (this.gameObject != null && !hasExploded)
        {
            hasExploded = true;
            Explode();
        }
    }
}