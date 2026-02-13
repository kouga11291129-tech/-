using UnityEngine;
using UnityEditor.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using Cysharp.Threading.Tasks;
using System.Threading;



public class StageUIChangeFlow : MonoBehaviour
{
    [SerializeField] private MonoBehaviour BackgroundData;
    private IBackgroundMaterialRepository _backgroundData;
    [SerializeField] private BackGroundMaterialAnimator BackGroundAnimation;
    [SerializeField] private StageNameTextAnimator stageTextAnimator;

    void Awake()
    {
        _backgroundData = BackgroundData as IBackgroundMaterialRepository;
    }


    void Start()
    {
        DebugGameObjectSetting.Validate(this);
    }
    public async UniTask ChangeStageFlow(int nextStageId,CancellationToken token)
    {
        try
        {
            await BackGroundAnimation.LerpChangeSkyColor(RenderSettings.skybox, Color.black, token);
            BackgroundMaterialData data = await _backgroundData.GetMaterialData(nextStageId, token);
            RenderSettings.skybox = data.CurrentMaterial;
            RenderSettings.skybox.SetColor("_Tint", Color.black);
            var _nextbackground = BackGroundAnimation.LerpChangeSkyColor(data.CurrentMaterial, data.FinalSkyMaterialColor,token);
            var _stageTextAnimator = stageTextAnimator.UpdateStageOfText(nextStageId, token);
            await UniTask.WhenAll(_nextbackground, _stageTextAnimator);
        }
        catch (OperationCanceledException){}
    }

}