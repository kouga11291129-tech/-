using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using Photon.Pun;
using Photon.Realtime;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class PlayerManager : MonoBehaviourPunCallbacks
{
    [Header("Movement Settings")]
    public float moveSpeed = 6.0f;
    public float maxHoldTime = 1.0f;
    public float maxJumpForce = 8.0f;
    public FloatingJoystick inputMove;
    public GameObject JumpButton;

    [Header("Fall/GameOver Settings")]
    public float fallSpeedThreshold = -15f;
    private bool isGameOver = false;
    private bool isFallingTooFast = false;


    [Header("Goal Direction UI")]
    public Transform goalTransform;
    public RectTransform indicatorImage;
    private float lastSentAngle = 0f;
    private float angleThreshold = 10f;

    [Header("GameOver UI")]
    public Cinemachine.CinemachineVirtualCamera virtualCamera;
    public SpriteRenderer playerSprite;

    public TextMeshProUGUI gameOverText1;
    public TextMeshProUGUI gameOverText2;
    public GameObject PlayerHeartCountImage;
    public GameObject rotatingObject;
    public TextMeshProUGUI PlayerCountText;

    [Header("Return UI")]
    public RectTransform EggImage;
    public GameObject ContinueButton;
    public GameObject ReturnButton;
    private Button returnButton;
    [SerializeField] private RectTransform childImageA;
    [SerializeField] private RectTransform childImageB;

    [Header("Respawn")]
    [SerializeField] private float respawnLift = 0.5f;

    [Header("Internal State")]
    public int rotationCount = 7;
    private Color originalColor;
    private Color targetColor = Color.blue;
    private Rigidbody2D rb;
    private bool isGrounded = false;
    private float holdTime = 0f;
    private Vector3 originalScale;
    private bool isPressingJump = false;
    public int PlayerHeart = 2;
    private int GameResetCount = 0;
    private float defaultCameraSize;
    private int IsOnePlayer;
    private bool Goal = false;

    private bool isInDangerZone = false;
    private float originalMoveSpeed;
    private float originalGravityScale;

    [Header("Hit Effect")]
    [SerializeField] private ParticleSystem hitEffectPrefab;
    public Transform cameraCenter;

    private bool hasTriggeredFallEffect = false;
    private float lastVelY = 0f;
    private bool fallKillArmed = false;
    public GameClearManager GameClearManager;
    private bool isGameClear = false;
    private static int OnePlayerNum = 0;
    
    // カスタムプロパティ用のキー
    private const string MATERIAL_ID_KEY = "EquippedMaterialID";
    private TextMeshProUGUI ContinueNumText;

    void Start()
    {
        // SoundManagerのインスタンスが有効か確認してから再生
        
        SoundBGMManager.Instance.PlayRandomNomalStageBGM();
        
        IsOnePlayer = PlayerPrefs.GetInt("IsOnePlayer", 0);
        if (IsOnePlayer ==0)
        {
            OnePlayerNum++;
            PlayerPrefs.SetInt("OnePlayerNum", OnePlayerNum);
        }
        else
        {
            PlayerPrefs.SetInt("QuestDone", 1);
        }
        
        rb = GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;
        defaultCameraSize = virtualCamera.m_Lens.OrthographicSize;
        originalMoveSpeed = moveSpeed;
        originalGravityScale = rb.gravityScale;
        isGrounded = false;
        this.GetComponent<CapsuleCollider2D>().isTrigger = false;
        
        returnButton = ReturnButton.GetComponent<Button>();
        returnButton.onClick.AddListener(OnExitButtonPressed);


        // 非オーナー（非クライアントマスターの画面に映る相手プレイヤー）は操作UIを非表示
        if (!photonView.IsMine && IsOnePlayer == 0)
        {
            inputMove.gameObject.SetActive(false);
            JumpButton.SetActive(false);
            // enabled = false; // PlayerManagerは常に動く必要があるのでコメントアウト
        }

        PlayerCountText.text = PlayerHeart.ToString();

        // 1. 【マテリアル設定】ローカルプレイヤーが選んだマテリアルをカスタムプロパティに設定
        if (photonView.IsMine) 
        {
            string equippedMaterialID = PlayerPrefs.GetString("EquippedEggID", "Egg_01");
            Hashtable props = new Hashtable { { MATERIAL_ID_KEY, equippedMaterialID } };
            PhotonNetwork.LocalPlayer.SetCustomProperties(props);
        }
        
        // 2. 【マテリアル初期適用】アバター生成時（Start時）の初期マテリアル適用
        // このアバターのオーナーのカスタムプロパティを読み込み、適用する
        if (photonView.Owner != null)
        {
            if (photonView.Owner.CustomProperties.TryGetValue(MATERIAL_ID_KEY, out object materialID))
            {
                ApplyMaterial((string)materialID);
            }
            // マテリアルIDがまだ設定されていない場合（念のため）
            else
            {
                ApplyMaterial("Egg_01"); 
            }
        }
    }
    
    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        // 変更されたプロパティにマテリアルIDが含まれているかチェック
        if (changedProps.ContainsKey(MATERIAL_ID_KEY))
        {
            // このPlayerManagerが管理するアバターのオーナーと、プロパティを変更したプレイヤーが同一であるか確認
            if (photonView.Owner == targetPlayer)
            {
                // IDを取得してマテリアルを適用
                ApplyMaterial((string)changedProps[MATERIAL_ID_KEY]);
            }
        }
    }
    
    void ApplyMaterial(string materialID)
    {
        // Resourcesフォルダからマテリアルをロード
        Material materialToApply = Resources.Load<Material>(materialID);

        if (materialToApply == null)
        {
            Debug.LogError($"Material '{materialID}' not found in any Resources folder. Applying default.");
            materialToApply = Resources.Load<Material>("Egg_01"); // 見つからない場合、デフォルトを試す
            if(materialToApply == null) return;
        }

        Renderer renderer = GetComponent<Renderer>();
        if (renderer == null)
        {
            Debug.LogError("Renderer component not found on the player.");
            return;
        }

        // マテリアル配列の最初の要素を置き換える
        Material[] currentMaterials = renderer.materials;
        if (currentMaterials.Length > 0)
        {
            currentMaterials[0] = materialToApply;
            renderer.materials = currentMaterials;
        }
    }
    
    void FixedUpdate()
    {
        // 非オーナーはFixedUpdateの操作ロジックを実行しない
        if (!photonView.IsMine && IsOnePlayer == 0) return; 

        if (Input.GetKey(KeyCode.A)) MoveLeft();
        if (Input.GetKey(KeyCode.D)) MoveRight();

        transform.position += transform.right * inputMove.Horizontal * moveSpeed * Time.deltaTime;

        if (Input.GetKey(KeyCode.Space) && isGrounded)
        {
            isPressingJump = true;
            holdTime += Time.deltaTime;
            float t = Mathf.Clamp01(holdTime / maxHoldTime);
            float scaleY = Mathf.Lerp(1f, 0.75f, t);
            transform.localScale = new Vector3(originalScale.x, scaleY, originalScale.z);
        }

        if (Input.GetKeyUp(KeyCode.Space) && isPressingJump)
        {
            ReleaseJump();
        }

        lastVelY = rb.velocity.y;
        SyncGoalDirection();
    }

    public void JumpButtonDown()
    {
        if (isGrounded)
        {
            isPressingJump = true;
            holdTime = 0f;
            StartCoroutine(HoldJumpCharge());
        }
    }

    public void JumpButtonUp()
    {
        if (isPressingJump) ReleaseJump();
    }

    void ReleaseJump()
    {
        isPressingJump = false;
        SoundSEManager.Instance.PlayPlayerJumpSound();
        VibrationMng.ShortVibration();

        float t = Mathf.Clamp01(holdTime / maxHoldTime);
        float jumpPower = Mathf.Lerp(6f, maxJumpForce, t);
        float currentY = transform.localScale.y;
        float reboundY = (1f - currentY) + 1f;
        
        // オーナー側のみRPCを送信
        if (photonView.IsMine || IsOnePlayer == 1)
        {
            photonView.RPC("SyncJump", RpcTarget.All, jumpPower, reboundY);
        }
        holdTime = 0f;
    }

    [PunRPC]
    void SyncJump(float jumpPower, float reboundY)
    {
        StartCoroutine(JumpEffect(new Vector3(originalScale.x, reboundY, originalScale.z), jumpPower));
    }

    IEnumerator HoldJumpCharge()
    {
        while (isPressingJump && holdTime < maxHoldTime)
        {
            holdTime += Time.deltaTime;
            float t = Mathf.Clamp01(holdTime / maxHoldTime);
            float scaleY = Mathf.Lerp(1f, 0.75f, t);
            transform.localScale = new Vector3(originalScale.x, scaleY, originalScale.z);
            yield return null;
        }
    }

    IEnumerator JumpEffect(Vector3 reboundScale, float jumpPower)
    {
        transform.localScale = reboundScale;
        yield return new WaitForSeconds(0.05f);
        rb.velocity = new Vector2(rb.velocity.x, jumpPower);
        transform.localScale = originalScale;
    }

    public void MoveLeft() => rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
    public void MoveRight() => rb.velocity = new Vector2(moveSpeed, rb.velocity.y);

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;

            if (!isGameOver && fallKillArmed && lastVelY < fallSpeedThreshold)
            {
                Vector2 contactPoint = collision.GetContact(0).point;
                if (photonView.IsMine || IsOnePlayer == 1)
                {
                    photonView.RPC("TriggerGameOver", RpcTarget.All, contactPoint);
                }
            }
        }

        if ((collision.gameObject.CompareTag("Trap")||collision.gameObject.CompareTag("Trap2") )&& !isGameOver)
        {
            Vector2 contactPoint = collision.GetContact(0).point;
            if (photonView.IsMine || IsOnePlayer == 1)
            {
                photonView.RPC("TriggerGameOver", RpcTarget.All, contactPoint);
            }
        }
        if (collision.gameObject.CompareTag("Goal") && !Goal)
        {
            Goal = true;
            if (GameClearManager != null) GameClearManager.OnGameClear();
            isGameClear = true;
            SoundSEManager.Instance.PlayGameClearEggSound();
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            fallKillArmed = true;
        }
    }

    [PunRPC]
    void TriggerFallEffect()
    {
        if (hasTriggeredFallEffect) return;
        hasTriggeredFallEffect = true;
        virtualCamera.m_Lens.OrthographicSize = defaultCameraSize;
        virtualCamera.Follow = null;
    }

    [PunRPC]
    void TriggerGameOver(Vector2 EffectPos)
    {
        if (isGameOver) return;
        isGameOver = true;

        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.simulated = false;

        moveSpeed = 0f;
        isPressingJump = false;
        isFallingTooFast = false;
        if (photonView.IsMine || IsOnePlayer == 1) // オーナーのみRPCを送信
        {
            photonView.RPC("StartGameOverSequence", RpcTarget.All, EffectPos);
        }
    }

    [PunRPC]
    void StartGameOverSequence(Vector2 EffectPos)
    {
        StartCoroutine(GameOverSequence(EffectPos));
    }

    IEnumerator GameOverSequence(Vector2 EffectPos)
    {
        yield return StartCoroutine(PreGameOverEffect(EffectPos));
        
        yield return new WaitForSeconds(1f);
        string message = "Game Over";
        gameOverText1.text = "";
        gameOverText2.text = "";
        gameOverText1.gameObject.SetActive(true);
        gameOverText2.gameObject.SetActive(true);

        foreach (char c in message)
        {
            gameOverText1.text += c;
            gameOverText2.text += c;
            SoundSEManager.Instance.PlayGameOverSound();
            yield return new WaitForSeconds(0.2f);
        }

        yield return new WaitForSeconds(1f);

        if (photonView.IsMine || IsOnePlayer == 1) // オーナーのみRPCを送信
        {
            photonView.RPC("SyncHeartChange", RpcTarget.All, -1);
        }

        virtualCamera.Follow = this.gameObject.transform;
    }

    public void PlayEffect(Vector3 position, float simulationSpeed = 0.5f)
    {
        if (hitEffectPrefab == null) return;

        Quaternion rotation = Quaternion.Euler(0f, -20f, 0f);

        ParticleSystem instance = Instantiate(hitEffectPrefab, position, rotation, transform);
        SoundSEManager.Instance.PlayPlayerTouchTrapSound();

        var main = instance.main;
        main.simulationSpeed = simulationSpeed;

        instance.Play();

        float lifetime = main.duration / simulationSpeed + main.startLifetime.constantMax;
        Destroy(instance.gameObject, lifetime);
    }

    IEnumerator PreGameOverEffect(Vector3 EffectPos)
    {
        rb.simulated = false;

        float zoomOutSize = 2.2f;
        float zoomDuration = 0.2f;
        float elapsed = 0f;
        float originalSize = virtualCamera.m_Lens.OrthographicSize;

        #if UNITY_IOS
        if (SystemInfo.supportsVibration)
        {
            Handheld.Vibrate();
        }
        #endif

         // PlayPlayerSkySound() は PlayPlayerMoveToSkySound() の間違いと判断し修正

        while (elapsed < zoomDuration)
        {
            float t = elapsed / zoomDuration;
            virtualCamera.m_Lens.OrthographicSize = Mathf.Lerp(originalSize, zoomOutSize, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        PlayEffect(EffectPos, 0.7f);
        yield return new WaitForSeconds(1f);
        virtualCamera.Follow = null;

        elapsed = 0f;
        while (elapsed < zoomDuration)
        {
            float t = elapsed / zoomDuration;
            virtualCamera.m_Lens.OrthographicSize = Mathf.Lerp(zoomOutSize, originalSize, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        this.GetComponent<CapsuleCollider2D>().isTrigger = true;
        Debug.Log("PreGameOverEffect completed, Player Collider set to trigger");

        Vector3 targetPos = virtualCamera.transform.position + new Vector3(-5f, 5f,0f);
        Vector3 startPos = this.gameObject.transform.position;
        Vector3 startScale = this.gameObject.transform.localScale;
        Vector3 targetScale = Vector3.zero;

        elapsed = 0f;
        float moveDuration = 1f;
        SoundSEManager.Instance.PlayPlayerSkySound();
        while (elapsed < moveDuration)
        {
            float t = elapsed / moveDuration;
            this.gameObject.transform.position = Vector3.Lerp(startPos, targetPos, t);
            this.gameObject.transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        this.GetComponent<CapsuleCollider2D>().isTrigger = false;
        Debug.Log("Istrrigerisfalse");

        this.gameObject.transform.localScale = targetScale;
    }

    [PunRPC]
    void SyncHeartChange(int delta)
    {
        StartCoroutine(RotateTextSequence(0.8f, delta));
    }

    IEnumerator RotateTextSequence(float rotationDuration, int PlayerCount)
    {
        PlayerHeartCountImage.SetActive(true);

        ContinueNumText = GameObject.Find("ContinueNumText").GetComponent<TextMeshProUGUI>();
        ContinueNumText.text = "x" + PlayerPrefs.GetInt("ContinueCount",0).ToString();
        ReturnButton.SetActive(false);
        ContinueButton.SetActive(false);

        float elapsed = 0f;
        float totalAngle = 360f * rotationCount;
        Quaternion initialRotation = rotatingObject.transform.rotation;
        bool heartReduced = false;

        while (elapsed < rotationDuration)
        {
            float t = elapsed / rotationDuration;
            float easedT = Mathf.SmoothStep(0f, 1f, t);
            float currentAngle = Mathf.Lerp(0f, totalAngle, easedT);
            rotatingObject.transform.rotation = Quaternion.Euler(0f, currentAngle, 0f);

            if (!heartReduced && t >= 0.5f)
            {
                if (photonView.IsMine || IsOnePlayer == 1) // オーナーのみハート値を変更
                {
                    PlayerHeart = Mathf.Max(0, PlayerHeart + PlayerCount);
                    // SoundSEManager.Instance.PlayPlayerHeartChangeSound() の代わりにPlayIncreasingThingSoundを使用
                    SoundSEManager.Instance.PlayPlayerHeartChangeSound();
                    photonView.RPC("UpdateHeartDisplay", RpcTarget.All, PlayerHeart);
                }
                heartReduced = true;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(1f);

        if (photonView.IsMine || IsOnePlayer == 1) // オーナーのみ次のアクションを決定
        {
            GameResetCount++;
            if (PlayerHeart == 0)
            {
                photonView.RPC("TriggerFallSequence", RpcTarget.All);
            }
            else if (PlayerCount < 0 && PlayerHeart > 0)
            {
                photonView.RPC("ResetGameOverVisuals", RpcTarget.All);
            }
            else if (GameResetCount % 2 == 0)
            {
                photonView.RPC("ResetGameOverVisuals", RpcTarget.All);
                GameResetCount = 0;
            }
        }
    }

    [PunRPC]
    void UpdateHeartDisplay(int newHeartValue)
    {
        PlayerCountText.text = newHeartValue.ToString();
    }

    [PunRPC]
    void TriggerFallSequence()
    {
        StartCoroutine(FallSequence());
    }

    IEnumerator FallSequence()
    {
        
        yield return RotateZ(0f, -10f, 0.3f);
        yield return RotateZ(-10f, 10f, 0.2f);
        yield return RotateZ(10f, -30f, 0.4f);
        yield return RotateZ(-30f, 90f, 0.6f);
        SoundSEManager.Instance.PlayPlayerOnHpSound();

        ReturnButton.SetActive(photonView.IsMine); // オーナーのみ操作可能
        if (PlayerPrefs.GetInt("ContinueCount",0) > 0)
        {
            ContinueButton.SetActive(photonView.IsMine);
        }
        
         // オーナーのみ操作可能
    }

    IEnumerator RotateZ(float fromAngle, float toAngle, float duration)
    {
        childImageA.gameObject.SetActive(false);
        childImageB.gameObject.SetActive(false);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            float angle = Mathf.LerpAngle(fromAngle, toAngle, t);
            EggImage.rotation = Quaternion.Euler(0f, 0f, angle);
            elapsed += Time.deltaTime;
            yield return null;
        }

        EggImage.rotation = Quaternion.Euler(0f, 0f, toAngle);
        
    }

    public void ContinueGame()
    {
        ContinueButton.SetActive(false);
        ReturnButton.SetActive(false);
        PlayerPrefs.SetInt("ContinueCount",PlayerPrefs.GetInt("ContinueCount",0)-1);


        if (photonView.IsMine || IsOnePlayer == 1) // オーナーのみRPCを送信
        {
            photonView.RPC("PlayHopAnimation", RpcTarget.All);
        }
    }

    [PunRPC]
    void PlayHopAnimation()
    {
        StartCoroutine(ContinueSequence());
    }

    IEnumerator ContinueSequence()
    {
        yield return RotateZ(EggImage.eulerAngles.z, 0f, 0.7f);
        StartCoroutine(HopToTarget(childImageA, EggImage.position, 1.4f));
        yield return new WaitForSeconds(1.6f);
        StartCoroutine(HopToTarget(childImageB, EggImage.position, 1.4f));
    }

    IEnumerator HopToTarget(RectTransform mover, Vector3 targetPos, float duration)
    {
        mover.gameObject.SetActive(true);
        Vector3 startPos = mover.position;
        float halfDuration = duration / 2f;

        float squashDuration = 0.2f;
        float squashElapsed = 0f;
        while (squashElapsed < squashDuration)
        {
            float t = squashElapsed / squashDuration;
            float scaleY = Mathf.Lerp(1f, 0.75f, t);
            mover.localScale = new Vector3(1f, scaleY, 1f);
            squashElapsed += Time.deltaTime;
            yield return null;
        }

        mover.localScale = new Vector3(1f, 0.75f, 1f);

        Vector3 midPos = Vector3.Lerp(startPos, targetPos, 0.5f);
        yield return StartCoroutine(HopOnce(mover, startPos, midPos, halfDuration, false));
        yield return StartCoroutine(HopOnce(mover, midPos, targetPos, halfDuration, true));
        SoundSEManager.Instance.PlayPlayerContinueEggSound(); // PlayPlayerContinueEggSound()の代わりにContinueAndGachaPrefabSoundを使用

        mover.position = targetPos;
        mover.localScale = new Vector3(1f, 1f, 1f);
    }

    IEnumerator HopOnce(RectTransform mover, Vector3 from, Vector3 to, float duration, bool isEnd)
    {
        float elapsed = 0f;
        mover.localScale = new Vector3(1f, 1.25f, 1f);

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            float x = Mathf.Lerp(from.x, to.x, t);
            float y = Mathf.Lerp(from.y, to.y, t);
            float bounce = Mathf.Sin(t * Mathf.PI) * 150f;

            mover.position = new Vector3(x, y + bounce, from.z);
            float scaleY = Mathf.Lerp(1.25f, 1f, t);
            mover.localScale = new Vector3(1f, scaleY, 1f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        mover.position = to;
        mover.localScale = new Vector3(1f, 1f, 1f);

        if (isEnd)
        {
            if (photonView.IsMine || IsOnePlayer == 1) // オーナーのみRPCを送信
            {
                photonView.RPC("SyncHeartChange", RpcTarget.All, +1);
            }
            mover.gameObject.SetActive(false);
            mover.position = new Vector3(-965f, 0f, 0f);
        }
    }

    [PunRPC]
    void ResetGameOverVisuals()
    {
        StopAllCoroutines();

        rb.simulated = false;
        this.GetComponent<CapsuleCollider2D>().isTrigger = false;
        Debug.Log("Istrrigerisfalse");

        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
            
            foreach (GameObject obj in allObjects)
            {
                // 名前に "ChasingBall(Clone)" が含まれているかチェック
                if (obj.name.Contains("ChasingBall 1(Clone)"))
                {
                    // Photonでインスタンス化されたオブジェクトはPhotonNetwork.Destroyで破棄
                    PhotonView pv = obj.GetComponent<PhotonView>();
                    if (pv != null)
                    {
                        PhotonNetwork.Destroy(obj);
                    }
                }
            }
        Vector3 spawn = Vector3.zero;
        spawn += Vector3.up * respawnLift;
        transform.position = spawn;


        moveSpeed = originalMoveSpeed;
        isGameOver = false;
        isFallingTooFast = false;
        hasTriggeredFallEffect = false;
        fallKillArmed = false;
        lastVelY = 0f;

        this.gameObject.transform.localScale = originalScale;
        PlayerHeartCountImage.SetActive(false);
        virtualCamera.m_Lens.OrthographicSize = defaultCameraSize;
        virtualCamera.Follow = this.gameObject.transform;

        gameOverText1.text = "";
        gameOverText2.text = "";
        gameOverText1.gameObject.SetActive(false);
        gameOverText2.gameObject.SetActive(false);

        rb.simulated = true;
    }

    void SyncGoalDirection()
    {
        if (goalTransform != null)
        {
            Vector3 direction = goalTransform.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            if (Mathf.Abs(angle - lastSentAngle) > angleThreshold)
            {
                lastSentAngle = angle;
                photonView.RPC("UpdateIndicatorRotation", RpcTarget.All, angle);
            }
        }
    }

    [PunRPC]
    void UpdateIndicatorRotation(float angle)
    {
        if (indicatorImage != null)
        {
            indicatorImage.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
    public bool IsFallingTooFast()
    {
        return isGameClear;
    }

    public void OnExitButtonPressed()
    {
        // オーナー（通常はMasterClient）のみがRPCを呼び出す責任を持つ
        if (PhotonNetwork.IsMasterClient || PhotonNetwork.CurrentRoom == null)
        {
            // RpcTarget.All で、全クライアントに切断処理の開始を通知
            photonView.RPC("RPC_ShowExitScreenAndDisconnect", RpcTarget.All);
        }
        else
        {
            // 非マスタークライアントが間違って呼び出した場合、マスターに処理を委譲（安全性のため）
            Debug.LogWarning("非マスタークライアントが切断シーケンスを開始しようとしました。マスタークライアントに処理を依頼します。");
            photonView.RPC("RPC_ShowExitScreenAndDisconnect", PhotonNetwork.MasterClient);
        }
    }

    [PunRPC]
    private void RPC_ShowExitScreenAndDisconnect()
    {
        if (ReturnButton != null)
        {
            ReturnButton.SetActive(true);
            
        }
        
        
        
        // 切断処理コルーチンを開始
        StartCoroutine(DelayedDisconnect());
    }

    private IEnumerator DelayedDisconnect()
    {
        yield return new WaitForSeconds(0.5f); // 2秒待機（UI表示のため）

        // UIを隠さずに、そのまま切断
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }
        else if (PhotonNetwork.IsConnected)
        {
            // ルームにいないがロビー接続中の場合、直接切断
            PhotonNetwork.Disconnect();
        }
        
    }
}