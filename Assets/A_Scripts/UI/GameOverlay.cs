using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Her sahnede üstte duran, kodla kurulan arayüz katmanı:
//  - Büyük AYARLAR butonu + ESC ile açılan ayarlar / duraklatma menüsü (ses, dil, tam ekran, animasyon)
//  - Görselli tutorial (ekonomi, soldaki kart, sağdaki market)
//  - Kısa ipucu baloncukları
//  - Oyun sahnesinde satın alınan eşyalar için Minecraft tarzı slot çubuğu
public class GameOverlay : MonoBehaviour
{
    static GameOverlay instance;
    public static bool IsOpen => instance != null && (instance.settingsRoot.gameObject.activeSelf || instance.tutorialRoot.gameObject.activeSelf);

    const int HotbarSlots = 5;

    Canvas canvas;
    Button settingsButton;
    RectTransform settingsRoot, settingsPanel, tutorialRoot, hintRoot, hotbarRoot, itemTooltip;
    TextMeshProUGUI settingsTitle, hintText, tutTitle, tutBody, tutPage;
    Image tutImage;
    Button langButton, fullscreenButton, motionButton, resumeButton, howToButton, mainMenuButton, quitButton, tutPrev, tutNext;
    readonly List<(TextMeshProUGUI label, string key)> staticLabels = new List<(TextMeshProUGUI, string)>();
    readonly List<Image> slotIcons = new List<Image>();
    GameFlowManager flow;
    int tutIndex;
    Action onTutorialClosed;
    Tween hintTween;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (instance != null) return;
        var go = new GameObject("GameOverlay");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<GameOverlay>();
    }

    void Awake()
    {
        Build();
        SceneManager.sceneLoaded += OnSceneLoaded;
        Loc.OnLanguageChanged += RefreshTexts;
        ApplySavedVolumes();
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Loc.OnLanguageChanged -= RefreshTexts;
    }

    bool InGame => flow != null;

    void OnSceneLoaded(Scene s, LoadSceneMode m)
    {
        Time.timeScale = 1f;
        settingsRoot.gameObject.SetActive(false);
        tutorialRoot.gameObject.SetActive(false);
        hintRoot.gameObject.SetActive(false);

        if (flow != null) flow.OnInventoryChanged -= RefreshHotbar;
        flow = FindAnyObjectByType<GameFlowManager>();
        if (flow != null) flow.OnInventoryChanged += RefreshHotbar;
        hotbarRoot.gameObject.SetActive(InGame);
        // Ana menüde çizili dişli butonu kullanılıyor (MainMenuSettingsButton), kendi butonumuzu gizle
        settingsButton.gameObject.SetActive(FindAnyObjectByType<MainMenuSettingsButton>() == null);
        RefreshHotbar();
        EnsureEventSystem();
        RefreshTexts();
    }

    static void EnsureEventSystem()
    {
        if (EventSystem.current != null || FindAnyObjectByType<EventSystem>() != null) return;
        var es = new GameObject("EventSystem", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
        DontDestroyOnLoad(es);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (tutorialRoot.gameObject.activeSelf) CloseTutorial();
            else ToggleSettings();
        }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // Test kısayolu (sadece editör / development build): F9 = oyun sonu ekranı
        if (Input.GetKeyDown(KeyCode.F9) && InGame) FindAnyObjectByType<EndGameManager>()?.ShowFinalResults();
#endif
    }

    // Tıklanan buton 'seçili' kalınca BOŞLUK/ENTER onu tekrar tetikliyordu (gün özeti atlanıyor,
    // market'te tekrar satın alınıyordu). Oyun klavyeyle menü gezmiyor, seçimi her kare temizle.
    void LateUpdate()
    {
        var es = EventSystem.current;
        if (es != null && es.currentSelectedGameObject != null && es.currentSelectedGameObject.GetComponent<TMP_InputField>() == null)
            es.SetSelectedGameObject(null);
    }

    // =============== PUBLIC API ===============
    public static void OpenSettingsPanel()
    {
        if (instance != null && !instance.settingsRoot.gameObject.activeSelf) instance.OpenSettings();
    }

    public static void ShowHint(string text, float seconds)
    {
        if (instance == null) return;
        instance.DoShowHint(text, seconds);
    }

    public static void SetHotbarVisible(bool visible)
    {
        if (instance == null) return;
        instance.hotbarRoot.gameObject.SetActive(visible && instance.InGame);
        if (!visible) instance.HideItemTooltip();
    }

    public static void ShowTutorialOnce(Action onClosed)
    {
        if (instance == null) { onClosed?.Invoke(); return; }
        if (PlayerPrefs.GetInt("TutorialSeen", 0) == 1) { onClosed?.Invoke(); return; }
        instance.OpenTutorial(onClosed);
    }

    // =============== BUILD ===============
    void Build()
    {
        canvas = RuntimeUI.MakeCanvas("OverlayCanvas", 500, transform);
        var cfg = DemoConfig.Get();

        // --- Ayarlar butonu (sağ alt, büyük) ---
        settingsButton = RuntimeUI.MakeButton(canvas.transform, Loc.Get("menu.settings"), new Vector2(260, 90), 40, ToggleSettings);
        RuntimeUI.Place((RectTransform)settingsButton.transform, new Vector2(1, 0), new Vector2(-160, 70), new Vector2(260, 90));
        staticLabels.Add((settingsButton.GetComponentInChildren<TextMeshProUGUI>(), "menu.settings"));

        // --- Hotbar (sol alt) ---
        hotbarRoot = RuntimeUI.MakeRect("Hotbar", canvas.transform);
        RuntimeUI.Place(hotbarRoot, new Vector2(0, 0), new Vector2(580, 70), new Vector2(HotbarSlots * 84 + 12, 96));
        var hbBg = hotbarRoot.gameObject.AddComponent<Image>();
        hbBg.color = new Color(0, 0, 0, 0.45f);
        var hl = hotbarRoot.gameObject.AddComponent<HorizontalLayoutGroup>();
        hl.padding = new RectOffset(8, 8, 8, 8); hl.spacing = 4;
        hl.childControlWidth = hl.childControlHeight = true;
        hl.childForceExpandWidth = hl.childForceExpandHeight = true;
        for (int i = 0; i < HotbarSlots; i++)
        {
            var slot = RuntimeUI.MakeImage("Slot" + i, hotbarRoot, cfg.slotSprite, cfg.slotSprite != null ? Color.white : new Color(0.55f, 0.5f, 0.42f, 0.9f));
            var inner = RuntimeUI.MakeImage("Inner", slot.transform, null, new Color(0.15f, 0.12f, 0.1f, 0.85f));
            RuntimeUI.Stretch(inner.rectTransform, 4);
            var icon = RuntimeUI.MakeImage("Icon", slot.transform, null);
            RuntimeUI.Stretch(icon.rectTransform, 8);
            icon.preserveAspect = true;
            icon.enabled = false;
            slotIcons.Add(icon);
            int idx = i;
            var trig = slot.gameObject.AddComponent<EventTrigger>();
            AddTrigger(trig, EventTriggerType.PointerEnter, () => ShowItemTooltip(idx));
            AddTrigger(trig, EventTriggerType.PointerExit, HideItemTooltip);
        }

        BuildItemCard(cfg);

        // --- İpucu baloncuğu ---
        hintRoot = RuntimeUI.MakeRect("Hint", canvas.transform);
        RuntimeUI.Place(hintRoot, new Vector2(0.5f, 1), new Vector2(0, -300), new Vector2(1100, 90));
        hintRoot.gameObject.AddComponent<Image>().color = new Color(0.05f, 0.04f, 0.03f, 0.72f);
        hintRoot.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
        hintText = RuntimeUI.MakeText("Text", hintRoot, "", 32, new Color(1f, 0.95f, 0.8f));
        RuntimeUI.Stretch(hintText.rectTransform, 14);
        hintRoot.gameObject.SetActive(false);

        BuildSettings(cfg);
        BuildTutorial(cfg);
    }

    void BuildSettings(DemoConfig cfg)
    {
        settingsRoot = RuntimeUI.MakeRect("Settings", canvas.transform);
        RuntimeUI.Stretch(settingsRoot);
        var dim = settingsRoot.gameObject.AddComponent<Image>();
        dim.color = RuntimeUI.Dim;

        var panelImg = RuntimeUI.MakeImage("Panel", settingsRoot, cfg.panelSprite, cfg.panelSprite != null ? RuntimeUI.StoneTint : new Color(0.45f, 0.45f, 0.45f));
        settingsPanel = panelImg.rectTransform;
        RuntimeUI.Place(settingsPanel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1100, 900));

        settingsTitle = RuntimeUI.MakeText("Title", settingsPanel, "", 64);
        RuntimeUI.Place(settingsTitle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -90), new Vector2(900, 90));
        settingsTitle.fontStyle = FontStyles.Bold;

        float y = -190;
        AddSliderRow("set.music", "MusicVol", y, v => { if (AudioManager.Instance) AudioManager.Instance.bgmSource.volume = v; }); y -= 80;
        AddSliderRow("set.sfx", "SFXVol", y, v => { if (AudioManager.Instance) AudioManager.Instance.sfxSource.volume = v; }); y -= 80;
        AddSliderRow("set.voice", "VoiceVol", y, v => { if (AudioManager.Instance) AudioManager.Instance.voSource.volume = v; }); y -= 95;

        langButton = AddToggleRow("set.language", y, () => Loc.Current = Loc.IsEnglish ? GameLanguage.TR : GameLanguage.EN); y -= 85;
        fullscreenButton = AddToggleRow("set.fullscreen", y, () =>
        {
            bool fs = !Screen.fullScreen;
            if (fs) Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
            else Screen.SetResolution(1600, 900, FullScreenMode.Windowed);
            DOVirtual.DelayedCall(0.1f, RefreshTexts).SetUpdate(true);
        }); y -= 85;
        motionButton = AddToggleRow("set.motion", y, () => { UIMotion.Reduced = !UIMotion.Reduced; RefreshTexts(); }); y -= 110;

        // Alt butonlar
        var row = RuntimeUI.MakeRect("Buttons", settingsPanel);
        // tablet görselinin sol kenarı kalın: görsel merkez ~25 birim sağda
        RuntimeUI.Place(row, new Vector2(0.5f, 0), new Vector2(25, 110), new Vector2(900, 90));
        var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        hl.spacing = 18; hl.childAlignment = TextAnchor.MiddleCenter;
        hl.childForceExpandWidth = hl.childForceExpandHeight = false;
        hl.childControlWidth = hl.childControlHeight = false;

        resumeButton = RuntimeUI.MakeButton(row, "", new Vector2(200, 76), 32, () => ToggleSettings());
        howToButton = RuntimeUI.MakeButton(row, "", new Vector2(200, 76), 32, () => { CloseSettings(); OpenTutorial(null); });
        mainMenuButton = RuntimeUI.MakeButton(row, "", new Vector2(200, 76), 32, GoToMainMenu);
        quitButton = RuntimeUI.MakeButton(row, "", new Vector2(200, 76), 32, () => { PlayerPrefs.Save(); Application.Quit(); });

        settingsRoot.gameObject.SetActive(false);
    }

    void AddSliderRow(string key, string pref, float y, Action<float> apply)
    {
        var label = RuntimeUI.MakeText("L_" + key, settingsPanel, "", 40, null, TextAlignmentOptions.Right);
        RuntimeUI.Place(label.rectTransform, new Vector2(0.5f, 1), new Vector2(-260, y), new Vector2(320, 70));
        staticLabels.Add((label, key));
        var s = RuntimeUI.MakeSlider(settingsPanel, new Vector2(520, 60), PlayerPrefs.GetFloat(pref, 1f), v =>
        {
            apply(v);
            PlayerPrefs.SetFloat(pref, v);
        });
        RuntimeUI.Place((RectTransform)s.transform, new Vector2(0.5f, 1), new Vector2(170, y), new Vector2(520, 60));
    }

    Button AddToggleRow(string key, float y, Action onClick)
    {
        var label = RuntimeUI.MakeText("L_" + key, settingsPanel, "", 40, null, TextAlignmentOptions.Right);
        RuntimeUI.Place(label.rectTransform, new Vector2(0.5f, 1), new Vector2(-260, y), new Vector2(320, 70));
        staticLabels.Add((label, key));
        var b = RuntimeUI.MakeButton(settingsPanel, "", new Vector2(300, 72), 36, () => { onClick(); RefreshTexts(); });
        RuntimeUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(60, y), new Vector2(300, 72));
        return b;
    }

    void BuildTutorial(DemoConfig cfg)
    {
        tutorialRoot = RuntimeUI.MakeRect("Tutorial", canvas.transform);
        RuntimeUI.Stretch(tutorialRoot);
        tutorialRoot.gameObject.AddComponent<Image>().color = RuntimeUI.Dim;

        var panel = RuntimeUI.MakeImage("Panel", tutorialRoot, cfg.panelSprite, cfg.panelSprite != null ? RuntimeUI.StoneTint : new Color(0.45f, 0.45f, 0.45f)).rectTransform;
        RuntimeUI.Place(panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1500, 860));

        tutTitle = RuntimeUI.MakeText("Title", panel, "", 60);
        tutTitle.fontStyle = FontStyles.Bold;
        RuntimeUI.Place(tutTitle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -90), new Vector2(1300, 90));

        tutImage = RuntimeUI.MakeImage("Image", panel, null);
        tutImage.preserveAspect = true;
        RuntimeUI.Place(tutImage.rectTransform, new Vector2(0, 0.5f), new Vector2(370, 10), new Vector2(520, 520));

        tutBody = RuntimeUI.MakeText("Body", panel, "", 36, null, TextAlignmentOptions.TopLeft);
        tutBody.fontStyle = FontStyles.Normal;
        RuntimeUI.Place(tutBody.rectTransform, new Vector2(1, 0.5f), new Vector2(-440, 10), new Vector2(760, 520));
        tutBody.enableAutoSizing = true; tutBody.fontSizeMin = 22; tutBody.fontSizeMax = 38;

        tutPage = RuntimeUI.MakeText("Page", panel, "", 30);
        RuntimeUI.Place(tutPage.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 110), new Vector2(200, 60));

        tutPrev = RuntimeUI.MakeButton(panel, "<", new Vector2(220, 80), 40, () => ShowTutPage(tutIndex - 1));
        RuntimeUI.Place((RectTransform)tutPrev.transform, new Vector2(0.5f, 0), new Vector2(-300, 110), new Vector2(220, 80));
        tutNext = RuntimeUI.MakeButton(panel, ">", new Vector2(260, 80), 40, () =>
        {
            if (tutIndex >= TutorialPageCount - 1) CloseTutorial();
            else ShowTutPage(tutIndex + 1);
        });
        RuntimeUI.Place((RectTransform)tutNext.transform, new Vector2(0.5f, 0), new Vector2(300, 110), new Vector2(260, 80));

        tutorialRoot.gameObject.SetActive(false);
    }

    static void AddTrigger(EventTrigger trig, EventTriggerType type, Action a)
    {
        var e = new EventTrigger.Entry { eventID = type };
        e.callback.AddListener(_ => a());
        trig.triggers.Add(e);
    }

    // =============== SETTINGS ===============
    void ToggleSettings()
    {
        if (settingsRoot.gameObject.activeSelf) CloseSettings();
        else OpenSettings();
    }

    void OpenSettings()
    {
        HideItemTooltip();
        settingsRoot.gameObject.SetActive(true);
        if (InGame) Time.timeScale = 0f;
        RefreshTexts();
        settingsPanel.localScale = Vector3.one * 0.9f;
        settingsPanel.DOScale(1f, 0.15f).SetUpdate(true);
    }

    void CloseSettings()
    {
        settingsRoot.gameObject.SetActive(false);
        PlayerPrefs.Save();
        if (!tutorialRoot.gameObject.activeSelf) Time.timeScale = 1f;
    }

    void GoToMainMenu()
    {
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        DOTween.KillAll();
        SceneManager.LoadScene(0);
    }

    void ApplySavedVolumes()
    {
        var am = AudioManager.Instance;
        if (am == null) return;
        am.bgmSource.volume = PlayerPrefs.GetFloat("MusicVol", 1f);
        am.sfxSource.volume = PlayerPrefs.GetFloat("SFXVol", 1f);
        am.voSource.volume = PlayerPrefs.GetFloat("VoiceVol", 1f);
    }

    void RefreshTexts()
    {
        foreach (var (label, key) in staticLabels) if (label != null) label.text = Loc.Get(key);
        settingsTitle.text = Loc.Get(InGame ? "set.pause" : "set.title");
        RuntimeUI.SetLabel(langButton, Loc.Get("set.langname"));
        RuntimeUI.SetLabel(fullscreenButton, Loc.Get(Screen.fullScreen ? "set.on" : "set.off"));
        RuntimeUI.SetLabel(motionButton, Loc.Get(UIMotion.Reduced ? "set.motion.low" : "set.motion.normal"));
        RuntimeUI.SetLabel(resumeButton, Loc.Get(InGame ? "set.resume" : "set.close"));
        RuntimeUI.SetLabel(howToButton, Loc.Get("set.howto"));
        RuntimeUI.SetLabel(mainMenuButton, Loc.Get("set.mainmenu"));
        RuntimeUI.SetLabel(quitButton, Loc.Get("set.quit"));
        howToButton.gameObject.SetActive(InGame);
        mainMenuButton.gameObject.SetActive(InGame);
        if (tutorialRoot.gameObject.activeSelf) ShowTutPage(tutIndex);
        RefreshHotbar();
    }

    // =============== HINT ===============
    void DoShowHint(string text, float seconds)
    {
        hintTween?.Kill();
        hintText.text = text;
        hintRoot.gameObject.SetActive(true);
        var cg = hintRoot.GetComponent<CanvasGroup>();
        cg.alpha = 0;
        hintTween = DOTween.Sequence()
            .Append(cg.DOFade(1, 0.3f))
            .AppendInterval(seconds)
            .Append(cg.DOFade(0, 0.5f))
            .OnComplete(() => hintRoot.gameObject.SetActive(false));
    }

    // =============== TUTORIAL ===============
    const int TutorialPageCount = 5;

    void OpenTutorial(Action onClosed)
    {
        onTutorialClosed = onClosed;
        HideItemTooltip();
        tutorialRoot.gameObject.SetActive(true);
        Time.timeScale = 0f;
        ShowTutPage(0);
    }

    void ShowTutPage(int i)
    {
        tutIndex = Mathf.Clamp(i, 0, TutorialPageCount - 1);
        var cfg = DemoConfig.Get();
        Sprite[] images = { cfg.tutorialSoul, cfg.tutorialPillar, cfg.crystalSprite, cfg.tutorialCard, cfg.tutorialShop };
        tutTitle.text = Loc.Get($"tut.{tutIndex + 1}.title");
        tutBody.text = Loc.Get($"tut.{tutIndex + 1}.body");
        tutImage.sprite = images[tutIndex];
        tutImage.enabled = tutImage.sprite != null;
        tutPage.text = $"{tutIndex + 1} / {TutorialPageCount}";
        tutPrev.interactable = tutIndex > 0;
        RuntimeUI.SetLabel(tutPrev, Loc.Get("tut.prev"));
        RuntimeUI.SetLabel(tutNext, Loc.Get(tutIndex == TutorialPageCount - 1 ? "tut.done" : "tut.next"));
    }

    void CloseTutorial()
    {
        tutorialRoot.gameObject.SetActive(false);
        PlayerPrefs.SetInt("TutorialSeen", 1);
        PlayerPrefs.Save();
        if (!settingsRoot.gameObject.activeSelf) Time.timeScale = 1f;
        var cb = onTutorialClosed;
        onTutorialClosed = null;
        cb?.Invoke();
    }

    // =============== HOTBAR ===============
    void RefreshHotbar()
    {
        var items = flow != null ? flow.OwnedItems : null;
        for (int i = 0; i < slotIcons.Count; i++)
        {
            var item = items != null && i < items.Count ? items[i] : null;
            slotIcons[i].sprite = item != null ? item.itemIcon : null;
            slotIcons[i].enabled = item != null && item.itemIcon != null;
        }
    }

    void ShowItemTooltip(int index)
    {
        if (flow == null || index >= flow.OwnedItems.Count) return;
        ShowItemCard(flow.OwnedItems[index], (RectTransform)slotIcons[index].transform.parent);
    }

    void HideItemTooltip() => HideItemCard();

    // =============== EŞYA KARTI (market + envanter ortak) ===============
    // Eşyanın sağ üstünde açılan konuşma balonu: başlık, çizgi, açıklama, sağ altta fiyat + kristal.
    void BuildItemCard(DemoConfig cfg)
    {
        itemTooltip = RuntimeUI.MakeRect("ItemCard", canvas.transform);
        itemTooltip.anchorMin = itemTooltip.anchorMax = new Vector2(0.5f, 0.5f);
        itemTooltip.pivot = Vector2.zero;
        itemTooltip.sizeDelta = new Vector2(CardWidth, 200);
        var bg = itemTooltip.gameObject.AddComponent<Image>();
        bg.sprite = cfg.roundedSprite; bg.type = Image.Type.Sliced; bg.pixelsPerUnitMultiplier = 0.35f;
        bg.color = new Color(0.04f, 0.03f, 0.03f, 0.72f);
        bg.raycastTarget = false;
        var vl = itemTooltip.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.padding = new RectOffset(26, 26, 18, 18); vl.spacing = 8;
        vl.childControlWidth = vl.childControlHeight = true;
        vl.childForceExpandWidth = true; vl.childForceExpandHeight = false;
        var fit = itemTooltip.gameObject.AddComponent<ContentSizeFitter>();
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Balon kuyruğu (eşyaya bakan köşe)
        tail = RuntimeUI.MakeImage("Tail", itemTooltip, null, bg.color);
        tail.raycastTarget = false;
        tail.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        tail.rectTransform.sizeDelta = new Vector2(26, 26);
        tail.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);

        cardTitle = RuntimeUI.MakeText("Title", itemTooltip, "", 40, Color.white, TextAlignmentOptions.Left);
        var line = RuntimeUI.MakeImage("Line", itemTooltip, null, new Color(1f, 1f, 1f, 0.85f));
        line.raycastTarget = false;
        var le = line.gameObject.AddComponent<LayoutElement>(); le.preferredHeight = 4; le.minHeight = 4;
        cardDesc = RuntimeUI.MakeText("Desc", itemTooltip, "", 31, new Color(1f, 0.96f, 0.88f), TextAlignmentOptions.TopLeft);
        cardDesc.fontStyle = FontStyles.Normal;

        // Fiyat kutusu (sağ alt)
        var row = RuntimeUI.MakeRect("PriceRow", itemTooltip);
        row.gameObject.AddComponent<LayoutElement>().preferredHeight = 58;
        var box = RuntimeUI.MakeImage("PriceBox", row, cfg.roundedSprite, new Color(1f, 1f, 1f, 0.12f));
        box.type = Image.Type.Sliced; box.pixelsPerUnitMultiplier = 0.6f; box.raycastTarget = false;
        box.rectTransform.anchorMin = box.rectTransform.anchorMax = new Vector2(1, 0.5f);
        box.rectTransform.pivot = new Vector2(1, 0.5f);
        box.rectTransform.anchoredPosition = Vector2.zero;
        box.rectTransform.sizeDelta = new Vector2(120, 56);
        cardPrice = RuntimeUI.MakeText("Price", box.transform, "", 36, new Color(0.45f, 0.75f, 1f), TextAlignmentOptions.Right);
        cardPrice.rectTransform.anchorMin = Vector2.zero; cardPrice.rectTransform.anchorMax = new Vector2(0.55f, 1);
        cardPrice.rectTransform.offsetMin = Vector2.zero; cardPrice.rectTransform.offsetMax = Vector2.zero;
        var crystal = RuntimeUI.MakeImage("Crystal", box.transform, cfg.crystalSprite);
        crystal.preserveAspect = true; crystal.raycastTarget = false;
        crystal.rectTransform.anchorMin = new Vector2(0.58f, 0.1f); crystal.rectTransform.anchorMax = new Vector2(0.95f, 0.9f);
        crystal.rectTransform.offsetMin = Vector2.zero; crystal.rectTransform.offsetMax = Vector2.zero;

        var group = itemTooltip.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false; group.interactable = false;
        itemTooltip.gameObject.SetActive(false);
    }

    const float CardWidth = 580f;
    Image tail;
    TextMeshProUGUI cardTitle, cardDesc, cardPrice;

    public static void ShowItemCard(ShopItemData item, RectTransform anchor)
    {
        if (instance == null || item == null || anchor == null) return;
        instance.ShowCard(item, anchor);
    }

    public static void HideItemCard()
    {
        if (instance != null && instance.itemTooltip != null) instance.itemTooltip.gameObject.SetActive(false);
    }

    void ShowCard(ShopItemData item, RectTransform anchor)
    {
        cardTitle.text = Loc.Upper(item.DisplayName);
        cardDesc.text = item.Description;
        cardPrice.text = item.price.ToString();
        itemTooltip.gameObject.SetActive(true);
        LayoutRebuilder.ForceRebuildLayoutImmediate(itemTooltip);

        // Eşyanın sağ üst köşesini bu canvas'ın koordinatlarına çevir
        var srcCanvas = anchor.GetComponentInParent<Canvas>();
        Camera cam = srcCanvas != null && srcCanvas.renderMode != RenderMode.ScreenSpaceOverlay ? srcCanvas.worldCamera : null;
        var corners = new Vector3[4];
        anchor.GetWorldCorners(corners); // 0 sol-alt, 1 sol-üst, 2 sağ-üst, 3 sağ-alt
        var root = (RectTransform)canvas.transform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(root, RectTransformUtility.WorldToScreenPoint(cam, corners[2]), null, out var topRight);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(root, RectTransformUtility.WorldToScreenPoint(cam, corners[1]), null, out var topLeft);

        Vector2 size = itemTooltip.rect.size;
        Vector2 half = root.rect.size * 0.5f;
        const float gap = 22f;
        // Sağa sığmıyorsa sol üste aç
        bool flip = topRight.x + gap + size.x > half.x - 10;
        Vector2 basePt = flip ? topLeft : topRight;
        itemTooltip.pivot = flip ? new Vector2(1, 0) : Vector2.zero;
        float x = flip ? basePt.x - gap : basePt.x + gap;
        float y = Mathf.Min(basePt.y + gap * 0.5f, half.y - 10 - size.y);
        itemTooltip.anchoredPosition = new Vector2(x, y);
        float tailY = Mathf.Clamp(basePt.y - y, 18f, size.y - 18f);
        tail.rectTransform.anchorMin = tail.rectTransform.anchorMax = new Vector2(flip ? 1 : 0, 0);
        tail.rectTransform.anchoredPosition = new Vector2(0, tailY);

        itemTooltip.DOKill();
        var g = itemTooltip.GetComponent<CanvasGroup>();
        g.alpha = 0f;
        g.DOFade(1f, 0.12f).SetUpdate(true).SetTarget(itemTooltip);
    }
}
