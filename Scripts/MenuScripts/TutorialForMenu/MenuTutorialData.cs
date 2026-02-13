using UnityEngine;

public class MenuTutorialData
{
    private const string TutorialKey = "MenuTutorialDone";

    /// <summary>
    /// チュートリアルが完了済みかどうか
    /// </summary>
    public bool IsCompleted()
    {
        return PlayerPrefs.GetInt(TutorialKey, 0) == 1;
    }

    
    public void SetCompleted()
    {
        PlayerPrefs.SetInt(TutorialKey, 1);
        PlayerPrefs.Save();
    }

   
    public void Reset()
    {
        PlayerPrefs.DeleteKey(TutorialKey);
        PlayerPrefs.Save();
    }
}