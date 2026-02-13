using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class WeeklyFlow : MonoBehaviour
{
    [Header("View Components")]
    [SerializeField] private WeeklyCurrentDateView _arrowView;
    [SerializeField] private List<RectTransform> _dayTargets;
    
    [Header("Modules")]
    [SerializeField] private RewardFlow _rewardFlow;

    [Header("Data")]
    [SerializeField] private WeeklyRewardList _rewardList;

    [Header("Debug")]
    [SerializeField] private Button _debugResetButton;

    private WeeklyData _repository;
    private bool _isProcessing = false;

    private void Start()
    {
        _repository = new WeeklyData();

        if (LoginTime.Instance != null)
        {
            LoginTime.Instance.OnDayReset += OnDayReset;
            CheckLoginAsync(LoginTime.Instance.GetCurrentBusinessDate()).Forget();
        }

        if (_debugResetButton != null)
        {
            _debugResetButton.onClick.AddListener(() =>
            {
                if (LoginTime.Instance != null) LoginTime.Instance.DebugAddDay();
                OnDayReset();
            });
        }
    }

    private void OnDestroy()
    {
        if (LoginTime.Instance != null)
            LoginTime.Instance.OnDayReset -= OnDayReset;
    }

    private void OnDayReset()
    {
        CheckLoginAsync(LoginTime.Instance.GetCurrentBusinessDate()).Forget();
    }

    private async Task CheckLoginAsync(DateTime today)
    {
        if (_isProcessing) return;
        _isProcessing = true;

        try
        {
            string todayStr = today.ToString("yyyyMMdd");
            string lastLogin = _repository.GetLastLoginDate();

            // 1. 日付更新チェック
            if (lastLogin != todayStr)
            {
                if (!string.IsNullOrEmpty(lastLogin) && _repository.IsClaimedToday())
                {
                    int nextIndex = _repository.GetDayIndex() + 1;
                    if (nextIndex >= 5) nextIndex = 0; 
                    _repository.SaveProgress(nextIndex, todayStr);
                }
                else
                {
                    _repository.SaveProgress(_repository.GetDayIndex(), todayStr);
                }
            }

            // 2. UI位置更新
            int currentDay = _repository.GetDayIndex();
            
            if (_arrowView != null && _dayTargets != null && currentDay < _dayTargets.Count)
            {
                // ★修正: World座標(.position)ではなく、RectTransformの座標(.anchoredPosition)を渡す
                _arrowView.SetPosition(_dayTargets[currentDay].anchoredPosition);
            }

            // 3. 未受け取りなら演出再生 -> 受け取り
            if (!_repository.IsClaimedToday())
            {
                UIAnimationEvent.RequestOpenPanel(PanelType.WeeklyBounas);

                await Task.Delay(700);
                await _arrowView.PlayFocusAnimation();
                
                UIAnimationEvent.RequestOpenPanel(PanelType.WeeklyBounas);

                // 報酬付与実行
                GrantDailyReward(currentDay);

                _repository.SetClaimed();
                Debug.Log($"[WeeklyFlow] Claimed Day {currentDay + 1}");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[WeeklyFlow] Error: {e.Message}");
        }
        finally
        {
            _isProcessing = false;
        }
    }

    private void GrantDailyReward(int dayIndex)
    {
        if (_rewardFlow == null || _rewardList == null) return;

        var rewards = _rewardList.GetRewardsForDay(dayIndex);

        foreach (var item in rewards)
        {
            _rewardFlow.GrantReward(item.Category, item.Amount, null);
        }

        if (rewards.Count == 0)
        {
            Debug.LogWarning($"[WeeklyFlow] Day {dayIndex + 1} has no rewards set in the list.");
        }
    }
}