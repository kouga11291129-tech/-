using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

// 役割: Content以下のボタンを自動収集し、Flowからの指示を配る
public class WarpUIView : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button openWarpMenuButton;
    [SerializeField] private GameObject warpScrollView;
    [SerializeField] private Transform warpScrollContent; // これだけはInspectorで設定してください

    private ScrollRect _scrollRect;

    private List<WarpStageButton> _stageButtons = new List<WarpStageButton>();

    public Button OpenWarpMenuButton => openWarpMenuButton;

    public void Initialize()
    {

        _stageButtons = warpScrollContent.GetComponentsInChildren<WarpStageButton>(true)
            .OrderBy(b => b.transform.GetSiblingIndex())
            .ToList();
            
        _scrollRect = warpScrollView.GetComponent<ScrollRect>();
    }

    public void RefreshButtons(int highestStageId, System.Action<int> onClick)
    {

        for (int i = 0; i < _stageButtons.Count; i++)
        {
            // リストのインデックス ＝ ステージID として扱う
            int stageId = i;
            bool isUnlocked = stageId <= highestStageId;

            // 各ボタンに設定を流し込む
            _stageButtons[i].Setup(stageId, isUnlocked, onClick);
        }
    }

    public void BringStageToTop(int stageId)
    {
        // 指定されたボタンをリストの先頭（見た目の上）に移動
        if (stageId >= 0 && stageId < _stageButtons.Count)
        {
            _stageButtons[stageId].transform.SetAsFirstSibling();
        }
    }

    public void ResetScrollPosition()
    {
        _scrollRect.verticalNormalizedPosition = 1f;
    }

    

    
}