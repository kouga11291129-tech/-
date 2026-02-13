using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;

// 役割: 指定された座標へプレイヤーをかっこよく移動させる（演出担当）
public class PlayerMovementActor : MonoBehaviour
{
    [SerializeField] private PlayerJumpAnimator _animator;
    [SerializeField] private PlayerJump _jumper;

    public void Initialize(Transform playerTransform)
    {
        _animator.Initialize(playerTransform);
        _jumper.Initialize(playerTransform);
    }

    // 共通の移動メソッド
    public async UniTask PlayMoveForJumpAnimation(Vector3 targetPos, CancellationToken token)
    {
        try
        {
            await _animator.MenuPlayerChangeScaleY(false, token);
            _jumper.MenuPlayerJump(targetPos, token).Forget();
            await _animator.MenuPlayerChangeScaleY(false, token);
            _animator.MenuPlayerChangeScaleY(true, token).Forget();

        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { Debug.LogException(ex); }
        finally { }
    }

    public async UniTask PlayMoveForWarpAnimation(Vector3 targetPos, CancellationToken token)
    {
        try
        {
            await _animator.MenuPlayerChangeScaleY(false, token);
            _jumper.PlayerMoveForWarp(targetPos);
            await _animator.MenuPlayerChangeScaleY(false, token);
            _animator.MenuPlayerChangeScaleY(true, token).Forget();
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { Debug.LogException(ex); }
        finally { }
    }
    
}