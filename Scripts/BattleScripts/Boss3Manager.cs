using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class Boss3Manager : MonoBehaviour, IBossAttackManager
{
    [Header("周回オブジェクト設定")]
    public GameObject orbitalPrefab;
    public float orbitalSpawnDistance = 3f;
    public float orbitalRotateSpeed = 60f;

    [Header("ランダム攻撃設定")]
    public GameObject attackPrefab;
    public float attackInterval = 4f;
    public BoxCollider2D spawnArea;

    private bool isOnePlayer;
    private List<GameObject> activeOrbitals = new List<GameObject>();
    private Coroutine randomAttackCoroutine;
    private bool hasGeneratedOrbitals = false;

    void Start()
    {
        SoundBGMManager.Instance.PlayBlackBossStageBGM();

        isOnePlayer = PlayerPrefs.GetInt("IsOnePlayer", 0) == 1;
        if (spawnArea == null)
        {
            Debug.LogError("攻撃範囲を示すBoxColliderが設定されていません！", this.gameObject);
        }
    }

    void Update()
    {
        if (PhotonNetwork.IsMasterClient || isOnePlayer)
        {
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

    public void ActivatePhase2()
    {
        if (PhotonNetwork.IsMasterClient || isOnePlayer)
        {
            if (randomAttackCoroutine != null) StopCoroutine(randomAttackCoroutine);
            randomAttackCoroutine = StartCoroutine(RandomAttackRoutine());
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

    private IEnumerator RandomAttackRoutine()
    {
        while (this.gameObject.activeInHierarchy)
        {
            yield return new WaitForSeconds(attackInterval);
            
            for (int i = 0; i < 4; i++)
            {
                float randomX = Random.Range(spawnArea.bounds.min.x, spawnArea.bounds.max.x);
                float randomY = Random.Range(spawnArea.bounds.min.y, spawnArea.bounds.max.y);
                
                Vector3 spawnPos = new Vector3(randomX, randomY, 0f);

                if (isOnePlayer)
                {
                    PhotonNetwork.Instantiate(attackPrefab.name, spawnPos, Quaternion.identity);
                }
                else
                {
                    PhotonNetwork.Instantiate(attackPrefab.name, spawnPos, Quaternion.identity);
                }
            }
        }
    }
    
    public void StopAttacks()
    {
        if(randomAttackCoroutine != null) StopCoroutine(randomAttackCoroutine);
        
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