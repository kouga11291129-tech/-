using UnityEngine;
using System.Collections.Generic;
// ScriptableObject自動生成
[AutoCreateAsset]
public class MenuTutorialWriterUI : ScriptableObject
{
    [System.Serializable]

    public struct PageData
    {
        [Header("説明テキスト")]
        [TextArea(3, 10)]
        public string DescriptionText;

        [Header("メイン画像 位置")]
        public Vector2 TutorialExplainImagePos;

        [Header("説明パネル 位置")]
        public Vector2 DescriptionPanelPosition;
    }

    [Header("ページデータリスト")]
    public List<PageData> Pages = new List<PageData>();
}