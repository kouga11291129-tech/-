using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerNameInput : MonoBehaviour
{
    [SerializeField] private GameObject inputPanel;
    [SerializeField] private InputField nameInputField;
    [SerializeField] private Button submitButton;

    public event Action<string> OnNameSubmitted;

    void Start()
    {
        submitButton.onClick.AddListener(OnSubmitClicked);
        inputPanel.SetActive(false);
    }

    public void Show() => inputPanel.SetActive(true);
    public void Hide() => inputPanel.SetActive(false);

    private void OnSubmitClicked()
    {
        string inputName = nameInputField.text;
        SoundSEManager.Instance.PlayRandomButtonSE();

        if (string.IsNullOrWhiteSpace(inputName))
        {
            Debug.Log("名前が入力されていません。");
            return;
        }

        OnNameSubmitted?.Invoke(inputName);
    }
}