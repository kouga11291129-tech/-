using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;

[RequireComponent(typeof(PhotonView))]
public class BossArenaManager : MonoBehaviourPunCallbacks
{
    [Header("管理対象オブジェクト")]
    public BossManager bossManager;
    public GameObject barrierObject1;
    public GameObject barrierObject2;
    public Slider healthSlider;

    [Header("アリーナ設定")]
    public float barrierStartY = -25f;
    public float barrierEndY = 0f;
    public float barrierMoveSpeed = 10f;
    
    private PhotonView photonView;
    private Vector3 initialBarrierPos1;
    private Vector3 initialBarrierPos2;
    private bool isOnePlayer;
    private List<GameObject> playersInArena = new List<GameObject>();
    private bool isBattleStarted = false;

    // プレイヤーの入室と退室の処理を制御するためのフラグ
    private bool isEntering = false;
    private bool isExiting = false;

    // バリアの移動コルーチンを制御するための変数
    private Coroutine barrierMoveCoroutine;

    void Start()
    {
        photonView = GetComponent<PhotonView>();
        isOnePlayer = PlayerPrefs.GetInt("IsOnePlayer", 0) == 1;
        if (healthSlider != null) healthSlider.gameObject.SetActive(false);

        initialBarrierPos1 = new Vector3(barrierObject1.transform.position.x, barrierStartY, barrierObject1.transform.position.z);
        initialBarrierPos2 = new Vector3(barrierObject2.transform.position.x, barrierStartY, barrierObject2.transform.position.z);
        barrierObject1.transform.position = initialBarrierPos1;
        barrierObject2.transform.position = initialBarrierPos2;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isBattleStarted && !isEntering)
        {
            isEntering = true;
            StartCoroutine(HandleEnterTrigger(other));
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && isBattleStarted && !isExiting)
        {
            Debug.Log("ExitPlayer");
            isExiting = true;
            StartCoroutine(HandleExitTrigger(other));
        }
    }

    private IEnumerator HandleEnterTrigger(Collider2D other)
    {
        if (!playersInArena.Contains(other.gameObject))
        {
            playersInArena.Add(other.gameObject);
        }
        
        if ((other.GetComponent<PhotonView>()?.IsMine ?? isOnePlayer))
        {
            isBattleStarted = true;
            
            if (isOnePlayer)
            {
                RPC_ActivateArena();
            }
            else
            {
                photonView.RPC("RequestBattleStart", RpcTarget.MasterClient);
            }
        }
        
        yield return new WaitForSeconds(0.1f);
        isEntering = false;
    }
    
    private IEnumerator HandleExitTrigger(Collider2D other)
    {
        if (playersInArena.Contains(other.gameObject))
        {
            playersInArena.Remove(other.gameObject);
        }
        
        if (playersInArena.Count == 0)
        {
            if (other.GetComponent<PhotonView>()?.IsMine ?? isOnePlayer)
            {
                if (isOnePlayer)
                {
                    ResetArena();
                }
                else
                {
                    photonView.RPC("RequestArenaReset", RpcTarget.MasterClient);
                }
            }
        }
        
        yield return new WaitForSeconds(0.1f);
        isExiting = false;
    }

    [PunRPC]
    private void RequestBattleStart()
    {
        if (!PhotonNetwork.IsMasterClient) return;
        photonView.RPC("RPC_ActivateArena", RpcTarget.All);
    }
    
    [PunRPC]
    private void RequestArenaReset()
    {
        if (!PhotonNetwork.IsMasterClient) return;
        photonView.RPC("ResetArena", RpcTarget.All);
    }

    [PunRPC]
    public void RPC_ActivateArena()
    {
        Debug.Log("アリーナ作動！戦闘を開始します。");
        SoundSEManager.Instance.PlayBossGateUpSound();
        if (healthSlider != null) 
        {
            healthSlider.gameObject.SetActive(true);
            if (bossManager != null)
            {
                healthSlider.maxValue = bossManager.maxHealth;
                healthSlider.value = bossManager.GetCurrentHealth();
            }
        }
        if (barrierMoveCoroutine != null) StopCoroutine(barrierMoveCoroutine);
        barrierMoveCoroutine = StartCoroutine(MoveBarrier(barrierEndY));

        if (bossManager != null)
        {
            bossManager.StartBattle();
        }
    }
    
    [PunRPC]
    public void ResetArena()
    {
        Debug.Log("アリーナをリセットします。");
        SoundSEManager.Instance.PlayBossGateUpSound();

        if(bossManager != null)
        {
            bossManager.StopAllCoroutines();
        }
        
        isBattleStarted = false;
        
        if (healthSlider != null) 
        {
            healthSlider.gameObject.SetActive(false);
        }
        
        if (barrierMoveCoroutine != null) StopCoroutine(barrierMoveCoroutine);
        barrierMoveCoroutine = StartCoroutine(MoveBarrier(barrierStartY));
        
        playersInArena.Clear();
    }

    private IEnumerator MoveBarrier(float targetY)
    {
        Vector3 targetPosition1 = new Vector3(barrierObject1.transform.position.x, targetY, barrierObject1.transform.position.z);
        Vector3 targetPosition2 = new Vector3(barrierObject2.transform.position.x, targetY, barrierObject2.transform.position.z);
        while (Mathf.Abs(barrierObject1.transform.position.y - targetY) > 0.01f)
        {
            barrierObject1.transform.position = Vector3.MoveTowards(barrierObject1.transform.position, targetPosition1, barrierMoveSpeed * Time.deltaTime);
            barrierObject2.transform.position = Vector3.MoveTowards(barrierObject2.transform.position, targetPosition2, barrierMoveSpeed * Time.deltaTime);
            yield return null;
        }
        barrierMoveCoroutine = null;
    }
}