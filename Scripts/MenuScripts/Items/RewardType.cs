using UnityEngine;

[AutoCreateAsset]
public class RewardType : ScriptableObject
{
    [Header("Identity")]
    public string ID; 
    public RewardCategory Category; // ★追加: 自身のカテゴリを設定

    [Header("Visuals")]
    public Sprite Icon;
    public GameObject Prefab;

    [Header("Logic")]
    public RewardData Saver;

    public int Save(int amount, string overrideID = null)
    {
        if (Saver != null)
        {
            string targetID = !string.IsNullOrEmpty(overrideID) ? overrideID : ID;
            return Saver.Save(targetID, amount);
        }
        return 0;
    }
    
    public int GetCurrentValue(string overrideID = null)
    {
        if (Saver != null)
        {
            string targetID = !string.IsNullOrEmpty(overrideID) ? overrideID : ID;
            return Saver.GetCurrentValue(targetID);
        }
        return 0;
    }
}