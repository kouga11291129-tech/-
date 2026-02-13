using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading;
using System.Threading.Tasks;
public class RewardMover : MonoBehaviour
{
    [SerializeField] private Image _iconImage;
    [SerializeField] private TextMeshProUGUI _amountText;

    public void Setup(Sprite icon, int amount)
    {
        if (_iconImage != null) _iconImage.sprite = icon;
        if (_amountText != null) _amountText.text = amount > 1 ? $"+{amount}" : "";
    }

    
    public async Task MoveAsync(Vector3 targetPos, float duration, CancellationToken token)
    {
        Vector3 startPos = transform.position;
        // 制御点をランダムに設定して放物線にする
        Vector3 controlPoint = (startPos + targetPos) * 0.5f + Vector3.up * UnityEngine.Random.Range(100f, 200f);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            token.ThrowIfCancellationRequested();

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            Vector3 m1 = Vector3.Lerp(startPos, controlPoint, t);
            Vector3 m2 = Vector3.Lerp(controlPoint, targetPos, t);
            transform.position = Vector3.Lerp(m1, m2, t);

            await Task.Yield(); 
        }

        transform.position = targetPos;
    }
}