using DG.Tweening;
using System; // Hover işlemleri için gerekli
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class DecisionManager : MonoBehaviour
{
    [Header("Zorunlu Referanslar")]
    [SerializeField] private GameObject decisionUIRoot; // Tüm Karar UI'ının ana paneli
    [SerializeField] private TextMeshProUGUI descriptionTextTarget; // Eski Diyalog Paneli'ndeki TMP Text objesi (Hover metni buraya yazılacak)
    [SerializeField] private GameObject descriptionPanel;


    [Header("Yargı Sütunu (Sütun)")]
    [SerializeField] private RectTransform columnRect; // Sütunun RectTransform'u
    [SerializeField] private Image columnImage; // Sütunun Resmi (SpriteRenderer)
    [SerializeField] private Sprite columnSprite; // Sütunun Sprite'ı
    [SerializeField] private Sprite columnSpriteTriggered; // Sütunun tetiklenmiş Sprite'ı
    [SerializeField] private Transform shinyEffectTransform; // Sütunun üzerindeki parlak efektin Transform'u
    [SerializeField] private Button columnButton; // Sütunun üzerindeki buton
    [SerializeField] private float columnEnterY = 50f; // Sütunun yukarı çıktığında duracağı Y konumu

    [Header("Parşömenler (Hayatlar)")]
    [SerializeField] private GameObject scrollsRoot; // Parşömenlerin ana tutucusu
    [SerializeField] private RectTransform scrollARect; // Sol parşömen Rect
    [SerializeField] private RectTransform scrollBRect; // Sağ parşömen Rect
    //[SerializeField] private TextMeshProUGUI scrollALabel; // Sol parşömen TMP
    //[SerializeField] private TextMeshProUGUI scrollBLabel; // Sağ parşömen TMP

    [SerializeField] private TextMeshProUGUI scrollACoin; // Sol parşömen TMP
    [SerializeField] private TextMeshProUGUI scrollBCoin; // Sağ parşömen TMP

    // Parşömenlerin başlangıç yerlerini tutmak için (Animasyon sonrası geri dönmek için)
    private Vector2 scrollAStartPos;
    private Vector2 scrollBStartPos;

    private SoulData currentSoulData;

    // Mevcut referanslarına ek olarak:
    [SerializeField] private Image soulImage; // Ruhun üzerine gitmesi için ruhun Image referansı
    [SerializeField] private List<SoulResult> allResults = new List<SoulResult>();

    private bool isProcessing = false;
    private bool shownColumnHint, shownScrollHint, shownArrowHint;
    private Color defaultCoinColor = Color.white;

    private Color CostColor(bool seer, int cost)
    {
        if (!seer) return defaultCoinColor;
        return currentSoulData.soulCoins >= cost ? new Color(0.12f, 0.62f, 0.23f) : new Color(0.75f, 0.2f, 0.17f);
    }

    private Tween idleTweenA;
    private Tween idleTweenB;
    [SerializeField] private float idleAmount = 15f; // Sallanma mesafesi
    [SerializeField] private float idleDuration = 2f; // Sallanma hızı
    [SerializeField] private float columnX = 28f; // Sütun görseli sola kaçık çizildiği için butonu ekran ortasına getiren kaydırma

    private void Awake()
    {
        // Başlangıç pozisyonlarını kaydet
        scrollAStartPos = scrollARect.anchoredPosition;
        scrollBStartPos = scrollBRect.anchoredPosition;
        if (scrollACoin != null) defaultCoinColor = scrollACoin.color;
    }

    private void Start()
    {
        ResetJudgementUI();

        // Oyun başında kapalı olduklarından emin olalım
        decisionUIRoot.SetActive(false);
        //scrollsRoot.SetActive(false);
        //descriptionPanel.SetActive(false);
        //columnRect.anchoredPosition = new Vector2(columnX, -1000f); // Ekranın altında
    }

    private void ResetJudgementUI()
    {
        idleTweenA?.Kill();
        idleTweenB?.Kill();

        // Sütunu ekranın altına gönder
        columnRect.anchoredPosition = new Vector2(columnX, -1000f);
        scrollsRoot.SetActive(false);
        columnImage.sprite = columnSprite;
        shinyEffectTransform.gameObject.SetActive(true);

        // Parşömenlerin yerini, ölçeğini ve rengini sıfırla
        scrollARect.anchoredPosition = scrollAStartPos;
        scrollBRect.anchoredPosition = scrollBStartPos;
        scrollARect.localScale = Vector3.one;
        scrollBRect.localScale = Vector3.one;
        scrollARect.gameObject.SetActive(true);
        scrollBRect.gameObject.SetActive(true);

        // Alpha değerlerini (renkleri) 1 yap (DOTween.To ile şeffaflaştırdığımız için)
        Image imgA = scrollARect.GetComponent<Image>();
        Image imgB = scrollBRect.GetComponent<Image>();
        if (imgA != null) imgA.color = Color.white;
        if (imgB != null) imgB.color = Color.white;

        descriptionPanel.SetActive(false);
    }

    // Diyalog bittiğinde bu metod çağırılacak
    public void StartJudgementPhase(SoulData data)
    {
        currentSoulData = data;
        isProcessing = false;

        //UI'ı her yeni ruhta resetliyoruz
        ResetJudgementUI();

        // Önce temizleyelim (Diyalog paneli TMP'sini siliyoruz)
        descriptionTextTarget.text = "";

        decisionUIRoot.SetActive(true);
        columnButton.gameObject.SetActive(true); // Butonu açalım
        scrollsRoot.SetActive(false); // Parşömenler henüz gelmesin

        // Animasyon 1: Sütun aşağıdan titreyerek yukarı çıkar
        // (OutBack veya OutElastic bounce hissi için iyidir)
        columnRect.DOAnchorPos(new Vector2(columnX, columnEnterY), 1.5f).SetEase(Ease.OutBounce).OnComplete(() =>
        {
            // Animasyon tamamlandığında sütun bir kez daha "shake" yapsın (vurgu için)
            columnRect.DOShakePosition(0.3f, 8f, 7, 90f, false, true);
            if (!shownColumnHint)
            {
                shownColumnHint = true;
                // İlk kararda görselli tutorial (bir kez), kapanınca sütun ipucu
                GameOverlay.ShowTutorialOnce(() => GameOverlay.ShowHint(Loc.Get("hint.column"), 5f));
            }
            else if (!shownArrowHint)
            {
                shownArrowHint = true;
                GameOverlay.ShowHint(Loc.Get("hint.arrows"), 6f);
            }
        });


        //// anim 2
        //columnRect.DOAnchorPos(new Vector2(0, columnEnterY), 1f).SetEase(Ease.OutBounce).OnComplete(() => {
        //    columnRect.DOShakePosition(0.3f, 10f);
        //});
    }

    // Sütun butonuna tıklanınca çağırılır (Inspector'dan Button -> OnClick'e bağla)
    public void OnJudgementButtonClick()
    {
        columnButton.gameObject.SetActive(false); // Butonu kapat

        columnImage.sprite = columnSpriteTriggered;
        shinyEffectTransform.gameObject.SetActive(false);


        // Parşömen yazılarını SO'dan yükle
        //scrollALabel.text = currentSoulData.optionA.lifeLabel;
        //scrollBLabel.text = currentSoulData.optionB.lifeLabel;

        scrollACoin.text = currentSoulData.optionA.coinCost.ToString();
        scrollBCoin.text = currentSoulData.optionB.coinCost.ToString();

        // Kâhin Gözlüğü: ruhun bütçesi yetiyorsa yeşil, yetmiyorsa kırmızı
        var flow = FindAnyObjectByType<GameFlowManager>();
        bool seer = flow != null && flow.HasEffect(ItemEffect.SeerGlasses);
        scrollACoin.color = CostColor(seer, currentSoulData.optionA.coinCost);
        scrollBCoin.color = CostColor(seer, currentSoulData.optionB.coinCost);

        if (!shownScrollHint)
        {
            shownScrollHint = true;
            GameOverlay.ShowHint(Loc.Get("hint.scrolls"), 7f);
        }

        // Parşömenleri aç ve bir animasyonla göster (Scale Up)
        scrollsRoot.SetActive(true);
        scrollsRoot.transform.localScale = Vector3.zero;
        //scrollsRoot.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack);

        // Parşömenler açılınca Idle animasyonunu başlat
        scrollsRoot.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack).OnComplete(() => {
            StartIdleAnimations();
        });
    }

    private void StartIdleAnimations()
    {
        // Sol parşömen için sonsuz döngü sallanma
        idleTweenA = scrollARect.DOAnchorPosY(scrollARect.anchoredPosition.y + idleAmount * UIMotion.Factor, idleDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);

        // Sağ parşömen için (biraz gecikmeli ki senkronize olmasınlar, daha doğal durur)
        idleTweenB = scrollBRect.DOAnchorPosY(scrollBRect.anchoredPosition.y + idleAmount * UIMotion.Factor, idleDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetDelay(0.2f);
    }

    public void OnScrollSelected(int index) // 0: Option A, 1: Option B
    {
        if (isProcessing) return;
        isProcessing = true;

        RectTransform selectedScroll = (index == 0) ? scrollARect : scrollBRect;
        RectTransform otherScroll = (index == 0) ? scrollBRect : scrollARect;
        otherScroll.gameObject.SetActive(false);
        //GameObject selectedScroll = (index == 0) ? scrollALabel.transform.parent.gameObject : scrollBLabel.transform.parent.gameObject;
        ChoiceLife selectedLife = (index == 0) ? currentSoulData.optionA : currentSoulData.optionB;

        //Kararı GameFlowManager'a bildiriyoruz
        FindAnyObjectByType<GameFlowManager>().ProcessDecision(currentSoulData, selectedLife);

        //// Seçimi kaydet
        //allResults.Add(new SoulResult
        //{
        //    soul = currentSoulData,
        //    selectedLife = selectedLife,
        //    day = FindAnyObjectByType<GameFlowManager>().currentDay
        //});





        // Parşömen Verme Sequence
        Sequence giveSeq = DOTween.Sequence();

        // 1. Önce parşömen biraz büyür (Vurgu)
        giveSeq.Append(selectedScroll.DOScale(1.2f, 0.3f).SetEase(Ease.OutBack));

        // 2. Ruha doğru uçar ve şeffaflaşır
        giveSeq.Append(selectedScroll.DOMove(soulImage.transform.position, 0.6f).SetEase(Ease.InBack));

        // Manuel Fade (Kendi kullandığın DOTween.To yöntemiyle)
        Image sImg = selectedScroll.GetComponent<Image>();
        giveSeq.Join(DOTween.To(() => sImg.color, x => sImg.color = x, new Color(1, 1, 1, 0), 0.5f));

        // 3. Ruh da aynı anda şeffaflaşıp gider
        giveSeq.Join(DOTween.To(() => soulImage.color, x => soulImage.color = x, new Color(1, 1, 1, 0), 0.5f));

        giveSeq.OnComplete(() => {
            decisionUIRoot.SetActive(false);
            // BURADA: Yeni ruhu çağırma kodunu tetikle
            Debug.Log("Yeni ruh çağrılıyor...");
            FindAnyObjectByType<GameFlowManager>().NextStep();
        });
    }

    // --- HOVER LOGIC (Fare Üzerine Gelince) ---
    // Bu metodları Inspector'daki EventTrigger bileşeniyle bağlayacağız

    public void OnPointerEnterScrollA()
    {
        idleTweenA.Pause(); // Sallanmayı durdur
        scrollARect.DOScale(1.15f, 0.3f).SetEase(Ease.OutBack); // Büyüt

        // Sol parşömen açıklaması üst TMP'ye anında yazılır (veya Typewriter ile)
        //descriptionTextTarget.text = currentSoulData.optionA.lifeDescription;
        OpenDialoguePanel(currentSoulData.optionA.Description); // Parşömen A'ya gelince panel açılıp açıklama gösterilsin
    }

    public void OnPointerEnterScrollB()
    {
        idleTweenB.Pause(); // Sallanmayı durdur
        scrollBRect.DOScale(1.15f, 0.3f).SetEase(Ease.OutBack); // Büyüt

        //descriptionTextTarget.text = currentSoulData.optionB.lifeDescription;
        OpenDialoguePanel(currentSoulData.optionB.Description); // Parşömen B'ye gelince panel açılıp açıklama gösterilsin
    }

    public void OnPointerExitScroll()
    {
        descriptionTextTarget.text = ""; // Fare gidince metni sil
            descriptionPanel.SetActive(false); // Paneli kapat

        // Eski boyuta dön ve sallanmaya devam et
        scrollARect.DOScale(1f, 0.3f).SetEase(Ease.OutSine);
        scrollBRect.DOScale(1f, 0.3f).SetEase(Ease.OutSine);

        idleTweenA.Play();
        idleTweenB.Play();
    }

    void OpenDialoguePanel(string dialogue)
    {
        descriptionPanel.SetActive(true);
        descriptionPanel.transform.localScale = new Vector3(1, 0, 1); // Dikeyde kapalı
        descriptionPanel.transform.DOScaleY(1, 0.5f).SetEase(Ease.OutExpo).OnComplete(() => {
            ShowLine(dialogue);
        });
    }

    private void ShowLine(string dialogue)
    {
        descriptionTextTarget.text = dialogue;
    }
}
