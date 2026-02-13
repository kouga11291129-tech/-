using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using System.Collections;

[RequireComponent(typeof(PhotonView))]
public class AttackPrefab : MonoBehaviour
{
    private BossManager bossManager;
    private PhotonView photonView;
    private bool isOnePlayer;
    public int AtackDamage = 5;

    void Start()
    {
        bossManager = FindObjectOfType<BossManager>();
        photonView = GetComponent<PhotonView>();
        isOnePlayer = PlayerPrefs.GetInt("IsOnePlayer", 0) == 1;
        SoundSEManager.Instance.PlayBallSound();

        if (photonView.IsMine || isOnePlayer)
        {
            StartCoroutine(DestroyAfterSeconds(5.5f));
        }
    }

    private IEnumerator DestroyAfterSeconds(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (this.gameObject != null && (photonView.IsMine || isOnePlayer))
        {
            DestroyProjectile();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (photonView.IsMine || isOnePlayer)
        {
            if (bossManager != null)
            {
                if (collision.gameObject.CompareTag("Ground") && !bossManager.Isreduce)
                {
                    bossManager.ReduceBossHp(AtackDamage);
                    DestroyProjectile();
                    Debug.Log("Groundの方で攻撃");
                }
                
            }
            // ★修正点: 1人プレイとオンラインで破壊処理を共通化
            
        }
    }

    void DestroyProjectile()
    {
        if (isOnePlayer || !PhotonNetwork.IsConnected)
        {
        Destroy(gameObject);
        }
        else if (photonView.IsMine)
        {
        PhotonNetwork.Destroy(gameObject);
        }

        Debug.Log("Projectile destroyed");
    }
}