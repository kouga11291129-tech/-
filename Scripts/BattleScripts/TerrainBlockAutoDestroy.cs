using UnityEngine;
using Photon.Pun;
using System.Collections;

public class TerrainBlockAutoDestroy : MonoBehaviourPunCallbacks
{
    // TerrainTouchPlacerから設定されるフィールド (参照用)
    public int iconIndex;
    public TerrainTouchPlacer placer; // TerrainTouchPlacerへの参照

    // アニメーション設定 (定数)
    private const float InitialDelayTime = 1f;
    private const float ScaleDuration = 2f;       
    private const float TargetXScale = 0f;        
    private const float InitialXScale = 1.7f;     

    // スケールアニメーションの状態を管理する変数
    private bool isScaleStarted = false;
    private float startTime;
    private Vector3 startScale;
    private Vector3 targetScale;

    private Collider2D placedCollider;


    void Start()
    {
        placedCollider = GetComponent<Collider2D>();
        
        // オブジェクトが生成されたら、初期スケールを強制的に設定
        Vector3 currentScale = transform.localScale;
        transform.localScale = new Vector3(InitialXScale, currentScale.y, currentScale.z);
        
        placer = FindObjectOfType<TerrainTouchPlacer>();
        if (placer == null)
        {
            Debug.LogError("TerrainTouchPlacerがシーン内に見つかりません！", this.gameObject);
        }

        // ★★★ 修正箇所: 初期表示の制御 ★★★
        // マスタークライアントかつマルチプレイの場合、自身を非表示にする
        if (PhotonNetwork.IsMasterClient && placer != null && placer.IsOnePlayer == 0)
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            foreach (Renderer r in renderers)
            {
                r.enabled = false;
            }
            if (placedCollider != null) placedCollider.enabled = false;
        }
        // ★★★ 修正箇所はここまで ★★★
    }

    // ★ コライダーのisTrigger状態を同期するRPC ★
    [PunRPC]
    public void SetColliderTriggerState(bool isTrigger)
    {
        SoundSEManager.Instance.PlayMakeGroundSound();
        if (placedCollider != null)
        {
            // isTriggerをfalseに設定することで、物理的な衝突判定が有効になります。
            placedCollider.isTrigger = isTrigger;
        }
    }
    
    // ★★★ 追加: プレビュー状態を切り替えるRPC ★★★
    [PunRPC]
    public void RPC_SetPreviewVisibility(bool isVisible)
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            r.enabled = isVisible;
        }
        
        if (placedCollider != null)
        {
            placedCollider.enabled = isVisible;
        }
    }
    // ★ ------------------------------------ ★
    
    // ★ 縮小処理を外部から開始するためのRPC ★
    [PunRPC]
    public void RPC_StartShrinking()
    {
        StartCoroutine(ScaleProcessCoroutine());
    }


    private IEnumerator ScaleProcessCoroutine()
    {
        // 1. 1秒間待機
        yield return new WaitForSeconds(InitialDelayTime);

        // 2. 2秒かけてX軸を縮小させるアニメーションの準備
        startTime = Time.time;
        startScale = transform.localScale;
        targetScale = new Vector3(TargetXScale, startScale.y, startScale.z); 
        
        isScaleStarted = true;
    }

    void Update()
    {
        if (isScaleStarted)
        {
            float elapsed = Time.time - startTime;

            if (elapsed < ScaleDuration)
            {
                float t = elapsed / ScaleDuration;
                
                float newX = Mathf.Lerp(startScale.x, targetScale.x, t);
                transform.localScale = new Vector3(newX, startScale.y, startScale.z);
            }
            else
            {
                // アニメーション終了
                transform.localScale = targetScale;
                isScaleStarted = false;

                // 破壊処理の呼び出し
                if (photonView.IsMine)
                {
                    photonView.RPC("DestroyAndResetUI", RpcTarget.All, iconIndex);
                }
            }
        }
    }

    [PunRPC]
    private void DestroyAndResetUI(int index)
    {
        // 1. TerrainTouchPlacerの設置カウントを減らし、アイコンを再表示
        if (placer != null)
        {
            placer.DecreaseTouchCount();
            placer.photonView.RPC("SetBlockIconActive", RpcTarget.All, index, true);
        }

        // 2. ブロックを破壊
        PhotonNetwork.Destroy(gameObject);
    }
}