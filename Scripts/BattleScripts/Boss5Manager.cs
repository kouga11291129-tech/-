using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class Boss5Manager : MonoBehaviour, IBossAttackManager
{
    [Header("周回オブジェクト設定")]
    public GameObject orbitalPrefab;
    public float orbitalSpawnDistance = 3f;
    public float orbitalRotateSpeed = 60f;

    [Header("ランダム攻撃設定")]
    public GameObject attackPrefab;
    public float attackInterval = 4f;
    public BoxCollider2D spawnArea;
    
    [Header("フェーズ2攻撃設定")]
    public GameObject circularAttackPrefab;
    public GameObject circularPrefab_LowHp; // ★ HP低下時のプレハブ
    public float circularAttackSpeed = 2f;
    public float returnTime = 1f;

    private bool isOnePlayer;
    private List<GameObject> activeOrbitals = new List<GameObject>();
    private Coroutine randomAttackCoroutine;
    private Coroutine circularAttackCoroutine;
    private bool hasGeneratedOrbitals = false;
    private bool hasChangedPrefab = false; // ★ 追加: プレハブ変更済みフラグ
    private BossManager bossManager; // ★ 追加: BossManagerへの参照

    void Start()
    {
        SoundBGMManager.Instance.PlayBlackBossStageBGM();
        isOnePlayer = PlayerPrefs.GetInt("IsOnePlayer", 0) == 1;
        if (spawnArea == null)
        {
            Debug.LogError("攻撃範囲を示すBoxColliderが設定されていません！", this.gameObject);
        }

        // ★ 追加: 親オブジェクトのBossManagerを取得
        bossManager = GetComponentInParent<BossManager>();
        if (bossManager == null)
        {
            Debug.LogError("BossManagerが見つかりません。このスクリプトはBossManagerの子オブジェクトに配置してください。", this.gameObject);
        }
    }

    void Update()
    {
        if (PhotonNetwork.IsMasterClient || isOnePlayer)
        {
            // ★ 追加: HP監視ロジック
            if (bossManager != null && !hasChangedPrefab && bossManager.GetCurrentHealth() / bossManager.maxHealth <= 0.3f)
            {
                if (circularPrefab_LowHp != null)
                {
                    circularAttackPrefab = circularPrefab_LowHp;
                    hasChangedPrefab = true;
                }
            }

            for (int i = activeOrbitals.Count - 1; i >= 0; i--)
            {
                GameObject orbital = activeOrbitals[i];
                if (orbital != null)
                {
                    orbital.transform.RotateAround(this.transform.position, Vector3.forward, orbitalRotateSpeed * Time.deltaTime);
                }
                else
                {
                    activeOrbitals.RemoveAt(i);
                }
            }
        }
    }
    
    public void StartAttacking()
    {
        if (hasGeneratedOrbitals) return;
        if (orbitalPrefab == null) return;
        
        Vector3[] directions = { Vector3.up, Vector3.down, Vector3.right, Vector3.left };
        foreach (var dir in directions)
        {
            Vector3 spawnPos = this.transform.position + (dir * orbitalSpawnDistance);
            GameObject orbitalObj = PhotonNetwork.Instantiate(orbitalPrefab.name, spawnPos, Quaternion.identity);
            orbitalObj.transform.SetParent(this.transform);
            activeOrbitals.Add(orbitalObj);
        }
        hasGeneratedOrbitals = true;
    }

    public void ActivatePhase2()
    {
        if (PhotonNetwork.IsMasterClient || isOnePlayer)
        {
            StopAttacks();
            if (circularAttackCoroutine != null) StopCoroutine(circularAttackCoroutine);
            circularAttackCoroutine = StartCoroutine(CircularAttackRoutine());
        }
    }
    
    private IEnumerator CircularAttackRoutine()
    {
        while (this.gameObject.activeInHierarchy)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player == null)
            {
                yield return null;
                continue;
            }

            GameObject circularAttackObj = PhotonNetwork.Instantiate(circularAttackPrefab.name, transform.position, Quaternion.identity);
            
            float elapsedTime = 0f;
            Vector3 startPos = transform.position;
            Vector3 endPos = player.transform.position;
            Vector3 middlePos = Vector3.Lerp(startPos, endPos, 0.5f);
            
            while (elapsedTime < circularAttackSpeed)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / circularAttackSpeed;
                circularAttackObj.transform.position = Vector3.Lerp(Vector3.Lerp(startPos, middlePos, t), Vector3.Lerp(middlePos, endPos, t), t);
                yield return null;
            }

            elapsedTime = 0f;
            startPos = circularAttackObj.transform.position;
            endPos = transform.position;
            middlePos = Vector3.Lerp(startPos, endPos, 0.5f);

            while(elapsedTime < returnTime)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / returnTime;
                circularAttackObj.transform.position = Vector3.Lerp(Vector3.Lerp(startPos, middlePos, t), Vector3.Lerp(middlePos, endPos, t), t);
                yield return null;
            }
            
            if (PhotonNetwork.IsMasterClient)
            {
                PhotonNetwork.Destroy(circularAttackObj);
            }
            yield return new WaitForSeconds(attackInterval);
        }
    }
    
    public void StopAttacks()
    {
        if (randomAttackCoroutine != null) StopCoroutine(randomAttackCoroutine);
        if (circularAttackCoroutine != null) StopCoroutine(circularAttackCoroutine);

        foreach(GameObject orbital in activeOrbitals)
        {
            if(orbital != null)
            {
                PhotonNetwork.Destroy(orbital);
            }
        }
        activeOrbitals.Clear();
        hasGeneratedOrbitals = false;
    }
}