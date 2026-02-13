using UnityEngine;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// 警告演出の制御クラス。Async/Awaitを使用し、AnimationCurveで動きを制御する。
/// </summary>
public class WarningAnimationView : MonoBehaviour
{
    [SerializeField] private RectTransform _panelRect;
    // [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private AnimationCurve _slideCurve;
    
    private CancellationTokenSource _cts;

    public async Task PlayWarningAsync()
    {
        // 既存のアニメーションがあればキャンセル
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        try
        {
            gameObject.SetActive(true);
            // _canvasGroup.alpha = 1f;

            // スライドイン
            await MoveRectAsync(new Vector2(1000, 0), Vector2.zero, 0.5f, token);
            
            // 待機
            await Task.Delay(1500, token);

            // スライドアウト
            await MoveRectAsync(Vector2.zero, new Vector2(-1000, 0), 0.5f, token);
            
            gameObject.SetActive(false);
        }
        catch (System.OperationCanceledException)
        {
            // キャンセル時は即座にリセットなどの処理
            gameObject.SetActive(false);
        }
        finally
        {
            _cts?.Dispose();
            _cts = null;
        }
    }

    private async Task MoveRectAsync(Vector2 start, Vector2 end, float duration, CancellationToken token)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            token.ThrowIfCancellationRequested();
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float value = _slideCurve.Evaluate(t); // カーブを使用した補間

            _panelRect.anchoredPosition = Vector2.LerpUnclamped(start, end, value);
            await Task.Yield();
        }
        _panelRect.anchoredPosition = end;
    }
}