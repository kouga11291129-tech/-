using UnityEngine;

public class SoundBGMManager : MonoBehaviour
{
    private static SoundBGMManager _instance;

    // Instanceプロパティを改造：nullなら自動生成する
    public static SoundBGMManager Instance
    {
        get
        {
            // インスタンスがまだ保持されていない場合
            if (_instance == null)
            {
                // まずシーン内を探す
                _instance = FindObjectOfType<SoundBGMManager>();

                // シーン内にもない場合（＝いきなり途中から再生した場合など）
                if (_instance == null)
                {
                    // Resourcesフォルダからプレハブをロード
                    GameObject prefab = Resources.Load<GameObject>("SoundBGMManager");
                    
                    if (prefab != null)
                    {
                        // 生成して設定
                        GameObject go = Instantiate(prefab);
                        go.name = "SoundBGMManager"; // (Clone)がつかないように名前修正
                        _instance = go.GetComponent<SoundBGMManager>();
                        
                        // 生成した瞬間にDontDestroyOnLoadを適用
                        DontDestroyOnLoad(go);
                    }
                    else
                    {
                        Debug.LogError("Resourcesフォルダに SoundBGMManager プレハブが見つかりません！");
                    }
                }
            }
            return _instance;
        }
    }

    [SerializeField] private AudioSource bgmAudioSource;

    // BGM Audio Clips
    [Header("BGM Audio Clips")]
    public AudioClip MenuBGM;
    public AudioClip GachaBGM;
    public AudioClip MatchingBGM;
    public AudioClip ShopBGM;

    public AudioClip TitleBGM;
    public AudioClip StoryBGM;
    public AudioClip BounasStageBGM; // スペルミスを修正しました (BonusStageBGM)
    public AudioClip StageClearBGM;
    
    [SerializeField] private AudioClip[] NomalStageBGMs; 
    public AudioClip RedBossStageBGM;
    public AudioClip BlackBossStageBGM;

    private const string BGM_VOLUME_KEY = "BGMVolume";

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // 保存されたボリュームを読み込む
        float savedVolume = PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 0.5f); // デフォルト値は0.5
        SetVolume(savedVolume);
    }

    /// <summary>
    /// BGMのボリュームを設定する
    /// </summary>
    /// <param name="volume">設定するボリューム (0.0fから1.0f)</param>
    public void SetVolume(float volume)
    {
        if (bgmAudioSource != null)
        {
            bgmAudioSource.volume = volume;
            PlayerPrefs.SetFloat(BGM_VOLUME_KEY, volume);
            PlayerPrefs.Save();
        }
    }

    /// <summary>
    /// BGMを再生する
    /// </summary>
    /// <param name="clip">再生するBGMのオーディオクリップ</param>
    public void PlayBGM(AudioClip clip)
    {
        // 再生するクリップが現在のクリップと同じで、かつ再生中であれば何もしない
        if (bgmAudioSource.clip == clip && bgmAudioSource.isPlaying)
        {
            return;
        }

        bgmAudioSource.clip = clip;
        bgmAudioSource.Play();
    }
    
    /// <summary>
    /// BGMの再生を停止する
    /// </summary>
    public void StopBGM()
    {
        bgmAudioSource.Stop();
    }
    // 一時停止と再生をしたい
    public void PauseBGM()
    {
        if (bgmAudioSource.isPlaying)
        {
            bgmAudioSource.Pause();
        }
    }
    public void ResumeBGM()
    {
        if (!bgmAudioSource.isPlaying && bgmAudioSource.clip != null)
        {
            bgmAudioSource.UnPause();
        }
    }

    //---------------------------------------------------------
    // 以下、各BGM専用の再生メソッド
    //---------------------------------------------------------

    public void PlayMenuBGM() => PlayBGM(MenuBGM);
    public void PlayGachaBGM() => PlayBGM(GachaBGM);
    public void PlayMatchingBGM() => PlayBGM(MatchingBGM);
    public void PlayStoryBGM() => PlayBGM(StoryBGM);
    public void PlayShopBGM() => PlayBGM(ShopBGM);

    public void PlayTitleBGM() => PlayBGM(TitleBGM);
    public void PlayBonusStageBGM() => PlayBGM(BounasStageBGM); // メソッド名も修正
    public void PlayStageClearBGM() => PlayBGM(StageClearBGM);
    public void PlayRedBossStageBGM() => PlayBGM(RedBossStageBGM);
    public void PlayBlackBossStageBGM() => PlayBGM(BlackBossStageBGM);

    /// <summary>
    /// NomalStageBGMs配列からランダムにBGMを再生する
    /// </summary>
    public void PlayRandomNomalStageBGM()
    {
        if (NomalStageBGMs != null && NomalStageBGMs.Length > 0)
        {
            int randomIndex = Random.Range(0, NomalStageBGMs.Length);
            PlayBGM(NomalStageBGMs[randomIndex]);
        }
    }
}