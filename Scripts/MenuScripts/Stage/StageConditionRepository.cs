using UnityEngine;
using System.Collections.Generic;
using System.Linq; // LINQを使うとリスト処理がスマートになります
using System.Threading;
using Cysharp.Threading.Tasks;
using Unity.Mathematics;

public sealed class StageConditionRepository : MonoBehaviour, IStageConditionRepository
{
    [SerializeField] private int maxStageId = 30;
    [SerializeField] private int minStageId = 0;

    private List<StageConditionData> LoadAllStages()
    {
        return Enumerable.Range(minStageId, maxStageId + 1)
                         .Select(id => GetStageData(id))
                         .ToList();
    }

    public StageConditionData GetStageData(int stageId)
    {
        bool isUnlocked = LoadBool(GetUnlockKey(stageId));
        bool isCleared = LoadBool(GetClearKey(stageId));

        if (stageId == minStageId) isUnlocked = true;
        return new StageConditionData(stageId, !isUnlocked, isCleared);
    }
    
    public int GetHighestCharangeStageid()
    {
        if (GetStageData(0).IsCleared == false) return 0;
        return LoadAllStages()
            .Where(data => data.IsCleared) 
            .Select(data => data.StageId)  
            .DefaultIfEmpty(0)            
            .Max() + 2;                        
    }

    public void SaveStageUnlock(int stageId)
    {
        if (stageId > maxStageId) return;
        SaveBool(GetUnlockKey(stageId), true);
    }

    public void SaveStageClear(int stageId)
    {
        if (stageId > maxStageId) return;
        SaveBool(GetClearKey(stageId), true);
    }



    private string GetUnlockKey(int id) => $"Stage{id}_Unlocked";
    private string GetClearKey(int id)  => $"Stage{id}_Cleared";
    private void SaveBool(string key, bool value)
    {
        PlayerPrefs.SetInt(key, value ? 1 : 0);
        PlayerPrefs.Save();
    }

    private bool LoadBool(string key, bool defaultValue = false)
    {
        return PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) == 1;
    }

    [ContextMenu("Delete Data")]
    public void DeleteAllData() => PlayerPrefs.DeleteAll();
}