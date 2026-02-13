using UnityEngine;

[AutoCreateAsset]
public class CurrencyRewardData : RewardData
{
    [SerializeField] private string _playerPrefsKey; // 例: "CoinCount"

    public override int Save(string id, int amount)
    {
        int current = PlayerPrefs.GetInt(_playerPrefsKey, 0);
        int next = current + amount;
        PlayerPrefs.SetInt(_playerPrefsKey, next);
        PlayerPrefs.Save();
        return next; 
    }
    public override int GetCurrentValue(string id)
    {
        return PlayerPrefs.GetInt(_playerPrefsKey, 0);

    }
        

    
}