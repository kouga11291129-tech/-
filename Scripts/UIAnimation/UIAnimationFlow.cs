using UnityEngine;
using UnityEngine.UI; // Button操作のために追加
using Cysharp.Threading.Tasks;
using System.Threading;

// 役割: ViewとLogicを繋ぎ、アニメーション管理およびイベントの紐付けを行う
public class UIAnimationFlow : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIAnimationView view;
    [SerializeField] private UIAnimationLogic logic;

    [Header("Settings")]
    [SerializeField] private float animationDuration = 0.4f;

    private UIPanelSetting _currentSetting;
    private CancellationTokenSource _cts;

    void Awake()
    {
        if (view != null) 
        {
            view.Initialize();
            // ▼ 追加: Viewの初期化後にボタンイベントを登録する
            RegisterButtonEvents();
        }
    }

    void Start()
    {
        DebugGameObjectSetting.Validate(this);
    }

    void OnEnable()
    {
        UIAnimationEvent.OnOpenRequested += OnOpenRequested;
        UIAnimationEvent.OnCloseRequested += OnCloseRequested;
    }

    void OnDisable()
    {
        UIAnimationEvent.OnOpenRequested -= OnOpenRequested;
        UIAnimationEvent.OnCloseRequested -= OnCloseRequested;
        CancelCurrentTask();
    }

    // --- 初期化処理 (イベント登録) ---

    private void RegisterButtonEvents()
    {
        var settings = view.GetAllSettings();
        if (settings == null) return;

        foreach (var setting in settings)
        {
            // StartButtonが設定されていればイベントを登録
            if (setting.StartButton != null)
            {
                var btn = setting.StartButton.GetComponent<Button>();
                if (btn != null)
                {
                    // ローカル変数にキャプチャ
                    var type = setting.Type;

                    // 既存のイベントは維持しつつ、RequestOpenを追加
                    btn.onClick.AddListener(() => 
                    {
                        UIAnimationEvent.RequestOpenPanel(type);
                    });
                }
            }
        }
    }

    // --- イベント受信 ---

    private void OnOpenRequested(PanelType type)
    {
        var targetSetting = view.GetSetting(type);
        if (targetSetting == null) return;

        if (_currentSetting == targetSetting)
        {
            CloseCurrentFlowAsync().Forget();
            return;
        }

        SwitchPanelFlowAsync(targetSetting).Forget();
    }

    private void OnCloseRequested()
    {
        if (_currentSetting != null)
        {
            CloseCurrentFlowAsync().Forget();
        }
    }

    // --- フロー処理 ---

    private async UniTaskVoid SwitchPanelFlowAsync(UIPanelSetting nextSetting)
    {
        var token = ResetToken();

        if (_currentSetting != null)
        {
            await RunCloseAnimation(_currentSetting, token);
            _currentSetting = null;
        }

        _currentSetting = nextSetting;
        
        if (SoundSEManager.Instance != null)
            SoundSEManager.Instance.PlayImageOpenSound();

        await RunOpenAnimation(nextSetting, token);
    }

    private async UniTaskVoid CloseCurrentFlowAsync()
    {
        if (_currentSetting == null) return;

        var token = ResetToken();
        var closingSetting = _currentSetting;
        _currentSetting = null;

        await RunCloseAnimation(closingSetting, token);
    }

    // --- アニメーション実行部 ---

    private async UniTask RunOpenAnimation(UIPanelSetting setting, CancellationToken token)
    {
        var target = setting.TargetImage;
        
        Vector2 startPos;
        if (setting.StartButton != null)
        {
            startPos = logic.CalculateStartLocalPosition(target, setting.StartButton);
        }
        else
        {
            startPos = setting.FinalAnchoredPosition;
        }

        Vector2 endPos = setting.FinalAnchoredPosition;

        view.SetActive(target, true);
        view.UpdateTransform(target, startPos, Vector3.zero);

        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / animationDuration);

            float scaleT = logic.CalculateScaleCurve(t);
            float posT = logic.CalculatePositionCurve(t);

            Vector2 currentPos = Vector2.Lerp(startPos, endPos, posT);
            float currentScale = Mathf.Lerp(0f, 1f, scaleT);

            view.UpdateTransform(target, currentPos, new Vector3(currentScale, currentScale, 1f));

            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }

        view.UpdateTransform(target, endPos, Vector3.one);
    }

    private async UniTask RunCloseAnimation(UIPanelSetting setting, CancellationToken token)
    {
        var target = setting.TargetImage;
        float duration = animationDuration * 0.7f;
        float elapsed = 0f;

        Vector2 startPos = target.anchoredPosition;
        Vector3 startScale = Vector3.one;

        Vector2 endPos;
        if (setting.StartButton != null)
        {
            endPos = logic.CalculateStartLocalPosition(target, setting.StartButton);
        }
        else
        {
            endPos = startPos;
        }
        
        Vector3 endScale = Vector3.zero;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            float curve = logic.CalculateCloseCurve(t);

            Vector2 currentPos = Vector2.Lerp(startPos, endPos, curve);
            Vector3 currentScale = Vector3.Lerp(startScale, endScale, curve);
            
            view.UpdateTransform(target, currentPos, currentScale);

            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }

        view.SetActive(target, false);
    }

    // --- ユーティリティ ---
    
    private CancellationToken ResetToken()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        return _cts.Token;
    }

    private void CancelCurrentTask()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }
}