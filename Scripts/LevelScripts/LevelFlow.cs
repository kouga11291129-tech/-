using UnityEngine;
using UnityEngine.UI;

public class LevelFlow : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private LevelRewardMaster _rewardMaster;
    
    [Header("Modules")]
    [SerializeField] private LevelSliderView _sliderView;
    [SerializeField] private LevelRewardListUI _listUI;
    [SerializeField] private GameObject _scrollViewRoot;
    [SerializeField] private Button LevelRewardOpenScrollButton;

    [SerializeField] private GameObject _claimebleObject;

    [Header("Integration")]
    [SerializeField] private RewardFlow _rewardSystem;
    [SerializeField] private StaminaFlow _staminaFlow;

    private LevelData _levelData;
    private RewardClaimData _claimData;

    void Start()
    {
        _levelData = new LevelData(); 
        _levelData.Load();
        _claimData = new RewardClaimData();

        LevelRewardOpenScrollButton.onClick.AddListener(() => OpenLevelScroll());

        _listUI.Initialize();

        if (_staminaFlow != null)
        {
            _staminaFlow.Initialize(_levelData);
        }

        RefreshAll();
        _claimebleObject.SetActive(HasClaimableReward());
        
        DebugGameObjectSetting.Validate(this);
    }

    public void OpenLevelScroll()
    {
        _scrollViewRoot.SetActive(true); // アクティブ化
        RefreshList();

        // スクロール位置を一番上に戻す
        var scroll = _scrollViewRoot.GetComponent<ScrollRect>();
        if (scroll != null) scroll.verticalNormalizedPosition = 1f;
    }
    
    private bool HasClaimableReward()
    {
        if (_rewardMaster == null || _levelData == null || _claimData == null) return false;

        int userLevel = _levelData.CurrentLevel;

        foreach (var data in _rewardMaster.Rewards)
        {
            int targetLevel = _rewardMaster.Rewards.IndexOf(data) + 1;

            bool isUnlocked = userLevel >= targetLevel;
            bool isClaimed = _claimData.IsClaimed(targetLevel);

            if (isUnlocked && !isClaimed)
            {
                return true;
            }
        }
        return false;
    }

    private void RefreshAll()
    {
        int nextExp = _levelData.GetExpThreshold(_levelData.CurrentLevel);
        _sliderView.UpdateView(_levelData.CurrentLevel, _levelData.CurrentExp, nextExp);

        if (_scrollViewRoot.activeSelf)
        {
            RefreshList();
        }
    }

    private void RefreshList()
    {
        var items = _listUI.GetItems();
        int userLevel = _levelData.CurrentLevel;

        // 1. 各ボタンの表示更新
        for (int i = 0; i < items.Count; i++)
        {
            int targetLevel = i + 1; // ボタン0番目はLv1想定
            var view = items[i];
            var data = _rewardMaster.GetData(targetLevel);

            if (data == null)
            {
                view.gameObject.SetActive(false);
                continue;
            }

            view.gameObject.SetActive(true);

            bool isUnlocked = userLevel >= targetLevel;
            bool isClaimed = _claimData.IsClaimed(targetLevel);

            view.Setup(targetLevel, data, isUnlocked, isClaimed, OnItemClicked);
        }

        // 2. 並び替えを実行
        LevelRewardSorter.Sort(items, userLevel, _claimData);
    }

    private void OnItemClicked(LevelRewardItemView clickedView)
    {
        int level = clickedView.Level;
        var data = _rewardMaster.GetData(level);

        if (data == null || data.RewardTypeSO == null) return;

        _claimData.SetClaimed(level);

        // ★修正点: ScriptableObject 自体ではなく、Category (Enum) を渡す
        _rewardSystem.GrantReward(
            data.RewardTypeSO.Category, 
            data.Quantity, 
            data.ItemID
        );

        RefreshList();
    }

    public void AddExp(int amount)
    {
        int oldLevel = _levelData.CurrentLevel;
        _levelData.AddExp(amount);

        if (_levelData.CurrentLevel > oldLevel)
        {
            if (_staminaFlow != null) _staminaFlow.OnLevelUp();
        }
        RefreshAll();
    }
}