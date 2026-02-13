using System;
using UnityEngine;
using UnityEngine.UI;

// 設定画面のUI要素を全て管理するView
public class SettingsUI : MonoBehaviour
{
    [SerializeField] private Button OpenSettingButton;

    [Header("Volume Sliders")]
    [SerializeField] private Slider seSlider;
    [SerializeField] private Slider bgmSlider;

    [Header("Link Buttons")]
    [SerializeField] private Button otherGameButton;
    [SerializeField] private Button openXProfileButton;
    [SerializeField] private Button openReviewButton;

    [Header("Sub Panel Buttons")]
    [SerializeField] private Button sharePanelButton;
    [SerializeField] private Button resetPanelButton;
    [SerializeField] private Button deletePanelButton;

    [Header("Share Panel UI")]
    [SerializeField] private GameObject sharePanelRoot;
    [SerializeField] private Button shareLineButton;
    [SerializeField] private Button shareXButton;
    [SerializeField] private Button closeShareButton;

    [Header("Reset Panel UI")]
    [SerializeField] private GameObject resetPanelRoot;

    [Header("Delete Panel UI")]
    [SerializeField] private GameObject deletePanelRoot;
    [SerializeField] private Button execDeleteButton;
    [SerializeField] private Button closeDeleteButton;

    // Events
    public event Action<float> OnSEVolumeChanged;
    public event Action<float> OnBGMVolumeChanged;
    public event Action OnOtherGameClicked;
    public event Action OnXProfileClicked;
    public event Action OnReviewClicked;
    public event Action OnShareLineClicked;
    public event Action OnShareXClicked;
    public event Action OnExecResetClicked;
    public event Action OnExecDeleteClicked;

    public void Initialize()
    {

        // Sliders
        seSlider.onValueChanged.AddListener(v => OnSEVolumeChanged?.Invoke(v));
        bgmSlider.onValueChanged.AddListener(v => OnBGMVolumeChanged?.Invoke(v));

        // Links
        otherGameButton.onClick.AddListener(() => OnOtherGameClicked?.Invoke());
        openXProfileButton.onClick.AddListener(() => OnXProfileClicked?.Invoke());
        openReviewButton.onClick.AddListener(() => OnReviewClicked?.Invoke());

        // Panel Openers
        sharePanelButton.onClick.AddListener(() => OpenPanel(sharePanelRoot));
        resetPanelButton.onClick.AddListener(() => OpenPanel(resetPanelRoot));
        deletePanelButton.onClick.AddListener(() => OpenPanel(deletePanelRoot));

        // Share Actions
        shareLineButton.onClick.AddListener(() => OnShareLineClicked?.Invoke());
        shareXButton.onClick.AddListener(() => OnShareXClicked?.Invoke());
        closeShareButton.onClick.AddListener(() => CloseAllPanels());

        // Delete Actions
        execDeleteButton.onClick.AddListener(() => 
        {
            OnExecDeleteClicked?.Invoke();
            CloseAllPanels();
        });
        closeDeleteButton.onClick.AddListener(() => CloseAllPanels());

        // Init State
        CloseAllPanels();
    }

    public void SetVolumes(float seVolume, float bgmVolume)
    {
        // スライダーの範囲設定（0~10表記にする場合）
        seSlider.wholeNumbers = true;
        seSlider.minValue = 0f;
        seSlider.maxValue = 10f;
        seSlider.value = Mathf.RoundToInt(seVolume * 10f);

        bgmSlider.wholeNumbers = true;
        bgmSlider.minValue = 0f;
        bgmSlider.maxValue = 10f;
        bgmSlider.value = Mathf.RoundToInt(bgmVolume * 10f);
    }

   

    private void OpenPanel(GameObject panel)
    {
        CloseAllPanels();
        panel.SetActive(true);
    }

    private void CloseAllPanels()
    {
        if (sharePanelRoot != null) sharePanelRoot.SetActive(false);
        if (resetPanelRoot != null) resetPanelRoot.SetActive(false);
        if (deletePanelRoot != null) deletePanelRoot.SetActive(false);
    }
}