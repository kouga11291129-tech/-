using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;





public sealed class StageNameTextAnimator :MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI CurrentStageText;
    [SerializeField] private float ChangeTextSpaceDuration = 0.3f;

    /// <summary>
    /// ステージ番号を更新し、UIアニメーションと背景変更を開始します。
    /// </summary> 
       
    public async UniTask UpdateStageOfText(int currentStageIndex,CancellationToken token)
    {
        float MinStageTextSpace = -43f;
        float MaxStageTextSpace = 0f;

        float ChangeSpacingTextElapsed = 0f;
        while (ChangeSpacingTextElapsed < ChangeTextSpaceDuration)
        {
            float t = ChangeSpacingTextElapsed / ChangeTextSpaceDuration;
            CurrentStageText.characterSpacing = Mathf.Lerp(MinStageTextSpace, MaxStageTextSpace, t);
            ChangeSpacingTextElapsed += Time.deltaTime;
            await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: token);
        }
        CurrentStageText.characterSpacing = MaxStageTextSpace;
        CurrentStageText.text = "Stage" + currentStageIndex.ToString();
    }
}

