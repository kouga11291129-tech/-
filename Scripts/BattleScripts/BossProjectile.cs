using UnityEngine;
using Photon.Pun;

[RequireComponent(typeof(PhotonView))]
public class BossProjectile : MonoBehaviour
{
    public enum MoveMode { Circular, Homing }
    private MoveMode currentMode;
    private Transform target;
    private Transform centerPoint;
    private float rotateSpeed = 90f;
    private float moveSpeed = 5f;
    private float orbitDistance;
    private PhotonView photonView;
    private bool isOnePlayer;

    void Awake()
    {
        photonView = GetComponent<PhotonView>();
        isOnePlayer = PlayerPrefs.GetInt("IsOnePlayer", 0) == 1;
    }

    // 1人プレイ用のSetup
    public void Setup(MoveMode mode, Transform playerTarget, Transform bossCenter)
    {
        this.currentMode = mode;
        this.target = playerTarget;
        this.centerPoint = bossCenter;
        Initialize();
    }
    
    // オンライン用のRPC Setup
    [PunRPC]
    public void RPC_Setup(int mode, int playerViewID, int bossViewID)
    {
        this.currentMode = (MoveMode)mode;
        PhotonView pvPlayer = PhotonView.Find(playerViewID);
        if (pvPlayer != null) this.target = pvPlayer.transform;
        PhotonView pvBoss = PhotonView.Find(bossViewID);
        if (pvBoss != null) this.centerPoint = pvBoss.transform;
        Initialize();
    }
    
    private void Initialize()
    {
        if (currentMode == MoveMode.Circular && centerPoint != null)
        {
            orbitDistance = Vector3.Distance(transform.position, centerPoint.position);
        }
    }

    void Update()
    {
        // ★修正点: オーナー、または1人プレイの場合に動く
        if (!photonView.IsMine && !isOnePlayer) return;

        if (currentMode == MoveMode.Circular)
        {
            if (centerPoint == null) { DestroyProjectile(); return; }
            transform.RotateAround(centerPoint.position, Vector3.up, rotateSpeed * Time.deltaTime);
            Vector3 direction = (transform.position - centerPoint.position).normalized;
            transform.position = centerPoint.position + direction * orbitDistance;
        }
        else if (currentMode == MoveMode.Homing)
        {
            if (target != null)
            {
                Vector3 direction = (target.position - transform.position).normalized;
                transform.position += direction * moveSpeed * Time.deltaTime;
                transform.LookAt(target);
            }
            else
            {
                transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
            }
        }
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (photonView.IsMine || isOnePlayer)
        {
            DestroyProjectile();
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
    }
}