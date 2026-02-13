using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Buttonを使用するために追加
using TMPro;
using Photon.Realtime;

public class TitleManager : MonoBehaviour
{

    [Header("Title UISettings")]
    
    [SerializeField]private RectTransform TitleNameUITransform;
    [SerializeField]private Button GameStartButton;

    [Header("TitleName UI Bounce Settings")]
    [SerializeField]private Vector2 StartTitleNameUIPos = new Vector2(0f, 800f);
    [SerializeField]private Vector2 TitleNameUIBounsPoint = new Vector2(0f, 200f);
    // ▼▼▼ ここから追加 ▼▼▼
    [Header("Name Input UI")]
    [SerializeField] private GameObject PlayerNameInputPanel;
    private string OpenGameForFirstTime = "OpenGameForFirstTime";
    
    void Start()
    {
        // UIの初期状態を設定
        SoundBGMManager.Instance.PlayTitleBGM();
        StartCoroutine(BardSESoundRoop());
        GameStartButton.gameObject.SetActive(false);
        PlayerNameInputPanel.SetActive(false);
        StartCoroutine(TitleNameUIBouns());
        GameStartButton.onClick.AddListener(StartGame);
        bool OpenGameForFirstTimeFlg = PlayerPrefs.GetInt(OpenGameForFirstTime, 0) == 0;
        if (OpenGameForFirstTimeFlg)
        {
            PlayerNameInputPanel.SetActive(true);
            Button PlayerNameSubmitButton = PlayerNameInputPanel.GetComponentInChildren<Button>();
            PlayerNameSubmitButton.onClick.AddListener(SubmitPlayerName);
        }
    }

    IEnumerator BardSESoundRoop()
    {
        while(true)
        {
            SoundSEManager.Instance.PlayBardSound();
            yield return new WaitForSeconds(3f);
        }
        
    }
    public void SubmitPlayerName()
    {
        InputField PlayerNameInputField = PlayerNameInputPanel.GetComponentInChildren<InputField>();
        string playerName = PlayerNameInputField.text;
        SoundSEManager.Instance.PlayRandomButtonSE();
        if (string.IsNullOrWhiteSpace(playerName))
        {
            Debug.Log("名前が入力されていません。");
            return;
        }
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.SetInt(OpenGameForFirstTime, 1);
        PlayerPrefs.Save();
        Debug.Log($"ようこそ, {playerName} さん！");

        // 入力パネルを非表示にする
        PlayerNameInputPanel.SetActive(false);
        SceneTransition.Instance.ShowScene("StoryScene");
    }


    IEnumerator TitleNameUIBouns()
    {
        TitleNameUITransform.anchoredPosition = StartTitleNameUIPos;
        yield return new WaitForSeconds(0.2f);
        StartCoroutine(TitleNameUIBoundSetting());
    }

    IEnumerator TitleNameUIBoundSetting()
    {
        Vector2 basePos = TitleNameUIBounsPoint;
        float InitialTitleNameUIBounsHeight = StartTitleNameUIPos.y;
        float InitialTitleNameBounsDuration = 1f;
        int bounceCount = 5;
        for (int i = 0; i < bounceCount; i++)
        {
            VibrationMng.ShortVibration();
            float NextBounsHeight = InitialTitleNameUIBounsHeight * Mathf.Pow(0.5f, i);
            float NextBounsDuration = InitialTitleNameBounsDuration * Mathf.Pow(0.5f, i);
            float ElapsedTime = 0f;
            while (ElapsedTime < NextBounsDuration)
            {
                float t = ElapsedTime / NextBounsDuration;
                float yOffset = NextBounsHeight * 4f * t * (1f - t);
                TitleNameUITransform.anchoredPosition = new Vector2(basePos.x, basePos.y + yOffset);
                ElapsedTime += Time.deltaTime;
                yield return null;
            }
            TitleNameUITransform.anchoredPosition = basePos;
        }
        if (!PlayerNameInputPanel.activeSelf)
        {
            GameStartButton.gameObject.SetActive(true);
        }
    }
    
    void StartGame()
    {
        SoundSEManager.Instance.PlayRandomButtonSE();
        SceneTransition.Instance.ShowScene("MenuScene");
    }


}