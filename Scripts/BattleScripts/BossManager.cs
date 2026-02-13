using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine.SceneManagement;

public interface IBossAttackManager
{
    void StartAttacking();
    void ActivatePhase2();
}

public class BossManager : MonoBehaviour
{
    [Header("ボスのステータス設定")]
    public float maxHealth = 100f;
    public int trapDamage = 10; 

    [Header("関連オブジェクト")]
    public Slider healthSlider;
    public BossArenaManager arenaManager; 

    private IBossAttackManager activeAttackManager;

    [Header("ボスの動作設定")]
    public float verticalMoveDistance = 3f;
    public float verticalMovePeriod = 4f;
    public float maxRotationAngle = 30f;
    
    [Header("やられ演出設定")]
    public GameObject destructionPrefab;
    public float effectDuration = 2f;
    public float fallSpeed = 3f;
    public float shakeMagnitude = 0.5f;
    public float shakeSpeed = 10f;

    private float currentHealth;
    private Vector3 initialPosition;
    private bool hasPoweredUp = false;
    private PhotonView photonView;
    private bool isOnePlayer;
    public bool Isreduce = false;

    

    void Start()
    {
        

        var allAttackManagers = GetComponents<IBossAttackManager>();
        foreach (var manager in allAttackManagers)
        {
            var monoBehaviour = manager as MonoBehaviour;
            if (monoBehaviour != null && monoBehaviour.enabled)
            {
                activeAttackManager = manager;
                Debug.Log($"アクティブな攻撃パターンとして {monoBehaviour.GetType().Name} を検出しました。");
                break;
            }
        }
        if (activeAttackManager == null)
        {
            Debug.LogWarning("有効な攻撃パターンManagerがアタッチされていないか、全て無効化されています。", this.gameObject);
        }

        initialPosition = transform.position;
        currentHealth = maxHealth;
        photonView = GetComponent<PhotonView>();
        isOnePlayer = PlayerPrefs.GetInt("IsOnePlayer", 0) == 1;
    }
    private IEnumerator BossMakeSound()
    {
        yield return new WaitForSeconds(3f);
        SoundSEManager.Instance.PlayBossSound();
    }

    public void ReduceBossHp(int damage)
    {
        
        if (isOnePlayer)
        {
            RPC_TakeDamage(damage);
        }
        else
        {
            photonView.RPC("RPC_TakeDamage", RpcTarget.All, damage);
        }
    }

    [PunRPC]
    private void RPC_TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;
        Isreduce = true;
        SoundSEManager.Instance.PlayBossReduceHpSound();
        currentHealth -= damage;
        Debug.Log($"ボスが{damage}のダメージを受けました。残りHP: {currentHealth}/{maxHealth}");
        if (currentHealth < 0) currentHealth = 0;
        if (healthSlider != null) healthSlider.value = currentHealth;

        if (currentHealth / maxHealth <= 0.5f && !hasPoweredUp)
        {
            hasPoweredUp = true;
            StartCoroutine(PowerUpRoutine());
        }
        if (currentHealth <= 0)
        {
            Die();
        }
        Isreduce = false;
    }
    
    public void StartBattle()
    {
        StartCoroutine(BossMakeSound());
        if (PhotonNetwork.IsMasterClient || isOnePlayer)
        {
            StartCoroutine(BossMovementRoutine());
            if (activeAttackManager != null)
            {
                activeAttackManager.StartAttacking();
            }
        }
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    private IEnumerator PowerUpRoutine()
    {
        SoundSEManager.Instance.PlayBossAngrySound();
        if ((PhotonNetwork.IsMasterClient || isOnePlayer) && activeAttackManager != null)
        {
            activeAttackManager.ActivatePhase2();
        }
        
        Renderer bossRenderer = GetComponentInChildren<Renderer>();
        Color originalColor = bossRenderer.material.color;
        Vector3 originalScale = transform.localScale;
        Vector3 targetScale = originalScale * 1.5f;
        float duration = 1.0f;
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float ratio = elapsedTime / duration;
            transform.localScale = Vector3.Lerp(originalScale, targetScale, ratio);
            bossRenderer.material.color = Color.Lerp(originalColor, Color.black, ratio);
            yield return null;
        }
        transform.localScale = targetScale;
        bossRenderer.material.color = Color.black;
    }

    private IEnumerator BossMovementRoutine()
    {
        while (currentHealth > 0)
        {
            if (PhotonNetwork.IsMasterClient || isOnePlayer)
            {
                float cycle = Time.time / verticalMovePeriod;
                float sinWave = Mathf.Sin(cycle * 2f * Mathf.PI);
                float newY = initialPosition.y + sinWave * verticalMoveDistance;
                float cosWave = Mathf.Cos(cycle * 2f * Mathf.PI);
                float targetRotation;
                if (cosWave >= 0)
                    targetRotation = Mathf.Lerp(0, maxRotationAngle, 1f - Mathf.Abs(1f - 2f * (Mathf.Asin(sinWave) / Mathf.PI + 0.5f)));
                else
                    targetRotation = -Mathf.Lerp(0, maxRotationAngle, 1f - Mathf.Abs(1f - 2f * (Mathf.Asin(sinWave) / Mathf.PI + 0.5f)));
                transform.position = new Vector3(initialPosition.x, newY, initialPosition.z);
                transform.rotation = Quaternion.Euler(targetRotation, transform.eulerAngles.y, transform.eulerAngles.z);
            }
            yield return null;
        }
    }

    private void Die()
    {
        StopAllCoroutines();
        DestroyKey destroykey = FindObjectOfType<DestroyKey>();
        if (destroykey != null)
        {
            destroykey.DestroyKeyStart();
        }
        StartCoroutine(DieRoutine());
    }

    private IEnumerator DieRoutine()
    {
        foreach (Collider col in GetComponentsInChildren<Collider>()) col.enabled = false;
        
        List<GameObject> effectInstances = new List<GameObject>();
        if (destructionPrefab != null)
        {
            Vector3[] offsets = { new Vector3(3, 3, 0), new Vector3(-3, -3, 0), Vector3.zero, new Vector3(3, -3, 0), new Vector3(-3, 3, 0) };
            foreach (var offset in offsets)
            {
                yield return new WaitForSeconds(0.2f);
                effectInstances.Add(Instantiate(destructionPrefab, transform.position + offset, Quaternion.identity));
            }
        }
        
        float fallTimer = 0f;
        // ここでもし現在のSceneの名前を取得してStage15であった場合はxとyを逆にする
        string currentSceneName = SceneManager.GetActiveScene().name;
        if (currentSceneName == "Stage15")
        {
            while (fallTimer < effectDuration)
            {
                if(PhotonNetwork.IsMasterClient || isOnePlayer)
                {
                    fallTimer += Time.deltaTime;
                    float shakeOffset = Mathf.Sin(Time.time * shakeSpeed) * shakeMagnitude;
                    
                    transform.Translate(new Vector3(-fallSpeed * Time.deltaTime, shakeOffset, 0), Space.World);
                }
                yield return null;
                
            }
            
        }
        else
        {
            
            while (fallTimer < effectDuration)
            {
                if(PhotonNetwork.IsMasterClient || isOnePlayer)
                {
                    fallTimer += Time.deltaTime;
                    float shakeOffset = Mathf.Sin(Time.time * shakeSpeed) * shakeMagnitude;
                    
                    transform.Translate(new Vector3(shakeOffset, -fallSpeed * Time.deltaTime, 0), Space.World);
                }
                yield return null;
            }
        }
    
        
        

        // ★変更点: 全てのコルーチンを確実に停止
        // StopAllCoroutines();

        // ★変更点: エフェクトを破棄する
        foreach (var instance in effectInstances)
        {
            if (instance != null) PhotonNetwork.Destroy(instance);
        }
        
        // ★変更点: ボス撃破時のアリーナリセット処理
        if (arenaManager != null)
        {
            if (isOnePlayer)
            {
                arenaManager.ResetArena();
            }
            else if (PhotonNetwork.IsMasterClient)
            {
                arenaManager.GetComponent<PhotonView>().RPC("ResetArena", RpcTarget.All);
            }
        }
        
        // ★変更点: ボス自身の破棄処理を最後に実行
        if (isOnePlayer)
        {
            PhotonNetwork.Destroy(this.gameObject);
        }
        else if(PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.Destroy(this.gameObject);
        }
    }

    // private void OnTriggerEnter2D(Collider2D other)
    // {
    //     if (other.CompareTag("Trap"))
    //     {
    //         if (isOnePlayer || PhotonNetwork.IsMasterClient)
    //         {
    //             Debug.Log("トラップに接触！ダメージを受けます。");
    //             ReduceBossHp(trapDamage);
    //         }

            
    //         // ★変更点: このelse ifは削除。PhotonViewを持たないオブジェクトはマスタークライアントが破棄する
    //         //else if (PhotonNetwork.IsMasterClient)
    //         //{
    //         //     Destroy(other.gameObject);
    //         //}
    //     }
    // }
}