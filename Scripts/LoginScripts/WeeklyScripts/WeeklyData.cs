using UnityEngine;
using System;

public class WeeklyData
{
    private const string KeyLastLoginDate = "Weekly_LastLoginDate";
    private const string KeyDayIndex = "Weekly_DayIndex";
    private const string KeyIsClaimedToday = "Weekly_IsClaimedToday";

    public int GetDayIndex() => PlayerPrefs.GetInt(KeyDayIndex, 0);
    public bool IsClaimedToday() => PlayerPrefs.GetInt(KeyIsClaimedToday, 0) == 1;

    public void SaveProgress(int dayIndex, string todayStr)
    {
        PlayerPrefs.SetInt(KeyDayIndex, dayIndex);
        PlayerPrefs.SetString(KeyLastLoginDate, todayStr);
        PlayerPrefs.SetInt(KeyIsClaimedToday, 0); // 新しい日は未受取
        PlayerPrefs.Save();
    }

    public void SetClaimed()
    {
        PlayerPrefs.SetInt(KeyIsClaimedToday, 1);
        PlayerPrefs.Save();
    }

    public string GetLastLoginDate() => PlayerPrefs.GetString(KeyLastLoginDate, "");
}