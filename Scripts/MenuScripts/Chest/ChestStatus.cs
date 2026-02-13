using UnityEngine;

public class ChestStatus : MonoBehaviour
{
    [Tooltip("このチェストが対応するステージ数")]
    public int StageIndex;

    private const string KeyPrefix = "Chest_Opened_Stage_";

    
    public bool IsOpened()
    {
        return PlayerPrefs.GetInt(KeyPrefix + StageIndex, 0) == 1;
    }

       public void SaveAsOpened()
    {
        PlayerPrefs.SetInt(KeyPrefix + StageIndex, 1);
        PlayerPrefs.Save();
    }
}