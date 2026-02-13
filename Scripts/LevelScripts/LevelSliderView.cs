using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelSliderView : MonoBehaviour
{
    [SerializeField] private Slider _expSlider;
    [SerializeField] private Text _levelText;

    public void UpdateView(int level, int currentExp, int nextExpThreshold)
    {
        if (_levelText != null) _levelText.text = $"Lv.{level}";
        
        if (_expSlider != null)
        {
            _expSlider.maxValue = nextExpThreshold;
            _expSlider.value = currentExp;
        }

        
    }
}