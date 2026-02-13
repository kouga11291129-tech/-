using System.Collections.Generic;

public interface IStageConditionRepository
{
    StageConditionData GetStageData(int stageId);
    int GetHighestCharangeStageid();

    // 特定のステージがアンロックされているかロードする
    void SaveStageUnlock(int stageId);
    void SaveStageClear(int stageId);
}