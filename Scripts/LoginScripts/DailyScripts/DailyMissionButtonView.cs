using UnityEngine;
using UnityEngine.UI;
using System;

public class DailyMissionButtonView : MonoBehaviour
{
    // InspectorでどのTypeのボタンかを指定する
    [SerializeField] private DailyMissionType _type; 
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _checkMark;

    public DailyMissionType Type => _type;
    
    // クリック時に自分のTypeを通知するイベント
    public event Action<DailyMissionType> OnMissionClicked;

    private void Start()
    {
        if (_button != null)
        {
            _button.onClick.AddListener(() => OnMissionClicked?.Invoke(_type));
        }
    }

    public void RefreshState(bool isConditionMet, bool isClaimed)
    {
        if (_button != null)
        {
            // 条件達成済み かつ 未受け取り の場合のみ押せる
            _button.interactable = isConditionMet && !isClaimed;
        }

        if (_checkMark != null)
        {
            _checkMark.SetActive(isClaimed);
        }
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }
}