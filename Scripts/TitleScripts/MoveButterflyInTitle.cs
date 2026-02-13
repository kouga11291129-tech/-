using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;

// 役割: タイトル画面の蝶々のアニメーション担当 (View)
public class MoveButterflyInTitle : MonoBehaviour
{
    [SerializeField] private List<GameObject> butterflyList;
    
    // パラメータ管理用クラス
    private class ButterflyWaveParams
    {
        public Vector3 BasePos;
        public float MoveSpeed;
        public float Amplitude;
        public bool IsMovingLeft; // 現在の進行方向
    }
    
    private Dictionary<GameObject, ButterflyWaveParams> _butterflyParams = new Dictionary<GameObject, ButterflyWaveParams>();

    // 初期化（Awakeでパラメータを決めておく）
    private void Awake()
    {
        foreach (GameObject butterfly in butterflyList)
        {
            if(butterfly == null) continue;

            _butterflyParams[butterfly] = new ButterflyWaveParams
            {
                BasePos = butterfly.transform.localPosition,
                MoveSpeed = UnityEngine.Random.Range(1.5f, 3.0f),
                Amplitude = UnityEngine.Random.Range(0.5f, 1.5f),
                IsMovingLeft = true // 最初は左へ
            };
        }
    }

    // 司令塔から呼ばれるメソッド
    public void StartButterflyMovement(CancellationToken token)
    {
        foreach (GameObject butterfly in butterflyList)
        {
            if (butterfly == null) continue;
            // それぞれの蝶を個別のタスクで動かす
            MoveSingleButterflyLoopAsync(butterfly, token).Forget();
        }
    }

    private async UniTaskVoid MoveSingleButterflyLoopAsync(GameObject butterfly, CancellationToken token)
    {
        var param = _butterflyParams[butterfly];

        try
        {
            while (!token.IsCancellationRequested)
            {
                float directionMultiplier = param.IsMovingLeft ? -1f : 1f;
                float yRotation = param.IsMovingLeft ? 180f : 0f;
                butterfly.transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

                await MoveOneWayAsync(butterfly, param, directionMultiplier, token);

                param.IsMovingLeft = !param.IsMovingLeft;
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    // 片道分の移動ロジック
    private async UniTask MoveOneWayAsync(GameObject butterfly, ButterflyWaveParams param, float directionSign, CancellationToken token)
    {
        float duration = (Mathf.PI * 2f) / param.MoveSpeed; 
        float time = 0f;

        Vector3 startPos = butterfly.transform.localPosition;

        while (time < duration)
        {
            time += Time.deltaTime;
            
            float xOffset = time * param.MoveSpeed * directionSign;
            
            float yOffset = Mathf.Sin(time * param.MoveSpeed) * param.Amplitude;

            
            butterfly.transform.localPosition = startPos + new Vector3(xOffset, yOffset, 0f);

            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }
    }
}