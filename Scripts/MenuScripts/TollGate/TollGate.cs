using UnityEngine;
using Cysharp.Threading.Tasks;

public class TollGate : MonoBehaviour
{
    [SerializeField] private TollGateUI uiView;
    [SerializeField] private TollGateObjectView objectView;
    [SerializeField] private PayCoinsAnimationForTollGate coinAnimation;

    private TollGateFlow _flow;

    void Start()
    {
        DebugGameObjectSetting.Validate(this);
        uiView.Initialize(() => SoundSEManager.Instance.PlayGateOpenSound());
        objectView.Initialize();

        _flow = new TollGateFlow(uiView, objectView, coinAnimation);
    }

    void OnDestroy()
    {
        _flow?.Dispose();
    }

    public void OpenTollGate(Vector3 playerPosition, int cost)
    {
        var token = this.GetCancellationTokenOnDestroy();
        _flow.StartInteraction(playerPosition, cost, token);
    }
}