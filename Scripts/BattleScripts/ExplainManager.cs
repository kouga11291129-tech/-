using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun; // [PUN] Photon.Pun名前空間は必須
// using Photon.Realtime; // Playerなどを直接扱わない場合は不要

// [PUN] MonoBehaviourからMonoBehaviourPunCallbacksに変更
public class ExplainManager : MonoBehaviourPunCallbacks
{
    public Button explainButton;
    public RectTransform targetImage;

    private bool isOpen = false;
    private Coroutine currentCoroutine;
    private int IsOnePlayer = 0;

    private void Start()
    {
        IsOnePlayer = PlayerPrefs.GetInt("IsOnePlayer", 0);

        // UIの初期状態は全クライアントで設定
        targetImage.gameObject.SetActive(false);
        explainButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -163);
        targetImage.anchoredPosition = new Vector2(0, -163);
        targetImage.localScale = new Vector3(0.1f, 0.1f, 1f);

        // ボタンのクリックイベント設定はマスタークライアントのみが行う
        // (マルチプレイ時のみ)
        if (IsOnePlayer == 0 && PhotonNetwork.IsMasterClient)
        {
            explainButton.onClick.AddListener(OnExplainButtonClick);
        }
        // [PUN] 1人プレイの場合は従来通り
        else if (IsOnePlayer == 1)
        {
             explainButton.onClick.AddListener(OnExplainButtonClick);
        }
        
        // ボタン自体は最初非表示
        explainButton.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // [PUN] ボタンの表示はマスタークライアントと1人プレイ時のみ
        if (IsOnePlayer == 1 || PhotonNetwork.IsMasterClient)
        {
            if (other.CompareTag("Player"))
            {
                explainButton.gameObject.SetActive(true);
                explainButton.GetComponentInChildren<Text>().text = "開く";
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // [PUN] ボタンの非表示はマスタークライアントと1人プレイ時のみ
            if (IsOnePlayer == 1 || PhotonNetwork.IsMasterClient)
            {
                explainButton.gameObject.SetActive(false);
            }

            // Imageを閉じる処理
            if (isOpen)
            {
                // [PUN] マルチプレイ時はマスタークライアントが全クライアントに閉じるよう命令
                if (IsOnePlayer == 0 && PhotonNetwork.IsMasterClient)
                {
                    photonView.RPC("RpcCloseImage", RpcTarget.All);
                }
                // [PUN] 1人プレイ時はそのまま閉じる
                else if (IsOnePlayer == 1)
                {
                     if (currentCoroutine == null)
                     {
                        currentCoroutine = StartCoroutine(CloseImage());
                     }
                }
            }
        }
    }

    private void OnExplainButtonClick()
    {
        if (currentCoroutine != null) return;
        SoundSEManager.Instance.PlayOpenExplainSound();

        // [PUN] マルチプレイ時はマスタークライアントがRPCを送信
        if (IsOnePlayer == 0)
        {
            if (!isOpen)
            {
                photonView.RPC("RpcOpenImage", RpcTarget.All);
            }
            else
            {
                photonView.RPC("RpcCloseImage", RpcTarget.All);
            }
        }
        // [PUN] 1人プレイ時は直接コルーチンを開始
        else
        {
            if (!isOpen)
            {
                currentCoroutine = StartCoroutine(OpenImage());
            }
            else
            {
                currentCoroutine = StartCoroutine(CloseImage());
            }
        }
    }

    // [PUN] 全クライアントで実行される「開く」アニメーションの命令
    [PunRPC]
    public void RpcOpenImage()
    {
        if (isOpen || currentCoroutine != null) return;
        currentCoroutine = StartCoroutine(OpenImage());
    }

    // [PUN] 全クライアントで実行される「閉じる」アニメーションの命令
    [PunRPC]
    public void RpcCloseImage()
    {
        if (!isOpen || currentCoroutine != null) return;
        currentCoroutine = StartCoroutine(CloseImage());
    }

    private IEnumerator OpenImage()
    {
        targetImage.gameObject.SetActive(true);
        isOpen = true; // [PUN] 最初に状態を更新

        Vector2 startPos = new Vector2(0, -163);
        Vector2 midPos = new Vector2(0, 62);
        Vector3 scaleA = new Vector3(0.1f, 0.1f, 1f);
        Vector3 scaleB = new Vector3(0.1f, 1f, 1f);
        Vector3 scaleC = new Vector3(1f, 1f, 1f);

        float halfDuration = 0.3f;
        float timer = 0f;

        // Phase 1
        while (timer < halfDuration)
        {
            float t = timer / halfDuration;
            targetImage.anchoredPosition = Vector2.Lerp(startPos, midPos, t);
            targetImage.localScale = Vector3.Lerp(scaleA, scaleB, t);
            timer += Time.deltaTime;
            yield return null;
        }
        targetImage.anchoredPosition = midPos;
        targetImage.localScale = scaleB;

        // Phase 2
        timer = 0f;
        while (timer < halfDuration)
        {
            float t = timer / halfDuration;
            targetImage.localScale = Vector3.Lerp(scaleB, scaleC, t);
            timer += Time.deltaTime;
            yield return null;
        }
        targetImage.localScale = scaleC;
        
        // [PUN] ボタンテキストの変更はマスタークライアントと1人プレイ時のみ
        if (IsOnePlayer == 1 || PhotonNetwork.IsMasterClient)
        {
            explainButton.GetComponentInChildren<Text>().text = "閉じる";
        }
        
        currentCoroutine = null;
    }

    private IEnumerator CloseImage()
    {
        isOpen = false; // [PUN] 最初に状態を更新

        Vector2 startPos = new Vector2(0, 62);
        Vector2 endPos = new Vector2(0, -163);
        Vector3 scaleC = new Vector3(1f, 1f, 1f);
        Vector3 scaleB = new Vector3(0.1f, 1f, 1f);
        Vector3 scaleA = new Vector3(0.1f, 0.1f, 1f);

        float halfDuration = 0.3f;
        float timer = 0f;

        // Phase 1
        while (timer < halfDuration)
        {
            float t = timer / halfDuration;
            targetImage.localScale = Vector3.Lerp(scaleC, scaleB, t);
            timer += Time.deltaTime;
            yield return null;
        }
        targetImage.localScale = scaleB;

        // Phase 2
        timer = 0f;
        while (timer < halfDuration)
        {
            float t = timer / halfDuration;
            targetImage.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            targetImage.localScale = Vector3.Lerp(scaleB, scaleA, t);
            timer += Time.deltaTime;
            yield return null;
        }
        targetImage.anchoredPosition = endPos;
        targetImage.localScale = scaleA;
        targetImage.gameObject.SetActive(false);
        
        // [PUN] ボタンテキストの変更はマスタークライアントと1人プレイ時のみ
        if (IsOnePlayer == 1 || PhotonNetwork.IsMasterClient)
        {
            explainButton.GetComponentInChildren<Text>().text = "開く";
        }

        currentCoroutine = null;
    }
}