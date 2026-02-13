using UnityEngine;
using System;

[Serializable]
public class DialogueData
{
    public enum Speaker { Hime, Daiku }
    public Speaker speaker;
    [TextArea(3, 10)]
    public string text;
}