using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;


public class LevelRewardItemView : MonoBehaviour
{
    [Header("UI Components (Auto Wired by Name)")]
    // 名前で検索するため、Hierarchy上のオブジェクト名をこれに合わせてください
    [SerializeField] private Text _levelText;   // Name: "LevelText"
    [SerializeField] private Image _rewardIcon;            // Name: "Icon"
    [SerializeField] private TextMeshProUGUI _amountText;  // Name: "AmountText"
    [SerializeField] private GameObject _checkMark;        // Name: "CheckMark"
    [SerializeField] private Button _button;               // このオブジェクト自身

    public int Level { get; private set; }
    private Action<LevelRewardItemView> _onClickCallback;

    /// <summary>
    /// エディタでスクリプトを貼り付けた時やリセット時に自動実行
    /// </summary>
    private void Reset()
    {
        AutoSetupUI();
    }

    /// <summary>
    /// 実行時にもリンク切れがあれば自動取得を試みる（任意）
    /// </summary>
    private void Awake()
    {
        if (_levelText == null || _rewardIcon == null || _amountText == null || _checkMark == null || _button == null)
        {
            AutoSetupUI();
        }
    }

    [ContextMenu("Auto Setup UI")]
    private void AutoSetupUI()
    {
        // 自分自身にあるボタンを取得
        if (_button == null) _button = GetComponent<Button>();

        // 下層オブジェクトを名前で再帰的に検索して取得
        _levelText = FindChildComponent<Text>("LevelText");
        _rewardIcon = FindChildComponent<Image>("Image");
        _amountText = FindChildComponent<TextMeshProUGUI>("Text (TMP)");

        // CheckMarkはGameObjectとして取得
        Transform checkTr = FindChildByName(transform, "Check");
        if (checkTr != null) _checkMark = checkTr.gameObject;
        
#if UNITY_EDITOR
        // エディタ上で設定完了を通知（必要に応じて）
        // UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    
    private T FindChildComponent<T>(string targetName) where T : Component
    {
        Transform found = FindChildByName(transform, targetName);
        if (found != null)
        {
            return found.GetComponent<T>();
        }
        return null;
    }

    private Transform FindChildByName(Transform parent, string targetName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == targetName) return child;
            
            // さらに深く探す
            Transform result = FindChildByName(child, targetName);
            if (result != null) return result;
        }
        return null;
    }


    public void Setup(int level, LevelRewardData data, bool isUnlocked, bool isClaimed, Action<LevelRewardItemView> onClick)
    {
        Level = level;
        _onClickCallback = onClick;

        // レベル表示
        if (_levelText != null) _levelText.text = $"Lv.{level}";

        // 報酬画像の決定
        Sprite displaySprite = null;
        if (data != null)
        {
            if (data.OverrideImage != null) displaySprite = data.OverrideImage;
            else if (data.RewardTypeSO != null) displaySprite = data.RewardTypeSO.Icon;
        }

        if (_rewardIcon != null) _rewardIcon.sprite = displaySprite;

        // テキスト表示
        if (_amountText != null && data != null)
        {
            if (!string.IsNullOrEmpty(data.Description))
            {
                _amountText.text = data.Description;
            }
            else
            {
                _amountText.text = $"x{data.Quantity}";
            }
        }

        // チェックマークとボタン状態
        if (_checkMark != null) _checkMark.SetActive(isClaimed);

        if (_button != null)
        {
            bool canClaim = isUnlocked && !isClaimed;
            _button.interactable = canClaim;
            
            _button.onClick.RemoveAllListeners();
            if (canClaim)
            {
                _button.onClick.AddListener(() => _onClickCallback?.Invoke(this));
            }
        }
    }

    public Vector3 GetIconPosition()
    {
        return _rewardIcon != null ? _rewardIcon.transform.position : transform.position;
    }
}