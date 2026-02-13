using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;

public class Boss1Manager : MonoBehaviourPunCallbacks, IPunObservable
{
    [Header("対象オブジェクト")]
    public GameObject target1;
    public GameObject target2;

    [Header("移動設定")]
    public float moveSpeed = 5f;
    public float stopY = 3f;
    public float targetMoveSpeed = 3f;

    [Header("攻撃設定")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 5f;
    public float fireInterval = 4f;

    [Header("HP管理")]
    public Slider BossHpSlider;
    public int maxHp = 5;
    private int currentHp;

    [Header("変化演出")]
    public float scaleDuration = 1f;
    public GameObject spawnOnTransform;

    [Header("討伐演出")]
    public GameObject deathEffectPrefab;
    public float deathAnimationDuration = 3f;
    public float shakeAmount = 0.1f;
    public float sinkSpeed = 0.5f;
    public float effectOffset = 2.5f;
    private bool isDying = false;

    [Header("怒りボス生成設定")]
    public float angrySpawnInterval = 3f;
    private Coroutine angrySpawnRoutine;
    private bool angrySpawningStopped = false;

    private bool triggered = false;
    private bool bossMoving = false;
    private bool fireStarted = false;
    private bool transformed = false;

    private Transform player;
    private Vector3 originalPos1;
    private Vector3 originalPos2;
    private float moveProgress = 0f;
    private Coroutine fireRoutineCoroutine;
    private Coroutine targetMoveCoroutine;
    private int lastPlayerHeart = -1;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector3 originalScale;
    private Color originalColor;
    
    private int IsOnePlayer = 0;

    void Start()
    {
        SoundBGMManager.Instance.PlayRedBossStageBGM();
        originalPos1 = target1.transform.position;
        originalPos2 = target2.transform.position;
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        originalScale = transform.localScale;
        originalColor = spriteRenderer.color;

        currentHp = maxHp;
        if (BossHpSlider != null)
        {
            BossHpSlider.maxValue = maxHp;
            BossHpSlider.value = currentHp;
        }
        BossHpSlider.gameObject.SetActive(true);
        IsOnePlayer = PlayerPrefs.GetInt("IsOnePlayer", 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!PhotonNetwork.IsMasterClient && IsOnePlayer == 0) return;

        if (!triggered && other.CompareTag("Player"))
        {
            PhotonView playerView = other.GetComponent<PhotonView>();
            
            if (playerView != null)
            {
                photonView.RPC("StartBossSequence", RpcTarget.All, playerView.ViewID);
            }
        }
    }
    
    // ★変更点: OnTriggerExit2Dを使用してターゲットを初期位置に戻す
    void OnTriggerExit2D(Collider2D other)
    {
        if (!PhotonNetwork.IsMasterClient && IsOnePlayer == 0) return;

        // プレイヤーがアリーナから退出した場合、ターゲットを初期位置に戻す

        if (triggered && other.CompareTag("Player"))
        {
            // RPCを呼ぶ前に、プレイヤーが本当に退出したか確認する
            if (player != null && other.gameObject == player.gameObject)
            {
                photonView.RPC("ResetTargetsRPC", RpcTarget.All);
            }
        }
    }

    [PunRPC]
    void StartBossSequence(int playerViewID)
    {
        triggered = true;
        BossHpSlider.gameObject.SetActive(true);
        PhotonView pv = PhotonView.Find(playerViewID);
        if (pv != null)
        {
            player = pv.transform;
        }

        Vector3 targetPos1 = new Vector3(originalPos1.x, 0f, originalPos1.z);
        Vector3 targetPos2 = new Vector3(originalPos2.x, 0f, originalPos2.z);
        if (targetMoveCoroutine != null) StopCoroutine(targetMoveCoroutine);
        targetMoveCoroutine = StartCoroutine(MoveTargets(targetPos1, targetPos2));
        
        bossMoving = true;

        if (player != null)
        {
            var pc = player.GetComponent<PlayerManager>();
            if (pc != null) lastPlayerHeart = pc.PlayerHeart;
        }
        
        if ((PhotonNetwork.IsMasterClient || IsOnePlayer == 1) && !fireStarted)
        {
            fireStarted = true;
            fireRoutineCoroutine = StartCoroutine(FireRoutine());
        }
    }

    private IEnumerator MoveTargets(Vector3 targetPos1, Vector3 targetPos2)
    {
        while (Vector3.Distance(target1.transform.position, targetPos1) > 0.01f || Vector3.Distance(target2.transform.position, targetPos2) > 0.01f)
        {
            target1.transform.position = Vector3.MoveTowards(target1.transform.position, targetPos1, targetMoveSpeed * Time.deltaTime);
            target2.transform.position = Vector3.MoveTowards(target2.transform.position, targetPos2, targetMoveSpeed * Time.deltaTime);
            yield return null;
        }
    }

    void Update()
    {
        if (isDying) return;

        if (PhotonNetwork.IsMasterClient || IsOnePlayer == 1)
        {
            if (bossMoving)
            {
                moveProgress += Time.deltaTime * moveSpeed / stopY;
                float easedY = Mathf.SmoothStep(0f, stopY, moveProgress);
                transform.position = new Vector3(transform.position.x, easedY, transform.position.z);

                if (moveProgress >= 1f)
                {
                    transform.position = new Vector3(transform.position.x, stopY, transform.position.z);
                    bossMoving = false;
                }
            }

            if (player != null)
            {
                var pc = player.GetComponent<PlayerManager>();
                if (pc != null && pc.PlayerHeart < lastPlayerHeart && IsOnePlayer == 0)
                {
                    photonView.RPC("ResetTargetsRPC", RpcTarget.All);
                    lastPlayerHeart = pc.PlayerHeart;
                }
            }
        }
        else
        {
            if (BossHpSlider != null)
            {
                BossHpSlider.value = currentHp;
            }
        }
    }

    [PunRPC]
    public void ResetTargetsRPC()
    {
        if (targetMoveCoroutine != null) StopCoroutine(targetMoveCoroutine);
        targetMoveCoroutine = StartCoroutine(MoveTargets(originalPos1, originalPos2));
        BossHpSlider.gameObject.SetActive(false);


        triggered = false;
        bossMoving = false;
        fireStarted = false;
        transformed = false;
        moveProgress = 0f;
        currentHp = maxHp;

        if (BossHpSlider != null) BossHpSlider.value = currentHp;
        transform.localScale = originalScale;
        if (spriteRenderer != null) spriteRenderer.color = originalColor;

        if (fireRoutineCoroutine != null) StopCoroutine(fireRoutineCoroutine);
        if (angrySpawnRoutine != null) StopCoroutine(angrySpawnRoutine);
        fireRoutineCoroutine = null;
        angrySpawnRoutine = null;
        angrySpawningStopped = true;
        isDying = false;

        transform.position = new Vector3(transform.position.x, 0f, transform.position.z);
        Debug.Log("Boss1Manager: 状態をリセットしました。");
    }

    IEnumerator FireRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(fireInterval);

            if (player == null) continue;

            Vector3 spawnPos = transform.position;
            GameObject bullet = PhotonNetwork.Instantiate("shoot1", spawnPos, Quaternion.identity);

            photonView.RPC("AnimateBulletRPC", RpcTarget.All, bullet.GetComponent<PhotonView>().ViewID, player.position);
        }
    }

    [PunRPC]
    void AnimateBulletRPC(int bulletViewID, Vector3 playerLastPos)
    {
        PhotonView bulletPV = PhotonView.Find(bulletViewID);
        if (bulletPV != null)
        {
            StartCoroutine(MoveBullet(bulletPV.gameObject, playerLastPos));
        }
    }

    IEnumerator MoveBullet(GameObject bullet, Vector3 playerLastPos)
    {
        float targetY = playerLastPos.y;
        if(animator) animator.SetTrigger("Move");

        while (bullet != null && Mathf.Abs(bullet.transform.position.y - targetY) > 0.1f)
        {
            Vector3 pos = bullet.transform.position;
            pos.y = Mathf.MoveTowards(pos.y, targetY, bulletSpeed * Time.deltaTime);
            bullet.transform.position = pos;
            yield return null;
        }

        if (bullet != null)
        {
            float directionX = (playerLastPos.x < bullet.transform.position.x) ? -1f : 1f;
            while (bullet != null)
            {
                bullet.transform.position += Vector3.right * directionX * bulletSpeed * Time.deltaTime;
                yield return null;
            }
        }
    }

    public void ReduceBossHp(int amount)
    {
        if (IsOnePlayer == 1)
        {
            ReduceBossHpRPC(amount);
        }
        else
        {
            photonView.RPC("ReduceBossHpRPC", RpcTarget.MasterClient, amount);
        }
    }
    
    [PunRPC]
    public void ReduceBossHpRPC(int amount)
    {
        if (IsOnePlayer == 0 && !PhotonNetwork.IsMasterClient) return;
        if (isDying) return;

        currentHp = Mathf.Max(0, currentHp - amount);
        Debug.Log($"Boss1Manager: HPが{amount}減少しました。現在のHP: {currentHp}");
        if(BossHpSlider != null) BossHpSlider.value = currentHp;
        
        if (currentHp == 20 && !transformed)
        {
            transformed = true;
            if (IsOnePlayer == 0)
            {
                 photonView.RPC("TransformBossRPC", RpcTarget.All);
            }
            else
            {
                StartCoroutine(TransformBossRPC());
            }
        }

        if (currentHp <= 0 && !isDying)
        {
            isDying = true;

            if (fireRoutineCoroutine != null) StopCoroutine(fireRoutineCoroutine);
            if (angrySpawnRoutine != null) StopCoroutine(angrySpawnRoutine);
            angrySpawningStopped = true;

            if (IsOnePlayer == 0)
            {
                 photonView.RPC("DeathSequenceRPC", RpcTarget.All);
            }
            else
            {
                StartCoroutine(DeathSequenceCoroutine());
            }
        }
    }

    [PunRPC]
    IEnumerator TransformBossRPC()
    {
        Debug.Log("Boss1Manager: HP is 2. Transforming...");

        Vector3 originalScale = transform.localScale;
        Vector3 targetScale = originalScale * 2f;
        Color originalColor = spriteRenderer.color;
        Color targetColor = Color.black;

        float elapsed = 0f;
        while (elapsed < scaleDuration)
        {
            float t = elapsed / scaleDuration;
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            spriteRenderer.color = Color.Lerp(originalColor, targetColor, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localScale = targetScale;
        spriteRenderer.color = targetColor;
        
        if (PhotonNetwork.IsMasterClient || IsOnePlayer == 1)
        {
            bulletSpeed *= 1.3f;
            if (angrySpawnRoutine == null)
            {
                angrySpawningStopped = false;
                angrySpawnRoutine = StartCoroutine(SpawnAngryBossLoop());
            }
        }
        Debug.Log("Boss1Manager: Transformation complete.");
    }

    IEnumerator SpawnAngryBossLoop()
    {
        while (!angrySpawningStopped)
        {
            yield return new WaitForSeconds(angrySpawnInterval);

            if (spawnOnTransform != null && player != null)
            {
                GameObject obj = PhotonNetwork.Instantiate("EnemyAttackPrefab", transform.position, Quaternion.identity);
                AngryBossManager abm = obj.GetComponent<AngryBossManager>();
                if (abm != null)
                {
                    abm.Initialize(player.position);
                }
            }
        }
    }

    [PunRPC]
    public void DeathSequenceRPC()
    {
        StartCoroutine(DeathSequenceCoroutine());
    }

    private IEnumerator DeathSequenceCoroutine()
    {
        List<GameObject> spawnedEffects = new List<GameObject>();
        target1.SetActive(false);
        target2.SetActive(false);
        BossHpSlider.gameObject.SetActive(false);
        
        if (deathEffectPrefab != null)
        {
            Vector3 center = transform.position;
            spawnedEffects.Add(Instantiate(deathEffectPrefab, center, Quaternion.identity));
            spawnedEffects.Add(Instantiate(deathEffectPrefab, center + new Vector3(effectOffset, effectOffset, 0), Quaternion.identity));
            spawnedEffects.Add(Instantiate(deathEffectPrefab, center + new Vector3(-effectOffset, effectOffset, 0), Quaternion.identity));
            spawnedEffects.Add(Instantiate(deathEffectPrefab, center + new Vector3(effectOffset, -effectOffset, 0), Quaternion.identity));
            spawnedEffects.Add(Instantiate(deathEffectPrefab, center + new Vector3(-effectOffset, -effectOffset, 0), Quaternion.identity));
        }

        float timer = 0f;
        Vector3 initialPos = transform.position;
        Color startColor = spriteRenderer.color;

        while (timer < deathAnimationDuration)
        {
            float xOffset = Random.Range(-shakeAmount, shakeAmount);
            float yOffset = Random.Range(-shakeAmount, shakeAmount);
            Vector3 shakePos = new Vector3(initialPos.x + xOffset, initialPos.y, initialPos.z);
            
            float sinkAmount = sinkSpeed * timer;
            transform.position = new Vector3(shakePos.x, initialPos.y - sinkAmount + yOffset, shakePos.z);

            float alpha = Mathf.Lerp(1f, 0f, timer / deathAnimationDuration);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            timer += Time.deltaTime;
            yield return null;
        }

        foreach (GameObject effect in spawnedEffects)
        {
            Destroy(effect);
        }

        if (IsOnePlayer == 1)
        {
            Destroy(gameObject);
        }
        else if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.Destroy(gameObject);
        }
    }
    
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(currentHp);
            stream.SendNext(transformed);
            stream.SendNext(triggered);
        }
        else
        {
            this.currentHp = (int)stream.ReceiveNext();
            this.transformed = (bool)stream.ReceiveNext();
            this.triggered = (bool)stream.ReceiveNext();
        }
    }
}