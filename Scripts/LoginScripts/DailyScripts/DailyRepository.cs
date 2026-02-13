using UnityEngine;
using System;

/// <summary>
/// デイリーミッションに関するデータ永続化を担当するクラス
/// 外部に対してキー名(String)を隠蔽し、Type(Enum)のみで操作させる
/// </summary>
public class DailyRepository
{
    private const string KeyClaimedPrefix = "Daily_Claimed_";
    private const string KeyConditionPrefix = "Daily_Condition_";
    private const string KeyBonasClaimed = "Daily_BonusClaimed";
    private const string KeyBonusPlayed = "Daily_BonusStagePlayed";
    private const string KeyLastResetDate = "Daily_LastResetDate";

    // --- 内部ヘルパー: Enumから一意のキーを生成 ---
    private string GetClaimedKey(DailyMissionType type) => KeyClaimedPrefix + type.ToString();
    private string GetConditionKey(DailyMissionType type) => KeyConditionPrefix + type.ToString();

    // --- 報酬受け取り状況 (Claimed) ---
    public bool IsClaimed(DailyMissionType type)
    {
        return PlayerPrefs.GetInt(GetClaimedKey(type), 0) == 1;
    }
    
    public void SetClaimed(DailyMissionType type)
    {
        PlayerPrefs.SetInt(GetClaimedKey(type), 1);
         PlayerPrefs.Save();
    }

    // --- ミッション達成条件 (Condition) ---
    // 外部から「やった」ことを保存する
    public void SaveConditionMet(DailyMissionType type)
    {
        string key = GetConditionKey(type);
        // すでに保存済みならIO負荷を避けるため書き込まないガードを入れても良い
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
        
        Debug.Log($"[DailyRepository] Condition Saved: {type}");
    }

    // 達成しているか確認する
    public bool IsConditionMet(DailyMissionType type)
    {
        return PlayerPrefs.GetInt(GetConditionKey(type), 0) == 1;
    }
    public bool IsBonasClaimed()
    {
        return PlayerPrefs.GetInt(KeyBonasClaimed, 0) == 1;
    }
    
    public void SetBonasClaimed()
    {
        PlayerPrefs.SetInt(KeyBonasClaimed, 1);
         PlayerPrefs.Save();
    }

    // --- ボーナスステージ ---
    public bool IsBonusStagePlayed() => PlayerPrefs.GetInt(KeyBonusPlayed, 0) == 1;
    
    public void SetBonusStagePlayed()
    {
        PlayerPrefs.SetInt(KeyBonusPlayed, 1);
        PlayerPrefs.Save();
    }

    // --- 日付管理 ---
    public string GetLastResetDate() => PlayerPrefs.GetString(KeyLastResetDate, "");
    
    public void SaveResetDate(string dateStr)
    {
        PlayerPrefs.SetString(KeyLastResetDate, dateStr);
        PlayerPrefs.Save();
    }

    // --- リセット処理 ---
    public void ResetAllData()
    {
        // 定義されている全てのMissionTypeについてデータを削除
        foreach (DailyMissionType type in Enum.GetValues(typeof(DailyMissionType)))
        {
            PlayerPrefs.DeleteKey(GetClaimedKey(type));
            PlayerPrefs.DeleteKey(GetConditionKey(type));
        }

        PlayerPrefs.DeleteKey(KeyBonusPlayed);
        PlayerPrefs.Save();
    }
}