using UnityEngine;

public abstract class RewardData : ScriptableObject
{
    // 保存を実行し、保存後の「最新の合計値」を返すように変更
    public abstract int Save(string id, int amount);

    public abstract int GetCurrentValue(string id);
}