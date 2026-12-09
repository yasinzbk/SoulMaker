using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;
using TMPro;

public class ShopSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image itemIcon;
    public Button buyButton;
    public GameObject soldOverlay; // Eşya satılınca üstüne gelecek "Satıldı" yazısı

    private ShopItemData myItem;
    private ShopManager myManager;
    private TextMeshProUGUI buyLabel;
    private bool sold;

    // --- Animasyon ---
    private RectTransform rectTransform;
    private Vector2 startPos;
    private Tween idleTween;
    public float idleAmount = 10f;
    public float idleDuration = 1.5f;

    public bool HasItem => myItem != null;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        startPos = rectTransform.anchoredPosition;
        buyLabel = buyButton != null ? buyButton.GetComponentInChildren<TextMeshProUGUI>(true) : null;
        Loc.OnLanguageChanged += UpdateLabel;
    }

    private void OnDestroy() { Loc.OnLanguageChanged -= UpdateLabel; }

    public void SetupSlot(ShopItemData item, ShopManager manager)
    {
        myItem = item;
        myManager = manager;
        sold = false;
        itemIcon.sprite = item.itemIcon;
        itemIcon.preserveAspect = true;
        itemIcon.enabled = item.itemIcon != null;

        soldOverlay.SetActive(false);
        buyButton.interactable = true;

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() => myManager.TryBuyItem(myItem, this));
        UpdateLabel();
    }

    public void ClearSlot()
    {
        myItem = null;
        gameObject.SetActive(false);
    }

    // Daha önce alınmış eşya tekrar çıktıysa "SAHİPSİN"
    public void RefreshState(GameFlowManager flow)
    {
        if (myItem == null || flow == null) return;
        if (flow.IsOwned(myItem)) MarkAsSold();
    }

    void UpdateLabel()
    {
        if (buyLabel == null || myItem == null) return;
        buyLabel.text = sold ? Loc.Get("game.owned") : $"{Loc.Get("game.buy")}  ({myItem.price})";
    }

    public void PlayAppearAnimation(float delay)
    {
        gameObject.SetActive(true);
        transform.DOKill();
        transform.localScale = Vector3.zero;
        rectTransform.anchoredPosition = startPos;
        transform.DOScale(sold ? 0.9f : 1f, 0.4f).SetDelay(delay).SetEase(Ease.OutBack).OnComplete(StartIdleAnimation);
    }

    private void StartIdleAnimation()
    {
        idleTween?.Kill();
        if (sold) return;
        idleTween = rectTransform.DOAnchorPosY(startPos.y + idleAmount * UIMotion.Factor, idleDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    public void MarkAsSold()
    {
        sold = true;
        buyButton.interactable = false;
        soldOverlay.SetActive(true);
        idleTween?.Kill();
        transform.DOScale(0.9f, 0.3f);
        UpdateLabel();
    }

    public void Shake()
    {
        transform.DOKill(true);
        transform.DOShakePosition(0.35f, new Vector3(12, 0, 0), 14, 0);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (myItem == null) return;
        if (!sold)
        {
            idleTween?.Pause();
            transform.DOScale(1.08f, 0.2f).SetEase(Ease.OutBack);
        }
        myManager.ShowTooltip(myItem, itemIcon != null ? itemIcon.rectTransform : (RectTransform)transform); // Satılmış olsa da ne işe yaradığı görünsün
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!sold)
        {
            transform.DOScale(1f, 0.2f).SetEase(Ease.OutSine);
            idleTween?.Play();
        }
        myManager?.HideTooltip();
    }
}
