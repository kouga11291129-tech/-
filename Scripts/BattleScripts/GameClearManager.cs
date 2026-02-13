using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Photon.Pun;
using System.Text.RegularExpressions;
using UnityEngine.SceneManagement;

public class GameClearManager : MonoBehaviourPun
{
    [Header("UI Elements")]
    public Slider expSlider;
    public Text levelText;
    public Text coinText;
    public GameObject resultImage;
    public GameObject ExitButton;
    public GameObject LevelUpText;
    public GameObject LevelUpText1;

    [Header("Goal Text Animation")]
    public TMP_Text[] goalLetters;
    public Vector2[] goalTargetPositions;
    public float letterMoveDuration = 1.5f;
    public float letterDelay = 0.3f;

    private PhotonView photonView;

    [Header("Stage Info")]
    public string stageName;

    private int stageIndex;
    private int GetExp;
    private int coinReward;
    private int isOnePlayer => PlayerPrefs.GetInt("IsOnePlayer", 0);

    void Start()
    {
        photonView = GetComponent<PhotonView>();
        stageName = SceneManager.GetActiveScene().name;
        stageIndex = StageIndexFromName(stageName);
        
        resultImage.SetActive(false);
        ExitButton.SetActive(false);
    }

    public void OnGameClear()
    {
        // シングルプレイまたはマスタークライアントのみがRPCを呼び出す
        if (photonView != null && (PhotonNetwork.IsMasterClient || isOnePlayer == 1))
        {
            photonView.RPC("ShowResultUI", RpcTarget.All);
        }
    }

    [PunRPC]
    void ShowResultUI()
    {
        StartCoroutine(PlayGoalSequence());
    }

    IEnumerator PlayGoalSequence()
    {
        yield return StartCoroutine(PlayGoalTextAnimation());
        yield return StartCoroutine(HandleGameClear());
    }

    IEnumerator PlayGoalTextAnimation()
    {
        SoundSEManager.Instance.PlayGameClearSound();
        for (int i = 0; i < goalLetters.Length; i++)
        {
            goalLetters[i].gameObject.SetActive(true);
            StartCoroutine(MoveLetter(goalLetters[i].rectTransform, goalTargetPositions[i], letterMoveDuration));
            yield return new WaitForSeconds(letterDelay);
        }

        yield return new WaitForSeconds(letterMoveDuration);
    }

    IEnumerator MoveLetter(RectTransform letter, Vector2 targetPos, float duration)
    {
        Vector2 startPos = letter.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            float easedT = Mathf.SmoothStep(0f, 1f, t);
            letter.anchoredPosition = Vector2.Lerp(startPos, targetPos, easedT);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        letter.anchoredPosition = targetPos;
    }

    IEnumerator HandleGameClear()
    {
        GetExp =70 + stageIndex * 10;
        coinReward =stageIndex * 5 + 50;
        // 1. ネットワーク切断 (マスタークライアントのみ実行すべきだが、ここでは切断処理をRPCの外に出す)
        // 

        // 2. クリア条件判定とPlayerPrefsへの保存 (マスタークライアントまたはシングルプレイのみが実行)
        HandleClearStatusUpdate();

        // 3. UI表示準備
        for (int i = 0; i < goalLetters.Length; i++)
            goalLetters[i].gameObject.SetActive(false);
        
        resultImage.SetActive(true);
        SoundSEManager.Instance.PlayResultShowSound();

        yield return new WaitForSeconds(1f);

        // --- EXP処理 (変更なし) ---
        int currentLevel = PlayerPrefs.GetInt("Level", 0);
        int currentExp = PlayerPrefs.GetInt("Exp", 0);
        int expToAdd = GetExp;

        expSlider.maxValue = GetExpThreshold(currentLevel);
        expSlider.value = currentExp;
        levelText.text = $"Lv.{currentLevel}";

        int remainingExp = expToAdd;
        int step = 5;

        while (remainingExp > 0)
        {
            yield return new WaitForSeconds(0.05f);
            
            int expThisFrame = Mathf.Min(step, remainingExp);
            currentExp += expThisFrame;
            SoundSEManager.Instance.PlayIncreasingThingSound(); // ExpSliderIncreasingSoundの代わり
            remainingExp -= expThisFrame;

            if (currentExp >= expSlider.maxValue)
            {
                int overflowExp = currentExp - GetExpThreshold(currentLevel);
                currentLevel++;
                SoundSEManager.Instance.PlayLevelUpSound();
                currentExp = overflowExp;
                expSlider.maxValue = GetExpThreshold(currentLevel);
                levelText.text = $"Lv.{currentLevel}";
                StartCoroutine(PlayLevelUpEffect());
            }

            expSlider.value = currentExp;
        }

        PlayerPrefs.SetInt("Level", currentLevel);
        PlayerPrefs.SetInt("Exp", currentExp);
        // --- EXP処理 終わり ---
        


        // --- コイン報酬アニメーション (修正箇所) ---
        int targetCoinAmount = coinReward;
        int currentDisplayedCoin = 0;
        float duration = 0.7f;
        float elapsed = 0f;
        int stepCoin = targetCoinAmount / 10 + 1; // 10ステップ以上で増加させるためのステップサイズ

        // コイン報酬テキストの初期化
        coinText.text = $"×{0}";

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            // 時間ベースで目標値まで線形補間
            currentDisplayedCoin = Mathf.RoundToInt(Mathf.Lerp(0, targetCoinAmount, t));
            coinText.text = $"×{currentDisplayedCoin}";

            // 効果音の再生（音の鳴りすぎを防ぐため、一定量増加した場合にのみ再生）
            if (SoundSEManager.Instance != null && currentDisplayedCoin > 0 && currentDisplayedCoin % stepCoin == 0)
            {
                SoundSEManager.Instance.PlayCoinPrefabSound();
            }
            
            yield return null;
        }

        // 最後に正確な目標値をセット
        coinText.text = $"×{targetCoinAmount}";
        
        // --- コイン報酬アニメーション 終わり ---

        // 4. コインの加算 (マスタークライアントまたはシングルプレイのみ)
        if (PhotonNetwork.IsMasterClient || isOnePlayer == 1)
        {
            int currentGetCoins = PlayerPrefs.GetInt("GetCoins", 0);
            PlayerPrefs.SetInt("GetCoins", targetCoinAmount + currentGetCoins);
        }
        else
        {
            int currentGetCoins = PlayerPrefs.GetInt("GetCoins", 0);
            PlayerPrefs.SetInt("GetCoins", targetCoinAmount + currentGetCoins);
        }
        
        PlayerPrefs.Save();
        if (isOnePlayer == 0 && PhotonNetwork.IsConnected)
        {
            // ここで即座に切断すると、RPCや他の同期処理が中断される可能性があるため、
            // UI表示後に実行するか、GameExitManagerのような専用のマネージャーに任せる方が望ましい。
            // 今回は既存のコード構造に従い、この位置に残す
            PhotonNetwork.Disconnect();
        }
        
        ExitButton.SetActive(true);
    }

    private void HandleClearStatusUpdate()
    {
        // 条件1: 前のステージがクリアされているか
        bool isPreviousStageCleared = false;
        if (stageIndex == 0)
        {
            isPreviousStageCleared = true;
        }
        else if (PlayerPrefs.GetInt($"Stage{stageIndex - 1}_Clear", 0) == 1)
        {
            isPreviousStageCleared = true;
        }

        // 条件2: 現在のステージがアンロックされているか (ステージ11以上でチェック)
        bool isCurrentStageUnlocked = false;
        if (stageIndex < 11)
        {
            isCurrentStageUnlocked = true;
        }
        else if (PlayerPrefs.GetInt($"Stage{stageIndex}_Unlocked", 0) == 1)
        {
            isCurrentStageUnlocked = true;
        }

        // 最終判定: 2つの条件を両方満たした場合のみ、クリアフラグを立てる
        if (isPreviousStageCleared && isCurrentStageUnlocked)
        {
            PlayerPrefs.SetInt($"Stage{stageIndex}_Clear", 1);
            Debug.Log($"Stage {stageIndex} cleared and saved.");
        }
        else
        {
            Debug.Log($"Stage {stageIndex} was completed, but not marked as cleared. Previous Cleared: {isPreviousStageCleared}, Current Unlocked: {isCurrentStageUnlocked}");
        }
        Debug.Log("isPreviousStageCleared: " + isPreviousStageCleared);
        Debug.Log("isCurrentStageUnlocked: " + isCurrentStageUnlocked);
        PlayerPrefs.Save();
    }

    int GetExpThreshold(int level)
    {
        return 50 + level * 25;
    }

    int StageIndexFromName(string name)
    {
        string digits = Regex.Match(name, @"\d+").Value;
        return int.TryParse(digits, out int index) ? index : 0;
    }

    IEnumerator PlayLevelUpEffect()
    {
        LevelUpText.SetActive(true);
        LevelUpText1.SetActive(true);
        float duration = 2f;
        float elapsed = 0f;
        Vector3 originalScale = LevelUpText.transform.localScale;
        while (elapsed < duration)
        {
            float wave = Mathf.Sin(elapsed * Mathf.PI * 2f) * 0.1f + 1f;
            Vector3 scale = originalScale * wave;
            LevelUpText.transform.localScale = scale;
            LevelUpText1.transform.localScale = scale;
            elapsed += Time.deltaTime;
            yield return null;
        }
        LevelUpText.transform.localScale = originalScale;
        LevelUpText1.transform.localScale = originalScale;
        LevelUpText.SetActive(false);
        LevelUpText1.SetActive(false);
    }

    public void OnExitButtonPressed()
    {
        PhotonNetwork.Disconnect();
    }
}