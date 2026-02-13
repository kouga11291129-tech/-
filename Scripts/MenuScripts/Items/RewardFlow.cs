using UnityEngine;
using System.Threading.Tasks;

public class RewardFlow : MonoBehaviour
{
    [Header("Modules")]
    [SerializeField] private RewardSpawner _spawner;
    [SerializeField] private RewardMoveTarget _target;
    [SerializeField] private RewardTextUpdater _textUpdater;

    void Awake()
    {
        DebugGameObjectSetting.Validate(this);
        _target.SetUp(_textUpdater);
        if (_target != null)
        {
            _target.RefreshAllViews();
        }
    }

    // ★変更: 外部からは Enum (RewardCategory) で呼ぶ
    public void GrantReward(RewardCategory category, int totalAmount, string itemID)
    {
        // Enum から実際の ScriptableObject を取得
        RewardType type = _target.GetRewardTypeAsset(category);
        
        if (type != null)
        {
            GrantRewardAsync(type, totalAmount, itemID).Forget();
        }
        else
        {
            Debug.LogError($"RewardFlow: No RewardType registered for category {category}");
        }
    }

    // 内部処理は引き続き RewardType を使用
    private async Task GrantRewardAsync(RewardType type, int totalAmount, string itemID)
    {
        RectTransform target = _target.GetTarget(type);
        if (target == null) return;

        int visualCount = Mathf.Min(totalAmount, 10);
        if (totalAmount == 1) visualCount = 1;

        int amountPerItem = totalAmount / visualCount;

        for (int i = 0; i < visualCount; i++)
        {
            RewardMover mover = _spawner.Spawn(type, 1);
            
            if (mover != null)
            {
                int saveAmount = (i == visualCount - 1) ? 
                    totalAmount - (amountPerItem * i) : amountPerItem;

                RunItemSequenceAsync(mover, type, target.position, saveAmount, itemID).Forget();
            }
            await Task.Delay(100, this.destroyCancellationToken);
        }
    }

    private async Task RunItemSequenceAsync(RewardMover mover, RewardType type, Vector3 destination, int saveAmount, string itemID)
    {
        var token = mover.destroyCancellationToken;

        try
        {
            await mover.MoveAsync(destination, 0.6f, token);

            // 保存実行
            int currentTotal = type.Save(saveAmount, itemID);

            // 表示更新
            TMPro.TextMeshProUGUI textComp = _target.GetText(type);
            if (textComp != null)
            {
                _textUpdater.UpdateText(textComp, currentTotal);
            }
        }
        catch (System.OperationCanceledException)
        {
        }
        finally
        {
            if (mover != null) Destroy(mover.gameObject);
        }
    }
}