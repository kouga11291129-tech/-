using UnityEngine;

public class ShareManager : MonoBehaviour
{
    // Inspectorで設定するための共有テキストとURL
    [Header("共有設定")]
    public string defaultShareText = "今、最高のゲームをプレイ中！みんなもやってみてね！";
    public string XShareText = "今、最高のゲームをプレイ中！みんなもやってみてね！";

    public string gameLinkUrl = "https://apps.apple.com/jp/app/%E4%BA%8C%E4%BA%BA%E3%81%A7%E5%86%92%E9%99%BA/id6749046607"; // ゲームのストアURLなどを設定

    /// <summary>
    /// LINEアプリを起動し、指定したメッセージを共有する
    /// </summary>
    public void ShareOnLine()
    {
        // 共有したいメッセージ全体を結合
        string message = defaultShareText + "\n" + gameLinkUrl;
        
        // URLスキームで渡すために、メッセージ全体をURLエンコードする
        // (日本語や特殊文字を安全に扱うために必須)
        string encodedMessage = WWW.EscapeURL(message);
        
        // LINEのメッセージ送信用のURLスキームを作成
        // line://msg/text/[エンコードされたメッセージ]
        string lineUrl = "line://msg/text/" + encodedMessage;
        
        // 作成したURLスキームを開く
        Application.OpenURL(lineUrl);

        Debug.Log("LINE共有URL: " + lineUrl);
    }

    /// <summary>
    /// X (旧Twitter) を起動し、指定したメッセージを共有する
    /// </summary>
    public void ShareOnX()
    {
        // 共有したいメッセージ全体を結合
        string message = XShareText + "\n" + gameLinkUrl;

        // URLエンコード
        string encodedMessage = WWW.EscapeURL(message);
        
        // Xの投稿用のウェブインテントURLを作成
        // ウェブインテントは、アプリがインストールされていればアプリが起動し、なければブラウザが開くため、最も一般的な方法です。
        // https://twitter.com/intent/tweet?text=[エンコードされたメッセージ]
        string xUrl = "https://twitter.com/intent/tweet?text=" + encodedMessage;
        
        // 作成したURLスキームを開く
        Application.OpenURL(xUrl);

        Debug.Log("X (Twitter) 共有URL: " + xUrl);
    }

    // 必要に応じて、引数でメッセージを受け取る関数も用意できます

    public void ShareOnLine(string customMessage)
    {
        string message = customMessage + "\n" + gameLinkUrl;
        string encodedMessage = WWW.EscapeURL(message);
        string lineUrl = "line://msg/text/" + encodedMessage;
        
        Application.OpenURL(lineUrl);
    }
    
    public void ShareOnX(string customMessage)
    {
        string message = customMessage + "\n" + gameLinkUrl;
        string encodedMessage = WWW.EscapeURL(message);
        string xUrl = "https://twitter.com/intent/tweet?text=" + encodedMessage;
        
        Application.OpenURL(xUrl);
    }
}