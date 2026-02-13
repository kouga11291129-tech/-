using UnityEngine;

/// <summary>
/// プレイヤーのレベルと経験値を管理するクラス (Model)
/// </summary>
public class LevelData 
{
    private const string KeyLevel = "Level";
    private const string KeyExp = "Exp";

    public int CurrentLevel { get; private set; }
    public int CurrentExp { get; private set; }

    /// <summary>
    /// 保存されたデータを読み込む（なければ初期値）
    /// </summary>
    public void Load()
    {
        CurrentLevel = PlayerPrefs.GetInt(KeyLevel, 1);
        CurrentExp = PlayerPrefs.GetInt(KeyExp, 0);
    }

    /// <summary>
    /// 現在の状態を保存する
    /// </summary>
    public void Save()
    {
        PlayerPrefs.SetInt(KeyLevel, CurrentLevel);
        PlayerPrefs.SetInt(KeyExp, CurrentExp);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// 経験値を加算し、レベルアップ判定を行う
    /// </summary>
    /// <param name="amount">獲得経験値</param>
    /// <returns>レベルアップしたかどうか</returns>
    public bool AddExp(int amount)
    {
        bool leveledUp = false;
        CurrentExp += amount;
        
        // レベルアップループ（一度に複数レベル上がる可能性も考慮）
        while (CurrentExp >= GetExpThreshold(CurrentLevel))
        {
            CurrentExp -= GetExpThreshold(CurrentLevel);
            CurrentLevel++;
            leveledUp = true;
            Debug.Log($"[LevelData] Level Up! Now Lv.{CurrentLevel}");
        }
        
        Save();
        return leveledUp;
    }

    // 必要経験値の計算式（例: 50 + Lv * 25）
    // バランス調整のため、本来はMasterDataやAnimationCurveで管理しても良い
    public int GetExpThreshold(int level)
    {
        return 50 + (level * 25);
    }

    // デバッグ用: 強制的にレベルを変更
    public void DebugSetLevel(int level)
    {
        CurrentLevel = level;
        CurrentExp = 0;
        Save();
    }
}