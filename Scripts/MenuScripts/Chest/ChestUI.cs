using UnityEngine;
using UnityEngine.UI;
using System;

public class ChestUI : MonoBehaviour
{
    [Header("UI Controls")]
    [SerializeField] private Button _sharedOpenButton;

    // ボタンが押されたことをFlowに通知
    public event Action OnOpenRequest;

    private void Start()
    {
        if (_sharedOpenButton != null)
        {
            _sharedOpenButton.onClick.AddListener(() => OnOpenRequest?.Invoke());
        }
    }

    public void SetButtonState(bool isActive, bool isInteractable)
    {
        if (_sharedOpenButton != null)
        {
            _sharedOpenButton.gameObject.SetActive(isActive);
            _sharedOpenButton.interactable = isInteractable;
        }
    }

   
    public void PlayOpenAnimation(ChestStatus targetChest)
    {
        if (targetChest == null) return;
        Animator anim = targetChest.GetComponent<Animator>();
        if (anim == null) anim = targetChest.GetComponentInChildren<Animator>();

        if (anim != null)
        {
            anim.SetTrigger("Open");
        }
    }

    
    public void ShowOpenedState(ChestStatus targetChest)
    {
        if (targetChest == null) return;
        Animator anim = targetChest.GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetTrigger("End");
        }
    }
}