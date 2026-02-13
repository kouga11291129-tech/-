using System.Collections.Generic;
using UnityEngine;
using System;


public class StageIndex 
{
    public int CurrentStageIndex { get; private set; }


    public StageIndex(int InitializeStageIndex)
    {
        CurrentStageIndex = InitializeStageIndex;
    }


    public void SetNextStageIndex(int moveToStageDirection)
    {
        if (moveToStageDirection == 0) return;
        CurrentStageIndex += moveToStageDirection;
    }
    
}

