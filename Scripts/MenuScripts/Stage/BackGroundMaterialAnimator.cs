using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using Cysharp.Threading.Tasks;
using System.Threading;




public sealed class BackGroundMaterialAnimator:MonoBehaviour
{
    [SerializeField] private float _totalSkyMaterialTransformDuration = 1.0f;

    public async UniTask LerpChangeSkyColor( Material NextMaterial, Color ChangeColor,CancellationToken token)
    {
        float colorChangeElapsedTime = 0f;
        Material runtimeMaterial = new Material(NextMaterial);
        Color currentColor = RenderSettings.skybox.GetColor("_Tint");
        while (colorChangeElapsedTime < _totalSkyMaterialTransformDuration)
        {
            Color ChangingColor = Color.Lerp(currentColor, ChangeColor, colorChangeElapsedTime / _totalSkyMaterialTransformDuration);
            NextMaterial.SetColor("_Tint", ChangingColor);
            colorChangeElapsedTime += Time.deltaTime;
            await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: token);
        }
        RenderSettings.skybox = runtimeMaterial;
        runtimeMaterial.SetColor("_Tint", ChangeColor);
    }
}
