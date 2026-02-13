using UnityEngine;
using System;

[Serializable]
public class LevelRewardData
{
    [Header("Behavior")]
    // Enumの代わりにScriptableObjectを直接セットする
    public RewardType RewardTypeSO;
    public string ItemID;      // 保存用ID (Coin等は空でも可)
    public int Quantity;       // 個数

    [Header("Visual Override")]
    public Sprite OverrideImage; // ボタンに表示する画像（空ならTypeのアイコン使用）
    public string Description;   // アイコン等の場合に個数の代わりに表示するテキスト
}