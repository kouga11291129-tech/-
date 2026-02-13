using UnityEngine;
using UnityEngine.UI;

// 役割: 画面上のUIパーツへの参照を保持するだけ。ロジックは一切持たない。
public class StoryUIView : MonoBehaviour
{
    [Header("Image Objects")]
    [SerializeField] private Image himeImage;
    [SerializeField] private Image daikuImage;
    [SerializeField] private Image himeDirectionImage; // 吹き出しのしっぽ等
    [SerializeField] private Image daikuDirectionImage;
    [SerializeField] private GameObject flashPanel;

    [Header("Text Objects")]
    [SerializeField] private Text himeNameText;
    [SerializeField] private Text daikuNameText;
    
    public void HideAll()
    {
        himeImage.gameObject.SetActive(false);
        daikuImage.gameObject.SetActive(false);
        himeDirectionImage.gameObject.SetActive(false);
        daikuDirectionImage.gameObject.SetActive(false);
        himeNameText.gameObject.SetActive(false);
        daikuNameText.gameObject.SetActive(false);
        flashPanel.SetActive(false);
    }


    public void SetHimeState(bool isActive, Sprite sprite = null, string name = null)
    {
        himeImage.gameObject.SetActive(isActive);
        himeDirectionImage.gameObject.SetActive(isActive);
        himeNameText.gameObject.SetActive(isActive);
        if (sprite != null) himeImage.sprite = sprite;
        if (name != null) himeNameText.text = name;
    }

    public void SetDaikuState(bool isActive, Sprite sprite = null, string name = null)
    {
        daikuImage.gameObject.SetActive(isActive);
        daikuDirectionImage.gameObject.SetActive(isActive);
        daikuNameText.gameObject.SetActive(isActive);
        if (sprite != null) daikuImage.sprite = sprite;
        if (name != null) daikuNameText.text = name;
    }
    
    public void SetDaikuTransform(Vector2 size, Quaternion rotation)
    {
        daikuImage.rectTransform.sizeDelta = size;
        daikuImage.rectTransform.localRotation = rotation;
    }

    public void SetFlashActive(bool isActive)
    {
        flashPanel.SetActive(isActive);
    }
}