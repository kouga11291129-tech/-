using UnityEngine;

public class iOSPushTest : MonoBehaviour
{
    private int[] notificationIds = new int[3];//int型の配列を作成　配列の数3　通知ID用

    private void Start()
    {
        //通知IDの設定　今回は3つ分を作成        
        notificationIds[0] = (int)MyNotificationType.TestPush1;
        notificationIds[1] = (int)MyNotificationType.TestPush2;
        notificationIds[2] = (int)MyNotificationType.TestPush3;






        //通知の削除
        iOSLocalPushNotification.LocalPushClear(notificationIds);

        //通知内容を作成して追加(iOS)
        iOSLocalPushNotification.AddNotification("プッシュ通知1", "45秒後の通知です", 1, 45, notificationIds[0]);
        iOSLocalPushNotification.AddNotification("プッシュ通知2", "60秒後の通知です", 2, 60, notificationIds[1]);
        iOSLocalPushNotification.AddNotification("プッシュ通知3", "75秒後の通知です", 3, 75, notificationIds[2]);//通知IDがプッシュ通知4と同じなのでプッシュ通知4に内容が上書きされる
        iOSLocalPushNotification.AddNotification("プッシュ通知4", "90秒後の通知です", 4, 90, notificationIds[2]);
    }

}
