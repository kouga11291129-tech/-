using UnityEngine;
using TMPro;

public class RewardTextUpdater : MonoBehaviour
{
    public void UpdateText(TextMeshProUGUI textComponent, int newValue)
    {
        if (textComponent == null) return;
        textComponent.text = "×" + newValue.ToString();
    }
}