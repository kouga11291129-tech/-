using UnityEngine;
using System.Collections.Generic;

[AutoCreateAsset]
public class LevelRewardMaster : ScriptableObject
{
    [Header("Rewards per Level (Element 0 = Lv.1)")]
    public List<LevelRewardData> Rewards;

    public LevelRewardData GetData(int level)
    {
        int index = level - 1;
        if (index >= 0 && index < Rewards.Count)
        {
            return Rewards[index];
        }
        return null;
    }
}