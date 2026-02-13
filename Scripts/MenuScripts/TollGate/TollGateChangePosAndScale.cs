using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public sealed class TollGateChangePosAndScale
{
    private readonly GameObject _tollGateObject;
    private readonly Transform _transform;
    private readonly Vector3 _originalScale;

    public TollGateChangePosAndScale(GameObject tollgate)
    {
        _tollGateObject = tollgate;
        _transform = tollgate.transform;
        _originalScale = _transform.localScale;
    }

    public async UniTask TollGateGoToHomeAfterPayment(CancellationToken token)
    {
        float minTollGateYScale = 0.85f;
        float maxTollGateYScale = 1.15f;

        await ChangeTollGateScale(minTollGateYScale, token);
        await ChangeTollGateScale(maxTollGateYScale, token);

        Vector3 startPos = _transform.position;
        Vector3 peakPos = startPos + new Vector3(0, 1f, 0);
        Vector3 endPos = new Vector3(startPos.x, -16f, startPos.z);

        await ChangeTollGatePos(startPos, peakPos, token);
        await ChangeTollGatePos(peakPos, endPos, token);

        _tollGateObject.SetActive(false);
        _transform.position = startPos;
        _transform.localScale = _originalScale;
    }

    private async UniTask ChangeTollGateScale(float scaleMultiplier, CancellationToken token)
    {
        Vector3 targetScale = _originalScale;
        targetScale.y *= scaleMultiplier;
        Vector3 startScale = _transform.localScale;

        float duration = 0.1f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            _transform.localScale = Vector3.Lerp(startScale, targetScale, elapsed / duration);
            await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: token);
        }
        _transform.localScale = targetScale;
    }

    private async UniTask ChangeTollGatePos(Vector3 start, Vector3 end, CancellationToken token)
    {
        float duration = 0.2f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            _transform.position = Vector3.Lerp(start, end, elapsed / duration);
            await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: token);
        }
        _transform.position = end;
    }
}   