using UnityEngine;

// PlayerPrefsを使って実際に保存するクラス
public class SoundRepository : ISaveSoundRepository
{
    private const string KeyBGM = "Key_BGM_Volume";
    private const string KeySE = "Key_SE_Volume";
    private const float DefaultVolume = 0.5f;

    public float GetBGMVolume()
    {
        return PlayerPrefs.GetFloat(KeyBGM, DefaultVolume);
    }

    public void SetBGMVolume(float value)
    {
        PlayerPrefs.SetFloat(KeyBGM, value);
        PlayerPrefs.Save();
    }

    public float GetSEVolume()
    {
        return PlayerPrefs.GetFloat(KeySE, DefaultVolume);
    }

    public void SetSEVolume(float value)
    {
        PlayerPrefs.SetFloat(KeySE, value);
        PlayerPrefs.Save();
    }
}