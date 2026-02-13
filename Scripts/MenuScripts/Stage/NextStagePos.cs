using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;


public class NextStagePos: MonoBehaviour
{
    public Vector3 _currentPlayerPosition { get; private set; }

    
    public readonly float MoveVerticalDistance = 4.1f;
    public readonly float MoveHorizontalDistance = 4.5f;

    [Header("Stage Settings")]
    [SerializeField ] private readonly List<bool> verticalFlags = new List<bool> {
        false, false, true, true, false,
        false, false, false, true, true, true, false, false, false, false,
        true, true, true, false, false, false, false, false, true, false,
        false, true, false, false, false
    };
    
    public Vector3 ReturnNextStagePos(int CurrentStageid, int direction)
    {
        var NextPlayerPosition = Vector3.zero;
        
        // 3. 移動後の位置を計算
        int sign = (direction >= 0) ? 1 : -1;
        for (int i = 0; i < math.abs(direction); i++)
        {
            int NextStageid = CurrentStageid + i*sign;
            Vector3 jumpDirection = direction >= 1
                ? NextMoveDirection(NextStageid, true)
                : NextMoveDirection(NextStageid, false);
            float distance = GetVerticalFlag(NextStageid) ? MoveVerticalDistance : MoveHorizontalDistance;
            NextPlayerPosition += jumpDirection * distance;
        }
        return NextPlayerPosition;
    }
    private bool GetVerticalFlag(int stageIndex)
    {
        if (stageIndex >= 0 && stageIndex < verticalFlags.Count)
        {
            return verticalFlags[stageIndex];
        }
        return false;
    }
    private Vector3 NextMoveDirection(int stageIndex, bool isRight)
    {
        bool goVertical = GetVerticalFlag(stageIndex);
        if (isRight) return goVertical ? Vector3.up : Vector3.right;
        return goVertical ? Vector3.down : Vector3.left;
    }
}



