using UnityEngine;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public class ChestFlow : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private ChestRewardList _rewardData;

    [Header("UI")]
    [SerializeField] private ChestUI _ui;

    [Header("Integration")]
    [SerializeField] private RewardFlow _rewardSystem;

    private ChestStatus _currentTargetStatus;
    private ChestRewardList.StageRewardData _currentTargetReward;

    private void Start()
    {
        if (_ui != null)
        {
            _ui.OnOpenRequest += HandleOpenRequest;
        }
        DebugGameObjectSetting.Validate(this);
    }


    public void Initialize(int currentStageIndex)
    {
        _currentTargetReward = _rewardData.GetData(currentStageIndex);
        
        
        _ui.SetButtonState(false, false);
        var allChests = FindObjectsOfType<ChestStatus>();
        _currentTargetStatus = allChests.FirstOrDefault(c => c.StageIndex == currentStageIndex);

        if (_currentTargetStatus == null)
        {
            Debug.LogWarning($"[ChestFlow] Stage {currentStageIndex} のチェストが見つかりません。");
            _ui.SetButtonState(false, false);
            return;
        }

        if (_currentTargetStatus.IsOpened())
        {
            _ui.ShowOpenedState(_currentTargetStatus);
            _ui.SetButtonState(false, false);
        }
        else
        {
            _ui.SetButtonState(true, true);
        }
    }

    // ボタンが押された時の処理
    private void HandleOpenRequest()
    {
        // 連打防止のためボタン無効化
        _ui.SetButtonState(true, false);

        // 非同期処理を開始 (Fire-and-forget)
        OpenSequenceAsync().Forget();
    }

    private async Task OpenSequenceAsync()
    {
        var token = this.destroyCancellationToken;

        try
        {
            _currentTargetStatus.SaveAsOpened();
            _ui.PlayOpenAnimation(_currentTargetStatus);
            _ui.SetButtonState(false, false);
            await Task.Delay(500, token);
            if (_rewardSystem != null && _currentTargetReward != null)
            {
                foreach (var item in _currentTargetReward.Rewards)
                {
                    token.ThrowIfCancellationRequested();

                    _rewardSystem.GrantReward(item.Category, item.Amount, null);

                    await Task.Delay(200, token);
                }
            }
        }
        catch (System.OperationCanceledException)
        {
        }
    }
}