using UnityEngine;

[AutoCreateAsset]
public class IconRewardData : RewardData
{
    [SerializeField] private string _baseKey = "Unlock_Icon";

    public override int Save(string id, int amount)
    {
        if (string.IsNullOrEmpty(id)) return 0;

        string key = $"{_baseKey}_{id}";
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();

        Debug.Log($"[Saver] Icon Unlocked: {key}");
        return 1; // 獲得状態(1)を返す
    }
    public override int GetCurrentValue(string id)
    {
        if (string.IsNullOrEmpty(id)) return 0;
        string key = $"{_baseKey}_{id}";
        return PlayerPrefs.GetInt(key, 0);
    }
}