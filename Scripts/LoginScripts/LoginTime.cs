using UnityEngine;
using System;
using System.Threading;
using System.Threading.Tasks;

public class LoginTime : MonoBehaviour
{
    public static LoginTime Instance { get; private set; }

    // 17時リセットイベント
    public event Action OnDayReset;

    private const int ResetHour = 17;
    private CancellationTokenSource _cts;
    private int _debugDayOffset = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        _cts = new CancellationTokenSource();
        CheckTimeLoop(_cts.Token);
    }

    private void OnDestroy()
    {
        _cts?.Cancel();
    }

    public DateTime GetCurrentBusinessDate()
    {
        DateTime now = DateTime.UtcNow.AddHours(9).AddDays(_debugDayOffset);
        if (now.Hour < ResetHour)
        {
            return now.Date.AddDays(-1);
        }
        return now.Date;
    }

    private async void CheckTimeLoop(CancellationToken token)
    {
        DateTime lastDate = GetCurrentBusinessDate();
        try
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(1000, token);
                DateTime currentDate = GetCurrentBusinessDate();
                if (currentDate > lastDate)
                {
                    Debug.Log($"[LoginTime] 17:00 Reset! {lastDate} -> {currentDate}");
                    lastDate = currentDate;
                    OnDayReset?.Invoke();
                }
            }
        }
        catch (OperationCanceledException) { }
    }

    public void DebugAddDay()
    {
        _debugDayOffset++;
        Debug.Log($"[Debug] Day Advanced. Offset: {_debugDayOffset}");
    }
}