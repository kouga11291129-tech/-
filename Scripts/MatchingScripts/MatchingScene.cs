using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;
using Hashtable = ExitGames.Client.Photon.Hashtable;
using System.Collections;

public class MatchingScene : MonoBehaviourPunCallbacks
{
    [Header("UI References")]
    [SerializeField] private Text roomCodeText;
    [SerializeField] private InputField roomInputField;
    [SerializeField] private Button createButton;
    [SerializeField] private Button joinButton;
    [SerializeField] private Button prepareButton;
    [SerializeField] private Button selectStageButton;
    [SerializeField] private Button goButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private CanvasGroup goButtonCanvasGroup; // GoButtonのCanvasGroup参照
    [SerializeField] private GameObject joinRoomImage;
    [SerializeField] private Transform avatarContainer;
    [SerializeField] private GameObject scrollViewRoot;
    [SerializeField] private Text selectedStageText;
    [SerializeField] private Text suggestText;
    [SerializeField] private Transform contentTransform;
    [SerializeField] private GameObject connectingImage;
    [SerializeField] private GameObject notConnectingImage;
    
    [Header("Avatar Positions")]
    [SerializeField] private Vector2 masterClientPosition = new Vector2(800f, 240f);
    [SerializeField] private Vector2 otherClientPosition = new Vector2(805f, 20f);

    private const string STAGE_NAME_KEY = "StageName";
    private const string IS_READY_KEY = "IsReady";
    private const string LEVEL_KEY = "Level";
    private const string PLAYER_NAME_KEY = "PlayerName";
    private const string SELECTED_STAGE_ROOM_KEY = "SStage"; // ★追加: ルームプロパティ用のキー

    private GameObject localAvatar;
    private PhotonView localAvatarView;

    private Dictionary<int, Dictionary<int, bool>> playerClearData = new Dictionary<int, Dictionary<int, bool>>();
    private Dictionary<int, Dictionary<int, bool>> playerUnlockData = new Dictionary<int, Dictionary<int, bool>>();
    private Dictionary<int, int> playerLevels = new Dictionary<int, int>();

    private int isOnePlayerMode = 0;
    private Coroutine connectionTimeoutCoroutine;
    private Coroutine connectingSoundCoroutine; // ★追加: 接続中サウンド用のコルーチン参照
    
    private void Start()
    {
        SoundBGMManager.Instance.PlayMatchingBGM();
        connectingImage.SetActive(true);
        notConnectingImage.SetActive(true);

        isOnePlayerMode = PlayerPrefs.GetInt("IsOnePlayer", 0);
        PhotonNetwork.NickName = PlayerPrefs.GetString(PLAYER_NAME_KEY, $"Guest{Random.Range(100, 1000)}");
        
        // 修正: マルチプレイ時（一人プレイではない時）は、selectedStageTextの初期値を空にする
        if (isOnePlayerMode == 1)
        {
            string savedStage = PlayerPrefs.GetString(STAGE_NAME_KEY, "");
            selectedStageText.text = !string.IsNullOrEmpty(savedStage) ? savedStage : "";
        }
        else
        {
            selectedStageText.text = "";
        }

        if (exitButton != null) exitButton.onClick.AddListener(OnExitButtonClicked);

        if (PhotonNetwork.InRoom)
        {
            SetupRoomUI();
            if (PhotonNetwork.IsMasterClient)
            {
                TriggerAvatarPositionUpdate();
            }
        }
        else
        {
            if (!PhotonNetwork.IsConnected)
            {
                // 接続開始時にUIを更新し、タイムアウト監視を開始
                // SoundSEManager.Instance.PlayConnectingSound(); // 最初の音はコルーチン側で鳴らすためコメントアウト
                StartConnectingProcess(); // ★修正: 新しい開始処理を呼び出す
                PhotonNetwork.ConnectUsingSettings();
            }
            else
            {
                OnConnectedToMaster();
                
            }
            InitializeUIForLobby();
        }
    }

    // ★追加: 接続開始処理をまとめる
    private void StartConnectingProcess()
    {
        connectingImage.SetActive(true);
        notConnectingImage.SetActive(false);
        // 既存のコルーチンを停止
        if (connectionTimeoutCoroutine != null) StopCoroutine(connectionTimeoutCoroutine);
        if (connectingSoundCoroutine != null) StopCoroutine(connectingSoundCoroutine);
        
        // 新しいコルーチンを開始
        connectionTimeoutCoroutine = StartCoroutine(ConnectionTimeoutCheck());
        connectingSoundCoroutine = StartCoroutine(RepeatConnectingSound());
    }

    // ★追加: 3秒ごとに音を鳴らすコルーチン
    private IEnumerator RepeatConnectingSound()
    {
        // UIがアクティブな間、繰り返す
        while (connectingImage != null && connectingImage.activeSelf)
        {
            // まず1回音を鳴らす
            SoundSEManager.Instance.PlayConnectingSound();
            
            // 3秒待機
            yield return new WaitForSeconds(1.5f);
        }
    }
    
    private void InitializeUIForLobby()
    {
        if (isOnePlayerMode == 1)
        {
            createButton.gameObject.SetActive(false);
            joinButton.gameObject.SetActive(false);
            prepareButton.gameObject.SetActive(false);
            selectStageButton.gameObject.SetActive(true);
            goButton.interactable = true;
            if(goButtonCanvasGroup != null) goButtonCanvasGroup.alpha = 1f; // 1人プレイは不透明
            scrollViewRoot.SetActive(false);
        }
        else
        {
            createButton.interactable = PhotonNetwork.IsConnectedAndReady;
            joinButton.interactable = PhotonNetwork.IsConnectedAndReady;
            prepareButton.interactable = false;
            selectStageButton.interactable = false;
            goButton.interactable = false;
            if(goButtonCanvasGroup != null) goButtonCanvasGroup.alpha = 0f; // マルチプレイ初期は透明
            scrollViewRoot.SetActive(false);
            joinRoomImage.SetActive(false);
            if(roomCodeText) roomCodeText.text = "";
        }
    }
    
    private void SetupRoomUI()
    {
        if (isOnePlayerMode == 1)
        {
            goButton.interactable = true;
            if(goButtonCanvasGroup != null) goButtonCanvasGroup.alpha = 1f;
            selectStageButton.interactable = true;
            prepareButton.gameObject.SetActive(false);
            return;
        }
        
        joinRoomImage.SetActive(false);
        createButton.gameObject.SetActive(false);
        joinButton.gameObject.SetActive(false);
        prepareButton.interactable = true;
        selectStageButton.interactable = true;
        if(roomCodeText) roomCodeText.text = $"{PhotonNetwork.CurrentRoom.Name}";
        connectingImage.SetActive(false);
        notConnectingImage.SetActive(false);
        goButton.gameObject.SetActive(true);
        VibrationMng.ShortVibration();

        
        if (PhotonNetwork.IsMasterClient)
        {
            CheckIfAllReady();
        }
        else
        {
            // 他のクライアントも初期は透明・操作不可
            goButton.interactable = false;
            if(goButtonCanvasGroup != null) goButtonCanvasGroup.alpha = 0f;
        }
    }
    
    public override void OnJoinedRoom()
    {
        if (isOnePlayerMode == 1)
        {
            SetupRoomUI();
            return;
        }

        if (localAvatar == null)
        {
            SoundSEManager.Instance.PlayMatchingSound();
            localAvatar = PhotonNetwork.Instantiate("Avatar", Vector3.zero, Quaternion.identity);
            localAvatarView = localAvatar.GetComponent<PhotonView>();
            localAvatar.transform.SetParent(avatarContainer, false);
            localAvatar.transform.localScale = Vector3.one;

            // ★修正: マスタークライアントの場合、自身のアバターの位置をローカルで即座に設定
            if (PhotonNetwork.IsMasterClient)
            {
                RectTransform rt = localAvatar.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchoredPosition = masterClientPosition;
                }
            }
        }

        int playerLevel = PlayerPrefs.GetInt("Level", 1);
        Hashtable initialProps = new Hashtable
        {
            { IS_READY_KEY, false },
            { LEVEL_KEY, playerLevel }
        };
        PhotonNetwork.LocalPlayer.SetCustomProperties(initialProps);
        
        SetupRoomUI();
        SendOwnClearData();
        SendOwnUnlockData();

        // 修正: ルームプロパティを使って選択ステージを共有
        if (PhotonNetwork.IsMasterClient)
        {
            // 変更なし: アバターインスタンス化完了を待つため、遅延して位置更新をトリガー (他のプレイヤーのために必要)
            StartCoroutine(DelayedAvatarPositionUpdate());
            
            // マスタークライアントはPlayerPrefsからステージ名を読み込み、ルームプロパティに設定
            string savedStage = PlayerPrefs.GetString(STAGE_NAME_KEY, "");
            if (!string.IsNullOrEmpty(savedStage))
            {
                selectedStageText.text = savedStage;
                Hashtable roomProps = new Hashtable { { SELECTED_STAGE_ROOM_KEY, savedStage } };
                PhotonNetwork.CurrentRoom.SetCustomProperties(roomProps);
            }
        }
        else
        {
            // 非マスタークライアントはルームプロパティからステージ名を取得して反映
            if (PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(SELECTED_STAGE_ROOM_KEY, out object stageNameValue))
            {
                selectedStageText.text = (string)stageNameValue;
            }
            // 非マスタークライアント側は、マスターからのRPCで位置が設定されるのを待つ
        }
    }

    // 新規追加: 遅延させて位置更新をトリガーするコルーチン
    private IEnumerator DelayedAvatarPositionUpdate()
    {
        // アバターのインスタンス化と親子関係の設定が完了するまでわずかに待機
        yield return new WaitForSeconds(0.1f);
        TriggerAvatarPositionUpdate();
    }


    private void TriggerAvatarPositionUpdate()
    {
        // マスタークライアントから全クライアントに位置更新RPCを送信
        if (!PhotonNetwork.IsMasterClient) return;

        int masterActorNum = PhotonNetwork.MasterClient.ActorNumber;
        int otherActorNum = -1;

        foreach (Player p in PhotonNetwork.PlayerList)
        {
            if (!p.IsMasterClient)
            {
                otherActorNum = p.ActorNumber;
                break;
            }
        }
        
        // 修正: otherActorNumが-1の場合は、RPCを送らないようにする (1人だけのルームの場合は不要なRPCを避ける)
        if (PhotonNetwork.CurrentRoom.PlayerCount >= 2 || otherActorNum != -1)
        {
             photonView.RPC("RPC_SetAvatarPositions", RpcTarget.All, masterActorNum, otherActorNum);
        }
    }
    
    [PunRPC]
    private void RPC_SetAvatarPositions(int masterActorNum, int otherActorNum)
    {
        if (avatarContainer == null) return;

        // すべての子オブジェクト（アバター）に対して処理
        foreach (Transform avatarTransform in avatarContainer)
        {
            PhotonView pv = avatarTransform.GetComponent<PhotonView>();
            if (pv == null || pv.Owner == null) continue;

            RectTransform rt = avatarTransform.GetComponent<RectTransform>();
            if (rt == null) continue;

            if (pv.Owner.ActorNumber == masterActorNum)
            {
                rt.anchoredPosition = masterClientPosition;
            }
            else if (pv.Owner.ActorNumber == otherActorNum && otherActorNum != -1)
            {
                rt.anchoredPosition = otherClientPosition;
            }
        }
    }
    
    public void OnGoButtonClicked()
    {
        string selectedStage = selectedStageText.text;
        if (string.IsNullOrEmpty(selectedStage))
        {
            Debug.LogWarning("ステージが選択されていません。");
            return;
        }
        
        PlayerPrefs.SetString(STAGE_NAME_KEY, selectedStage);
        PlayerPrefs.Save();
        SoundSEManager.Instance.PlayPrepareSound();


        if (isOnePlayerMode == 1)
        {
            SceneManager.LoadScene(selectedStage);
            return;
        }

        if (PhotonNetwork.IsMasterClient)
        {
            photonView.RPC("RPC_LoadSelectedStage", RpcTarget.All, selectedStage);
        }
    }

    public override void OnConnectedToMaster()
    {
        // 接続成功したらConnectingImageとNotConnectingImageを非表示にする
        if (isOnePlayerMode == 0)
        {
            connectingImage.SetActive(false);
            notConnectingImage.SetActive(false);

        }
        
        // タイムアウト監視コルーチンを停止
        if (connectionTimeoutCoroutine != null)
        {
            StopCoroutine(connectionTimeoutCoroutine);
        }
        // ★修正: 接続中サウンドコルーチンを停止
        if (connectingSoundCoroutine != null)
        {
            StopCoroutine(connectingSoundCoroutine);
        }


        if (isOnePlayerMode == 1)
        {
            if (!PhotonNetwork.InRoom) CreateRoom();
            return;
        }
        createButton.interactable = true;
        joinButton.interactable = true;
    }

    public void CreateRoom()
    {
        string roomCode = Random.Range(100000, 1000000).ToString();
        StartCoroutine(ConnectedCodeNumBer());
        RoomOptions options = new RoomOptions { MaxPlayers = 2 };
        PhotonNetwork.CreateRoom(roomCode, options, TypedLobby.Default);
    }

    

    public void JoinRoom()
    {
        string roomCode = roomInputField.text.Trim();
        roomCode = ConvertFullWidthToHalfWidth(roomCode);
        if (!string.IsNullOrEmpty(roomCode))
        {
            PhotonNetwork.JoinRoom(roomCode);
        }
        

    }
    private string ConvertFullWidthToHalfWidth(string fullWidthText)
{
    if (string.IsNullOrEmpty(fullWidthText)) return fullWidthText;

    // 全角数字と半角数字のマッピング
    var map = new Dictionary<char, char>
    {
        {'０', '0'}, {'１', '1'}, {'２', '2'}, {'３', '3'}, {'４', '4'},
        {'５', '5'}, {'６', '6'}, {'７', '7'}, {'８', '8'}, {'９', '9'}
    };

    System.Text.StringBuilder sb = new System.Text.StringBuilder();
    foreach (char c in fullWidthText)
    {
        if (map.ContainsKey(c))
        {
            sb.Append(map[c]);
        }
        else
        {
            // 数字以外の文字はそのまま追加
            sb.Append(c);
        }
    }

    return sb.ToString();
}

    public override void OnCreatedRoom()
    {
        roomCodeText.text = $"{PhotonNetwork.CurrentRoom.Name}";
        
    }
    
    public void OnPrepareButtonClicked()
    {
        bool currentReadyState = PhotonNetwork.LocalPlayer.CustomProperties.ContainsKey(IS_READY_KEY)
            ? (bool)PhotonNetwork.LocalPlayer.CustomProperties[IS_READY_KEY]
            : false;
        
        Hashtable newProps = new Hashtable { { IS_READY_KEY, !currentReadyState } };
        PhotonNetwork.LocalPlayer.SetCustomProperties(newProps);
        SoundSEManager.Instance.PlayPrepareSound();
    }

    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        if (changedProps.ContainsKey(IS_READY_KEY))
        {
            bool isReady = (bool)changedProps[IS_READY_KEY];

            if (avatarContainer == null) return;

            foreach (Transform avatarTransform in avatarContainer)
            {
                PhotonView pv = avatarTransform.GetComponent<PhotonView>();
                if (pv != null && pv.Owner.ActorNumber == targetPlayer.ActorNumber)
                {
                    AvatarReady ar = avatarTransform.GetComponent<AvatarReady>();
                    if (ar != null)
                    {
                        ar.GetComponent<PhotonView>().RPC("UpdateReadyTextRPC", RpcTarget.All, isReady);
                    }
                    break;
                }
            }
            
            if (PhotonNetwork.IsMasterClient)
            {
                CheckIfAllReady();
            }
        }
    }
    
    public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
    {
        // ルームプロパティが更新されたとき（主に非マスタークライアントのステージ表示更新用）
        if (!PhotonNetwork.IsMasterClient && propertiesThatChanged.ContainsKey(SELECTED_STAGE_ROOM_KEY))
        {
            selectedStageText.text = (string)propertiesThatChanged[SELECTED_STAGE_ROOM_KEY];
        }
    }


    private void CheckIfAllReady()
    {
        if (!PhotonNetwork.IsMasterClient || isOnePlayerMode == 1) return;
        
        // プレイヤーが揃っていない場合
        if (PhotonNetwork.CurrentRoom.PlayerCount < 2)
        {
            goButton.interactable = false;
            if(goButtonCanvasGroup != null) goButtonCanvasGroup.alpha = 0f; 
            return;
        }
        
        // 誰かが準備できていない場合
        foreach (Player p in PhotonNetwork.PlayerList)
        {
            if (!p.CustomProperties.TryGetValue(IS_READY_KEY, out object isReadyValue) || !(bool)isReadyValue)
            {
                goButton.interactable = false;
                if(goButtonCanvasGroup != null) goButtonCanvasGroup.alpha = 0f; 
                return;
            }
        }
        
        // 全員準備完了
        goButton.interactable = true;
        if(goButtonCanvasGroup != null) goButtonCanvasGroup.alpha = 1f; 
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        SoundSEManager.Instance.PlayMatchingSound();
        if (PhotonNetwork.IsMasterClient)
        {
            // 変更: 新しいプレイヤーのアバターインスタンス化を待つため、少し遅延させる
            StartCoroutine(DelayedAvatarPositionUpdate());
            CheckIfAllReady();
        }
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            TriggerAvatarPositionUpdate();
            CheckIfAllReady();
        }
    }
    
    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            TriggerAvatarPositionUpdate();
        }
    }
    
    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.LogWarning($"部屋作成失敗: {message}。再試行します。");
        CreateRoom();
    }

    [PunRPC]
    private void RPC_ReceiveLevel(int actorNumber, int level)
    {
        playerLevels[actorNumber] = level;
    }

    private void SendOwnClearData()
    {
        int actorNumber = PhotonNetwork.LocalPlayer.ActorNumber;
        int stageButtonCount = contentTransform.childCount; 
        for (int i = 0; i < stageButtonCount; i++)
        {
            bool isClear = PlayerPrefs.GetInt($"Stage{i}_Clear", 0) == 1;
            photonView.RPC("RPC_ReceiveClearData", RpcTarget.AllBuffered, actorNumber, i, isClear);
        }
    }

    [PunRPC]
    private void RPC_ReceiveClearData(int actorNumber, int stageIndex, bool isClear)
    {
        if (!playerClearData.ContainsKey(actorNumber))
            playerClearData[actorNumber] = new Dictionary<int, bool>();
        playerClearData[actorNumber][stageIndex] = isClear;
    }

    private void SendOwnUnlockData()
    {
        int actorNumber = PhotonNetwork.LocalPlayer.ActorNumber;
        int stageButtonCount = contentTransform.childCount;
        for (int i = 11; i < stageButtonCount; i++)
        {
            bool isUnlocked = PlayerPrefs.GetInt($"Stage{i}_Unlocked", 0) == 1;
            if (isUnlocked)
            {
                photonView.RPC("RPC_ReceiveUnlockData", RpcTarget.OthersBuffered, actorNumber, i, isUnlocked);
            }
        }
    }

    [PunRPC]
    private void RPC_ReceiveUnlockData(int actorNumber, int stageIndex, bool isUnlocked)
    {
        if (!playerUnlockData.ContainsKey(actorNumber))
            playerUnlockData[actorNumber] = new Dictionary<int, bool>();
        playerUnlockData[actorNumber][stageIndex] = isUnlocked;
    }
    
    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.LogWarning($"部屋参加失敗: {message}");
    }

    public void ShowJoinImageButton()
    {
        joinRoomImage.SetActive(true);
    }

    public void OnSelectStageButtonClicked()
    {
        if (scrollViewRoot.activeSelf)
        {
            scrollViewRoot.SetActive(false);
            return;
        }
        
        scrollViewRoot.SetActive(true);
        // photonView.IsMineは不要（このスクリプトはプレイヤーアバターではなくMatchingSceneのオブジェクトにアタッチされているため）
        SoundSEManager.Instance.PlayStageChooseButtonSound();

        int localId = PhotonNetwork.LocalPlayer.ActorNumber;
        int masterId = PhotonNetwork.IsMasterClient ? localId : (PhotonNetwork.MasterClient != null ? PhotonNetwork.MasterClient.ActorNumber : -1);
        int otherId = -1;
        if(PhotonNetwork.CurrentRoom.PlayerCount > 1)
        {
            otherId = PhotonNetwork.IsMasterClient 
                ? (PhotonNetwork.PlayerListOthers.Length > 0 ? PhotonNetwork.PlayerListOthers[0].ActorNumber : -1) 
                : (PhotonNetwork.MasterClient != null ? PhotonNetwork.MasterClient.ActorNumber : -1);
        }

        if (isOnePlayerMode == 0 && (masterId == -1 || otherId == -1) && PhotonNetwork.CurrentRoom.PlayerCount > 1) return;

        List<Transform> buttons = contentTransform.Cast<Transform>().ToList();
        buttons = buttons.OrderBy(b => int.Parse(b.name.Split('(', ')')[1])).ToList();
        
        int highestJointlyClearedIndex = -1;
        int highestClearedIndex = -1;
        int firstPlayableUnclearedIndex = -1;
        int priorityTargetIndex = -1;

        if (isOnePlayerMode == 0)
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                // masterIdとlocalIdが同一人物の場合があるため、GetClearStatusで確認
                bool jointlyCleared = GetClearStatus(i, masterId, localId);
                if (jointlyCleared)
                {
                    highestJointlyClearedIndex = i;
                }
                else
                {
                    break;
                }
            }

            int nextStageIndex = highestJointlyClearedIndex + 1;
            if (nextStageIndex >= 11 && nextStageIndex < buttons.Count)
            {
                bool localUnlocked = PlayerPrefs.GetInt($"Stage{nextStageIndex}_Unlocked", 0) == 1;
                bool otherUnlocked = playerUnlockData.ContainsKey(otherId) && playerUnlockData[otherId].ContainsKey(nextStageIndex) && playerUnlockData[otherId][nextStageIndex];
                
                if (localUnlocked || otherUnlocked)
                {
                    priorityTargetIndex = nextStageIndex;
                }
            }
        }

        for (int i = 0; i < buttons.Count; i++)
        {
            bool isPlayable = IsStagePlayable(i, masterId, localId, otherId);
            Button btn = buttons[i].GetComponent<Button>();
            btn.interactable = isPlayable;
            
            bool isCleared = GetClearStatus(i, masterId, localId);

            if (isCleared) highestClearedIndex = i;
            else if (isPlayable && firstPlayableUnclearedIndex == -1) firstPlayableUnclearedIndex = i;
            
            int index = i;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnStageButtonClicked(index));
            buttons[i].Find("StageText").GetComponent<Text>().text = $"Stage{index}";
            UpdateStageTexts(buttons[i], index, masterId, localId);
        }

        int targetIndexToShow = -1;
        if (priorityTargetIndex != -1) targetIndexToShow = priorityTargetIndex;
        else if (firstPlayableUnclearedIndex != -1) targetIndexToShow = firstPlayableUnclearedIndex;
        else if (highestClearedIndex != -1) targetIndexToShow = highestClearedIndex;
        
        if (targetIndexToShow != -1 && targetIndexToShow < buttons.Count)
        {
            buttons[targetIndexToShow].SetAsFirstSibling();
        }
    }
    
    private bool IsStagePlayable(int stageIndex, int masterId, int localId, int otherId)
    {
        if (stageIndex == 0) return true;
        
        // 1つ前のステージが共同クリアされているか
        if (!GetClearStatus(stageIndex - 1, masterId, localId)) return false;

        if (stageIndex >= 11)
        {
            if (isOnePlayerMode == 1)
            {
                if (PlayerPrefs.GetInt($"Stage{stageIndex}_Unlocked", 0) != 1) return false;
            }
            else
            {
                bool localUnlocked = PlayerPrefs.GetInt($"Stage{stageIndex}_Unlocked", 0) == 1;
                bool otherUnlocked = playerUnlockData.ContainsKey(otherId) && playerUnlockData[otherId].ContainsKey(stageIndex) && playerUnlockData[otherId][stageIndex];

                if (!localUnlocked && !otherUnlocked)
                {
                    return false;
                }
            }
        }

        return true;
    }
    
    private bool GetClearStatus(int stageIndex, int masterId, int localId)
    {
        if (isOnePlayerMode == 1)
        {
            return PlayerPrefs.GetInt($"Stage{stageIndex}_Clear", 0) == 1;
        }
        else
        {
            bool masterClear = playerClearData.ContainsKey(masterId) && playerClearData[masterId].ContainsKey(stageIndex) && playerClearData[masterId][stageIndex];
            bool localClear = playerClearData.ContainsKey(localId) && playerClearData[localId].ContainsKey(stageIndex) && playerClearData[localId][stageIndex];
            // マルチプレイでは、マスターとローカルの両方がクリアしている必要がある
            return masterClear && localClear;
        }
    }

    private void UpdateStageTexts(Transform buttonTransform, int index, int masterId, int localId)
    {
        if (isOnePlayerMode == 1)
        {
            bool localClear = PlayerPrefs.GetInt($"Stage{index}_Clear", 0) == 1;
            SetText(buttonTransform, "CliantMasterText", localClear ? "Clear" : "Not Clear");
            SetText(buttonTransform, "LocalPlayerText", "", false);
        }
        else
        {
            bool masterClearStatus = playerClearData.ContainsKey(masterId) && playerClearData[masterId].ContainsKey(index) && playerClearData[masterId][index];
            bool localClearStatus = playerClearData.ContainsKey(localId) && playerClearData[localId].ContainsKey(index) && playerClearData[localId][index];
            SetText(buttonTransform, "CliantMasterText", masterClearStatus ? "Clear" : "Not Clear");
            SetText(buttonTransform, "LocalPlayerText", localClearStatus ? "Clear" : "Not Clear", true);
        }
    }

    private void SetText(Transform parent, string childName, string text, bool? isActive = null)
    {
        Transform child = parent.Find(childName);
        if (child == null) return;
        Text uiText = child.GetComponent<Text>();
        if (uiText != null) uiText.text = text;
        if (isActive.HasValue) child.gameObject.SetActive(isActive.Value);
    }

    private void OnStageButtonClicked(int index)
    {
        string stageName = $"Stage{index}";
        PlayerPrefs.SetString(STAGE_NAME_KEY, stageName);
        SoundSEManager.Instance.PlayStageChooseButtonSound();
        if (isOnePlayerMode == 1)
        { RPC_UpdateSelectedStageText(index); return; }
        
        if (PhotonNetwork.IsMasterClient)
        { 
            // ★追加: マスタークライアントはステージ選択時にルームプロパティを更新する
            Hashtable roomProps = new Hashtable { { SELECTED_STAGE_ROOM_KEY, stageName } };
            PhotonNetwork.CurrentRoom.SetCustomProperties(roomProps);
            
            photonView.RPC("RPC_UpdateSelectedStageText", RpcTarget.AllBuffered, index);
        }
        else
        { 
            photonView.RPC("RPC_UpdateSuggestText", RpcTarget.All, index); 
        }
    }

    [PunRPC]
    private void RPC_UpdateSelectedStageText(int index)
    {
        selectedStageText.text = $"Stage{index}";
        scrollViewRoot.SetActive(false);
    }

    [PunRPC]
    private void RPC_UpdateSuggestText(int index)
    {
        suggestText.text = $"提案:Stage{index}";
        scrollViewRoot.SetActive(false);
    }

    [PunRPC]
    private void RPC_LoadSelectedStage(string stageName)
    {
        PhotonNetwork.CurrentRoom.IsOpen = false;
        SceneManager.LoadScene(stageName);
    }


    IEnumerator ConnectedCodeNumBer()
    {
        yield return new WaitForSeconds(0.7f);
        connectingImage.SetActive(false);
        notConnectingImage.SetActive(false);
    }
    
    public override void OnDisconnected(DisconnectCause cause)
    {
        // 接続失敗時にConnectingImageを非表示にし、NotConnectingImageを表示する
        connectingImage.SetActive(true);
        notConnectingImage.SetActive(true);
        // SoundSEManager.Instance.PlayConnectingSound(); // 最初の音はコルーチン側で鳴らすためコメントアウト
        
        // 既存のコルーチンを停止して、再接続試行中の音を鳴らし始める
        if (connectionTimeoutCoroutine != null)
        {
            StopCoroutine(connectionTimeoutCoroutine);
        }
        StartConnectingProcess(); // ★修正: 再接続処理（音の繰り返しも含む）を呼び出す
    }

    public void OnExitButtonClicked()
    {
        // ★修正: Disconnect時に音のコルーチンを停止
        if (connectingSoundCoroutine != null)
        {
            StopCoroutine(connectingSoundCoroutine);
        }
        // UIを非表示に
        connectingImage.SetActive(false);
        notConnectingImage.SetActive(false);
        
        PhotonNetwork.Disconnect();
        SceneTransition.Instance.ShowScene("MenuScene");
        PlayerPrefs.SetInt("NonConsumeStamina",1);
        PlayerPrefs.Save();
        
    }

    public override void OnLeftRoom()
    {
        
    }
    
    private IEnumerator ConnectionTimeoutCheck()
    {
        // 4秒待機
        Debug.Log("4秒間接続を試みます...");
        yield return new WaitForSeconds(4.0f);

        // 4秒経過してもまだ接続されていない場合
        if (!PhotonNetwork.IsConnected)
        {
            // 接続試行を中止し、UIを更新
            PhotonNetwork.Disconnect();
            // Disconnect時にOnDisconnectedが呼ばれ、そこで再度StartConnectingProcess()が呼ばれるため、ここでは処理を任せる
        }
    }
}