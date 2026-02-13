using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveSoundRepository : ISaveSoundRepository
{

    private const string SE_VOLUME_KEY = "SEVolume";
    private const string BGM_VOLUME_KEY = "BGMVolume";
    public float GetSEVolume()
    {
        return PlayerPrefs.GetFloat(SE_VOLUME_KEY, 1.0f);
    }
    public void SetSEVolume(float volume)
    {
        PlayerPrefs.SetFloat(SE_VOLUME_KEY, volume);
        PlayerPrefs.Save();
    }
    public float GetBGMVolume()
    {
        return PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 1.0f);
    }
    public void SetBGMVolume(float volume)
    {
        PlayerPrefs.SetFloat(BGM_VOLUME_KEY, volume);
        PlayerPrefs.Save();
    }
}
