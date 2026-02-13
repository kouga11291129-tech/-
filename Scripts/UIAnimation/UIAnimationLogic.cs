using UnityEngine;

// 役割: 座標計算やイージング計算を行う（状態は持たない）
public class UIAnimationLogic : MonoBehaviour
{
    // ボタンのワールド座標を、Imageの親基準のローカル座標に変換する
    public Vector2 CalculateStartLocalPosition(RectTransform targetImage, RectTransform startButton)
    {
        if (startButton == null || targetImage == null) return Vector2.zero;

        // 1. ボタンのワールド座標を取得
        Vector3 buttonWorldPos = startButton.position;

        // 2. Imageの親Transformを使ってローカル座標に変換
        // (Image自体で変換すると、Imageが動いた時に基準が狂うため親を使う)
        Vector3 localPos3D = targetImage.parent.InverseTransformPoint(buttonWorldPos);

        // 2D UIなのでzは無視してVector2で返す
        return new Vector2(localPos3D.x, localPos3D.y);
    }

    // イージング計算（飛び出す動き: EaseOutBack風）
    public float CalculateScaleCurve(float t)
    {
        // t は 0.0f ～ 1.0f
        // 1.0を超えて少し戻る動き
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }

    // 位置移動のイージング（EaseOutQuart）
    public float CalculatePositionCurve(float t)
    {
        return 1f - Mathf.Pow(1f - t, 4f);
    }

    // 閉じる時のイージング（EaseInQuad）
    public float CalculateCloseCurve(float t)
    {
        return t * t; 
    }
}