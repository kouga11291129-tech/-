using UnityEngine;
using System;

public class StaminaRepository : MonoBehaviour
{
    private const string KeyStamina = "User_Stamina";
    private const string KeyLastTime = "User_Stamina_LastUpdate";

    public (int current, DateTime lastUpdate) Load()
    {
        int current = PlayerPrefs.GetInt(KeyStamina, 30);
        string timeStr = PlayerPrefs.GetString(KeyLastTime, DateTime.Now.ToString());
        
        if (!DateTime.TryParse(timeStr, out DateTime lastUpdate))
        {
            lastUpdate = DateTime.Now;
        }
        return (current, lastUpdate);
    }

    public void Save(int current, DateTime updateTime)
    {
        PlayerPrefs.SetInt(KeyStamina, current);
        PlayerPrefs.SetString(KeyLastTime, updateTime.ToString());
        PlayerPrefs.Save();
    }
}