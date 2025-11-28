using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueController : MonoBehaviour
{
    public static DialogueController Instance;
    [SerializeField] private RectTransform _leftBeginPoint;
    [SerializeField] private RectTransform _leftFinalPoint;
    [SerializeField] private RectTransform _rightBeginPoint;
    [SerializeField] private RectTransform _rightFinalPoint;
    [SerializeField] private Image _leftImage;
    [SerializeField] private Image _rightImage;
    [SerializeField] private TMP_Text _dialogueText;
    [SerializeField] private float _speed;
    [SerializeField] private DialogueBundle _data;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}

[System.Serializable]
public class Dialogue
{
    public string Id;
    public string Name;
    public string Phrase;
    public Sprite Sprite;
}