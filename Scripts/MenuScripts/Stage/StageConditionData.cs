using System;
using UnityEngine;

[Serializable]
public class StageConditionData
{
    [field: SerializeField] public int StageId { get; private set; }
    [field: SerializeField] public bool IsLocked { get; private set; }
    [field: SerializeField] public bool IsCleared { get; private set; } // 変数名をIsClearedに短縮

    public StageConditionData(int id, bool isLocked, bool isCleared)
    {
        StageId = id;
        IsLocked = isLocked;
        IsCleared = isCleared;
    }

    // 状態変化は新しいインスタンスを返す（ワンライナーで記述）
    public StageConditionData Clear()  => new StageConditionData(StageId, IsLocked, true);
    public StageConditionData Unlock() => new StageConditionData(StageId, false, IsCleared);
}