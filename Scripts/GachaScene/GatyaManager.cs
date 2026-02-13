using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GatyaManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject GatyaTicketNumImage;
    [SerializeField] private GameObject chooseButton;
    [SerializeField] private Slider gatyaSlider;
    [SerializeField] private Button goButton;
    [SerializeField] private Text usageText;

    [Header("Result UI")]
    [SerializeField] private GameObject resultImage;
    [SerializeField] private Text continueTicketText;
    [SerializeField] private Text gatyaTicketText;
    [SerializeField] private GameObject ExitButton;

    private int amount;
    private int GetContinue = 0;
    private int GetStamina = 0;
    private int gatyaCount;

    
    

    void Start()
    {
        GatyaTicketNumImage.SetActive(true);
        chooseButton.SetActive(false);

        gatyaCount = PlayerPrefs.GetInt("GatyaCount", 0);
        if (gatyaSlider != null)
        {
            gatyaSlider.maxValue = gatyaCount;
            gatyaSlider.value = gatyaCount > 0 ? 1 : 0;
            gatyaSlider.onValueChanged.AddListener(UpdateUsageText);
        }

        UpdateUsageText(gatyaSlider.value);



        resultImage.SetActive(false);
    }

    void UpdateUsageText(float value)
    {
        amount = Mathf.RoundToInt(value);
        SoundSEManager.Instance.PlaySliderChangeSound();
        if (usageText != null)
        {
            usageText.text = $"{amount}枚使用します";
        }
    }

    public void ShowResult(int getStaminanum,int getContinuenum)
    {
        resultImage.SetActive(true);
        SoundSEManager.Instance.PlayResultShowSound();
        if (getStaminanum<2)
        {
            getStaminanum = 0;
        }
        if (getContinuenum<2)
        {
            getContinuenum = 0;
        }
        StartCoroutine(AnimateTicketCount(getStaminanum, getContinuenum));
    }

    IEnumerator AnimateTicketCount(int GetStaminaCount, int GetContinueCount)
    {

        int current = 0;
        float baseDelay = 0.1f;
        
        Debug.Log($"beforeGetContinue: {GetContinueCount}, GetStamina: {GetStaminaCount}");
        
        
        GetContinue = GetContinueCount * amount/2;
        while (current < GetContinue)
        {
            current++;
            SoundSEManager.Instance.PlayIncreasingThingSound();
            continueTicketText.text = $"x{current}";
            float delay = Mathf.Lerp(baseDelay, 0.01f, (float)current / GetContinue); // 徐々に速く
            yield return new WaitForSeconds(delay);
        }

        current = 0;
        baseDelay = 0.1f;
        
        GetStamina = GetStaminaCount * amount;
        while (current < GetStamina)
        {
            current++;
            SoundSEManager.Instance.PlayIncreasingThingSound();
            gatyaTicketText.text = $"x{current}";
            float delay = Mathf.Lerp(baseDelay, 0.005f, (float)current / GetStamina); // 徐々に速く
            yield return new WaitForSeconds(delay);
        }
        
        Debug.Log($"GetContinue: {GetContinue}, GetStamina: {GetStamina}");

            
        ExitButton.SetActive(true);
        PlayerPrefs.SetInt("GatyaCount", gatyaCount - amount);
        
        PlayerPrefs.SetInt("ContinueNum",GetContinue);
            
        
        PlayerPrefs.SetInt("StaminaNum",GetStamina);
        PlayerPrefs.Save();


        
        

    }

    public void CanPressButton()
    {
        chooseButton.SetActive(true);
        GatyaTicketNumImage.SetActive(false);
    }
}
