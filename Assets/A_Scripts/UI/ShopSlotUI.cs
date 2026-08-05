using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

public class ShopSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image itemIcon;
    public Button buyButton;
    public GameObject soldOverlay; // Eþya satýlýnca üstüne gelecek "Satýldý" yazýsý/görseli

    private ShopItemData myItem;
    private ShopManager myManager;

    // --- Animasyon Deðiþkenleri ---
    private RectTransform rectTransform;
    private Vector2 startPos;
    private Tween idleTween;
    public float idleAmount = 10f; // Ne kadar sallanacak
    public float idleDuration = 1.5f; // Ne hýzda sallanacak

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        startPos = rectTransform.anchoredPosition; // Baþlangýç yerini kaydet
    }

    public void SetupSlot(ShopItemData item, ShopManager manager)
    {
        myItem = item;
        myManager = manager;
        itemIcon.sprite = item.itemIcon;

        soldOverlay.SetActive(false);
        buyButton.interactable = true;

        // Butona týklandýðýnda Manager'a haber ver
        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() => myManager.TryBuyItem(myItem, this));
    }
    public void PlayAppearAnimation(float delay)
    {
        gameObject.SetActive(true);
        transform.localScale = Vector3.zero;
        rectTransform.anchoredPosition = startPos; // Yerini sýfýrla

        // Önce büyüyerek gelsin, bitince süzülmeye baþlasýn
        transform.DOScale(1f, 0.4f).SetDelay(delay).SetEase(Ease.OutBack).OnComplete(StartIdleAnimation);
    }

    private void StartIdleAnimation()
    {
        idleTween?.Kill();
        idleTween = rectTransform.DOAnchorPosY(startPos.y + idleAmount, idleDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }


    public void MarkAsSold()
    {
        buyButton.interactable = false;
        soldOverlay.SetActive(true);

        // Satýlýnca sallanmayý durdurup hafif küçültebiliriz
        idleTween?.Kill();
        transform.DOScale(0.9f, 0.3f);
    }

    // Fare üzerine gelince
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (myItem != null && buyButton.interactable)
        {
            idleTween?.Pause(); // Süzülmeyi durdur
            transform.DOScale(1.1f, 0.2f).SetEase(Ease.OutBack); // Biraz büyüt
            myManager.ShowTooltip(myItem);
        }
    }

    // Fare çýkýnca
    public void OnPointerExit(PointerEventData eventData)
    {
        if (buyButton.interactable)
        {
            transform.DOScale(1f, 0.2f).SetEase(Ease.OutSine); // Eski boyuta dön
            idleTween?.Play(); // Süzülmeye devam et
        }
        myManager.HideTooltip();
    }
}