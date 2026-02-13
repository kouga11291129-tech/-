using UnityEngine;

// データ削除やリセットのロジック担当
public class SettingDataService
{
    private const string KeyOpenTutorialForMenu = "OpenTutorialForMenu";

    public void ResetTutorial()
    {
        PlayerPrefs.SetInt(KeyOpenTutorialForMenu, 0);
        PlayerPrefs.Save();
    }

    public void DeleteAllData()
    {
        Debug.Log("全データを削除しました");
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}