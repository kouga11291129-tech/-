using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class MenuTutorialUI : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private RectTransform tutorialDisplayRect;
    [SerializeField] private RectTransform descriptionPanelDisplayRect;
    [SerializeField] private Button nextButton;
    
    [Header("Dependencies")]
    [SerializeField] private MenuTutorialTypeWriter typeWriter;

    [Header("Control Targets")]
    [SerializeField] private List<Button> buttonsToLock;

    public Button NextButton => nextButton;
    public MenuTutorialTypeWriter TypeWriter => typeWriter;

    public void SetVisible(bool isVisible)
    {
        gameObject.SetActive(isVisible);
        if (tutorialDisplayRect != null) tutorialDisplayRect.gameObject.SetActive(isVisible);
        if (descriptionPanelDisplayRect != null) descriptionPanelDisplayRect.gameObject.SetActive(isVisible);
        if (nextButton != null) nextButton.gameObject.SetActive(isVisible);
    }

    
    public void UpdateView(MenuTutorialWriterUI.PageData pageData)
    {
        if (tutorialDisplayRect != null)
        {
            tutorialDisplayRect.anchoredPosition = pageData.TutorialExplainImagePos;
        }

        if (descriptionPanelDisplayRect != null)
        {
            descriptionPanelDisplayRect.anchoredPosition = pageData.DescriptionPanelPosition;
        }
    }

    
    public void SetButtonsInteractable(bool interactable)
    {
        foreach (var btn in buttonsToLock)
        {
            if (btn != null)
            {
                btn.interactable = interactable;
            }
        }
    }
}