using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;
using System;


public class MenuPlayer : MonoBehaviour
{
    public bool isGround { get; private set; } = true;

    public GameObject Player { get; private set; }

    void Awake()
    {
        Player = this.gameObject;
        isGround = true;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) 
        {
            // 非同期処理を開始（待たずにメソッドを抜ける）
            SetGroundDelayAsync().Forget();
        }
    }

    private async UniTaskVoid SetGroundDelayAsync()
    {
        // 0.3秒待つ
        // ※GetCancellationTokenOnDestroy() を渡すことで、
        // 待っている間にプレイヤーが破壊されてもエラーにならないようにする
        await UniTask.Delay(TimeSpan.FromSeconds(0.3f), cancellationToken: this.GetCancellationTokenOnDestroy());

        // 0.3秒後にtrueにする
        isGround = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = false; 
        }
    }
}
