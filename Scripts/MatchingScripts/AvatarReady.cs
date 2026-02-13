using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime; // Player と Hashtable を使うために追加
using Hashtable = ExitGames.Client.Photon.Hashtable; // Hashtableの参照を明確化

public class AvatarReady : MonoBehaviourPunCallbacks // MonoBehaviourPunからMonoBehaviourPunCallbacksに変更
{
    [Header("UI References")]
    [SerializeField] private TMP_Text readyText;
    [SerializeField] private Text nameText; // 名前表示用のTextを追加
    [SerializeField] private Text levelText; // レベル表示用のTextを追加

    // カスタムプロパティを識別するためのキー (MatchingSceneと合わせる)
    private const string LEVEL_KEY = "Level";

    private void Start()
    {
        // 自身のPhotonViewのオーナー情報を使って、初期表示を更新
        if (photonView.Owner != null)
        {
            UpdateDisplay(photonView.Owner);
        }
    }

    /// <summary>
    /// プレイヤー情報を使ってUI全体を更新するヘルパーメソッド
    /// </summary>
    private void UpdateDisplay(Player player)
    {
        // ニックネームを表示
        if (nameText != null)
        {
            nameText.text = player.NickName;
        }

        // カスタムプロパティからレベル情報を取得して表示
        if (levelText != null)
        {
            if (player.CustomProperties.TryGetValue(LEVEL_KEY, out object levelValue))
            {
                levelText.text = "Lv." + levelValue.ToString();
            }
            else
            {
                levelText.text = "Lv.0"; // 取得できなかった場合のデフォルト表示
            }
        }
    }

    /// <summary>
    /// 準備状態のテキストを更新するRPC
    /// </summary>
    [PunRPC]
    public void UpdateReadyTextRPC(bool isReady)
    {
        if (readyText != null)
        {
            if (isReady)
            {
                readyText.text = "Go!!";
                readyText.color = Color.yellow;
            }
            else
            {
                readyText.text = "Ready?";
                readyText.color = Color.white;
            }
        }
    }
    
    /// <summary>
    /// プレイヤーのプロパティが更新されたときに呼ばれるコールバック
    /// </summary>
    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        // このアバターの持ち主のプロパティが変更された場合
        if (targetPlayer != null && targetPlayer == photonView.Owner)
        {
            // レベルなどが更新される可能性を考慮して、表示を更新する
            UpdateDisplay(targetPlayer);
        }
    }
}