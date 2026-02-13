using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[AutoCreateAsset]
public class ChestRewardList : ScriptableObject
{
    [System.Serializable]
    public class RewardSetting
    {
        public RewardCategory Category;
        public int Amount;
    }

    [System.Serializable]
    public class StageRewardData
    {
        public int StageIndex;
        public List<RewardSetting> Rewards;
    }

    [SerializeField] private List<StageRewardData> _stageRewards;

    public StageRewardData GetData(int stageIndex)
    {
        return _stageRewards.FirstOrDefault(x => x.StageIndex == stageIndex);
    }
}