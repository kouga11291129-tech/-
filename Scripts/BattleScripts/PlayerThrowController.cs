using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;

public class PlayerThrowController : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private FloatingJoystick joystick;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Image aimArrowImage;
    [SerializeField] private Transform playerTransform;

    [Header("設定")]
    [SerializeField] private float maxLaunchForce = 20f;
    [SerializeField] private float minPullDistance = 0.2f;
    [Header("照準の矢印の幅")]
    [SerializeField] private float minArrowWidth = 20f;
    [SerializeField] private float maxArrowWidth = 100f;
    private float PrefabPosition = 0.075f;

    private float lastSyncTime = 0f;
    private const float syncInterval = 0.1f; // 同期間隔を短くして滑らかに

    private PhotonView photonView;
    private GameObject currentProjectile;
    private bool isAiming = false;
    private Vector2 lastAimDirection = Vector2.zero;

    void Start()
    {
        photonView = GetComponent<PhotonView>();

        // 自分のアバターのスクリプトだけがUIを非表示にする
        if (photonView.IsMine && aimArrowImage != null)
        {
            aimArrowImage.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // このスクリプトが自分のアバターのものでない場合は、何もしない
        // if (!photonView.IsMine)
        // {
        // return;
        // }

        // IsOnePlayerが1の場合は常に操作可能
        if (PlayerPrefs.GetInt("IsOnePlayer", 0) == 1)
        {
            HandleLocalPlayerInput();
        }
        // マルチプレイヤーモードでは、非クライアント（ゲスト）のみが操作可能
        else if (!PhotonNetwork.IsMasterClient)
        {
            HandleLocalPlayerInput();
        }
        // マスタークライアントの場合は、UIを非表示にする
        else
        {
            // if (joystick.gameObject.activeSelf) joystick.gameObject.SetActive(false);
            // if (isAiming)
            // {
            // // マスターが誤って照準を出していたらリセット
            // ResetAiming();
            // }
            joystick.gameObject.SetActive(false);
        }
    }

    private void HandleLocalPlayerInput()
    {
        if (!joystick.gameObject.activeSelf) joystick.gameObject.SetActive(true);

        Vector2 inputDir = new Vector2(joystick.Horizontal, joystick.Vertical);
        float pullDistance = inputDir.magnitude;

        if (pullDistance > minPullDistance)
        {
            if (!isAiming)
            {
                isAiming = true;
                StartAiming();
            }
            UpdateAiming(inputDir);
        }
        else if (isAiming)
        {
            LaunchProjectile();
        }
    }

    private void StartAiming()
    {
        if (playerTransform == null) return;

        // 自分のUIを有効化し、RPCで他のプレイヤーに通知
        SetAimVisualState(true, 0);
        photonView.RPC("RPC_SetAimVisualState", RpcTarget.Others, true, 0f);

        currentProjectile = PhotonNetwork.Instantiate(projectilePrefab.name, playerTransform.position, Quaternion.identity);

        if (currentProjectile != null)
        {
            int projectileViewID = currentProjectile.GetComponent<PhotonView>().ViewID;
            int parentViewID = playerTransform.gameObject.GetComponent<PhotonView>().ViewID;

            SetParent(projectileViewID, parentViewID); 
            photonView.RPC("RPC_SetParent", RpcTarget.OthersBuffered, projectileViewID, parentViewID);
        
        }
    }

    private void UpdateAiming(Vector2 inputDir)
    {
        if (currentProjectile == null || playerTransform == null) return;

        lastAimDirection = inputDir;

        Vector2 launchDirection = -inputDir.normalized;
        float angle = Mathf.Atan2(launchDirection.y, launchDirection.x) * Mathf.Rad2Deg;

        // 自分のUIを更新
        SetAimVisualRotation(angle);
        SetAimVisualWidth(inputDir.magnitude);

        // 一定間隔で角度を他のプレイヤーに同期
        if (Time.time - lastSyncTime > syncInterval)
        {
            lastSyncTime = Time.time;
            photonView.RPC("RPC_SetAimVisualRotation", RpcTarget.Others, angle);
        }
    }

    private void LaunchProjectile()
    {
        if (currentProjectile != null)
        {
            currentProjectile.transform.SetParent(null);
            Vector2 launchDirection = -lastAimDirection.normalized;
            float pullAmount = Mathf.Clamp01(lastAimDirection.magnitude);
            float launchForce = pullAmount * maxLaunchForce;

            PhotonView projectilePV = currentProjectile.GetComponent<PhotonView>();
            if (projectilePV != null)
            {
                projectilePV.RPC("Launch", RpcTarget.All, launchDirection, launchForce);
                SoundSEManager.Instance.PlayThrowObjectSound();
            }
        }

        ResetAiming();
        currentProjectile = null;
    }

    private void ResetAiming()
    {
        isAiming = false;
        // 自分のUIを無効化し、RPCで他のプレイヤーに通知
        SetAimVisualState(false, 0);
        photonView.RPC("RPC_SetAimVisualState", RpcTarget.Others, false, 0f);
    }

    // --- UI操作とRPCをここにまとめる ---

    private void SetAimVisualState(bool isActive, float angle)
    {
        if (aimArrowImage != null)
        {
            aimArrowImage.gameObject.SetActive(isActive);
            if (isActive)
            {
                // ▼▼▼ 変更点: UIの位置をアンカーの中心に固定 ▼▼▼
                aimArrowImage.rectTransform.anchoredPosition = Vector2.zero;
                aimArrowImage.transform.rotation = Quaternion.Euler(0, 0, angle);
            }
        }
    }

    private void SetAimVisualRotation(float angle)
    {
        if (aimArrowImage != null && aimArrowImage.gameObject.activeSelf)
        {
            // ▼▼▼ 変更点: UIの位置をアンカーの中心に固定 ▼▼▼
            aimArrowImage.rectTransform.anchoredPosition = Vector2.zero;
            aimArrowImage.transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    private void SetAimVisualWidth(float pullMagnitude)
    {
        if (aimArrowImage != null)
        {
            float pullAmount = Mathf.Clamp01(pullMagnitude);
            float newWidth = Mathf.Lerp(minArrowWidth, maxArrowWidth, pullAmount);
            RectTransform arrowRect = aimArrowImage.rectTransform;
            arrowRect.sizeDelta = new Vector2(newWidth, arrowRect.sizeDelta.y);
        }
    }
    private void SetParent(int projectileViewID, int parentViewID)
    {
        PhotonView projectileView = PhotonView.Find(projectileViewID);
        PhotonView parentView = PhotonView.Find(parentViewID);

        if (projectileView != null && parentView != null)
        {
            projectileView.transform.SetParent(parentView.transform);
            projectileView.transform.localPosition = new Vector3(0, PrefabPosition, 0);
        }
    }

    [PunRPC]
    private void RPC_SetAimVisualState(bool isActive, float angle)
    {
        // このRPCは相手の"抜け殻"アバターのスクリプトで実行される
        SetAimVisualState(isActive, angle);
    }
    [PunRPC]
    private void RPC_SetParent(int projectileViewID, int parentViewID)
    {
        SetParent(projectileViewID, parentViewID);
    }

    [PunRPC]
    private void RPC_SetAimVisualRotation(float angle)
    {
        // このRPCは相手の"抜け殻"アバターのスクリプトで実行される
        SetAimVisualRotation(angle);
    }
}