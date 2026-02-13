using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class SoundSEManager : MonoBehaviour
{
    private static SoundSEManager _instance;

    // Instanceプロパティを改造
    public static SoundSEManager Instance
    {
        get
        {
            if (_instance == null)
            {
                // シーン内を探す
                _instance = FindObjectOfType<SoundSEManager>();

                if (_instance == null)
                {
                    GameObject prefab = Resources.Load<GameObject>("SoundSEManager");
                    
                    if (prefab != null)
                    {
                        GameObject go = Instantiate(prefab);
                        go.name = "SoundSEManager";
                        _instance = go.GetComponent<SoundSEManager>();
                        
                        // 生成時にDontDestroyOnLoadを適用
                        DontDestroyOnLoad(go);
                    }
                    else
                    {
                        Debug.LogError("Resourcesフォルダに SoundSEManager プレハブが見つかりません！");
                    }
                }
            }
            return _instance;
        }
    }

    [SerializeField] private AudioSource seAudioSource;

    // ボタンのSEを格納する配列
    [SerializeField] private AudioClip[] buttonClips;

    // 共通SE
    [Header("Common Audio Clips")]
    public AudioClip BardSound;
    public AudioClip OpenChestSound;
    public AudioClip SliderChangeSound;

    // MenuScene SEs
    [Header("MenuScene Audio Clips")]
    public AudioClip MenuSceneJumpSound;
    public AudioClip MenuSceneTouchGroundSound;
    public AudioClip CoinPrefabSound;
    public AudioClip ContinueAndGachaPrefabSound;
    public AudioClip GetStaminaSound;
    public AudioClip MovePrefabSound;
    public AudioClip SceneChangeSound;
    public AudioClip ImageOpenSound;
    public AudioClip LevelScrollButtonSound;
    public AudioClip DailyRewardGetSound;
    public AudioClip SutaminaLessSound;
    public AudioClip GateOpenSound;
    public AudioClip DailyBounasPrefabSound;
    public AudioClip DailyBounasPrefabCoinAndGatyaSound;


    // GachaScene SEs
    [Header("GachaScene Audio Clips")]
    public AudioClip ChooseButtonSound;
    public AudioClip MovePlayerSound;
    public AudioClip OneMissSound;
    public AudioClip RemoveOneSound;
    public AudioClip GetThingSound;

    // Gacha & StageScene SEs
    [Header("GachaAndStageScene Audio Clips")]
    public AudioClip PlayerTouchTrapSound;
    public AudioClip PlayerMoveToSkySound;
    public AudioClip ResultShowSound;
    public AudioClip IncreasingThingSound;

    // ShopSEs
    [Header("Shop Audio Clips")]
    public AudioClip BuyItemSound;

    // MatchingScene SEs
    [Header("MatchingScene Audio Clips")]
    public AudioClip ConnectingSound;
    public AudioClip StageChooseButtonSound;
    public AudioClip MatchingSound;
    public AudioClip PrepareSound;
    public AudioClip StartGameSound;

    // Stage Audio Clips
    [Header("Stage Audio Clips")]
    public AudioClip PlayerJumpSound;
    public AudioClip MakeGroundSound;
    public AudioClip OpenExplainSound;
    public AudioClip PlayerGroundSound;
    public AudioClip PlayerFallSound;
    public AudioClip ThorowObjectSound; // スペルミスを修正 (ThrowObjectSound)
    public AudioClip BreakBoxSound;
    public AudioClip MoveGroundSound;
    public AudioClip BreakObjectSound;
    public AudioClip WarningSound;
    public AudioClip BallSound;
    public AudioClip GameClearSound;
    public AudioClip PlayerHeartChangeSound;
    public AudioClip PlayerOnHpSound;
    public AudioClip PlayerContinueEggSound;
    public AudioClip GameClearEggSound;
    public AudioClip GameOverSound;
    public AudioClip LevelUpSound;
    public AudioClip ExpSliderIncreasingSound;
    public AudioClip BreakBossSound;
    public AudioClip GetkeySound;
    public AudioClip BossGateUpSound;
    public AudioClip BossSound;
    public AudioClip BossAngrySound;
    public AudioClip BossReduceHpSound;

    // BonusStage Audio Clips
    [Header("BonusStage Audio Clips")]
    [SerializeField] private AudioClip[] GetCoinClips;
    [SerializeField] private AudioClip[] CountDownClips;
    private int _nextCoinClipIndex = 0; // 次に再生するコインクリップのインデックス
    private int _nextCountDownClipIndex = 0; // 次に再生するカウントダウンクリップのインデックス


    [Header("StoryScene Audio Clips")]
    public AudioClip WomenSound;
    public AudioClip MenSound;
    public AudioClip FlashSound;
    public AudioClip NotificationSound;



    private const string SE_VOLUME_KEY = "SEVolume";

    private void Awake()
    {
        // シングルトンの重複チェック
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            // すでにInstanceが存在する場合（自動生成された後にシーン配置のものがロードされた場合など）は破棄
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat(SE_VOLUME_KEY, 0.5f);
        SetVolume(savedVolume);
    }
    
    public void SetVolume(float volume)
    {
        if (seAudioSource != null)
        {
            seAudioSource.volume = volume;
            PlayerPrefs.SetFloat(SE_VOLUME_KEY, volume);
            PlayerPrefs.Save();
        }
    }

    public void PlaySE(AudioClip clip)
    {
        if (seAudioSource != null && clip != null)
        {
            seAudioSource.PlayOneShot(clip);
        }
    }

    public void PlayRandomButtonSE()
    {
        if (buttonClips != null && buttonClips.Length > 0)
        {
            int randomIndex = Random.Range(0, buttonClips.Length);
            PlaySE(buttonClips[randomIndex]);
        }
    }

    public void PlayPrefabSound()
    {
        StartCoroutine(PrefabSE());
    }

    IEnumerator PrefabSE()
    {
        PlaySE(CoinPrefabSound);
        yield return new WaitForSeconds(0.1f);
        PlaySE(MovePrefabSound);
    }

    public void PlayPlayerSkySound()
    {
        StartCoroutine(PlayerSkySE());
    }
    IEnumerator PlayerSkySE()
    {
        PlayerPrefs.SetFloat("OrignalVolume", PlayerPrefs.GetFloat(SE_VOLUME_KEY, 1));
        
        PlaySE(PlayerMoveToSkySound);
        yield return new WaitForSeconds(0.5f);
        SetVolume(PlayerPrefs.GetFloat(SE_VOLUME_KEY, 1)*0.6f);
        PlaySE(PlayerMoveToSkySound);
        yield return new WaitForSeconds(0.5f);
        SetVolume(PlayerPrefs.GetFloat(SE_VOLUME_KEY, 1)*0.3f);
        PlaySE(PlayerMoveToSkySound);
        yield return new WaitForSeconds(0.5f);
        SetVolume(PlayerPrefs.GetFloat("OrignalVolume",1));


    }


    
    //---------------------------------------------------------
    // 以下、各AudioClip専用の再生メソッド
    //---------------------------------------------------------

    // Common SEs
    public void PlayBardSound() => PlaySE(BardSound);
    public void PlayOpenChestSound() => PlaySE(OpenChestSound);
    public void PlaySliderChangeSound() => PlaySE(SliderChangeSound);

    // MenuScene SEs
    public void PlayMenuSceneJumpSound() => PlaySE(MenuSceneJumpSound);
    public void PlayMenuSceneTouchGroundSound() => PlaySE(MenuSceneTouchGroundSound);
    public void PlayCoinPrefabSound() => PlaySE(CoinPrefabSound);
    public void PlayContinueAndGachaPrefabSound() => PlaySE(ContinueAndGachaPrefabSound);
    public void PlayGetStaminaSound() => PlaySE(GetStaminaSound);
    public void PlayMovePrefabSound() => PlaySE(MovePrefabSound);
    public void PlaySceneChangeSound() => PlaySE(SceneChangeSound);
    public void PlayImageOpenSound() => PlaySE(ImageOpenSound);
    public void PlayLevelScrollButtonSound() => PlaySE(LevelScrollButtonSound);
    public void PlayDailyRewardGetSound() => PlaySE(DailyRewardGetSound);
    public void PlaySutaminaLessSound() => PlaySE(SutaminaLessSound);
    public void PlayGateOpenSound() => PlaySE(GateOpenSound);

    public void PlayDailyBounasPrefabSound() => PlaySE(DailyBounasPrefabSound);
    public void PlayDailyBounasPrefabCoinAndGatyaSound() => PlaySE(DailyBounasPrefabCoinAndGatyaSound);


    


    // GachaScene SEs
    public void PlayChooseButtonSound() => PlaySE(ChooseButtonSound);
    public void PlayMovePlayerSound() => PlaySE(MovePlayerSound);
    public void PlayOneMissSound() => PlaySE(OneMissSound);
    public void PlayRemoveOneSound() => PlaySE(RemoveOneSound);
    public void PlayGetThingSound() => PlaySE(GetThingSound);

    // Gacha & StageScene SEs
    public void PlayPlayerTouchTrapSound() => PlaySE(PlayerTouchTrapSound);
    public void PlayResultShowSound() => PlaySE(ResultShowSound);
    public void PlayIncreasingThingSound() => PlaySE(IncreasingThingSound);

    // Shop SEs
    public void PlayBuyItemSound() => PlaySE(BuyItemSound);

    // MatchingScene SEs
    public void PlayConnectingSound() => PlaySE(ConnectingSound);
    public void PlayStageChooseButtonSound() => PlaySE(StageChooseButtonSound);
    public void PlayMatchingSound() => PlaySE(MatchingSound);
    public void PlayPrepareSound() => PlaySE(PrepareSound);
    public void PlayStartGameSound() => PlaySE(StartGameSound);

    // Stage SEs
    public void PlayPlayerJumpSound() => PlaySE(PlayerJumpSound);
    public void PlayMakeGroundSound() => PlaySE(MakeGroundSound);
    public void PlayOpenExplainSound() => PlaySE(OpenExplainSound);
    public void PlayPlayerGroundSound() => PlaySE(PlayerGroundSound);
    public void PlayPlayerFallSound() => PlaySE(PlayerFallSound);
    public void PlayThrowObjectSound() => PlaySE(ThorowObjectSound); // メソッド名を修正
    public void PlayBreakBoxSound() => PlaySE(BreakBoxSound);
    public void PlayMoveGroundSound() => PlaySE(MoveGroundSound);
    public void PlayBreakObjectSound() => PlaySE(BreakObjectSound);
    public void PlayWarningSound() => PlaySE(WarningSound);
    public void PlayBallSound() => PlaySE(BallSound);
    public void PlayGameClearSound() => PlaySE(GameClearSound);
    public void PlayGameClearEggSound() => PlaySE(GameClearEggSound);
    public void PlayGameOverSound() => PlaySE(GameOverSound);
    public void PlayPlayerHeartChangeSound() => PlaySE(PlayerHeartChangeSound);
    public void PlayPlayerOnHpSound() => PlaySE(PlayerOnHpSound);
    public void PlayPlayerContinueEggSound() => PlaySE(PlayerContinueEggSound);
    public void PlayLevelUpSound() => PlaySE(LevelUpSound);
    public void PlayExpSliderIncreasingSound() => PlaySE(ExpSliderIncreasingSound);
    public void PlayGetkeySound() => PlaySE(GetkeySound);
    public void PlayBossGateUpSound() => PlaySE(BossGateUpSound);
    public void PlayBossSound() => PlaySE(BossSound);
    public void PlayBossAngrySound() => PlaySE(BossAngrySound);
    public void PlayBossReduceHpSound() => PlaySE(BossReduceHpSound);


    public void PlayWomenSound() => PlaySE(WomenSound);
    public void PlayMenSound() => PlaySE(MenSound);
    public void PlayFlashSound() => PlaySE(FlashSound);
    public void PlayNotificationSound() => PlaySE(NotificationSound);


    




    public void PlayBreakBossSound() => PlaySE(BreakBossSound);

    // BonusStage SEs
    public void PlayRandomGetCoinClip()
    {
        // 現在のインデックスにあるクリップを再生
        PlaySE(GetCoinClips[_nextCoinClipIndex]);

        // 次のインデックスを計算
        _nextCoinClipIndex++;
        
        // 配列の最後まで来たら、インデックスを0に戻す
        if (_nextCoinClipIndex >= GetCoinClips.Length)
        {
            _nextCoinClipIndex = 0;
        }
    }

    public void PlayCountDownClip()
    {
        // 現在のインデックスにあるクリップを再生
        PlaySE(CountDownClips[_nextCountDownClipIndex]);

        // 次のインデックスを計算
        _nextCountDownClipIndex++;
        
        // 配列の最後まで来たら、インデックスを0に戻す
        if (_nextCountDownClipIndex >= GetCoinClips.Length)
        {
            _nextCountDownClipIndex = 0;
        }
    }
}