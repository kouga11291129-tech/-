using UnityEngine;
using UnityEngine.UI;
using System;

public class DailyBonusStageView : MonoBehaviour
{
    [SerializeField] private Button BonasStageButton;
    [SerializeField] private Button _yesbutton;

    public event Action OnyesBonusClicked;

    public event Action OnBonusStageClicked;


    private void Start()
    {
        BonasStageButton.onClick.AddListener(() => OnBonusStageClicked?.Invoke());
        _yesbutton.onClick.AddListener(() => OnyesBonusClicked?.Invoke());
    }

    public void SetVisible(bool isVisible)
    {
        if (BonasStageButton != null)
        {
            BonasStageButton.gameObject.SetActive(isVisible);
        }
    }
}