using UnityEngine;
using System.Collections.Generic;

public class LevelRewardListUI : MonoBehaviour
{
    [SerializeField] private Transform _contentParent;
    private List<LevelRewardItemView> _items = new List<LevelRewardItemView>();

    // 起動時にボタンを収集（または生成）
    public void Initialize()
    {
        _items.Clear();
        foreach (Transform child in _contentParent)
        {
            var view = child.GetComponent<LevelRewardItemView>();
            if (view != null) _items.Add(view);
        }
    }

    public List<LevelRewardItemView> GetItems() => _items;
}