using UnityEngine;

public class BackgroundMaterialData
{
    public Material CurrentMaterial { get; }
    public Color FinalSkyMaterialColor { get; }

    public BackgroundMaterialData(Material material, Color color)
    {
        CurrentMaterial = material;
        FinalSkyMaterialColor = color;
    }

    // 静的プロパティとして定義することで、インスタンス化せずにデフォルト値へアクセス可能にする
    public static BackgroundMaterialData Empty => new BackgroundMaterialData(null, Color.black);
}

