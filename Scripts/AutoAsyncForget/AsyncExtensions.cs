using System.Threading.Tasks;
using UnityEngine;

public static class AsyncExtensions
{
    // 非同期処理の投げっぱなし（Fire-and-forget）用
    public static void Forget(this Task task)
    {
        var _ = task.ContinueWith(t => 
        {
            if (t.IsFaulted) Debug.LogException(t.Exception);
        }, TaskContinuationOptions.OnlyOnFaulted);
    }
}