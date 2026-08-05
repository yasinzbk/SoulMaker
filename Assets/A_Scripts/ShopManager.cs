using UnityEngine;
using TMPro;
using DG.Tweening;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    [Header("Paneller ve Animasyon")]
    public RectTransform mainScreen;
    public RectTransform shopPanel; // Maðaza ekraný
    private float screenWidth = 1920f;

    [Header("Maðaza Ýçeriði")]
    public List<ShopItemData> allAvailableItems; // Oyundaki tüm satýlýk eþyalar
    public ShopSlotUI[] shopSlots; // 3 adet eþya yuvasý (Prefab yerine direkt sahnede 3 tane oluþturacaðýz)

    [Header("Tooltip (Bilgi Baloncuðu)")]
    public GameObject tooltipPanel;
    public TextMeshProUGUI tooltipItemName;
    public TextMeshProUGUI tooltipDescription;
    public TextMeshProUGUI tooltipPrice;

    private void Start()
    {
        // Maðaza baþlangýçta SAÐDA (-1920 deðil, +1920) gizli duracak
        shopPanel.anchoredPosition = new Vector2(screenWidth, 0);
        shopPanel.gameObject.SetActive(false);
        tooltipPanel.SetActive(false);

        GenerateDailyItems();
    }

    // --- ANÝMASYONLAR ---
    public void OpenShop()
    {
        shopPanel.gameObject.SetActive(true);

        // YENÝ: Ekran kayarken eþyalar gizli kalýr ki farenin altýna denk gelmesinler
        foreach (var slot in shopSlots)
        {
            slot.gameObject.SetActive(false);
        }

        // Ana ekran sola, maðaza ortaya gelir
        mainScreen.DOAnchorPos(new Vector2(-screenWidth, 0), 0.6f).SetEase(Ease.OutCubic);

        // Ekran kaymasý bitince (.OnComplete) eþyalarý sýrayla göster
        shopPanel.DOAnchorPos(new Vector2(0, 0), 0.6f).SetEase(Ease.OutCubic).OnComplete(() =>
        {
            for (int i = 0; i < shopSlots.Length; i++)
            {
                // i * 0.15f ile her eþyanýn çýkýþý arasýnda milisaniyelik gecikme olur (Staggered effect)
                shopSlots[i].PlayAppearAnimation(i * 0.15f);
            }
        });
    }

    public void CloseShop()
    {
        // Kapanýrken tooltipi anýnda kapat ki ekranda asýlý kalmasýn
        HideTooltip();

        // Ana ekran ortaya, maðaza saða döner
        mainScreen.DOAnchorPos(new Vector2(0, 0), 0.6f).SetEase(Ease.InCubic);
        shopPanel.DOAnchorPos(new Vector2(screenWidth, 0), 0.6f).SetEase(Ease.InCubic).OnComplete(() =>
        {
            shopPanel.gameObject.SetActive(false);
        });
    }

    // --- MAÐAZA MANTIÐI ---
    public void GenerateDailyItems()
    {
        // Jam sonrasýna uygun basit bir sistem: 3 yuva için havuzdan rastgele eþya seçiyoruz.
        // Ýleride gün sayýsýna göre spesifik eþyalar gelmesini de yapabiliriz.
        for (int i = 0; i < shopSlots.Length; i++)
        {
            if (allAvailableItems.Count > 0)
            {
                ShopItemData randomItem = allAvailableItems[Random.Range(0, allAvailableItems.Count)];
                shopSlots[i].SetupSlot(randomItem, this);
            }
        }
    }

    // Eþyaya týklanýnca tetiklenir
    public void TryBuyItem(ShopItemData item, ShopSlotUI slot)
    {
        GameFlowManager flowManager = FindAnyObjectByType<GameFlowManager>();

        if (flowManager.totalPlayerCoins >= item.price)
        {
            // Parayý düþ
            flowManager.totalPlayerCoins -= item.price;

            // TODO: Eþyanýn efektini oyuna uygula (Kozmetikse masaya koy, Buff ise kaydet)
            Debug.Log($"Satýn Alýndý: {item.itemName}. Kalan Para: {flowManager.totalPlayerCoins}");

            // Eþyayý maðazadan kaldýr (Slotu gizle veya Satýldý yazdýr)
            slot.MarkAsSold();
            HideTooltip();
        }
        else
        {
            Debug.Log("Para yetersiz!");
            // Buraya kýrmýzý bir "Yetersiz Bakiye" uyarýsý ekleyebilirsin
        }
    }

    // --- TOOLTIP MANTIÐI (Üzerine Gelince) ---
    public void ShowTooltip(ShopItemData item)
    {
        tooltipItemName.text = item.itemName;
        tooltipDescription.text = item.itemDescription;
        tooltipPrice.text = item.price.ToString() + " Para";

        tooltipPanel.SetActive(true);

        // Önceki animasyonlarý iptal et (Hýzlý fare hareketlerinde bozulmayý engeller)
        tooltipPanel.transform.DOKill();

        // Küçücükten orijinal boyutuna OutBack ile sýçrayarak gelsin
        tooltipPanel.transform.localScale = Vector3.zero;
        tooltipPanel.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
    }

    public void HideTooltip()
    {
        tooltipPanel.transform.DOKill();

        // Ýçine doðru küçülerek kaybolsun
        tooltipPanel.transform.DOScale(0f, 0.2f).SetEase(Ease.InBack).OnComplete(() =>
        {
            tooltipPanel.SetActive(false);
        });
    }
}