using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class TollGateFlow : IDisposable
{
    private readonly TollGateUI _uiView;
    private readonly TollGateObjectView _objectView;
    private readonly PayCoinsAnimationForTollGate _coinAnimation;

    private CancellationToken _token;
    private int _currentCost;

    public TollGateFlow(
        TollGateUI uiView,
        TollGateObjectView objectView,
        PayCoinsAnimationForTollGate coinAnimation)
    {
        _uiView = uiView;
        _objectView = objectView;
        _coinAnimation = coinAnimation;

        _uiView.OnYesClicked += HandleYesClicked;
        _uiView.OnNoClicked += HandleNoClicked;
        _uiView.OnShowExplainClicked += HandleShowExplainClicked;
    }

    public void Dispose()
    {
        _uiView.OnYesClicked -= HandleYesClicked;
        _uiView.OnNoClicked -= HandleNoClicked;
        _uiView.OnShowExplainClicked -= HandleShowExplainClicked;
    }

    public void StartInteraction(Vector3 playerPos, int cost, CancellationToken token)
    {
        _token = token;
        _currentCost = cost;
        _objectView.ShowAt(playerPos);
        _uiView.ClosePaymentDialog();
        _uiView.SetInteractable(true);
    }

    private void HandleShowExplainClicked()
    {
        _uiView.ShowPaymentDialog(_currentCost);
    }

    private void HandleNoClicked()
    {
        _uiView.ClosePaymentDialog();
    }

    private void HandleYesClicked()
    {
        _uiView.ClosePaymentDialog();
        ExecutePaymentSequence(_token).Forget();
    }

    private async UniTaskVoid ExecutePaymentSequence(CancellationToken token)
    {
        if (_coinAnimation != null)
        {
            await _coinAnimation.AnimatePayment(_currentCost, token);
        }

        if (_uiView != null)
        {
            await _uiView.ShowMessage("ありがとう", token);
        }

        if (_objectView != null)
        {
            await _objectView.PlayRetreatAnimation(token);
        }
    }
}