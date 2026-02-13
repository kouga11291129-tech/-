using UnityEngine;
using Photon.Pun;

// Avatarプレハブにアタッチしてください
public class AvatarParenting : MonoBehaviour
{
    void Start()
    {
        // "AvatarContainer"というタグを持つオブジェクトをシーンから探す
        Transform avatarContainer = GameObject.FindGameObjectWithTag("AvatarContainer")?.transform;

        if (avatarContainer != null)
        {
            // 見つけたコンテナの子オブジェクトになり、UI表示を整える
            transform.SetParent(avatarContainer, false);
        }
        else
        {
            Debug.LogError("AvatarContainerオブジェクトが見つかりません。avatarContainerに'AvatarContainer'タグを設定してください。");
        }
    }
}