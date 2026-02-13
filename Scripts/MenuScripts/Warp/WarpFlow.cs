using UnityEngine;
using Cysharp.Threading.Tasks;

// 役割: データとViewを繋ぐ
public class WarpFlow : MonoBehaviour
{
    [SerializeField] private WarpUIView uiView;
    [SerializeField] private StageMoveFlow _moveFlow;
    [SerializeField] private StageConditionRepository _repo;

    void Start()
    {
        uiView.OpenWarpMenuButton.onClick.AddListener(OnOpenMenuClicked);
        DebugGameObjectSetting.Validate(this);
        uiView.Initialize();

        for(int i = 0; i <30; i++){
            _repo.SaveStageClear(i);
        }

    }

    private void OnOpenMenuClicked()
    {
        uiView.ResetScrollPosition();
        int highestStageId = _repo.GetHighestCharangeStageid();
        uiView.RefreshButtons(highestStageId, OnWarpButtonClicked);
        uiView.BringStageToTop(highestStageId);
    }

    private void OnWarpButtonClicked(int targetStageId)
    {

        if (SoundSEManager.Instance != null) SoundSEManager.Instance.PlayRandomButtonSE();
        VibrationMng.ShortVibration();

        _moveFlow.OnWarpRequested(targetStageId).Forget();
    }
}