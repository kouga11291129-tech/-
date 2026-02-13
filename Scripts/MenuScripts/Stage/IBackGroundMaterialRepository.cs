using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;


public interface IBackgroundMaterialRepository
{
    UniTask<BackgroundMaterialData> GetMaterialData(int stageId, CancellationToken token);
}