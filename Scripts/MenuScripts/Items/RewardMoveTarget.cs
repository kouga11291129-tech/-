using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class RewardMoveTarget : MonoBehaviour
{
    [System.Serializable]
    public class TargetData
    {
        public RewardType Type;
        public RectTransform TargetTransform;
        public TextMeshProUGUI TargetText; 
    }

    [SerializeField] private List<TargetData> _targets;

    private RewardTextUpdater _textUpdater;

    public void SetUp(RewardTextUpdater textUpdater)
    {
        _textUpdater = textUpdater;
    }

    public void RefreshAllViews()
    {
        if (_textUpdater == null) return;

        foreach (var data in _targets)
        {
            if (data.TargetText == null || data.Type == null) continue;

            int currentValue = data.Type.GetCurrentValue();
            _textUpdater.UpdateText(data.TargetText, currentValue);
        }
    }

    // ★追加: Category(Enum)に対応するRewardType(SO)を探して返す
    public RewardType GetRewardTypeAsset(RewardCategory category)
    {
        foreach (var data in _targets)
        {
            if (data.Type != null && data.Type.Category == category)
            {
                return data.Type;
            }
        }
        
        Debug.LogWarning($"[RewardMoveTarget] RewardType not found for category: {category}");
        return null;
    }

    public RectTransform GetTarget(RewardType type)
    {
        foreach (var data in _targets)
        {
            if (data.Type == type) return data.TargetTransform;
        }
        return null;
    }

    public TextMeshProUGUI GetText(RewardType type)
    {
        foreach (var data in _targets)
        {
            if (data.Type == type) return data.TargetText;
        }
        return null;
    }
}