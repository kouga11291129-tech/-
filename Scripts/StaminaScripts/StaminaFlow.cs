using UnityEngine;
using System;
using System.Threading;
using System.Threading.Tasks;

public class StaminaFlow : MonoBehaviour
{
    [Header("Modules")]
    [SerializeField] private StaminaRepository _repository;
    [SerializeField] private StaminaUIView _uiView;
    [SerializeField] private WarningAnimationView _warningView; // スタミナ不足時の演出

    private StaminaModel _model;
    private LevelData _levelDataRef; // レベル参照用
    private CancellationTokenSource _cts;

    void Awake()
    {
        DebugGameObjectSetting.Validate(this);
    }

    // LevelFlowのStartから呼ばれる
    public void Initialize(LevelData levelData)
    {
        _levelDataRef = levelData;
        _model = new StaminaModel();

        // 1. ロード
        var (current, lastUpdate) = _repository.Load();
        _model.Setup(current);

        // 2. 経過時間の計算 (現在時刻 - 最後に保存した時刻)
        // これによりオフライン中やシーン遷移中の時間を埋める
        TimeSpan elapsed = DateTime.Now - lastUpdate;
        _model.CalculateRecovery(elapsed, _levelDataRef.CurrentLevel);

        // 3. UI更新と保存
        Refresh();
        Save();

        // 4. 定期更新ループ開始
        StartUpdateLoop();
    }

    private void StartUpdateLoop()
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        UpdateLoopAsync(_cts.Token).Forget();
    }

    // 1秒ごとに更新するループ
    private async Task UpdateLoopAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            await Task.Delay(1000, token); // 1秒待機

            if (_model != null && _levelDataRef != null)
            {
                int oldVal = _model.CurrentVal;
                
                // ロジック進行
                _model.Tick(1.0f, _levelDataRef.CurrentLevel);

                // UI更新
                Refresh();

                // 値が変わっていたら保存（毎秒保存は負荷が高いので変化時のみ）
                if (oldVal != _model.CurrentVal)
                {
                    Save();
                }
            }
        }
    }

    // レベルアップ時に最大値を即更新するために呼ばれる
    public void OnLevelUp()
    {
        Refresh();
    }

    // スタミナ消費リクエスト
    public bool TryConsumeStamina(int amount)
    {
        if (_model.TryConsume(amount))
        {
            Save();
            Refresh();
            return true;
        }
        else
        {
            // 不足時はWarning演出
            if (_warningView != null) _warningView.PlayWarningAsync().Forget();
            return false;
        }
    }

    private void Refresh()
    {
        if (_model == null || _levelDataRef == null) return;
        int max = _model.GetMaxStamina(_levelDataRef.CurrentLevel);
        _uiView.UpdateView(_model.CurrentVal, max, _model.SecondsUntilNext);
    }

    private void Save()
    {
        _repository.Save(_model.CurrentVal, DateTime.Now);
    }

    private void OnDisable()
    {
        _cts?.Cancel();
        Save(); // 終了時に確実に保存
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause) Save(); // 中断時に保存
    }
}