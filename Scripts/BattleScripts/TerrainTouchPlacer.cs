using UnityEngine;
using Photon.Pun;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Linq; 

public class TerrainTouchPlacer : MonoBehaviourPun
{
    [Header("設定オブジェクト")]
    public GameObject terrainBlockPrefab;
    public Collider2D placementAreaCollider;

    [Header("回転設定")]
    public float rotationSpeed = 90f;

    [Header("最大設置数 & 表示アイコン")]
    public int maxPlacements = 2;
    public GameObject[] blockIcons;

    private GameObject currentPreview;
    private bool isTouchingInsideArea = false;
    public int touchCount = 0;

    private bool isRotatingLeft = false;
    private bool isRotatingRight = false;
    public GameObject rotateLeftButton;
    public GameObject rotateRightButton;
    // ★修正: publicにしてTerrainBlockAutoDestroyからアクセス可能にする
    public int IsOnePlayer; 

    // ブロック設置に使われている指のIDを追跡
    private int activePlacementTouchId = -1; 
    private Quaternion currentRotation = Quaternion.identity;


    void Start()
    {
        IsOnePlayer = PlayerPrefs.GetInt("IsOnePlayer", 0);
        
        // マスタークライアントかつマルチプレイの場合、回転ボタンを非表示
        // ※ IsOnePlayer == 0 はマルチプレイ
        if (PhotonNetwork.IsMasterClient && IsOnePlayer == 0)
        {
            rotateLeftButton.SetActive(false);
            rotateRightButton.SetActive(false);
            // ※ returnしないことで、回転ボタン非表示以外の初期化は続行
        }
        
        // 初期回転を設定 (Start時点では currentPreview は null のはずなので、これは冗長だが残しておく)
        if (currentPreview != null)
        {
            currentRotation = currentPreview.transform.rotation;
        }
    }

    void Update()
    {
        // マルチプレイでマスタークライアントは設置操作をしない (自身が操作するプレイヤーとして扱わない)
        if (PhotonNetwork.IsMasterClient && IsOnePlayer == 0) return;

        HandleBlockPlacement();
        HandleRotation();
    }

    private void HandleBlockPlacement()
    {
        // まだブロックを設置できるかどうか
        if (touchCount >= maxPlacements) return;

        bool isMasterClient = PhotonNetwork.IsMasterClient && IsOnePlayer == 0;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            
            // ----------------------------------------------------
            // 1. Began処理 (ブロック生成) - 修正箇所
            // ----------------------------------------------------
            
            // activePlacementTouchIdが未設定かつ、タップ開始時
            if (activePlacementTouchId == -1 && touch.phase == TouchPhase.Began)
            {
                if (EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                {
                    continue; // UI上のタッチは無視
                }

                Vector3 worldPos = Camera.main.ScreenToWorldPoint(touch.position);
                worldPos.z = 0f;

                // 設置エリア内のタッチか判定
                if (placementAreaCollider.OverlapPoint(worldPos))
                {
                    activePlacementTouchId = touch.fingerId; 
                    
                    // プレビュー生成
                    currentPreview = PhotonNetwork.Instantiate(terrainBlockPrefab.name, worldPos, currentRotation);
                    
                    PhotonView pv = currentPreview.GetComponent<PhotonView>();
                    
                    // ★★★ 修正箇所: タッチ開始時にマスタークライアント側のみ非表示にする ★★★
                    if (isMasterClient)
                    {
                        // マスタークライアント自身は非表示
                        currentPreview.SetActive(false); 
                    }
                    // ★★★ 修正箇所はここまで ★★★

                    // マルチプレイ時、他のクライアントにプレビューとして表示を指示
                    if (pv != null && IsOnePlayer == 0)
                    {
                        // 非マスタークライアントにのみ表示を指示（非マスターは生成されたら表示）
                        // ※ 注意: RPC_SetPreviewVisibilityの実装が、生成直後の初期化も兼ねる必要があります
                        pv.RPC("RPC_SetPreviewVisibility", RpcTarget.Others, true); 
                    }
                }
                
                // Began処理が終わったら、このフレームの他の処理はスキップして次のタッチへ
                continue;
            }

            // ----------------------------------------------------
            // 2. Moved/Ended/Canceled 処理 (プレビュー操作と確定) - 修正箇所
            // ----------------------------------------------------
            
            // プレビューが存在しない、またはこの指で開始されたものでなければスキップ
            if (currentPreview == null || touch.fingerId != activePlacementTouchId) continue; 

            Vector3 currentWorldPos = Camera.main.ScreenToWorldPoint(touch.position);
            currentWorldPos.z = 0f;
            
            // Moved処理
            if (touch.phase == TouchPhase.Moved)
            {
                currentPreview.transform.position = currentWorldPos;
            }
            // Ended処理 (短いタップでもBeganの直後にこれが実行されればブロックが確定される)
            else if (touch.phase == TouchPhase.Ended)
            {
                // 最終位置を確定
                currentPreview.transform.position = currentWorldPos;
                Quaternion rotation = currentPreview.transform.rotation;
                
                GameObject placedBlock = currentPreview;
                PhotonView placedBlockPhotonView = placedBlock.GetComponent<PhotonView>();
                
                // ★★★ 修正箇所: Ended時に最初にマスター側で表示を有効にする ★★★
                if (isMasterClient)
                {
                    placedBlock.SetActive(true);
                }
                // ★★★ 修正箇所はここまで ★★★

                // ★★★ 修正箇所: その後、全クライアントで表示を有効にするRPCを呼び出す ★★★
                // 確定処理として、全てのクライアントで正式なブロックとして表示
                placedBlockPhotonView.RPC("RPC_SetPreviewVisibility", RpcTarget.All, true);
                // ★★★ 修正箇所はここまで ★★★

                // コライダー設定を全クライアントに同期 (IsTriggerをfalseにする想定)
                placedBlockPhotonView.RPC("SetColliderTriggerState", RpcTarget.All, false);
                photonView.RPC("SetBlockCollider", RpcTarget.All, placedBlockPhotonView.ViewID, false);


                TerrainBlockAutoDestroy blockScript = placedBlock.GetComponent<TerrainBlockAutoDestroy>();
                if (blockScript != null)
                {
                    blockScript.iconIndex = touchCount;
                    blockScript.placer = this;
                    // ブロックの縮小（破壊）プロセスを開始
                    placedBlockPhotonView.RPC("RPC_StartShrinking", RpcTarget.All); 
                }

                // UIアイコンの状態を全クライアントに同期
                photonView.RPC("SetBlockIconActive", RpcTarget.All, touchCount, false);

                if (touchCount < blockIcons.Length)
                    blockIcons[touchCount].SetActive(false);

                // 初期化とカウントアップ
                touchCount++;
                currentPreview = null;
                activePlacementTouchId = -1; // ロック解除
                currentRotation = rotation; // 最後に設置した回転を保持
            }
            // Canceled処理
            else if (touch.phase == TouchPhase.Canceled)
            {
                // ... (Canceled処理は変更なし)
                if (currentPreview != null)
                {
                    // キャンセルされたらプレビューを破棄
                    PhotonNetwork.Destroy(currentPreview);
                }
                currentPreview = null;
                activePlacementTouchId = -1; // ロック解除
            }
        }
    }

    private void HandleRotation()
    {
        // プレビューブロックの回転処理
        if (currentPreview != null)
        {
            float rotationAmount = 0f;

            // デバッグ用キー操作
            if (Input.GetKey(KeyCode.K)) rotationAmount += rotationSpeed * Time.deltaTime;
            if (Input.GetKey(KeyCode.J)) rotationAmount -= rotationSpeed * Time.deltaTime;
            
            // UIボタン操作
            if (isRotatingRight) rotationAmount += rotationSpeed * Time.deltaTime;
            if (isRotatingLeft) rotationAmount -= rotationSpeed * Time.deltaTime;

            if (rotationAmount != 0f)
            {
                currentPreview.transform.Rotate(0f, 0f, rotationAmount);
                currentRotation = currentPreview.transform.rotation; 
            }
        }
    }

    // --- RPCs ---

    [PunRPC]
    public void SetBlockIconActive(int index, bool isActive)
    {
        if (index >= 0 && index < blockIcons.Length)
        {
            blockIcons[index].SetActive(isActive);
        }
    }
    
    [PunRPC]
    public void SetBlockCollider(int viewID, bool isTrigger)
    {
        PhotonView targetView = PhotonView.Find(viewID);
        if (targetView != null)
        {
            Collider2D placedCollider = targetView.GetComponent<Collider2D>();
            if (placedCollider != null)
            {
                placedCollider.isTrigger = isTrigger;
            }
        }
    }
    
    // --- ボタンコールバック ---

    public void StartRotateLeft() => isRotatingLeft = true;
    public void StopRotateLeft() => isRotatingLeft = false;
    public void StartRotateRight() => isRotatingRight = true;
    public void StopRotateRight() => isRotatingRight = false;

    public void DecreaseTouchCount()
    {
        // ブロックが破壊されたときに、設置可能数を回復させるためのメソッド
        touchCount = Mathf.Max(0, touchCount - 1);
    }
}