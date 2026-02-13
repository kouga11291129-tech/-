using UnityEngine;

public class RewardSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _defaultPrefab;
    [SerializeField] private Transform _spawnRoot;

    public RewardMover Spawn(RewardType type, int amount)
    {
        if (_spawnRoot == null) return null;

        GameObject prefab = type.Prefab != null ? type.Prefab : _defaultPrefab;
        GameObject obj = Instantiate(prefab, _spawnRoot);
        RectTransform rectTr = obj.GetComponent<RectTransform>();
        rectTr.anchoredPosition = Vector2.zero;

        var mover = obj.GetComponent<RewardMover>();
        if (mover != null)
        {
            mover.Setup(type.Icon, 1);
        }
        return mover;
    }
}