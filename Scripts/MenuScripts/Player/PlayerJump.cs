using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;



public class PlayerJump : MonoBehaviour
{
    [SerializeField] private float MenuPlayerJumpMaxDuration = 0.6f;
    [SerializeField] private float MenuPlayerJumpMotionTime = 0.2f;
    private readonly float MenuPlayerJumpHeight = 1.5f;
    public Vector3 WarpInitialPos = new Vector3(0, 0.5f, 0);

    private Transform MenuPlayer;
    public void Initialize(Transform target)
    {
        MenuPlayer = target;
    }


    public async UniTask MenuPlayerJump(Vector3 NextPos, CancellationToken token)
    {
        Vector3 MenuPlayerJumpStartPos = MenuPlayer.position;
        Vector3 MenuPlayerJumpTargetPos = MenuPlayerJumpStartPos + NextPos;
        float MenuPlayerJumpDurationTimer = 0f;
        while (MenuPlayerJumpDurationTimer < MenuPlayerJumpMaxDuration)
        {
            float MenuPlayerJumppingScaleTimer = MenuPlayerJumpDurationTimer / MenuPlayerJumpMaxDuration;
            Vector3 MenuPlayerMovePos = Vector3.Lerp(MenuPlayerJumpStartPos, MenuPlayerJumpTargetPos, Mathf.SmoothStep(0, 1, MenuPlayerJumppingScaleTimer));
            float MenuPlayer_YOffset = MenuPlayerJumpHeight * Mathf.Sin(Mathf.PI * MenuPlayerJumppingScaleTimer);
            MenuPlayer.position = new Vector3(MenuPlayerMovePos.x, MenuPlayerMovePos.y + MenuPlayer_YOffset, MenuPlayerMovePos.z);
            MenuPlayerJumpDurationTimer += Time.deltaTime;
            await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: token);
        }
        MenuPlayer.position = MenuPlayerJumpTargetPos;

    }
    
    public void PlayerMoveForWarp(Vector3 NextPos)
    {
        Vector3 MenuPlayerJumpStartPos = MenuPlayer.position;
        MenuPlayer.position = MenuPlayerJumpStartPos + NextPos + WarpInitialPos;
    }
}
