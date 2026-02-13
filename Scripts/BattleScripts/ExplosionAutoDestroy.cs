using UnityEngine;
using System.Collections;
using Photon.Pun;

[RequireComponent(typeof(PhotonView))]
public class ExplosionAutoDestroy : MonoBehaviour
{
    [Tooltip("この時間（秒）が経過した後にオブジェクトを破棄します。アニメーションの長さに合わせてください。")]
    [SerializeField] private float lifetime = 0.3f;

    private PhotonView photonView;

    void Start()
    {
        photonView = GetComponent<PhotonView>();
        SoundSEManager.Instance.PlayBreakBossSound();

        // 自分がこのオブジェクトのオーナーである場合のみ、破棄処理のタイマーを開始
        if (photonView.IsMine)
        {
            StartCoroutine(DestroyAfterDelay());
        }
    }

    private IEnumerator DestroyAfterDelay()
    {
        // 設定されたlifetime秒だけ待機
        yield return new WaitForSeconds(lifetime);

        // ネットワーク経由で自身を破棄
        PhotonNetwork.Destroy(gameObject);
    }
}