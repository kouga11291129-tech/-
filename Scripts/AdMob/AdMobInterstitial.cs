using UnityEngine;
using GoogleMobileAds.Api;
using UnityEngine.SceneManagement;


public class AdMobInterstitial : MonoBehaviour
{
    private InterstitialAd interstitialAd;
    private string adUnitId;
    

    private void Start()
    {
#if UNITY_ANDROID
        adUnitId = "ca-app-pub-3940256099942544/1033173712";      
#elif UNITY_IPHONE
        adUnitId = "ca-app-pub-1669225714178174/9137303545";
#else
        adUnitId = "unexpected_platform";
#endif

        // SceneTransformオブジェクトがシーンに存在することを確認してください

        
        if (PlayerPrefs.GetInt("NotAds", 0) == 1) return;

        // 最初の広告を1度だけ読み込む
        LoadAd();
    }

    public void LoadAd()
    {
        if (PlayerPrefs.GetInt("NotAds", 0) == 1) return;
        
        // 既に次の広告が準備されている、または読み込み中の場合は何もしない
        if (interstitialAd != null)
        {
            Debug.Log("Ad is already loaded or loading.");
            return;
        }

        Debug.Log("Interstitial ad load start");

        // このように修正してください
        AdRequest request = new AdRequest();

        InterstitialAd.Load(adUnitId, request, OnInterstitialAdLoaded);
    }

    public void ShowAdMobInterstitial()
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {

            interstitialAd.Show();
        }
        else
        {
            Debug.Log("Interstitial ad not ready");

            SceneChange();
            LoadAd();
        }
    }

    private void OnInterstitialAdLoaded(InterstitialAd ad, LoadAdError error)
    {
        if (error != null || ad == null)
        {
            Debug.LogError("Failed to load interstitial ad: " + error);
            return;
        }

        Debug.Log("Interstitial ad loaded");
        interstitialAd = ad;
        RegisterEventHandlers(interstitialAd);
    }

    private void RegisterEventHandlers(InterstitialAd ad)
    {
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Interstitial ad full screen content opened.");
        };

        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial ad full screen content closed.");

            // 広告を閉じたら、使い捨てなので破棄する
            interstitialAd.Destroy();
            interstitialAd = null;
            // 注意：ここでは自動的に再読み込みしません

            SceneChange();
        };

        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Interstitial ad failed to open full screen content with error : " + error);

            // 広告を破棄
            if (interstitialAd != null)
            {
                interstitialAd.Destroy();
                interstitialAd = null;
            }
            // 注意：ここでは自動的に再読み込みしません

            SceneChange();
        };
    }
    
    void SceneChange()
    {
        bool IsBounasScene = SceneManager.GetActiveScene().name == "BounasScene";
        SceneTransition.Instance.ShowScene(IsBounasScene ? "BounasStage" : "MenuScene");
    }
}