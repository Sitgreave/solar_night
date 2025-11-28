using System;
using UnityEngine;

[Serializable]
public class DialogueData
{
    public string Name;
    public Sprite Sprite;
    public ESide Side;
    [TextArea(2, 5)] public string Phrase;
}