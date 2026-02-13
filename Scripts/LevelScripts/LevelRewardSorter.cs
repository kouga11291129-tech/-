using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public static class LevelRewardSorter
{
    
    public static void Sort(List<LevelRewardItemView> items, int currentLevel, RewardClaimData claimData)
    {
        var sortedItems = items.OrderBy(item => 
        {
            bool isClaimed = claimData.IsClaimed(item.Level);
            bool isUnlocked = currentLevel >= item.Level;

            if (!isClaimed && isUnlocked)
            {
                return 0; // 1. 受取可能 (一番上)
            }
            else if (!isClaimed && !isUnlocked)
            {
                return 1; // 2. 未達成/ロック中 (真ん中)
            }
            else
            {
                return 2; // 3. 受取済み (一番下)
            }
        })
        .ThenBy(item => item.Level) // 同じグループ内ではレベルが低い順
        .ToList();

        for (int i = 0; i < sortedItems.Count; i++)
        {
            sortedItems[i].transform.SetSiblingIndex(i);
        }
    }
}