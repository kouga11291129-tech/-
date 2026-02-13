using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Cinemachine;

public class AllBounasStageManager : MonoBehaviour
{
    // UI要素
    public Text explainText;
    public Image explainImage;
    public Button nextButton;
    public TMP_Text countDownText;
    
    // 方向を示すUI Imageを追加
    public Image directionImage;

    // カメラと非表示にするGameObject
    public CinemachineVirtualCamera virtualCamera;
    public GameObject objectToDeactivate;

    // ゴールオブジェクトと目標座標
    public GameObject goalObject;
    private float[] goalPositionsX = { -10.5f, 0f, 10.5f };

    // 方向プレハブと配置間隔
    // 真ん中、左、右のプレハブを格納する配列
    public GameObject[] directionPrefabs = new GameObject[3];
    public float distanceBetweenPrefabs = 10.0f;

    // 表示する説明文の配列
    private string[] explanations;
    // 0:左, 1:真ん中, 2:右
    private string[] directions = { "左", "真ん中", "右" };
    private string goalDirection;

    // カウントダウンとカメラ制御
    private int currentExplanationIndex = 0;
    private Coroutine textDisplayCoroutine;
    private int[] prefabDirections = new int[6];
    private bool isCountdownActive = false;
    private float countdownTime = 3f;
    private float countdownTimer;
    private float cameraMoveTimer = 0f;

    void Start()
    {
        explainImage.gameObject.SetActive(false);
        nextButton.gameObject.SetActive(false);
        countDownText.gameObject.SetActive(false);
        
        if (directionImage != null)
        {
            directionImage.gameObject.SetActive(false);
        }

        InitializeGoalAndExplanation();
        nextButton.onClick.AddListener(OnNextButtonClicked);
        StartCoroutine(ShowExplanationAfterDelay(2f));
    }

    void Update()
    {
        if (isCountdownActive)
        {
            countdownTimer -= Time.deltaTime;
            cameraMoveTimer += Time.deltaTime;

            // カメラの動き
            float currentY = virtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>().m_TrackedObjectOffset.y;
            float targetY;

            if (countdownTimer > 1f)
            {
                // カウントダウン中はゆっくり移動
                targetY = Mathf.Lerp(0f, -3.0f, cameraMoveTimer / 2f);
            }
            else
            {
                // カウントダウンが1秒を切ったら大きく移動
                targetY = Mathf.Lerp(currentY, -6.5f, (3f - countdownTimer) / 1.5f);
            }

            var body = virtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
            if (body != null)
            {
                body.m_TrackedObjectOffset.y = targetY;
            }
            
            // カウントダウン終了
            if (countdownTimer <= 0)
            {
                isCountdownActive = false;
                countDownText.gameObject.SetActive(false);
                
                StartCoroutine(EndCountdown());
            }
        }
    }

    void InitializeGoalAndExplanation()
    {
        int randomIndex = Random.Range(0, goalPositionsX.Length);
        float targetX = goalPositionsX[randomIndex];
        goalDirection = directions[randomIndex];

        if (goalObject != null)
        {
            goalObject.transform.position = new Vector3(targetX, goalObject.transform.position.y, goalObject.transform.position.z);
        }

        explanations = new string[] {
            "ようこそ、ボーナスステージへ！",
            "ここではお金持ちの私が皆さんにコインをプレゼントします！！",
            "今回は" + goalDirection + "にGoalがあるよ",
            "最初に矢印が表示されるから記憶してね!!",
            "それじゃあ、がんばってね！"
        };

        for (int i = 0; i < 6; i++)
        {
            prefabDirections[i] = Random.Range(0, 3);
        }
    }

    IEnumerator ShowExplanationAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        explainImage.gameObject.SetActive(true);
        nextButton.gameObject.SetActive(true);
        StartDisplayingText();
    }

    void StartDisplayingText()
    {
        if (textDisplayCoroutine != null)
        {
            StopCoroutine(textDisplayCoroutine);
        }
        explainText.text = "";
        textDisplayCoroutine = StartCoroutine(DisplayTextOneByOne(explanations[currentExplanationIndex]));
    }

    IEnumerator DisplayTextOneByOne(string text)
    {
        SoundSEManager.Instance.PlayGateOpenSound();
        for (int i = 0; i < text.Length; i++)
        {
            float displaySpeed = 0.1f - (0.005f * i);
            if (displaySpeed < 0.03f) displaySpeed = 0.03f;
            explainText.text += text[i];
            yield return new WaitForSeconds(displaySpeed);
        }
    }

    void OnNextButtonClicked()
    {
        currentExplanationIndex++;
        if (currentExplanationIndex >= explanations.Length)
        {
            explainImage.gameObject.SetActive(false);
            nextButton.gameObject.SetActive(false);
            
            StartCoroutine(StartCountdownAndPrefabPlacing());
        }
        else
        {
            StartDisplayingText();
        }
    }

    /// <summary>
    /// カウントダウンとプレハブの配置を同時に行うコルーチン
    /// </summary>
    IEnumerator StartCountdownAndPrefabPlacing()
    {
        countDownText.gameObject.SetActive(true);
        
        // すべてのプレハブを一気に生成
        for (int i = 0; i < 6; i++)
        {
            int directionIndex = prefabDirections[i];
            GameObject prefabToInstantiate = directionPrefabs[directionIndex];

            float prefabX = 0f;
            if (directionIndex == 0) // 左
            {
                prefabX = 37f;
            }
            else if (directionIndex == 2) // 右
            {
                prefabX = -37f;
            }
            else // 真ん中
            {
                prefabX = -50f;
            }

            Vector3 spawnPosition = new Vector3(prefabX, transform.position.y - (distanceBetweenPrefabs * (i + 1)), 0);
            Instantiate(prefabToInstantiate, spawnPosition, Quaternion.identity);
        }

        // 3, 2, 1, Go!!! のカウントダウンを表示
        countDownText.text = "3";
        yield return new WaitForSeconds(0.6f);
        countDownText.text = "2";
        yield return new WaitForSeconds(0.6f);
        countDownText.text = "1";
        yield return new WaitForSeconds(0.6f);
        countDownText.text = "Go!!!";
        
        yield return new WaitForSeconds(0.5f);
        
        isCountdownActive = true;
        countDownText.gameObject.SetActive(false);
    }
    
    /// <summary>
    /// ゲーム開始後の方向指示画像表示を管理するコルーチン
    /// </summary>
    IEnumerator EndCountdown()
    {
        if (objectToDeactivate != null)
        {
            objectToDeactivate.SetActive(false);
        }
        
        // 全てのImageを1.5秒かけて順次表示
        for (int i = 0; i < 6; i++)
        {
            if (directionImage != null)
            {
                directionImage.gameObject.SetActive(true);
                
                int directionIndex = prefabDirections[i];
                float rotationZ = 0;
                if (directionIndex == 0) rotationZ = -90;
                else if (directionIndex == 2) rotationZ = 90;
                directionImage.transform.rotation = Quaternion.Euler(0, 0, rotationZ);
            }
            
            yield return new WaitForSeconds(0.3f); // 1.5秒 / 6回 = 0.25秒
            directionImage.gameObject.SetActive(false);
            yield return new WaitForSeconds(0.1f); // 少し間を空
        }

        // 全てのImageが表示された後、1秒間表示を維持
        yield return new WaitForSeconds(1f);
        
        // 全てのImageを非表示にする
        if (directionImage != null)
        {
            directionImage.gameObject.SetActive(false);
        }
    }
}