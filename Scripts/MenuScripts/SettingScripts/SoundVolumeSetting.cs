using UnityEngine;
using UnityEngine.UI;

// UIの初期化とイベント購読のみに責任を持つ
public class SoundvolumeSetting : MonoBehaviour
{
    [SerializeField] private Slider SESlider;
    [SerializeField] private Slider BGMSlider;

    private ISaveSoundRepository _SoundData;
   

    // 必要なインターフェースのみを受け取る（ISP）
    public void Initialize(ISaveSoundRepository SoundData)
    {
        _SoundData = SoundData;
        InitializeVolumeSlider();
        if (SESlider != null)
        {
            SESlider.onValueChanged.AddListener(OnSESliderValueChanged);
        }
        if (BGMSlider != null)
        {
            BGMSlider.onValueChanged.AddListener(OnBGMSliderValueChanged);
        }
    }

    private void InitializeVolumeSlider()
    {
        InitializeSlider(SESlider, _SoundData.GetSEVolume());
        InitializeSlider(BGMSlider, _SoundData.GetBGMVolume());
    }

    private void InitializeSlider(Slider slider, float savedVolume)
    {
        if (slider != null)
        {
            slider.wholeNumbers = true;
            slider.minValue = 0f;
            slider.maxValue = 10f;
            int sliderIntValue = Mathf.RoundToInt(savedVolume * 10f);
            slider.value = sliderIntValue;
        }
    }

    public void OnBGMSliderValueChanged(float value)
    {
        float newVolume = value / 10f;
        _SoundData.SetBGMVolume(newVolume);
    }

    public void OnSESliderValueChanged(float value)
    {
        float newVolume = value / 10f;
        _SoundData.SetSEVolume(newVolume);
    }
}