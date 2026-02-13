using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConnectingTextMove : MonoBehaviour
{
    public Text[] texts; // Unityエディタで4つのTextオブジェクトをここにドラッグ＆ドロップ
    public float moveDistance = 50f; // 動く距離
    public float moveSpeed = 3f; // 動きの速さ
    public float delayTime = 0.2f; // 各テキストの動き始めるまでの遅延時間
    public float waitTimeBetweenWaves = 1.0f; // 波打ちが終わってから次の波打ちが始まるまでの待機時間

    void Start()
    {
        // 4つのテキストそれぞれに対して、波打つ動きを開始するコルーチンを呼び出す
        for (int i = 0; i < texts.Length; i++)
        {
            StartCoroutine(AnimateText(texts[i], i * delayTime));
        }
    }

    // コルーチンでテキストをアニメーションさせる
    IEnumerator AnimateText(Text text, float delay)
    {
        // 指定された遅延時間だけ待機する
        yield return new WaitForSeconds(delay);
        

        Vector3 originalPos = text.rectTransform.localPosition;
        float time = 0f;

        while (true)
        {
            // 波打ち1回分の時間を計算
            float waveDuration = (2 * Mathf.PI) / moveSpeed;

            // 波打ちのアニメーション
            while (time < waveDuration)
            {
                float yOffset = Mathf.Sin(time * moveSpeed) * moveDistance;
                text.rectTransform.localPosition = new Vector3(originalPos.x, originalPos.y + yOffset, originalPos.z);
                time += Time.deltaTime;
                yield return null;
            }

            // アニメーションが終了した位置で停止
            text.rectTransform.localPosition = originalPos;
            time = 0f;

            // 各テキストが波打ちを終えたら待機
            yield return new WaitForSeconds(waitTimeBetweenWaves - delay);
        }
    }
}