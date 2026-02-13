using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;

public class DailyEffect : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject _flyPrefab;
    
    [Tooltip("親となるImageのRectTransformを指定してください")]
    [SerializeField] private RectTransform _targetParent;

    [Header("Spawn Settings")]
    [SerializeField] private int _spawnCount = 5;
    [Tooltip("開始位置をランダムに散らす範囲")]
    [SerializeField] private float _scatterRange = 50f; 
    [SerializeField] private float _pauseDuration = 0.5f;
    [SerializeField] private float _moveDuration = 0.5f;

    /// <summary>
    /// UI上の2点間を移動する演出
    /// </summary>
    /// <param name="worldStartPos">開始点(Button)のワールド座標</param>
    /// <param name="worldEndPos">終了点(Sliderハンドル)のワールド座標</param>
    public async Task PlayFlyAnimationAsync(Vector3 worldStartPos, Vector3 worldEndPos)
    {
        if (_flyPrefab == null || _targetParent == null) return;

        var tasks = new List<Task>();

        // 1. ワールド座標を「親(Image)の中心からのローカル座標」に変換
        // これにより、親がどこにあっても、子がどこにあっても正確な相対位置が取れる
        Vector3 localStartPos = _targetParent.InverseTransformPoint(worldStartPos);
        Vector3 localEndPos = _targetParent.InverseTransformPoint(worldEndPos);

        // Z軸のズレによる非表示を防ぐため0にする
        localStartPos.z = 0;
        localEndPos.z = 0;

        for (int i = 0; i < _spawnCount; i++)
        {
            // 親(Image)の下に生成
            GameObject obj = Instantiate(_flyPrefab, _targetParent);
            RectTransform rect = obj.GetComponent<RectTransform>();

            // ★最重要: アンカーとピボットを「中心」に強制リセット
            // これをしないとPrefab側の設定によって位置が大きくずれる
            if (rect != null)
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = _flyPrefab.GetComponent<RectTransform>().sizeDelta; // サイズ維持
            }

            obj.transform.localScale = Vector3.one;
            obj.transform.localRotation = Quaternion.identity;
            
            // 手前に表示
            obj.transform.SetAsLastSibling();

            // 少し位置を散らす（ランダム性を持たせたほうが自然に見えます）
            Vector3 randomOffset = new Vector3(
                UnityEngine.Random.Range(-_scatterRange, _scatterRange),
                UnityEngine.Random.Range(-_scatterRange, _scatterRange),
                0
            );
            
            // 順番に少しずつ出現を遅らせる
            float delay = _pauseDuration + (i * 0.05f); 

            tasks.Add(AnimateSingleObjectAsync(obj, localStartPos + randomOffset, localEndPos, delay));
        }

        await Task.WhenAll(tasks);
    }

    private async Task AnimateSingleObjectAsync(GameObject obj, Vector3 startLocal, Vector3 endLocal, float delay)
    {
        if (obj == null) return;

        // 初期位置へ移動
        obj.transform.localPosition = startLocal;

        try
        {
            // 出現後のタメ（一時停止）
            int delayMs = (int)(delay * 1000);
            if (delayMs > 0) await Task.Delay(delayMs);

            if (obj == null) return;

            // 移動アニメーション
            float elapsed = 0f;
            while (obj != null && elapsed < _moveDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / _moveDuration);
                
                // イージング (EaseInOutQuad)
                t = t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;

                obj.transform.localPosition = Vector3.Lerp(startLocal, endLocal, t);
                await Task.Yield();
            }
            
            if(obj != null) obj.transform.localPosition = endLocal;
        }
        finally
        {
            if (obj != null) Destroy(obj);
        }
    }
}