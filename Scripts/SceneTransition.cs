using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance { get; private set; }

    [Header("Assets")]
    [Tooltip("動かしたい画像のPrefab（Imageがついているもの）")]
    [SerializeField] private GameObject _transitionPrefab;

    [Header("Settings")]
    [SerializeField] private float _duration = 0.8f;
    [SerializeField] private EaseType _easeType = EaseType.Linear;

    // 内部で保持する参照
    private RectTransform _moveTargetRect; // 動かす対象
    private CanvasGroup _inputBlocker;     // 入力ブロック用

    private bool _isTransitioning = false;
    private enum EaseType { Linear, EaseOutQuad, EaseInOutQuad }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 自分自身（と作成するCanvas）を永続化

            // 初期化：Canvasを作り、Prefabを入れる
            SetupCanvasAndPrefab();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Canvasを作成し、その中にPrefabを生成して配置する
    /// </summary>
    private void SetupCanvasAndPrefab()
    {
        // 1. Canvas用の子オブジェクトを作成
        GameObject canvasObj = new GameObject("TransitionCanvas");
        canvasObj.transform.SetParent(this.transform); // 自分（DontDestroy）の子にする

        // 2. Canvas設定（最前面に表示）
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32767; // Max Value

        // 3. スケーラー設定（画面サイズ追従）
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // 4. Raycaster（UI反応用）と CanvasGroup（入力ブロック用）
        canvasObj.AddComponent<GraphicRaycaster>();
        _inputBlocker = canvasObj.AddComponent<CanvasGroup>();
        _inputBlocker.blocksRaycasts = false; // 最初はブロックしない

        // 5. ユーザー指定のPrefabを生成
        if (_transitionPrefab != null)
        {
            GameObject obj = Instantiate(_transitionPrefab, canvasObj.transform);
            
            _moveTargetRect = obj.GetComponent<RectTransform>();
            
            // Prefabのサイズ変更は行わず、位置だけ初期位置（画面外）にしておく
            if (_moveTargetRect != null)
            {
                // 初期状態は画面外(-2500)
                _moveTargetRect.anchoredPosition = new Vector2(-2500f, 0f);
            }
            
            // 最初は非表示にしておく
            obj.SetActive(false);
        }
        else
        {
            Debug.LogError("SceneTransition: Prefabが設定されていません！");
        }
    }

    public void ShowScene(string nextSceneName)
    {
        if (_isTransitioning || _moveTargetRect == null) return;
        LoadSceneFlowAsync(nextSceneName).Forget();
    }

    private async UniTaskVoid LoadSceneFlowAsync(string nextSceneName)
    {
        var token = this.GetCancellationTokenOnDestroy();
        _isTransitioning = true;
        _inputBlocker.blocksRaycasts = true; // 入力をブロック

        try
        {
            // 閉じる（スライドイン：画面外 -> 中央）
            await SlideAsync(true, token);

            if (SoundSEManager.Instance != null) SoundSEManager.Instance.PlaySceneChangeSound();
            PlayerPrefs.Save();

            // シーンロード
            await SceneManager.LoadSceneAsync(nextSceneName).ToUniTask(cancellationToken: token);
            
            // ロード直後の待機
            await UniTask.Delay(300, cancellationToken: token);

            // 開く（スライドアウト：中央 -> 画面外）
            await SlideAsync(false, token);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            Debug.LogException(ex);
        }
        finally
        {
            _isTransitioning = false;
            if (_inputBlocker != null) _inputBlocker.blocksRaycasts = false; // ブロック解除
        }
    }

    private async UniTask SlideAsync(bool isSlideIn, CancellationToken token)
    {
        _moveTargetRect.gameObject.SetActive(true);

        // 移動座標の固定設定
        // X座標 -2500f を使用
        float offScreenX = -2500f;
        
        Vector2 startPos, endPos;

        if (isSlideIn)
        {
            // スライドイン（画面を隠す）
            // (-2500, 0) から (0, 0) へ移動
            startPos = new Vector2(offScreenX, 0f);
            endPos = Vector2.zero;
        }
        else
        {
            // スライドアウト（画面を表示する）
            // (0, 0) から (-2500, 0) へ移動
            startPos = Vector2.zero;
            endPos = new Vector2(offScreenX, 0f);
        }

        float time = 0;
        while (time < _duration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / _duration);
            float easeT = ApplyEase(t, _easeType);
            
            _moveTargetRect.anchoredPosition = Vector2.Lerp(startPos, endPos, easeT);
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }

        _moveTargetRect.anchoredPosition = endPos;

        if (!isSlideIn)
        {
            _moveTargetRect.gameObject.SetActive(false);
        }
    }

    private float ApplyEase(float t, EaseType type)
    {
        switch (type)
        {
            case EaseType.EaseOutQuad: return 1 - (1 - t) * (1 - t);
            case EaseType.EaseInOutQuad: return t < 0.5 ? 2 * t * t : 1 - Mathf.Pow(-2 * t + 2, 2) / 2;
            default: return t;
        }
    }

    public async UniTask WaitTransitionInAsync(CancellationToken token = default)
    {
        while (_isTransitioning || (_moveTargetRect != null && _moveTargetRect.gameObject.activeSelf))
        {
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }
    }
}