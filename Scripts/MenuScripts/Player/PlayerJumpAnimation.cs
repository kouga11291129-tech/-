using System.Collections;
using UnityEngine;
using System;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEditor;


// 役割: プレイヤーの見た目に関するすべて（スケール変更、位置アニメーション、音の再生）に集中します。（SRP）


public sealed class PlayerJumpAnimator : MonoBehaviour
{
    
    public static float MenuPlayerScaleY_Shrink = 0.85f;
    public static float MenuPlayerScaleY_Expand = 1.15f;
    public static float MenuPlayerOriginalScale = 1f;
    private Transform MenuPlayer;
    private bool Shrink = true;

    public void Initialize(Transform target)
    {
        MenuPlayer = target;
    }
    
    public async UniTask MenuPlayerChangeScaleY(bool Jumped,CancellationToken token)
    {
        float targetScaleY = Shrink ? MenuPlayerScaleY_Shrink : MenuPlayerScaleY_Expand;
        float MenuPlayerScaleFrom = MenuPlayer.localScale.y;
        float MenuPlayerScaleTo = targetScaleY;
        if (Jumped){MenuPlayerScaleTo = MenuPlayerOriginalScale;}
        float duration = 0.2f;

        float MenuPlayerJumpMotionDuration = 0f;
        while (MenuPlayerJumpMotionDuration < duration)
        {
            float JumpMotionElapsedTime = MenuPlayerJumpMotionDuration / duration;
            float MenuPlayerYScale = Mathf.Lerp(MenuPlayerScaleFrom, MenuPlayerScaleTo, JumpMotionElapsedTime);
            Vector3 MenuPlayerCurrentScale = MenuPlayer.localScale;
            MenuPlayerCurrentScale.y = MenuPlayerYScale;
            MenuPlayer.localScale = MenuPlayerCurrentScale;
            MenuPlayerJumpMotionDuration += Time.deltaTime;
            await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: token);
        }
        Vector3 MenuPlayerFinalScale = MenuPlayer.localScale;
        MenuPlayerFinalScale.y = MenuPlayerScaleTo;
        MenuPlayer.localScale = MenuPlayerFinalScale;
        Shrink = !Shrink;

    }
}