using System;

// 1. ここに Enum を定義します
// public なので、他のスクリプトからも PanelType.Shop のように使えます
public enum PanelType
{
    None,
    Settings,          // 設定画面
    Warp,              // ワープ画面
    Shop,              // ショップ画面
    BattleStageSelect, // ステージ選択
    TollGate,          // 料金所
    GameExplain,       // ゲーム説明
    BonasStage,       // ボーナスステージ
    DailyBounas,       // デイリーボーナス
    WeeklyBounas,      // ウィークリーボーナス
    Matching,          // マッチング画面
    LevelReward,       // レベル報酬
    Profile            // プロフィール
}

// 2. イベント管理クラス
public static class UIAnimationEvent
{
    // 開くリクエスト（引数でタイプを指定）
    public static event Action<PanelType> OnOpenRequested;
    
    // 閉じるリクエスト
    public static event Action OnCloseRequested;

    // 外部から呼ぶメソッド
    public static void RequestOpenPanel(PanelType type)
    {
        // Debug.Log($"Open Request: {type}");
        OnOpenRequested?.Invoke(type);
    }

    public static void RequestClosePanel()
    {
        // Debug.Log("Close Request");
        OnCloseRequested?.Invoke();
    }
}