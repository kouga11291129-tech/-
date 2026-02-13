using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

[Serializable]
public class UIPanelSetting
{
    public PanelType Type;
    public RectTransform TargetImage;       // 動かすImage
    public RectTransform StartButton;       // 飛び出し元のボタン
    public Vector2 FinalAnchoredPosition;   // 最終位置
}

// 役割: データ保持と、Transformへの反映のみ行う（イベント登録などのロジックは持たない）
public class UIAnimationView : MonoBehaviour
{
    [Tooltip("パネル設定リスト")]
    [SerializeField] private List<UIPanelSetting> panelSettings;

    // 初期化：全パネルを隠すのみ
    public void Initialize()
    {
        foreach (var setting in panelSettings)
        {
            if (setting.TargetImage != null)
                setting.TargetImage.gameObject.SetActive(false);
        }
    }

    // Flowが設定リストを参照できるように公開
    public List<UIPanelSetting> GetAllSettings()
    {
        return panelSettings;
    }

    // 特定の設定を取得する
    public UIPanelSetting GetSetting(PanelType type)
    {
        return panelSettings.FirstOrDefault(x => x.Type == type);
    }

    // パネルの表示/非表示切り替え
    public void SetActive(RectTransform target, bool isActive)
    {
        if (target != null) target.gameObject.SetActive(isActive);
    }

    // 座標とスケールを適用する
    public void UpdateTransform(RectTransform target, Vector2 anchoredPos, Vector3 scale)
    {
        if (target != null)
        {
            target.anchoredPosition = anchoredPos;
            target.localScale = scale;
        }
    }
}