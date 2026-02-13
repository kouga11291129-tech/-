using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Photon.Pun;
using Photon.Realtime;

public class CreatTrap : MonoBehaviourPun
{
    // === インスペクターで設定する項目 ===
    [Header("UI References")]
    [SerializeField] private TMP_Text warningText;

    [Header("Trap GameObjects")]
    public GameObject Trap1;
    public GameObject Trap2; 

    [Header("Cycle Timings")]
    [Tooltip("危険状態の持続時間 (DANGER_DURATIONとして使用)")]
    public float dangerDuration = 4f; 
    [Tooltip("警告の点滅時間")]
    public float warningStartTime = 2.5f;

    private const string WARNING_MESSAGE = "WARNING";

    // ★追加: TrapのPhotonViewを保持するための辞書
    private Dictionary<int, PhotonView> trapViews = new Dictionary<int, PhotonView>();


    void Start()
    {
        // UIの初期設定は全クライアントでローカルに実行
        if (warningText != null)
        {
            warningText.gameObject.SetActive(false);
            warningText.text = WARNING_MESSAGE;
            Color color = warningText.color;
            color.a = 0f;
            warningText.color = color;
        }
        
        // ★修正: TrapのPhotonViewを取得
        if (Trap1 != null) trapViews.Add(1, Trap1.GetComponent<PhotonView>());
        if (Trap2 != null) trapViews.Add(2, Trap2.GetComponent<PhotonView>());

        // 初期状態の表示設定を全クライアントで適用
        // SetTrapState(1, true); // ローカルでの直接設定を削除
        // SetTrapState(2, false); 
        
        // ★修正: 初期状態もRPCで確実に同期させる
        if (PhotonNetwork.IsMasterClient)
        {
            RPC_SetTrapActive(1, true);
            RPC_SetTrapActive(2, false);
        }
        
        // マスタークライアントのみがサイクルを制御するコルーチンを開始
        if (PhotonNetwork.IsMasterClient)
        {
            if (Trap2 == null)
            {
                Debug.Log("Trap2が未設定のため、単一トラップサイクルを開始します。");
                StartCoroutine(SingleTrapCycle());
            }
            else
            {
                Debug.Log("Trap1とTrap2が存在するため、危険->Warningサイクルを開始します。");
                StartCoroutine(DangerWarningCycle());
            }
        }
    }

    /// <summary>
    /// トラップの状態を切り替えるローカル関数 -> RPCに置き換え
    /// </summary>
    private void SetTrapState(int trapIndex, bool isActive)
    {
        GameObject targetTrap = trapIndex == 1 ? Trap1 : Trap2;
        if (targetTrap != null)
        {
            targetTrap.SetActive(isActive);
        }
    }
    
    // ★追加: マスタークライアントがトラップのSetActiveを同期するためのRPC
    [PunRPC]
    private void RPC_SetTrapActive(int trapIndex, bool isActive)
    {
        // ローカル関数ではなく、RPC内で直接SetActiveを呼び出す
        SetTrapState(trapIndex, isActive);
        
        // ★確認: 非マスタークライアントでWarningが表示されない問題に対処
        // SetTrapState(trapIndex, isActive)はSetActiveのみを行うので、ここでは不要だが、
        // 念のため、SetActive(true)になるトラップがSetActive(false)のWarningと同時に実行されないことを確認
    }
    
    // ★追加: 全てのトラップのSetActiveを同期するためのRPC
    [PunRPC]
    private void RPC_SetAllTrapsActive(bool isActive)
    {
        SetTrapState(1, isActive);
        SetTrapState(2, isActive);
    }

    // --- メインサイクル (Trap1 -> Warning -> Trap2 -> Warning -> Trap1) ---

    private IEnumerator DangerWarningCycle()
    {
        int currentDangerTrapIndex = 1;

        // Start()でTrap1が表示された後の、最初の危険持続時間待機
        yield return new WaitForSeconds(dangerDuration); 

        while (true)
        {
            // === 1. Warningフェーズ開始 ===
            
            // 次にアクティブになるトラップのインデックスを計算
            int trapToActivateNext = currentDangerTrapIndex == 1 ? 2 : 1;

            // RPCを呼び出し、全クライアントでWarning表示とトラップ非表示を実行
            photonView.RPC("RPC_StartWarning", RpcTarget.All); 
            
            // 警告時間待機
            yield return new WaitForSeconds(warningStartTime);

            // === 2. 次の危険フェーズ開始 (トラップ切り替え) ===
            
            // RPCを呼び出し、全クライアントでWarning非表示と次のトラップ表示を実行
            photonView.RPC("RPC_StartDanger", RpcTarget.All, trapToActivateNext);
            
            // 次の危険トラップを更新
            currentDangerTrapIndex = trapToActivateNext; 
            
            // 危険状態の持続時間待機
            yield return new WaitForSeconds(dangerDuration);
        }
    }

    // --- 単一トラップサイクル (Trap2がnullの場合) ---
    
    private IEnumerator SingleTrapCycle()
    {
        yield return new WaitForSeconds(dangerDuration); 

        while (true)
        {
            // === 1. 警告フェーズ開始 (Trap1非表示, UI点滅) ===
            photonView.RPC("RPC_StartWarning", RpcTarget.All); 
            yield return new WaitForSeconds(warningStartTime);

            // === 2. 危険フェーズ開始 (Trap1表示) ===
            photonView.RPC("RPC_StartDanger", RpcTarget.All, 1); // Trap1をアクティブに
            yield return new WaitForSeconds(dangerDuration); 
        }
    }


    // ----------------------------------------------------
    // RPC 受信処理
    // ----------------------------------------------------

    /// <summary>
    /// 警告フェーズ開始を全クライアントで実行 (トラップ非表示, UI点滅)
    /// </summary>
    [PunRPC]
    private void RPC_StartWarning()
    {
        // ★修正: マスタークライアントがトラップを非表示にするRPCを呼び出す
        if (PhotonNetwork.IsMasterClient)
        {
            // SetTrapState(1, false); の代わりに RPCを呼び出す
            photonView.RPC("RPC_SetAllTrapsActive", RpcTarget.All, false);
        }
        
        if (warningText != null)
        {
            // ★修正: アクティブにしてすぐにアルファ値をリセットし、確実に点滅を開始させる
            warningText.gameObject.SetActive(true);
            warningText.alpha = 0f; // 念のためアルファ値をリセット
            StartCoroutine(WarningBlink(warningStartTime));
        }
    }

    /// <summary>
    /// 危険フェーズ開始を全クライアントで実行 (危険トラップ表示、もう一方は非表示)
    /// </summary>
    [PunRPC]
    private void RPC_StartDanger(int dangerTrapIndex)
    {
        if (warningText != null) warningText.gameObject.SetActive(false);
        
        // ★修正: マスタークライアントがトラップのSetActiveを制御するRPCを呼び出す
        if (PhotonNetwork.IsMasterClient)
        {
            photonView.RPC("RPC_SetTrapActive", RpcTarget.All, dangerTrapIndex, true);
            photonView.RPC("RPC_SetTrapActive", RpcTarget.All, dangerTrapIndex == 1 ? 2 : 1, false);
        }
    }
    
    // ----------------------------------------------------
    // ローカルアニメーション処理
    // ----------------------------------------------------

    private IEnumerator WarningBlink(float duration)
    {
        float timer = 0f;
        while (timer < duration)
        {
            float frequency = 10f + (timer * 7f); 
            float alpha = Mathf.Sin(timer * frequency) * 0.5f + 0.5f;

            if (warningText != null)
            {
                warningText.alpha = alpha;
            }
            timer += Time.deltaTime;
            yield return null;
        }

        if (warningText != null)
        {
            // 終了時は確実に不透明にする
            warningText.alpha = 1f;
        }
    }
}