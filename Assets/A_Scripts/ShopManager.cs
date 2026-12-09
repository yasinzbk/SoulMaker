using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections.Generic;
using System.Linq;

public class ShopManager : MonoBehaviour
{
    [Header("Paneller ve Animasyon")]
    public RectTransform mainScreen;
    public RectTransform shopPanel; // Mağaza ekranı
    private float screenWidth = 1920f;

    [Header("Mağaza İçeriği")]
    public List<ShopItemData> allAvailableItems; // Oyundaki tüm satılık eşyalar
    public ShopSlotUI[] shopSlots; // Sahnedeki eşya yuvaları

    [Header("Tooltip (Bilgi Baloncuğu)")]
    public GameObject tooltipPanel;
    public TextMeshProUGUI tooltipItemName;
    public TextMeshProUGUI tooltipDescription;
    public TextMeshProUGUI tooltipPrice;
    public Image tooltipIcon;

    private void Start()
    {
        // Mağaza başlangıçta sağda gizli
        shopPanel.anchoredPosition = new Vector2(screenWidth, 0);
        shopPanel.gameObject.SetActive(false);
        tooltipPanel.SetActive(false);

        // Eşya bilgisi artık GameOverlay'deki ortak kartta (eşyanın sağ üstünde) gösteriliyor

        GenerateDailyItems();
    }

    // --- ANİMASYONLAR ---
    public void OpenShop()
    {
        shopPanel.gameObject.SetActive(true);
        RefreshSlots();

        // Ekran kayarken eşyalar gizli kalır
        foreach (var slot in shopSlots) slot.gameObject.SetActive(false);

        mainScreen.DOAnchorPos(new Vector2(-screenWidth, 0), 0.6f).SetEase(Ease.OutCubic);
        shopPanel.DOAnchorPos(new Vector2(0, 0), 0.6f).SetEase(Ease.OutCubic).OnComplete(() =>
        {
            for (int i = 0; i < shopSlots.Length; i++)
                if (shopSlots[i].HasItem) shopSlots[i].PlayAppearAnimation(i * 0.15f);
        });
    }

    public void CloseShop()
    {
        HideTooltip();
        mainScreen.DOAnchorPos(new Vector2(0, 0), 0.6f).SetEase(Ease.InCubic);
        shopPanel.DOAnchorPos(new Vector2(screenWidth, 0), 0.6f).SetEase(Ease.InCubic).OnComplete(() =>
        {
            shopPanel.gameObject.SetActive(false);
        });
    }

    // --- MAĞAZA MANTIĞI ---
    // Her gün havuzdan farklı eşyalar (tekrarsız) dizilir, sahip olunanlar "SAHİPSİN" görünür
    public void GenerateDailyItems()
    {
        var pool = allAvailableItems.Where(i => i != null).OrderBy(_ => Random.value).ToList();
        for (int i = 0; i < shopSlots.Length; i++)
        {
            if (i < pool.Count) shopSlots[i].SetupSlot(pool[i], this);
            else shopSlots[i].ClearSlot();
        }
        RefreshSlots();
    }

    void RefreshSlots()
    {
        var flow = FindAnyObjectByType<GameFlowManager>();
        foreach (var slot in shopSlots) slot.RefreshState(flow);
    }

    public void TryBuyItem(ShopItemData item, ShopSlotUI slot)
    {
        GameFlowManager flow = FindAnyObjectByType<GameFlowManager>();

        if (flow.TryPurchase(item))
        {
            slot.MarkAsSold();
            HideTooltip();
            GameOverlay.ShowHint(Loc.Format("game.bought", item.DisplayName), 2.5f);
        }
        else
        {
            slot.Shake();
            GameOverlay.ShowHint(Loc.Get("game.notenough"), 2f);
        }
    }

    // --- TOOLTIP ---
    public void ShowTooltip(ShopItemData item, RectTransform anchor)
    {
        GameOverlay.ShowItemCard(item, anchor);
    }

    public void HideTooltip()
    {
        GameOverlay.HideItemCard();
    }
}
