using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;


public class BackgroundMaterialRepository : MonoBehaviour, IBackgroundMaterialRepository
{
    [Header("Default Settings")]
    [SerializeField] private Material _defaultMaterial;
    [SerializeField] private Color _defaultTint = Color.gray;

    [Header("Stage Mappings")]
    [SerializeField] private List<StageMaterialMapping> _materialMappings;
    public async UniTask<BackgroundMaterialData> GetMaterialData(int stageId, CancellationToken token)
    {
        // サーバー通信やアセットの非同期ロードを想定した擬似的な待機時間
        // 実際にはここで Addressables.LoadAssetAsync や WebRequest を行う
        await UniTask.Delay(TimeSpan.FromMilliseconds(100), cancellationToken: token);

        // LINQを使用して該当データを検索
        var match = _materialMappings.FirstOrDefault(mapping => mapping.IsMatch(stageId));

        if (match != null)
        {
            return new BackgroundMaterialData(match.TargetMaterial, match.FinalMaterialColor);
        }

        return new BackgroundMaterialData(_defaultMaterial, _defaultTint);
    }
}

[Serializable]
public class StageMaterialMapping
{
    public string Label;
    
    [Header("対象となるステージ番号リスト")]
    public List<int> ChangeStageIndices = new List<int>();

    [Header("適用するマテリアル")]
    public Material TargetMaterial;

    public Color FinalMaterialColor = Color.gray;

    public bool IsMatch(int stageId)
    {
        return ChangeStageIndices.Contains(stageId);
    }
}



