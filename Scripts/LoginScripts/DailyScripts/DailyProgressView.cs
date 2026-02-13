using UnityEngine;
using UnityEngine.UI;
using System;

public class DailyProgressView : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private Button _rewardButton;

    public event Action OnRewardClicked;

    // ★修正箇所: _slider.handleRect が null の場合も考慮する
    public Transform SliderHandleTransform
    {
        get
        {
            if (_slider != null && _slider.handleRect != null)
            {
                return _slider.handleRect;
            }
            // スライダーやハンドルがない場合は、このView自体の場所を返す（エラー回避）
            return transform;
        }
    }

    private void Start()
    {
        if (_rewardButton != null)
        {
            _rewardButton.onClick.AddListener(() => OnRewardClicked?.Invoke());
        }
    }

    public void UpdateProgress(float progress01, bool isComplete)
    {
        if (_slider != null)
        {
            _slider.value = progress01;
        }

        if (_rewardButton != null)
        {
            _rewardButton.interactable = isComplete;
        }
    }
    public void SetRewardButton(bool flg)
    {
        _rewardButton.interactable = flg;
    }
}