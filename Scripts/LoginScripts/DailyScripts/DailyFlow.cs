using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// デイリーミッション画面のメインコントローラー
/// </summary>
public class DailyFlow : MonoBehaviour
{
    [Header("Configuration")]
    [Tooltip("使用するミッションポリシー(SO)をリストで登録")]
    [SerializeField] private List<MissionData> _missionPolicies;

    [Header("UI Components")]
    [SerializeField] private List<DailyMissionButtonView> _missionButtons;
    [SerializeField] private DailyProgressView _progressView;
    [SerializeField] private DailyMissionView _missionView;
    [SerializeField] private DailyBonusStageView _bonusView;
    [SerializeField] private DailyEffect _effectPlayer;

    [SerializeField] private RewardFlow _rewardFlow;


    private DailyRepository _repository;

    
    public static void MissionClear(DailyMissionType type)
    {
        var repo = new DailyRepository();
        repo.SaveConditionMet(type);
    }

    // =================================================================

    private void Start()
    {
        _repository = new DailyRepository();

        InitializeEvents();

        // 日付リセット監視
        if (LoginTime.Instance != null)
        {
            CheckDateReset();
            LoginTime.Instance.OnDayReset += OnDayReset;
        }
        


        // 画面の初期描画
        RefreshAll();
    }

    private void OnDestroy()
    {
        if (LoginTime.Instance != null)
            LoginTime.Instance.OnDayReset -= OnDayReset;
    }

    private void InitializeEvents()
    {
        // 各ボタンのクリックイベント購読
        foreach (var btn in _missionButtons)
        {
            // ラムダ式でTypeを渡してフローを実行
            btn.OnMissionClicked += (type) => ExecuteClaimFlow(type);
        }

        if (_progressView != null) _progressView.OnRewardClicked += HandleRewardClicked;
        if (_bonusView != null) _bonusView.OnyesBonusClicked += HandleBonusClicked;
        if (_missionView != null) _missionView.OnOpenDaily += HandleOpenDaily;
    }

    /// <summary>
    /// 報酬受け取りの一連のフロー
    /// </summary>
    public async void ExecuteClaimFlow(DailyMissionType type)
    {
        // 1. データを更新
        _repository.SetClaimed(type);

        // 2. UIを再描画（ボタンを押せなくする等）
        RefreshAll();
        var targetButton = _missionButtons.FirstOrDefault(b => b.Type == type);
        if (targetButton != null && _effectPlayer != null && _progressView != null)
        {
            await _effectPlayer.PlayFlyAnimationAsync(
                targetButton.GetPosition(),
                _progressView.SliderHandleTransform.position
            );
        }
    }

    private void CheckDateReset()
    {
        string todayStr = LoginTime.Instance.GetCurrentBusinessDate().ToString("yyyyMMdd");
        
        if (_repository.GetLastResetDate() != todayStr)
        {
            _repository.ResetAllData();
            _repository.SaveResetDate(todayStr);
            
            // リセット直後にログイン達成を再設定
            MissionClear(DailyMissionType.Login);
        }
    }

    private void OnDayReset()
    {
        CheckDateReset();
        RefreshAll();
    }

    private void HandleOpenDaily()
    {
        RefreshAll();
    }

    /// <summary>
    /// 全てのボタンと進捗バーの状態を最新データに基づいて更新する
    /// </summary>
    private void RefreshAll()
    {
        if (_missionPolicies == null) return;
        _progressView.SetRewardButton(_repository.IsBonasClaimed());

        int claimedCount = 0;
        int totalMissions = _missionPolicies.Count;

        foreach (var btn in _missionButtons)
        {
            // ボタンのTypeに一致する設定(SO)を探す
            var policy = _missionPolicies.FirstOrDefault(p => p.Type == btn.Type);
            
            if (policy != null)
            {
                // Repositoryを通して状態を確認
                bool isConditionMet = policy.IsConditionMet(_repository);
                bool isClaimed = _repository.IsClaimed(btn.Type);

                if (isClaimed) claimedCount++;

                // Viewに反映
                btn.RefreshState(isConditionMet, isClaimed);
            }
            else
            {
                // 対応するポリシーがない場合は無効化
                btn.RefreshState(false, false);
            }
        }

        // 進捗バー更新
        float progress = totalMissions > 0 ? (float)claimedCount / totalMissions : 0f;
        bool isComplete = claimedCount >= totalMissions;

        if (_progressView != null)
            _progressView.UpdateProgress(progress, isComplete);

        if (_bonusView != null)
            _bonusView.SetVisible(!_repository.IsBonusStagePlayed());
    }

    private void HandleRewardClicked()
    {
        Debug.Log("Daily Complete Reward Claimed");
        UIAnimationEvent.RequestOpenPanel(PanelType.DailyBounas);
        _rewardFlow.GrantReward(RewardCategory.Coin, 100, null);
        _rewardFlow.GrantReward(RewardCategory.Continue, 2, null);
        SetReceveButton();

    }
    private void SetReceveButton()
    {
        _progressView.SetRewardButton(false);
        _repository.SetBonasClaimed();
    }

    private void HandleBonusClicked()
    {
        SceneTransition.Instance.ShowScene("BonasStageScene");
        _repository.SetBonusStagePlayed();
        RefreshAll();
    }
}