using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks; // UniTask
using System.Threading;
using System;

public class TitleSceneFlow : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TitleNameAnimation nameAnimation;
    [SerializeField] private PlayerNameInput nameInput;
    [SerializeField] private MoveButterflyInTitle butterflyAnimation;
    [SerializeField] private Button gameStartButton;

    private PlayerProfileRepository _repository;


    void Start()
    {
        _repository = new PlayerProfileRepository();



        // UI初期化
        gameStartButton.gameObject.SetActive(false);
        gameStartButton.onClick.AddListener(OnGameStartClicked);

        nameInput.OnNameSubmitted += HandleNameSubmitted;

        // BGM再生
        SoundBGMManager.Instance.PlayTitleBGM();

        // メインフローと環境音ループを開始 (Forgetで投げっぱなし)
        var token = this.GetCancellationTokenOnDestroy();
        StartTitleFlow(token).Forget();
        BirdSoundLoop(token).Forget();
        if (butterflyAnimation != null)
        {
            butterflyAnimation.StartButterflyMovement(token);
        }
        DebugGameObjectSetting.Validate(this);
    }

    void OnDestroy()
    {
        if (nameInput != null)
            nameInput.OnNameSubmitted -= HandleNameSubmitted;
    }

    // ▼▼▼ メインフロー（コルーチンではなくasync/await） ▼▼▼
    private async UniTaskVoid StartTitleFlow(CancellationToken token)
    {
        try
        {
            // 1. アニメーションが終わるのを待つ
            await nameAnimation.PlayBounceAnimationAsync(token);

            // 2. 終わったら条件分岐
            if (_repository.IsFirstTimeLaunch())
            {
                nameInput.Show();
            }
            else
            {
                gameStartButton.gameObject.SetActive(true);
            }
        }
        catch (OperationCanceledException)
        {
           
        }
    }

    private async UniTaskVoid BirdSoundLoop(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested) // 無限ループ
            {
                SoundSEManager.Instance.PlayBardSound();
                // 3秒待つ
                await UniTask.Delay(3000, cancellationToken: token);
            }
        }
        catch (OperationCanceledException) { }
    }

    // --- 以下、イベントハンドラ ---

    private void HandleNameSubmitted(string playerName)
    {
        _repository.SavePlayerName(playerName);
        Debug.Log($"ようこそ, {playerName} さん！");

        nameInput.Hide();
        SceneTransition.Instance.ShowScene("StoryScene");
    }

    private void OnGameStartClicked()
    {
        SoundSEManager.Instance.PlayRandomButtonSE();
        SceneTransition.Instance.ShowScene("MenuScene");
    }
}