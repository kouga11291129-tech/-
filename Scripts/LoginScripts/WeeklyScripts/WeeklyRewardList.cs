using UnityEngine;
using System.Collections.Generic;
using System;
[AutoCreateAsset]
public class WeeklyRewardList : ScriptableObject
{
    // 1つの報酬定義
    [Serializable]
    public class RewardItem
    {
        public RewardCategory Category;
        public int Amount;
    }

    // 1日分の報酬グループ（複数設定可能にするためのラッパークラス）
    [Serializable]
    public class DailyRewardGroup
    {
        [Header("Rewards for this day")]
        public List<RewardItem> Rewards;
    }

    [Header("Day 1 to Day 5 Settings")]
    [Tooltip("Element 0 = 1日目, Element 4 = 5日目")]
    [SerializeField] private List<DailyRewardGroup> _days;

    /// <summary>
    /// 指定された日（0始まり）の報酬リストを取得する
    /// </summary>
    public List<RewardItem> GetRewardsForDay(int dayIndex)
    {
        if (_days != null && dayIndex >= 0 && dayIndex < _days.Count)
        {
            return _days[dayIndex].Rewards;
        }
        return new List<RewardItem>(); // 範囲外なら空リストを返す
    }
}