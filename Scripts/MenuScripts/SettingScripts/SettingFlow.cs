using System;

public class SettingsFlow : IDisposable
{
    private readonly SettingsUI _view;
    private readonly ISaveSoundRepository _soundRepo;
    private readonly OpenOtherApp _appService;
    private readonly SettingDataService _dataService;

    public SettingsFlow(
        SettingsUI view,
        ISaveSoundRepository soundRepo,
        OpenOtherApp appService,
        SettingDataService dataService)
    {
        _view = view;
        _soundRepo = soundRepo;
        _appService = appService;
        _dataService = dataService;

        // イベント購読
        _view.OnSEVolumeChanged += HandleSEChanged;
        _view.OnBGMVolumeChanged += HandleBGMChanged;
        
        _view.OnOtherGameClicked += _appService.OpenOtherGameUrl;
        _view.OnXProfileClicked += _appService.OpenXProfileUrl;
        _view.OnReviewClicked += _appService.RequestStoreReview;
        
        _view.OnShareLineClicked += _appService.ShareOnLine;
        _view.OnShareXClicked += _appService.ShareOnX;
        
        _view.OnExecResetClicked += _dataService.ResetTutorial;
        _view.OnExecDeleteClicked += _dataService.DeleteAllData;

        // 初期表示反映
        RefreshView();
    }

    public void Dispose()
    {
        // イベント解除（メモリリーク防止）
        _view.OnSEVolumeChanged -= HandleSEChanged;
        _view.OnBGMVolumeChanged -= HandleBGMChanged;
        
        _view.OnOtherGameClicked -= _appService.OpenOtherGameUrl;
        _view.OnXProfileClicked -= _appService.OpenXProfileUrl;
        _view.OnReviewClicked -= _appService.RequestStoreReview;
        
        _view.OnShareLineClicked -= _appService.ShareOnLine;
        _view.OnShareXClicked -= _appService.ShareOnX;
        
        _view.OnExecResetClicked -= _dataService.ResetTutorial;
        _view.OnExecDeleteClicked -= _dataService.DeleteAllData;
    }

    private void RefreshView()
    {
        // リポジトリからデータを取得してViewに反映
        float se = _soundRepo.GetSEVolume();
        float bgm = _soundRepo.GetBGMVolume();
        _view.SetVolumes(se, bgm);
    }

    private void HandleSEChanged(float sliderValue)
    {
        // Slider(0-10) -> Volume(0.0-1.0)
        float normalized = sliderValue / 10f;
        _soundRepo.SetSEVolume(normalized);
        // ここで実際のSoundManagerに音量変更を通知する処理を入れても良い
    }

    private void HandleBGMChanged(float sliderValue)
    {
        float normalized = sliderValue / 10f;
        _soundRepo.SetBGMVolume(normalized);
    }
}