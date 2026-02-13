using UnityEngine;
using Cysharp.Threading.Tasks; // UniTask
using System.Threading;

public class TitleNameAnimation : MonoBehaviour
{
    [SerializeField] private RectTransform titleNameUITransform;
    [Header("Bounce Settings")]
    [SerializeField] private Vector2 startPos = new Vector2(0f, 800f);
    [SerializeField] private Vector2 bounceBasePos = new Vector2(0f, 200f);

    // async UniTask に変更。これで呼び出し元は await できる。
    public async UniTask PlayBounceAnimationAsync(CancellationToken token)
    {
        titleNameUITransform.gameObject.SetActive(true);

        // 初期位置
        titleNameUITransform.anchoredPosition = startPos;
        
        // 0.2秒待機
        await UniTask.Delay(200, cancellationToken: token);

        float initialHeight = startPos.y;
        float duration = 1f;
        int bounceCount = 5;

        for (int i = 0; i < bounceCount; i++)
        {
            VibrationMng.ShortVibration();

            float nextHeight = initialHeight * Mathf.Pow(0.5f, i);
            float nextDuration = duration * Mathf.Pow(0.5f, i);
            float elapsed = 0f;

            while (elapsed < nextDuration)
            {
                // 毎フレーム待機 (yield return null の代わり)
                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: token);

                float t = elapsed / nextDuration;
                float yOffset = nextHeight * 4f * t * (1f - t);
                titleNameUITransform.anchoredPosition = new Vector2(bounceBasePos.x, bounceBasePos.y + yOffset);

                elapsed += Time.deltaTime;
            }
            // 着地位置補正
            titleNameUITransform.anchoredPosition = bounceBasePos;
        }
    }
}