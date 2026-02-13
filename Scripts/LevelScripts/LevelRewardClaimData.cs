using UnityEngine;

/// <summary>
/// レベルアップ報酬の受け取り状況を管理するクラス (Model)
/// </summary>
public class RewardClaimData 
{
    private const string KeyClaimedPrefix = "Reward_Claimed_Lv_";

    
    public bool IsClaimed(int level)
    {
        return PlayerPrefs.GetInt(KeyClaimedPrefix + level, 0) == 1;
    }

    
    public void SetClaimed(int level)
    {
        PlayerPrefs.SetInt(KeyClaimedPrefix + level, 1);
        PlayerPrefs.Save();
    }

    public void DebugResetAllClaims(int maxLevel)
    {
        for(int i = 1; i <= maxLevel; i++)
        {
            PlayerPrefs.DeleteKey(KeyClaimedPrefix + i);
        }
        PlayerPrefs.Save();
    }
}