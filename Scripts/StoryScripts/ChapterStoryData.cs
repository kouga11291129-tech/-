using UnityEngine;
using System.Collections.Generic;
using System;

[Serializable]
public class ChapterStoryData
{
    [Header("Phase Settings")]
    public string PhaseName = "Chapter"; // 管理用メモ

    [Header("Visuals")]
    public Sprite HimeSprite;
    public Sprite DaikuSprite;
    public string HimeDisplayName = "姫";
    public string DaikuDisplayName = "大工";

    [Header("Dialogues")]
    public List<DialogueData> Dialogues = new List<DialogueData>();
}