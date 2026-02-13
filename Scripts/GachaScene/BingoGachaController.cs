using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Cinemachine;
using System.Net.Http.Headers;

public class BingoGatyaController : MonoBehaviour
{
    public Transform gridParent;
    public RectTransform selectorImage;
    public RectTransform canvasTransform;

    [Header("Missジャンプ設定")]
    public Transform playerTransform;
    public float jumpDistance = 100f;
    public float jumpHeight = 50f;
    public float jumpDuration = 0.4f;

    [Header("結果テキスト")]
    public RectTransform resultTextTransform;
    public Text resultText1;
    public Text resultText2;

    [Header("Miss演出設定")]
    public Canvas mainCanvas;
    public CinemachineVirtualCamera virtualCamera;
    public Transform cameraOriginalTarget;
    public GameObject SceneImage;
    public Text GameOverText;
    public Image PlayerBackImage;
    public Button ChooseButton;
    public GameObject ReturnButton;
    public float cameraOriginalOrthoSize = 5f;
    public GameObject effectPrefab;
    public float cameraZoomDuration = 1f;
    public float cameraResetDuration = 1f;
    public float playerShrinkDuration = 1f;

    private enum CellType { A, B, Miss }
    private CellType[] cellTypes = new CellType[9];
    private bool[] revealed = new bool[9];
    private int currentIndex = 0;
    private int missCount = 0;
    private int ACount = 0;
    private int BCount = 0;
    public GatyaManager GatyaManager;


    void Start()
    {
        InitializeCells();
        UpdateSelectorPosition();
        SoundBGMManager.Instance.PlayGachaBGM();
    }

    void InitializeCells()
    {
        List<Transform> cells = new List<Transform>();

        for (int i = 0; i < gridParent.childCount; i++)
        {
            Transform cell = gridParent.GetChild(i);
            if (cell.GetComponent<Image>() != null &&
                (cell.name.Contains("PrefabA") || cell.name.Contains("PrefabB") || cell.name.Contains("PrefabMiss")))
            {
                cells.Add(cell);
            }
        }

        Shuffle(cells);

        for (int i = 0; i < cells.Count; i++)
        {
            cells[i].SetSiblingIndex(i);
            string name = cells[i].name;
            if (name.Contains("PrefabA")) cellTypes[i] = CellType.A;
            else if (name.Contains("PrefabB")) cellTypes[i] = CellType.B;
            else cellTypes[i] = CellType.Miss;
        }
    }

    void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    // ▼▼▼ 修正箇所 ▼▼▼
    public void MoveSelection(int direction)
    {
        int row = currentIndex / 3;
        int col = currentIndex % 3;
        int nextIndex = currentIndex;
        SoundSEManager.Instance.PlayChooseButtonSound();


        switch (direction)
        {
            case 0: // 上へ移動
                nextIndex = (row == 0) ? currentIndex + 6 : currentIndex - 3;
                break;
            case 1: // 下へ移動
                nextIndex = (row == 2) ? currentIndex - 6 : currentIndex + 3;
                break;
            case 2: // 左へ移動
                nextIndex = (col == 0) ? currentIndex + 2 : currentIndex - 1;
                break;
            case 3: // 右へ移動
                nextIndex = (col == 2) ? currentIndex - 2 : currentIndex + 1;
                break;
        }

        // 移動先がまだ明かされていない場合のみ移動を実行
        if (!revealed[nextIndex])
        {
            currentIndex = nextIndex;
            UpdateSelectorPosition();
        }
    }
    // ▲▲▲ 修正箇所 ▲▲▲

    void UpdateSelectorPosition()
    {
        Transform targetCell = gridParent.GetChild(currentIndex);
        Transform imageTransform = targetCell.Find("Image");

        if (selectorImage != null && imageTransform != null)
        {
            selectorImage.SetParent(targetCell, false);
            int imageIndex = imageTransform.GetSiblingIndex();
            selectorImage.SetSiblingIndex(imageIndex + 1);
            selectorImage.localPosition = Vector3.zero;
        }
    }

    public void ChoseButton()
    {
        if (revealed[currentIndex]) return;
        PlayerPrefs.SetInt("GatyaDone", 1);

        ChooseButton.interactable = false;
        VibrationMng.ShortVibration();


        revealed[currentIndex] = true;

        Transform cell = gridParent.GetChild(currentIndex);
        Transform nameImage = cell.Find("Image");

        if (nameImage != null)
        {
            Vector3 escapeTarget = new Vector3(900f, 350f, 0f);
            StartCoroutine(Escape(nameImage, escapeTarget));
        }

        CellType type = cellTypes[currentIndex];

        if (type == CellType.Miss)
        {
            missCount++;
            StartCoroutine(JumpPlayerRight());
            

            if (missCount >= 3)
            {
                StartCoroutine(PlayMissFinalSequence());
            }
        }
        else if (type == CellType.A)
        {
            ACount++;
            SoundSEManager.Instance.PlayRemoveOneSound();
            string message = ACount == 2 ? "Continue Tichet Get" : "Continue Ticket残り一枚";
            StartCoroutine(ShowResultText(message, resultTextTransform));
        }
        else if (type == CellType.B)
        {
            BCount++;
            SoundSEManager.Instance.PlayRemoveOneSound();

            string message = BCount == 2 ? "Stamina Get" : "Stamina残り一枚";
            StartCoroutine(ShowResultText(message, resultTextTransform));

        }

        Debug.Log($"選択された内容: {type}");

        for (int i = 0; i < 9; i++)
        {
            if (!revealed[i])
            {
                currentIndex = i;
                UpdateSelectorPosition();
                return;
            }
        }

        if (selectorImage != null)
            selectorImage.gameObject.SetActive(false);
    }

    IEnumerator Escape(Transform target, Vector3 destination)
    {
        target.SetParent(canvasTransform, false);
        RectTransform rt = target.GetComponent<RectTransform>();
        Vector3 start = rt.localPosition;

        float duration = 0.3f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            rt.localPosition = Vector3.Lerp(start, destination, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        rt.localPosition = destination;
    }

    IEnumerator JumpPlayerRight()
    {
        yield return new WaitForSeconds(0.5f);
        if (playerTransform == null) yield break;
        SoundSEManager.Instance.PlayMovePlayerSound();

        Vector3 startPos = playerTransform.localPosition;
        Vector3 endPos = startPos + new Vector3(jumpDistance, 0f, 0f);
        Vector3 startScale = new Vector3(1f, 0.85f, 1f);
        Vector3 peakScale = new Vector3(1f, 1.15f, 1f);

        float elapsed = 0f;
        float duration = jumpDuration;

        playerTransform.localScale = startScale;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            float heightOffset = Mathf.Sin(t * Mathf.PI) * jumpHeight;
            Vector3 currentPos = Vector3.Lerp(startPos, endPos, t);
            currentPos.z -= heightOffset;

            Vector3 currentScale = Vector3.Lerp(startScale, peakScale, Mathf.Sin(t * Mathf.PI));
            playerTransform.localPosition = currentPos;
            playerTransform.localScale = currentScale;

            elapsed += Time.deltaTime;
            yield return null;
        }

        playerTransform.localPosition = endPos;
        playerTransform.localScale = Vector3.one;
        ChooseButton.interactable = true;
        if (missCount == 2) SoundSEManager.Instance.PlayOneMissSound();
    }

    IEnumerator ShowResultText(string message, RectTransform textTransform)
    {
        textTransform.gameObject.SetActive(true);
        resultText1.text = message;
        resultText2.text = message;

        Vector3 rightStart = new Vector3(1660f, 0f, 0f);
        Vector3 center = new Vector3(0f, 0f, 0f);
        Vector3 leftEnd = new Vector3(-1660f, 0f, 0f);

        textTransform.localPosition = rightStart;

        float durationIn = 0.4f;
        float elapsed = 0f;

        while (elapsed < durationIn)
        {
            float t = elapsed / durationIn;
            float easedT = 1f - Mathf.Pow(1f - t, 2f);
            textTransform.localPosition = Vector3.Lerp(rightStart, center, easedT);
            elapsed += Time.deltaTime;
            yield return null;
        }

        textTransform.localPosition = center;
        yield return new WaitForSeconds(0.7f);

        float durationOut = 0.4f;
        elapsed = 0f;

        while (elapsed < durationOut)
        {
            float t = elapsed / durationOut;
            float easedT = t * t;
            textTransform.localPosition = Vector3.Lerp(center, leftEnd, easedT);
            elapsed += Time.deltaTime;
            yield return null;
        }

        textTransform.localPosition = leftEnd;
        textTransform.gameObject.SetActive(false);
        ChooseButton.interactable = true;
    }

    IEnumerator PlayMissFinalSequence()
    {
        // 1. Canvasの子要素を個別に非表示（SceneImageと自分以外）

        yield return new WaitForSeconds(0.8f);
        if (mainCanvas != null)
        {
            foreach (Transform child in mainCanvas.transform)
            {
                if (child.gameObject != this.gameObject && child.gameObject != SceneImage)
                {
                    child.gameObject.SetActive(false);
                }
            }
        }

        // 2. このスクリプトがついている GameObject の子をすべて非表示
        foreach (Transform child in this.transform)
        {
            child.gameObject.SetActive(false);
        }

        // 3. この GameObject の透明度をゼロにする（CanvasGroupを使う）
        CanvasGroup cg = this.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = this.gameObject.AddComponent<CanvasGroup>();
        }
        cg.alpha = 0f;
        
        #if UNITY_IOS
        if (SystemInfo.supportsVibration)
        {
            Handheld.Vibrate();
        }
        #endif



        if (virtualCamera != null && playerTransform != null)
            virtualCamera.Follow = playerTransform;

        float startSize = virtualCamera.m_Lens.OrthographicSize;
        float targetSize = 2.5f;
        float elapsed = 0f;

        while (elapsed < cameraZoomDuration)
        {
            virtualCamera.m_Lens.OrthographicSize = Mathf.Lerp(startSize, targetSize, elapsed / cameraZoomDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        virtualCamera.m_Lens.OrthographicSize = targetSize;


        if (effectPrefab != null && playerTransform != null)
            Instantiate(effectPrefab, playerTransform.position - new Vector3(0f, 0.6f, 0), Quaternion.identity);
            SoundSEManager.Instance.PlayPlayerTouchTrapSound();




        // 5. Follow解除 & Ortho Size戻す
        Color startColor = PlayerBackImage.color;
        Color targetColor = Color.red;
        float fadeDuration = 1.0f;
        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            PlayerBackImage.color = Color.Lerp(startColor, targetColor, elapsed / fadeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }


        PlayerBackImage.color = targetColor;
        yield return new WaitForSeconds(1f);

        virtualCamera.Follow = null;
        elapsed = 0f;
        Vector3 startCamPos = virtualCamera.transform.position;
        Vector3 targetCamPos = new Vector3(13.5f, 0f, -6f);

        while (elapsed < cameraResetDuration)
        {
            virtualCamera.m_Lens.OrthographicSize = Mathf.Lerp(targetSize, cameraOriginalOrthoSize, elapsed / cameraResetDuration);
            virtualCamera.transform.position = Vector3.Lerp(startCamPos, targetCamPos, elapsed / cameraResetDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        virtualCamera.m_Lens.OrthographicSize = cameraOriginalOrthoSize;
        virtualCamera.transform.position = targetCamPos;


        // 7. Playerを(0,0,0)に移動しながら縮小
        Vector3 startPos = playerTransform.localPosition;
        Vector3 startScale = playerTransform.localScale;
        Vector3 targetPos = Vector3.zero;
        Vector3 targetScale = Vector3.zero;
        SoundSEManager.Instance.PlayPlayerSkySound();


        elapsed = 0f;
        while (elapsed < playerShrinkDuration)
        {
            float t = elapsed / playerShrinkDuration;
            playerTransform.localPosition = Vector3.Lerp(startPos, targetPos, t);
            playerTransform.localScale = Vector3.Lerp(startScale, targetScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        playerTransform.localPosition = targetPos;
        playerTransform.localScale = targetScale;
        GameOverText.gameObject.SetActive(true);

        // 6. 背景を赤くする


        // 7. Game Over を一文字ずつ表示
        string gameOverMessage = "Game Over";
        GameOverText.text = "";

        float charDelay = 0.15f; // 文字ごとの表示間隔（秒）

        for (int i = 0; i < gameOverMessage.Length; i++)
        {
            GameOverText.text += gameOverMessage[i];
            yield return new WaitForSeconds(charDelay);
        }
        Debug.Log($"B: {BCount}, A: {ACount}");
        if (ACount == 2 || BCount == 2) GatyaManager.ShowResult(BCount, ACount);
        else
        {
            ReturnButton.SetActive(true);
        }
    }
}