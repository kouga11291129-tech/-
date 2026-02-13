using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;

public class MenuTutorialFlow : MonoBehaviour
{
    [Header("Resources (ScriptableObject)")]
    [SerializeField] private MenuTutorialWriterUI writerUI; // ScriptableObject

    [Header("Scene References (View)")]
    [SerializeField] private MenuTutorialUI tutorialUI;
    
    // Model & Logic (内部インスタンス)
    private MenuTutorialData _dataModel;
    private MenuTutorialPageLogic _pageLogic;

    private void Awake()
    {
        _dataModel = new MenuTutorialData();
    }

    private void Start()
    {
        // 依存関係チェック
        if (writerUI == null || tutorialUI == null)
        {
            Debug.LogError("MenuTutorialFlow: Data or UI is missing.");
            return;
        }
        _dataModel.SetCompleted();

        // 完了済みチェック
        if (_dataModel.IsCompleted())
        {
            // 既に終わっていれば即座に片付けて終了
            Cleanup(true);
            return;
        }

        // ロジック初期化
        _pageLogic = new MenuTutorialPageLogic(writerUI.Pages.Count);

        // ボタンイベント登録
        tutorialUI.NextButton.onClick.AddListener(OnNextButtonClicked);

        // チュートリアル開始
        StartTutorialSequence().Forget();
    }

    private async UniTaskVoid StartTutorialSequence()
    {
        var token = this.GetCancellationTokenOnDestroy();

        // UI初期化（表示ON、他ボタンロック）
        tutorialUI.SetVisible(true);
        tutorialUI.SetButtonsInteractable(false);

        // 最初のページを表示
        await ShowCurrentPage(token);
    }

    /// <summary>
    /// 現在のページ内容をUIに反映して再生
    /// </summary>
    private async UniTask ShowCurrentPage(CancellationToken token)
    {
        int index = _pageLogic.CurrentPageIndex;
        if (index >= writerUI.Pages.Count) return;

        // データ取得
        var pageData = writerUI.Pages[index];

        // UI更新 (画像位置など)
        tutorialUI.UpdateView(pageData);

        // テキスト再生 (TypeWriterへ依頼)
        // Note: PlayAsyncは完了を待てるが、ボタン入力による割り込みがあるため
        // ここでawaitするかどうかは仕様次第。今回は「待つ」実装にする。
        await tutorialUI.TypeWriter.PlayAsync(pageData.DescriptionText, token);
    }

    /// <summary>
    /// 次へボタンが押された時のハンドラ
    /// </summary>
    private void OnNextButtonClicked()
    {
        var token = this.GetCancellationTokenOnDestroy();

        // ロジックに判断を仰ぐ
        bool isTyping = tutorialUI.TypeWriter.IsTyping;
        var result = _pageLogic.TryAdvance(isTyping);

        switch (result)
        {
            case MenuTutorialPageLogic.AdvanceResult.SkipAnimation:
                // Viewにスキップ命令
                tutorialUI.TypeWriter.Skip();
                break;

            case MenuTutorialPageLogic.AdvanceResult.NextPage:
                // 次のページを表示
                ShowCurrentPage(token).Forget();
                break;

            case MenuTutorialPageLogic.AdvanceResult.Finished:
                // 終了処理
                CompleteTutorial();
                break;
        }
    }

    /// <summary>
    /// チュートリアル完了時の処理
    /// </summary>
    private void CompleteTutorial()
    {
        // データを保存
        _dataModel.SetCompleted();
        Debug.Log("チュートリアル完了");

        Cleanup(false);
    }

    /// <summary>
    /// 後片付け
    /// </summary>
    private void Cleanup(bool isInitialSkip)
    {
        if (tutorialUI != null)
        {
            // イベント解除
            tutorialUI.NextButton.onClick.RemoveListener(OnNextButtonClicked);
            
            // UI非表示・ロック解除
            tutorialUI.SetVisible(false);
            tutorialUI.SetButtonsInteractable(true);
        }

        // 自身を破棄
        Destroy(this.gameObject);
    }
}