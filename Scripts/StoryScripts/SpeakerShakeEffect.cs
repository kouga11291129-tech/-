using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

// 役割: アタッチされているオブジェクトを揺らすだけ

public class SpeakerShakeEffect : MonoBehaviour
{
    [SerializeField] private float shakeDistance = 10f;
    [SerializeField] private float duration = 0.2f;

    private RectTransform _rectTransform;
    private Vector3 _originalPos;
    private bool _initialized = false;
    private CancellationTokenSource _shakeCts;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    public void Shake()
    {
        if (!_initialized)
        {
            _originalPos = _rectTransform.anchoredPosition;
            _initialized = true;
        }
        else
        {
            _rectTransform.anchoredPosition = _originalPos;
        }

        _shakeCts?.Cancel();
        _shakeCts?.Dispose();
        _shakeCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());

        ShakeAsync(_shakeCts.Token).Forget();
    }

    private async UniTaskVoid ShakeAsync(CancellationToken token)
    {
        Vector3 startPos = _originalPos;
        for (int i = 0; i < 4; i++)
        {
            Vector3 target = startPos;
            target.y += (i % 2 == 0) ? shakeDistance : 0;
            float time = 0;
            float moveTime = duration / 4f;
            Vector3 currentStart = _rectTransform.anchoredPosition;

            while (time < moveTime)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: token);
                time += Time.deltaTime;
                _rectTransform.anchoredPosition = Vector3.Lerp(currentStart, target, time / moveTime);
            }
            _rectTransform.anchoredPosition = target;
        }
        _rectTransform.anchoredPosition = startPos;
    }
}