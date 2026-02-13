using UnityEngine;
using System;

public class StaminaModel
{
    private const int BaseMax = 30;
    private const int RecoverInterval = 120; // 2分

    public int CurrentVal { get; private set; }
    public double SecondsUntilNext { get; private set; } // 次回回復までの残り秒数

    public void Setup(int current)
    {
        CurrentVal = current;
        SecondsUntilNext = RecoverInterval;
    }

    public int GetMaxStamina(int level)
    {
        return BaseMax + level;
    }

    // 時間経過による回復計算（オフライン/シーン移動分）
    public void CalculateRecovery(TimeSpan elapsed, int level)
    {
        int max = GetMaxStamina(level);
        if (CurrentVal >= max) return;

        double totalSeconds = elapsed.TotalSeconds;
        if (totalSeconds <= 0) return;

        // 何回分回復したか
        int recoverAmount = (int)(totalSeconds / RecoverInterval);
        
        // 余り時間を次の回復カウントから引く
        double remainder = totalSeconds % RecoverInterval;
        SecondsUntilNext -= remainder;

        // もし残り時間が0を切ったらさらに回復
        if (SecondsUntilNext <= 0)
        {
            recoverAmount++;
            SecondsUntilNext += RecoverInterval;
        }

        Add(recoverAmount, max);
    }

    public void Tick(float dt, int level)
    {
        int max = GetMaxStamina(level);
        if (CurrentVal >= max)
        {
            SecondsUntilNext = RecoverInterval;
            return;
        }

        SecondsUntilNext -= dt;
        if (SecondsUntilNext <= 0)
        {
            Add(1, max);
            SecondsUntilNext += RecoverInterval;
        }
    }

    private void Add(int amount, int max)
    {
        CurrentVal = Mathf.Min(CurrentVal + amount, max);
    }

    public bool TryConsume(int amount)
    {
        if (CurrentVal >= amount)
        {
            CurrentVal -= amount;
            return true;
        }
        return false;
    }
}