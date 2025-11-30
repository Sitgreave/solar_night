using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Minigames.Views.Buttons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueController : MonoBehaviour
{
    [Header("Positions")] [SerializeField] private RectTransform _leftBeginPoint;
    [SerializeField] private RectTransform _leftFinalPoint;
    [SerializeField] private RectTransform _rightBeginPoint;
    [SerializeField] private RectTransform _rightFinalPoint;
    [Header("Images")] [SerializeField] private Image _leftImage;
    [SerializeField] private Image _rightImage;
    [Header("UI")] [SerializeField] private TMP_Text _dialogueText;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private float _speed = 0.02f;
    [SerializeField] private ObservedButton _button;
    [SerializeField] private CanvasGroup _canvasGroup;
    [Header("Data")] [SerializeField] private DialogueBundle _dialogueBundle;
    private CancellationTokenSource _typingCts;
    [SerializeField] private DialogueSequence _currentSequence = new DialogueSequence();
    private int _currentIndex;
    private bool _awaitNextClick;
    private readonly Dictionary<ESide, DialogueData> _lastCharacter = new();

    // ======================================================================
    // INIT
    // ======================================================================

    private void Awake()
    {
        _button.Clicked += Next;
        _currentSequence = new DialogueSequence();
    }

    // ======================================================================
    // PUBLIC API
    // ======================================================================
    public int SequenceCount()
    {
        var stepsExist = _currentSequence.Steps is { Count: > 0 };
        return stepsExist ? _currentSequence.Steps.Count : 0;
    }

    public UniTask ShowSequence(int id)
    {
        gameObject.SetActive(true);
        _canvasGroup.alpha = 0f;
        _canvasGroup.DOFade(1f, 0.3f);

        _currentSequence = _dialogueBundle.GetDialogueSequence(id);
        _currentIndex = 0;

        _dialogueText.text = "";
        _nameText.text = "";
        _nameText.gameObject.SetActive(false);

        _leftImage.gameObject.SetActive(false);
        _rightImage.gameObject.SetActive(false);

        return RunCurrent();
    }

    // ======================================================================
    // BUTTON LOGIC
    // ======================================================================

    public void Next()
    {
        // 1. Если идёт тайпинг — скип
        if (!_awaitNextClick)
        {
            Skip();
            return;
        }

        // 2. Тайпинг завершён — продолжаем
        _awaitNextClick = false;

        // 3. Если последняя реплика — закрыть
        if (_currentIndex >= _currentSequence.Steps.Count - 1)
        {
            CloseDialogue();
        }
    }

    public void Skip()
    {
        _typingCts?.Cancel();
    }

    // ======================================================================
    // SEQUENCE LOOP
    // ======================================================================

    private async UniTask RunCurrent()
    {
        while (_currentIndex < _currentSequence?.Steps?.Count)
        {
            var step = _currentSequence.Steps[_currentIndex];

            await ShowDialogue(step);
            _currentIndex++;

            if (_currentIndex >= _currentSequence.Steps.Count)
                break;
        }

        PlayerStats.LastDialogueId++;
    }

    private async UniTask ShowDialogue(DialogueData step)
    {
        await UpdateCharacter(step);
        UpdateName(step);

        await TypeText(step.Phrase);

        _awaitNextClick = true;
        await UniTask.WaitUntil(() => !_awaitNextClick);
    }

    private void OnDestroy()
    {
        _button.Clicked -= Next;
    }
    // ======================================================================
    // NAME UI
    // ======================================================================

    private void UpdateName(DialogueData step)
    {
        if (_nameText == null)
            return;

        if (string.IsNullOrWhiteSpace(step.Name))
        {
            _nameText.text = "";
            _nameText.gameObject.SetActive(false);
            return;
        }

        if (!_nameText.gameObject.activeSelf)
            _nameText.gameObject.SetActive(true);

        _nameText.DOFade(0f, 0.1f)
                .OnComplete(() =>
                {
                    _nameText.text = step.Name;
                    _nameText.DOFade(1f, 0.1f);
                });
    }

    // ======================================================================
    // CHARACTER HANDLING
    // ======================================================================

    private async UniTask UpdateCharacter(DialogueData data)
    {
        var hasPrev = _lastCharacter.TryGetValue(data.Side, out var prev);
        var same = hasPrev && prev.Name == data.Name;

        if (!same && hasPrev)
            await HideCharacter(GetImage(prev.Side));

        if (!same)
        {
            _lastCharacter[data.Side] = data;

            var img = GetImage(data.Side);
            img.sprite = data.Sprite;
            img.SetNativeSize();

            await ShowCharacter(data.Side);
            HighlightActiveCharacter(data.Side);
        }
        else
        {
            HighlightActiveCharacter(data.Side);
        }
    }

    private async UniTask ShowCharacter(ESide side)
    {
        var img = GetImage(side);
        var rect = img.rectTransform;

        var begin = side == ESide.Left ? _leftBeginPoint : _rightBeginPoint;
        var final = side == ESide.Left ? _leftFinalPoint : _rightFinalPoint;

        float fixedY = final.anchoredPosition.y;
        rect.anchoredPosition = new Vector2(begin.anchoredPosition.x, fixedY);

        img.color = Color.white;
        rect.gameObject.SetActive(true);

        var seq = DOTween.Sequence();
        seq.Append(rect.DOAnchorPosX(final.anchoredPosition.x, 0.3f).SetEase(Ease.OutCubic));
        seq.Join(rect.DOScale(1f, 0.3f).From(0.85f));

        await seq.AsyncWaitForCompletion();
    }

    private async UniTask HideCharacter(Image img)
    {
        var rect = img.rectTransform;

        var seq = DOTween.Sequence();
        seq.Append(img.DOFade(0f, 0.2f));
        seq.Join(rect.DOScale(0.8f, 0.2f));
        await seq.AsyncWaitForCompletion();

        rect.localScale = Vector3.one;
        img.color = Color.white;
        img.gameObject.SetActive(false);
    }

    private void HighlightActiveCharacter(ESide activeSide)
    {
        const float activeAlpha = 1f;
        const float inactiveAlpha = 0.55f;

        if (_leftImage.gameObject.activeSelf)
            _leftImage.DOFade(activeSide == ESide.Left ? activeAlpha : inactiveAlpha, 0.25f);

        if (_rightImage.gameObject.activeSelf)
            _rightImage.DOFade(activeSide == ESide.Right ? activeAlpha : inactiveAlpha, 0.25f);
    }

    private Image GetImage(ESide side)
        => side == ESide.Left ? _leftImage : _rightImage;

    // ======================================================================
    // TYPING
    // ======================================================================

    private async UniTask TypeText(string text)
    {
        _typingCts?.Cancel();
        _typingCts = new CancellationTokenSource();

        _dialogueText.text = "";

        for (int i = 0; i < text.Length; i++)
        {
            if (_typingCts.IsCancellationRequested)
            {
                _dialogueText.text = text;
                return;
            }

            _dialogueText.text += text[i];
            await UniTask.Delay(TimeSpan.FromSeconds(_speed));
        }
    }

    // ======================================================================
    // CLOSE
    // ======================================================================

    private void CloseDialogue()
    {
        _dialogueText.text = "";
        _nameText.text = "";
        _nameText.gameObject.SetActive(false);

        _leftImage.gameObject.SetActive(false);
        _rightImage.gameObject.SetActive(false);

        _currentIndex = _currentSequence.Steps.Count;

        _canvasGroup.DOFade(0f, 0.3f)
                .SetEase(Ease.OutCubic)
                .OnComplete(() => gameObject.SetActive(false));
    }
}