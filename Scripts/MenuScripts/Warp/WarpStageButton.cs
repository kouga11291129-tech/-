using UnityEngine;
using UnityEngine.UI;
using System;

// 役割: ボタン1つ分の表示と入力検知。コンポーネントは自動取得する。
public class WarpStageButton : MonoBehaviour
{
    private Button _button;
    private Text _buttonText;
    private int _stageId;
    private Action<int> _onClickAction;

    private void Awake()
    {
        // Inspector設定不要：自分で取得する
        _button = GetComponent<Button>();
        _buttonText = GetComponentInChildren<Text>(); // 子にあるTextを探す
    }

    public void Setup(int stageId, bool isUnlocked, Action<int> onClick)
    {
        _stageId = stageId;
        _onClickAction = onClick;

        if (_buttonText != null)
        {
            _buttonText.text = $"Stage {_stageId}";
        }

        if (_button != null)
        {
            _button.interactable = isUnlocked;
            _button.onClick.RemoveAllListeners();
            
            if (isUnlocked)
            {
                _button.onClick.AddListener(() => _onClickAction?.Invoke(_stageId));
            }
        }
    }
}