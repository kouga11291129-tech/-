using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RecoverText : MonoBehaviour
{
    // 各アイテムのテキストUIをインスペクターからアタッチしてください
    [Header("Item Text References")]
    public Text hisyouhi480Text;
    public Text hisyouhi500Text;
    public Text hisyouhi1280Text;
    
    // 購入復元完了時に表示する画像UIをインスペクターからアタッチしてください
    [Header("Restore Image")]
    public GameObject restoreCompleteImage;

    // 購入復元完了画像の表示時間
    private const float DisplayDuration = 1.0f;

    // PlayerPrefsに保存される購入キー
    private const string Purchase480Key = "480Parchase";
    private const string Purchase500Key = "500Parchase";
    private const string Purchase1280Key = "1280Parchase";

    private void Start()
    {
        // 初期状態では画像を非表示にしておく
        if (restoreCompleteImage != null)
        {
            restoreCompleteImage.SetActive(false);
        }
    }

    /// <summary>
    /// 購入復元ボタンが押されたときに呼び出されるメソッド。
    /// </summary>
    public void OnPurchaseRestoreButtonPressed()
    {
        bool restored = false;

        // 480円アイテムの復元チェック
        if (PlayerPrefs.GetInt(Purchase480Key, 0) == 1)
        {
            if (hisyouhi480Text != null)
            {
                hisyouhi480Text.text = "購入済み";
                restored = true;
            }
        }
        
        // 500円アイテムの復元チェック
        if (PlayerPrefs.GetInt(Purchase500Key, 0) == 1)
        {
            if (hisyouhi500Text != null)
            {
                hisyouhi500Text.text = "購入済み";
                restored = true;
            }
        }

        // 1280円アイテムの復元チェック
        if (PlayerPrefs.GetInt(Purchase1280Key, 0) == 1)
        {
            if (hisyouhi1280Text != null)
            {
                hisyouhi1280Text.text = "購入済み";
                restored = true;
            }
        }

        // 一つでも購入済みアイテムが見つかった場合、復元完了画像を表示
        if (restored && restoreCompleteImage != null)
        {
            StartCoroutine(ShowRestoreCompleteImage());
        }
    }

    /// <summary>
    /// 購入復元完了画像を一定時間表示するコルーチン。
    /// </summary>
    private IEnumerator ShowRestoreCompleteImage()
    {
        restoreCompleteImage.SetActive(true);
        yield return new WaitForSeconds(DisplayDuration);
        restoreCompleteImage.SetActive(false);
    }
}