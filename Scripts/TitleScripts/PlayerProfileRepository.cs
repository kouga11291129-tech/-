using UnityEngine;

public class PlayerProfileRepository
{
    private const string KeyOpenGameForFirstTime = "OpenGameForFirstTime";

    private const string KeyPlayerName = "PlayerName";

    public bool IsFirstTimeLaunch()
    {
        return PlayerPrefs.GetInt(KeyOpenGameForFirstTime, 0) == 0;
    }

    public void ResetGameForFirstTime()
    {
        PlayerPrefs.SetInt(KeyOpenGameForFirstTime, 0);
        PlayerPrefs.Save();
    }

    public void SavePlayerName(string name)
    {
        PlayerPrefs.SetString(KeyPlayerName, name);
        PlayerPrefs.SetInt(KeyOpenGameForFirstTime, 1);
        PlayerPrefs.Save();
    }
}