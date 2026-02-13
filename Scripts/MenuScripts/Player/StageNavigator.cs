using UnityEngine;

// 役割: ステージIDに基づいた「座標」や「コスト」などのデータを提供する
public class StageNavigator : MonoBehaviour
{
    [SerializeField] private NextStagePos _posCalculator;
    [SerializeField] private UnlockCostCalculator _costCalculator;
    [SerializeField] private StageConditionRepository _repo;

    public (Vector3 pos, int direction, int cost) GetStageDataByButton(int currentId, int direction)
    {
        int nextId = currentId + direction;
        Vector3 pos = _posCalculator.ReturnNextStagePos(currentId, direction);
        int cost = _costCalculator.CalculateUnlockCost(nextId);
        
        return (pos, direction, cost);
    }

    // B. 絶対移動（ワープ用）
    public (Vector3 pos, int direction, int cost) GetStageDataByWarp(int currentId, int targetStageId)
    {
        int direction = targetStageId - currentId;
        Vector3 pos = _posCalculator.ReturnNextStagePos(currentId, direction); 
        int cost = _costCalculator.CalculateUnlockCost(targetStageId);
        return (pos, direction, cost);
    }

    public bool CanWarpTo(int targetId)
    {
        return targetId <= _repo.GetHighestCharangeStageid();
    }
}