using UnityEngine;
#if UNITY_IOS
using UnityEngine.iOS; 
#endif

// 外部アプリ連携やURLオープンのロジック担当
public class OpenOtherApp
{
    private const string OtherGameURL = "https://apps.apple.com/jp/app/%E7%84%A1%E9%99%90%E3%82%B7%E3%83%A3%E3%83%88%E3%83%AB%E3%83%A9%E3%83%B3-%E8%84%B1%E5%87%BA%E3%82%A2%E3%82%AF%E3%82%B7%E3%83%A7%E3%83%B3%E3%82%B2%E3%83%BC%E3%83%A0/id6747099838";
    private const string XURL = "https://x.com/oootoko1129";
    private const string DefaultShareText = "今、二人で冒険をプレイしているんだけど一緒にやろう!!";
    private const string XShareText = "今、二人で冒険をプレイ中なんだけど一緒にやらない！?";
    private const string ThisGameLinkUrl = "https://apps.apple.com/jp/app/%E4%BA%8C%E4%BA%BA%E3%81%A7%E5%86%92%E9%99%BA/id6749046607";

    public void OpenOtherGameUrl()
    {
        Application.OpenURL(OtherGameURL);
    }

    public void OpenXProfileUrl()
    {
        Application.OpenURL(XURL);
    }

    public void RequestStoreReview()
    {
#if UNITY_IOS
        Device.RequestStoreReview();
#elif UNITY_ANDROID
        Application.OpenURL(ThisGameLinkUrl); 
#else
        Debug.LogWarning("Review prompt not supported on this platform.");
#endif
    }

    public void ShareOnLine()
    {
        string message = $"{DefaultShareText}\n{ThisGameLinkUrl}";
        string encodedMessage = UnityEngine.Networking.UnityWebRequest.EscapeURL(message);
        string lineUrl = $"line://msg/text/{encodedMessage}";
        Application.OpenURL(lineUrl);
    }

    public void ShareOnX()
    {
        string message = $"{XShareText}\n{ThisGameLinkUrl}";
        string encodedMessage = UnityEngine.Networking.UnityWebRequest.EscapeURL(message);
        string xUrl = $"https://twitter.com/intent/tweet?text={encodedMessage}";
        Application.OpenURL(xUrl);
    }
}