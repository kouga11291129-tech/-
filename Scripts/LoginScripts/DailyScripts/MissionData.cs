using UnityEngine;

[AutoCreateAsset]
public class MissionData : ScriptableObject
{
    [Header("Configuration")]
    [Tooltip("このミッションの種類を選択")]
    [SerializeField] private DailyMissionType _type;

    public DailyMissionType Type => _type;

    // 条件達成状況を確認する
    // Repositoryに対して「自分のTypeは達成されていますか？」と問い合わせる
    public bool IsConditionMet(DailyRepository repository)
    {
        return repository.IsConditionMet(_type);
    }
}