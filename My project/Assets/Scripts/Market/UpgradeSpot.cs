using UnityEngine;
using TMPro;
using DefaultNamespace.Upgrade;

[RequireComponent(typeof(Collider2D))]
public class UpgradeSpot : MonoBehaviour
{
    [Header("Setup")] public EUpgradeType UpgradeType;
    public UpgradeData UpgradeData;
    public SpriteRenderer Renderer;
    public TMP_Text PriceLabel;
    [Header("Colors")] public Color NormalColor = Color.white;
    public Color HoverColor = new Color(1f, 1f, 1f, 0.85f);
    public Color DisabledColor = new Color(0.6f, 0.6f, 0.6f, 0.5f);
    private Camera _cam;
    private bool _hover;

    private void Start()
    {
        _cam = Camera.main;
        UpdateVisual();
    }

    private void Update()
    {
        UpdateVisual(); // ← вот это нужно, чтобы реагировать мгновенно
        UpdateHover();
        HandleClick();
    }

    // ===========================================================
    //                        ОБНОВЛЕНИЕ ЦЕНЫ
    // ===========================================================
    private void UpdateVisual()
    {
        int cost = UpgradeData.GetNextCost(UpgradeType);

        // если больше нет уровней
        if (cost < 0)
        {
            PriceLabel.text = "MAX";
            Renderer.color = DisabledColor;
            return;
        }

        // обычная цена
        PriceLabel.text = cost.ToString();

        // проверка денег
        bool canBuy = PlayerStats.Money >= cost;
        Renderer.color = canBuy ? NormalColor : DisabledColor;
    }

    // ===========================================================
    //                       ОБРАБОТКА ХОВЕРА
    // ===========================================================
    private void UpdateHover()
    {
        Vector3 mouse = _cam.ScreenToWorldPoint(Input.mousePosition);
        mouse.z = 0;

        Collider2D hit = Physics2D.OverlapPoint(mouse);

        bool nowHover = hit == GetComponent<Collider2D>();

        if (_hover != nowHover)
        {
            _hover = nowHover;
            ApplyHoverColor();
        }
    }

    private void ApplyHoverColor()
    {
        int cost = UpgradeData.GetNextCost(UpgradeType);
        bool canBuy = cost >= 0 && PlayerStats.Money >= cost;

        if (cost < 0) // MAX
        {
            Renderer.color = DisabledColor;
            return;
        }

        if (!canBuy)
        {
            Renderer.color = DisabledColor;
            return;
        }

        // простейшая подсветка
        Renderer.color = _hover ? HoverColor : NormalColor;
    }

    // ===========================================================
    //                           КЛИК
    // ===========================================================
    private void HandleClick()
    {
        if (!_hover) return;
        if (!Input.GetMouseButtonDown(0)) return;

        // попытка купить
        if (UpgradeData.BuyUpgrade(UpgradeType))
        {
            UpdateVisual(); // обновить цену
        }

        ApplyHoverColor(); // обновить цвет
    }
}