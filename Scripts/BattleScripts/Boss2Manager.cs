using UnityEngine;
using System.Collections;
using Photon.Pun;

public class Boss2Manager : MonoBehaviour,IBossAttackManager
{
    [Header("攻撃設定")]
    public GameObject projectilePrefab;
    public Transform playerTarget;
    public float attackInterval = 3f;

    private bool isPhase2 = false;
    public int dis = 2;
    private bool isOnePlayer;
    private PhotonView bossPhotonView;
    


    // ★追加: フェーズ2攻撃コルーチンへの参照 (DieRoutineで停止させる場合などに利用可能)
    private Coroutine phase2AttackRoutine; 

    void Start()
    {
        isOnePlayer = PlayerPrefs.GetInt("IsOnePlayer", 0) == 1;
        bossPhotonView = GetComponent<PhotonView>();
        
        SoundBGMManager.Instance.PlayRedBossStageBGM();
    }

    public void StartAttacking()
    {
        if (PhotonNetwork.IsMasterClient || isOnePlayer)
        {
            StartCoroutine(AttackRoutine());
        }
    }
    
    public void ActivatePhase2()
    {
        if (PhotonNetwork.IsMasterClient || isOnePlayer)
        {
            isPhase2 = true;
            // フェーズ2では4方向攻撃のみを実行
            // ★修正: AttackRoutineはisPhase2を見て自動終了するので、ここで新しいコルーチンを開始
            if (PhotonNetwork.IsMasterClient)
            {
                // マスタークライアントで値を変更し、RPCで全クライアントに通知
                float newInterval = attackInterval + 2f;
                bossPhotonView.RPC("RPC_UpdateAttackInterval", RpcTarget.All, newInterval);
                
                Debug.Log($"フェーズ2に移行: Attack Intervalを {attackInterval} から {newInterval} に変更しました。");
            }
            phase2AttackRoutine = StartCoroutine(SpawnFourWayCircularAttack());
        }

        
    }
    [PunRPC]
    private void RPC_UpdateAttackInterval(float newInterval)
    {
        attackInterval = newInterval;
    }

    private IEnumerator AttackRoutine()
    {
        while (true)
        {
            if (isPhase2)
            {
                // ★修正箇所: フェーズ2に移行したら、このコルーチンを break で終了させる
                Debug.Log("フェーズ1攻撃ルーチンを終了し、フェーズ2に移行します。");
                yield break; 
            }

            yield return new WaitForSeconds(attackInterval);
            
            // 初期段階では単発の攻撃
            SpawnSingleCircular();
        }
    }
    
    // ★修正: 1人プレイ/マルチプレイに応じてInstantiateを切り替える
    private void Spawn(Vector3 spawnPos)
    {
        GameObject obj;
        if (isOnePlayer)
        {
            // 1人プレイ時は通常のInstantiateを使用
            obj = PhotonNetwork.Instantiate(projectilePrefab.name, spawnPos, Quaternion.identity);
        }
        else
        {
            // マルチプレイ時はPhotonNetwork.Instantiateを使用
            obj = PhotonNetwork.Instantiate(projectilePrefab.name, spawnPos, Quaternion.identity);
        }
        
        // PhotonViewIDの取得は、後続のSetup処理などで利用される場合のために残しておきますが、
        // 実際にはInstantiateされたオブジェクトのスクリプト側で処理されることが多いです。
        int playerViewID = (playerTarget != null && playerTarget.GetComponent<PhotonView>() != null) ? playerTarget.GetComponent<PhotonView>().ViewID : -1;
        int bossViewID = (bossPhotonView != null) ? bossPhotonView.ViewID : -1;
        
        // 攻撃オブジェクトの初期設定（省略されている部分）
        // var script = obj.GetComponent<Boss>();
        // if(isOnePlayer)
        // {
        //     script.Setup(mode, playerTarget, this.transform);
        // }
        // else
        // {
        //     obj.GetComponent<PhotonView>().RPC("RPC_Setup", RpcTarget.All, (int)mode, playerViewID, bossViewID);
        // }
    }
    
    // 単発の攻撃生成
    private void SpawnSingleCircular()
    {
        if(playerTarget == null) return;
        Vector3 spawnDirection = (playerTarget.position - transform.position).normalized;
        Vector3 spawnPos = transform.position + spawnDirection * 2f;
        Spawn(spawnPos);
    }
    
    // フェーズ2の4方向攻撃
    IEnumerator SpawnFourWayCircularAttack()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackInterval);
            Debug.Log("4方向攻撃！");
            Vector3[] directions = { transform.forward, -transform.forward, -transform.right };
            foreach (var dir in directions)
            {
                Vector3 spawnPos = transform.position + dir * dis;
                Spawn(spawnPos);
            }
        }
    }
}