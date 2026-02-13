using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

public sealed class PayCoinsAnimationForTollGate : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private Transform startDisplayCoinUITransform;
    [SerializeField] private Transform mainCanvas;

    [SerializeField] private float startInterval = 0.2f;
    [SerializeField] private float endInterval = 0.02f;
    [SerializeField] private int maxVisualCoins = 20;
    [SerializeField] private float moveSpeed = 2500f;

    public async UniTask AnimatePayment(int cost, CancellationToken token)
    {
        int spawnCount = Mathf.Min(cost, maxVisualCoins);
        if (spawnCount <= 0) return;

        for (int i = 0; i < spawnCount; i++)
        {
            float progress = (float)i / spawnCount;
            float currentDelay = Mathf.Lerp(startInterval, endInterval, progress);
            
            GameObject coin = Instantiate(coinPrefab, startDisplayCoinUITransform.position, Quaternion.identity, mainCanvas);
            MovePlayerCoinToTollGate(coin, token).Forget();
            
            await UniTask.Delay(System.TimeSpan.FromSeconds(currentDelay), cancellationToken: token);
        }
    }

    private async UniTask MovePlayerCoinToTollGate(GameObject coin, CancellationToken token)
    {
        if (!coin.TryGetComponent<RectTransform>(out var coinRect))
        {
            Destroy(coin);
            return;
        }

        Vector2 targetPosition = Vector2.zero;

        try
        {
            while (coin != null && Vector2.Distance(coinRect.anchoredPosition, targetPosition) > 10f)
            {
                coinRect.anchoredPosition = Vector2.MoveTowards(
                    coinRect.anchoredPosition, 
                    targetPosition, 
                    moveSpeed * Time.deltaTime
                );
                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: token);
            }
        }
        catch (System.OperationCanceledException) { }
        finally
        {
            if (coin != null) Destroy(coin);
        }
    }
}