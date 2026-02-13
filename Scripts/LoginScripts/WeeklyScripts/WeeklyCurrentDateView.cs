using UnityEngine;
using System.Threading;
using System;
using System.Threading.Tasks;

public class WeeklyCurrentDateView : MonoBehaviour
{
    [SerializeField] private RectTransform _arrowImage;
    private CancellationTokenSource _cts;

    private void OnDestroy()
    {
        _cts?.Cancel();
    }

    // ★修正: 引数を Vector2 にし、RectTransform.anchoredPosition にセットする
    public void SetPosition(Vector2 anchoredPos)
    {
        if (_arrowImage != null)
        {
            _arrowImage.anchoredPosition = anchoredPos;
        }
    }

    public async Task PlayFocusAnimation()
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        
        await AnimateAsync(_cts.Token);
    }

    private async Task AnimateAsync(CancellationToken token)
    {
        Vector3 baseScale = Vector3.one*1.3f;
        Vector3 smallScale = Vector3.one * 0.7f;
        float duration = 0.8f;

        try
        {
            for (int i = 0; i < 3; i++)
            {
                await TweenScale(baseScale, smallScale, duration * 0.5f, token);
                await TweenScale(smallScale, baseScale, duration * 0.5f, token);
            }
            if (_arrowImage != null) _arrowImage.localScale = baseScale;
        }
        catch (OperationCanceledException)
        {
            if (_arrowImage != null) _arrowImage.localScale = baseScale;
        }
    }

    private async Task TweenScale(Vector3 from, Vector3 to, float time, CancellationToken token)
    {
        if (_arrowImage == null) return;

        float elapsed = 0f;
        while (elapsed < time)
        {
            token.ThrowIfCancellationRequested();
            elapsed += Time.deltaTime;
            _arrowImage.localScale = Vector3.Lerp(from, to, elapsed / time);
            await Task.Yield();
        }
        _arrowImage.localScale = to;
    }
}