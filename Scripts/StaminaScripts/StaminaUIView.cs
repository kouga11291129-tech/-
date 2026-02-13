using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class StaminaUIView : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private TextMeshProUGUI _valueText; // "30 / 35"
    [SerializeField] private Text _timerText; // "01:59"
    [SerializeField] private Text _maxvalue;

    public void UpdateView(int current, int max, double secondsNext)
    {
        if (_slider != null)
        {
            _slider.maxValue = max;
            _slider.value = current;
        }

        if (_valueText != null)
        {
            _valueText.text = $"{current}";
            _maxvalue.text = $"/{max}";
        }

        if (_timerText != null)
        {
            if (current >= max)
            {
                _timerText.text = "MAX";
            }
            else
            {
                // 残り時間をMM:SSで表示
                TimeSpan span = TimeSpan.FromSeconds(secondsNext);
                _timerText.text = $"{span.Minutes:D2}:{span.Seconds:D2}";
            }
        }
    }
}