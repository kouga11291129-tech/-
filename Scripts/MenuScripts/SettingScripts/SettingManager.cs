using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private SettingsUI uiView;

    private SettingsFlow _flow;

    void Start()
    {
        // 1. Repository & Service (Logic/Data) の生成
        ISaveSoundRepository soundRepo = new SoundRepository();
        OpenOtherApp appService = new OpenOtherApp();
        SettingDataService dataService = new SettingDataService();

        // 2. Viewの初期化
        uiView.Initialize();

        // 3. Flowの生成（依存性を注入）
        _flow = new SettingsFlow(uiView, soundRepo, appService, dataService);
    }

    void OnDestroy()
    {
        _flow?.Dispose();
    }
}