using UnityEngine;
using UnityEngine.UI;
using System;
using Cysharp.Threading.Tasks;
using System.Threading;

public class TollGateUI : MonoBehaviour
{
    [SerializeField] private GameObject explainRoot;
    [SerializeField] private Button showExplainButton;
    [SerializeField] private Text explainText;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;
    [SerializeField] private Button stageMatchingButton;
    [SerializeField] private PayAfterTypewriter messageView;

    public event Action OnYesClicked;
    public event Action OnNoClicked;
    public event Action OnShowExplainClicked;

    public void Initialize(Action onTypeSound)
    {
        yesButton.onClick.RemoveAllListeners();
        noButton.onClick.RemoveAllListeners();
        showExplainButton.onClick.RemoveAllListeners();

        yesButton.onClick.AddListener(() => OnYesClicked?.Invoke());
        noButton.onClick.AddListener(() => OnNoClicked?.Invoke());
        showExplainButton.onClick.AddListener(() => OnShowExplainClicked?.Invoke());

        if (messageView != null)
        {
            messageView.Initialize(onTypeSound);
        }
    }
    void Awake()
    {
        DebugGameObjectSetting.Validate(this);
    }

    public void ShowPaymentDialog(int cost)
    {
        if (explainText != null) explainText.text = $"通行料として {cost}コイン を支払いますか？";
        SetPanelActive(true);
        if (showExplainButton != null) showExplainButton.gameObject.SetActive(false);
    }

    public void ClosePaymentDialog()
    {
        SetPanelActive(false);
        if (showExplainButton != null) showExplainButton.gameObject.SetActive(true);
    }

    public void SetInteractable(bool canPay)
    {
        if (yesButton != null) yesButton.interactable = canPay;
        if (stageMatchingButton != null) stageMatchingButton.interactable = canPay;
    }

    public async UniTask ShowMessage(string text, CancellationToken token)
    {
        if (messageView != null)
        {
            await messageView.ShowMessage(text, token);
            await UniTask.Delay(1000, cancellationToken: token);
            messageView.Hide();
        }
    }

    private void SetPanelActive(bool isActive)
    {
        if (explainRoot != null) explainRoot.SetActive(isActive);
    }
}