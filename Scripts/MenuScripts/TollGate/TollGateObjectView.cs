using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

public class TollGateObjectView : MonoBehaviour
{
    private TollGateChangePosAndScale _animatorLogic;
    private readonly Vector3 _offset = new Vector3(0, 0.5f, 0);

    public void Initialize()
    {
        _animatorLogic = new TollGateChangePosAndScale(this.gameObject);
    }

    public void ShowAt(Vector3 basePosition)
    {
        this.gameObject.SetActive(true);
        this.transform.position = basePosition + _offset;
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }

    public async UniTask PlayRetreatAnimation(CancellationToken token)
    {
        if (_animatorLogic != null)
        {
            await _animatorLogic.TollGateGoToHomeAfterPayment(token);
        }
    }
}