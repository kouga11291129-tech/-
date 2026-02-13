using System.Collections;
using UnityEngine;

#if UNITY_IOS
using Unity.Notifications.iOS;
#endif

#if UNITY_ANDROID
using Unity.Notifications.Android;
#endif

public class RegisterForNotification : MonoBehaviour
{
	public GameObject NotificationRequestPanel;//iOSでの通知許可リクエストウインドウ事前説明パネル

	/// <summary>
	/// 通知許可リクエストウインドウを表示する前の事前説明パネルの表示
	/// </summary>
	public void ActiveNotificationRequestPanel()
	{
		//セーブに使うキーの文字列を設定
		string saveKey = "NotificationRequest";

		//セーブキーを持っていない時に処理
		if (PlayerPrefs.GetInt(saveKey,0) == 0)
		{
			//パネルを表示
			NotificationRequestPanel.SetActive(true);
            SoundSEManager.Instance.PlayNotificationSound();
            PlayerPrefs.SetInt(saveKey, 1);

			//1の値を保存(保存する値はなんでも良い)
			//セーブを実行
			PlayerPrefs.Save();
		}
	}


	/// <summary>
	/// iOS、Androidでの通知許可リクエストウインドウを表示
	/// <para>一度拒否されたら再表示されません。許可をいただくチャンスは一度きりです。</para>
	/// <para>注意！通知許可リクエストで許可される前に設定したプッシュ通知は表示されません。</para>
	/// </summary>
	public void RequestRegisterForNotification()
	{

		StartCoroutine(RequestNotificationPermission());
        NotificationRequestPanel.SetActive(false);

		

	}

	//通知許可ウインドウの表示
	private IEnumerator RequestNotificationPermission()
	{
#if UNITY_IOS
		AuthorizationOption authorizationOption = AuthorizationOption.Alert | AuthorizationOption.Badge | AuthorizationOption.Sound;
		using (var req = new AuthorizationRequest(authorizationOption, true))
		{
			while (!req.IsFinished)
			{
				yield return null;
			};

			string res = "\n RequestAuthorization:";
			res += "\n finished: " + req.IsFinished;
			res += "\n granted :  " + req.Granted;
			res += "\n error:  " + req.Error;
			res += "\n deviceToken:  " + req.DeviceToken;
			Debug.Log(res);
		}
#endif

#if UNITY_ANDROID
        PermissionRequest request = new PermissionRequest();
        while (request.Status == PermissionStatus.RequestPending)
#endif
		yield return null;
	}

}
