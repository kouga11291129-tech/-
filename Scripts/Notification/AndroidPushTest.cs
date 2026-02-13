using System.Collections;
using UnityEngine;

#if UNITY_ANDROID
using Unity.Notifications.Android;//Androidのプッシュ通知を使用する際に必要
#endif

public class AndroidPushTest : MonoBehaviour
{
    private int[] notificationIds = new int[3];//int型の配列を作成　配列の数3　通知ID用

    private void Start()
    {
        //Android通知許可ウインドウの表示
        StartCoroutine(RequestNotificationPermission());

        //通知IDの設定　今回は3つ分を作成
        notificationIds[0] = (int)MyNotificationType.TestPush1;
        notificationIds[1] = (int)MyNotificationType.TestPush2;
        notificationIds[2] = (int)MyNotificationType.TestPush3;

        //通知チャンネルIDの設定
        string channelId = "pushtest_test01_channel";
        //プッシュ通知用のチャンネルを作成・登録
        AndroidLocalPushNotification.RegisterChannel(channelId, "テスト用の通知", "テストを通知します");

        //通知の削除
        AndroidLocalPushNotification.LocalPushClear(notificationIds);

        //通知内容を作成して追加(Android)
        AndroidLocalPushNotification.AddNotification("プッシュ通知1", "45秒後の通知です", 1, 45, channelId, notificationIds[0]);
        AndroidLocalPushNotification.AddNotification("プッシュ通知2", "60秒後の通知です", 2, 60, channelId, notificationIds[1]);
        AndroidLocalPushNotification.AddNotification("プッシュ通知3", "75秒後の通知です", 3, 75, channelId, notificationIds[2]);//通知IDがプッシュ通知4と同じなのでプッシュ通知4に内容が上書きされる
        AndroidLocalPushNotification.AddNotification("プッシュ通知4", "90秒後の通知です", 4, 90, channelId, notificationIds[2]);
    }


    //Android通知許可ウインドウの表示
    private IEnumerator RequestNotificationPermission()
    {
#if UNITY_ANDROID
        PermissionRequest request = new PermissionRequest();
        while (request.Status == PermissionStatus.RequestPending)
#endif
        yield return null;
    }

}
