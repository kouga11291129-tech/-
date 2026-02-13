using UnityEngine;

public sealed class UnlockCostCalculator: MonoBehaviour
{
    private const int NonUnlockCostMaxStageId = 10;
    private const int BaseCost = 50;
    private const int CostTax = 5;

    public int CalculateUnlockCost(int stageIndex)
    {
        if (stageIndex <= NonUnlockCostMaxStageId) return 0;
        return (stageIndex - NonUnlockCostMaxStageId) * CostTax + BaseCost;
    }
}