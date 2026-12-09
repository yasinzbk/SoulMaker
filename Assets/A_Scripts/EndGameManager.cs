using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class EndGameManager : MonoBehaviour
{
    public GameObject endScreenPanel;
    public Transform contentParent; // ScrollView içindeki Content objesi
    public GameObject endingCardPrefab; // Görsel + metin içeren küçük kart

    public void ShowFinalResults()
    {
        endScreenPanel.SetActive(true);
        GameOverlay.SetHotbarVisible(false); // ÇIKIŞ butonunun üstüne biniyordu
        var gameFlow = FindAnyObjectByType<GameFlowManager>();

        float delay = 0f;
        foreach (var result in gameFlow.allPickedResults)
        {
            // Bonus ruh getiren seçimler "ara seçim"dir, listede gösterme
            if (result.selectedLife.bonusSoul != null) continue;

            GameObject card = Instantiate(endingCardPrefab, contentParent);
            var img = card.transform.Find("ResultImage")?.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = result.selectedLife.endingSprite != null ? result.selectedLife.endingSprite : result.soul.baseSprite;
                img.preserveAspect = true;
            }
            card.GetComponentInChildren<TextMeshProUGUI>().text = $"<b>{result.soul.DisplayName}</b>\n{result.selectedLife.Ending}";
            PopIn(card.transform, delay);
            delay += 0.12f;
        }

        // Baş Meleğin kararı + demo kapanış kartı
        bool kept = gameFlow.totalPlayerCoins > 0;
        AddTextCard(Loc.Get(kept ? "end.verdict.good" : "end.verdict.bad"), delay); delay += 0.12f;
        AddTextCard(Loc.Get("end.thanks"), delay);
        AddWishlistButton(delay + 0.12f);
    }

    void AddTextCard(string text, float delay)
    {
        // Basit metin kartı (prefab'daki metin iç içe kaydırma alanında, görselsiz kartta daralıyordu)
        var bg = RuntimeUI.MakeImage("TextCard", contentParent, null, new Color(0.08f, 0.05f, 0.1f, 0.6f));
        bg.rectTransform.sizeDelta = new Vector2(1000, 240);
        var le = bg.gameObject.AddComponent<LayoutElement>();
        le.preferredWidth = 1000; le.preferredHeight = 240;
        var tmp = RuntimeUI.MakeText("Text", bg.transform, text, 40, Color.white);
        RuntimeUI.Stretch(tmp.rectTransform, 24);
        tmp.enableAutoSizing = true; tmp.fontSizeMin = 20; tmp.fontSizeMax = 40;
        PopIn(bg.transform, delay);
    }

    void AddWishlistButton(float delay)
    {
        string url = DemoConfig.Get().steamStoreUrl;
        if (string.IsNullOrEmpty(url)) return;

        var btn = RuntimeUI.MakeButton(contentParent, Loc.Get("end.wishlist"), new Vector2(620, 120), 44,
            () => Application.OpenURL(url));
        var le = btn.gameObject.AddComponent<LayoutElement>();
        le.preferredHeight = 120; le.preferredWidth = 620;
        PopIn(btn.transform, delay);
    }

    static void PopIn(Transform t, float delay)
    {
        t.localScale = Vector3.zero;
        t.DOScale(1, 0.5f).SetEase(Ease.OutBack).SetDelay(delay);
    }
}
