using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using System.Threading;
using Unity.VisualScripting;
using UnityEditor;
using System;

public class StageMoveFlow : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private PlayerMovementActor _movementActor; // 実行部隊
    [SerializeField] private StageNavigator _navigator;          // 計算部隊
    [SerializeField] private StageUIChangeFlow _uiFlow;
    [SerializeField] private TollGateFlow _tollGate;
    [SerializeField] private MenuPlayer _player;
    [SerializeField] private ChestFlow _chest;



    [Header("Input")]
    [SerializeField] private Button _rightButton;
    [SerializeField] private Button _leftButton;
    // ワープボタンの親管理クラスなどがあればここに追加

    // 状態管理
    private StageIndex _stageIndex;
    private Transform _playerTransform;

    void Awake()
    {
        _playerTransform = _player.Player.transform;
        _movementActor.Initialize(_playerTransform);
        _rightButton.onClick.AddListener(() => OnArrowButtonClicked(1).Forget());
        _leftButton.onClick.AddListener(() => OnArrowButtonClicked(-1).Forget());
        
        // ワープイベントの購読 (前の会話のUIAnimationRequest的な仕組みを使うとベター)
        // Example: WarpRequest.OnWarpRequested += (id) => OnWarpRequested(id).Forget();
    }

    void Start()
    {
        _stageIndex = new StageIndex(0);
        DebugGameObjectSetting.Validate(this);
        var token = this.GetCancellationTokenOnDestroy();
        _uiFlow.ChangeStageFlow(_stageIndex.CurrentStageIndex, token).Forget();

    }

    // -----------------------------------------------------------
    //  左右ボタン
    // -----------------------------------------------------------
    private async UniTaskVoid OnArrowButtonClicked(int direction)
    {
        if (!_player.isGround) return;
        var token = this.GetCancellationTokenOnDestroy();
        int currentId = _stageIndex.CurrentStageIndex;
        var data = _navigator.GetStageDataByButton(currentId, direction);
        _movementActor.PlayMoveForJumpAnimation(data.pos, token).Forget();

        ExecuteMoveFlow(data, token).Forget();
    }

    // -----------------------------------------------------------
    // ワープ (外部から呼ばれる想定)
    // -----------------------------------------------------------
    public async UniTaskVoid OnWarpRequested(int targetId)
    {
        if (!_player.isGround) return;
        var token = this.GetCancellationTokenOnDestroy();
        int currentId = _stageIndex.CurrentStageIndex;
        if (!_navigator.CanWarpTo(targetId)) 
        {
            Debug.Log("まだ行けません！");
            return;
        }
        if (_stageIndex.CurrentStageIndex == targetId) return;
        var data = _navigator.GetStageDataByWarp(currentId, targetId);
        _movementActor.PlayMoveForWarpAnimation(data.pos, token).Forget();
        ExecuteMoveFlow(data, token).Forget();
    }

    private async UniTask ExecuteMoveFlow((Vector3 pos, int direction, int cost) data, CancellationToken token)
    {
        try
        {
            _stageIndex.SetNextStageIndex(data.direction);
            int nextid = _stageIndex.CurrentStageIndex;
            _uiFlow.ChangeStageFlow(nextid, token).Forget();
            _chest.Initialize(nextid);
            _tollGate.StartInteraction(_playerTransform.position, data.cost, token);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { Debug.LogException(ex); }
    }
}