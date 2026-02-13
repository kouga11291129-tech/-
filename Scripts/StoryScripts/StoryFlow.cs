using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;

public class StoryFlow : MonoBehaviour
{
    [Header("1. UI View (見た目)")]
    [SerializeField] private StoryUIView uiView;

    [Header("2. Logic Components (演出機能)")]
    [SerializeField] private MenuTutorialTypeWriter typeWriter; // テキスト操作担当
    [SerializeField] private SpeakerShakeEffect himeShaker;      // 姫の揺れ担当
    [SerializeField] private SpeakerShakeEffect daikuShaker;     // 大工の揺れ担当

    [Header("3. Data (シナリオ)")]
    [SerializeField] private List<ChapterStoryData> scenarios = new List<ChapterStoryData>();

    // 内部変数
    private int _currentScenarioIndex = 0;
    private int _currentDialogueIndex = 0;
    private ChapterStoryData _currentData;
    
    private bool _isTransitioning = false;
    private bool _isStoryFinished = false;

    void Start()
    {
        // 初期化：ViewとTypeWriterをリセット
        uiView.HideAll();
        typeWriter.Clear();
        SoundBGMManager.Instance.PlayStoryBGM();

        if (scenarios.Count > 0)
        {
            StartScenario(_currentScenarioIndex);
        }
        DebugGameObjectSetting.Validate(this);
    }

    

    void OnMouseDown()
    {
        if (_isStoryFinished || _isTransitioning) return;

        // Flowが直接TypeWriterの状態を確認する
        if (typeWriter.IsTyping)
        {
            typeWriter.Skip();
            return;
        }

        NextDialogue();
    }

    private void StartScenario(int scenarioIndex)
    {
        _currentScenarioIndex = scenarioIndex;
        _currentDialogueIndex = -1;
        _currentData = scenarios[_currentScenarioIndex];

        // --- シナリオ開始時の見た目セットアップ ---
        
        // 1. 画像と名前の更新 (Viewへ指示)
        // 表示はまだOFFのまま、リソースだけセットしておく
        uiView.SetHimeState(false, _currentData.HimeSprite, _currentData.HimeDisplayName);
        uiView.SetDaikuState(false, _currentData.DaikuSprite, _currentData.DaikuDisplayName);

        // 2. 特殊演出の適用 (Flowがロジックを持つ)
        // 例: 大工の名前に"木"が含まれていたら回転させる
        if (_currentData.DaikuDisplayName.Contains("木"))
        {
            uiView.SetDaikuTransform(new Vector2(1000f, 500f), Quaternion.Euler(0, 0, 90f));
        }
        else
        {
            uiView.SetDaikuTransform(new Vector2(500f, 1000f), Quaternion.identity);
        }

        NextDialogue();
    }

    private void NextDialogue()
    {
        _currentDialogueIndex++;

        // --- 章の終了判定 ---
        if (_currentDialogueIndex >= _currentData.Dialogues.Count)
        {
            if (_currentScenarioIndex + 1 < scenarios.Count)
            {
                TransitionToNextScenarioAsync(_currentScenarioIndex + 1).Forget();
            }
            else
            {
                FinishStory();
            }
            return;
        }

        // --- 会話の演出実行 ---
        DialogueData dialogue = _currentData.Dialogues[_currentDialogueIndex];
        bool isHime = (dialogue.speaker == DialogueData.Speaker.Hime);

        // 1. Viewの表示切替
        uiView.SetHimeState(isHime);
        uiView.SetDaikuState(!isHime);

        // 2. 音声再生 (Managerへ指示)
        if (isHime) SoundSEManager.Instance.PlayWomenSound();
        else SoundSEManager.Instance.PlayMenSound();

        // 3. 揺れ演出 (Shakerへ直接指示)
        if (isHime && himeShaker != null) himeShaker.Shake();
        if (!isHime && daikuShaker != null) daikuShaker.Shake();

        // 4. 文字送り (TypeWriterへ直接指示)
        var token = this.GetCancellationTokenOnDestroy();
        typeWriter.PlayAsync(dialogue.text, token).Forget();
    }

    private async UniTaskVoid TransitionToNextScenarioAsync(int nextIndex)
    {
        _isTransitioning = true;
        var token = this.GetCancellationTokenOnDestroy();

        // 演出手順
        uiView.HideAll();             // 1. 全消し
        typeWriter.Clear();           // 2. テキストクリア
        uiView.SetFlashActive(true);  // 3. フラッシュON
        
        SoundBGMManager.Instance.PauseBGM();
        SoundSEManager.Instance.PlayFlashSound();

        await UniTask.Delay(TimeSpan.FromSeconds(2.0f), cancellationToken: token);

        uiView.SetFlashActive(false); // 4. フラッシュOFF
        SoundBGMManager.Instance.ResumeBGM();

        _isTransitioning = false;
        StartScenario(nextIndex);
    }

    private void FinishStory()
    {
        _isStoryFinished = true;
        uiView.HideAll();
        SceneTransition.Instance.ShowScene("MenuScene");
    }
}