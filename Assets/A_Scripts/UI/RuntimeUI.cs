using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Kodla arayüz kurmak için küçük yardımcılar. Görseller DemoConfig'ten gelir,
// böylece oyunun taş buton / parşömen stiliyle uyumlu kalır.
public static class RuntimeUI
{
    // Ana menü butonlarıyla aynı stil: beyaz yazı + siyah dış hat (outline materyali)
    public static readonly Color TextDark = Color.white;
    // Açık taş görsellerini griye çeker; beyaz yazı okunur
    public static readonly Color StoneTint = new Color(0.5f, 0.52f, 0.6f);
    public static readonly Color ButtonTint = new Color(0.62f, 0.64f, 0.72f, 0.85f); // alfa /0.85 ile 1 olur
    public static readonly Color Dim = new Color(0f, 0f, 0f, 0.6f);

    public static Canvas MakeCanvas(string name, int sortOrder, Transform parent = null)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        if (parent != null) go.transform.SetParent(parent, false);
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortOrder;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    public static RectTransform MakeRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    public static void Stretch(RectTransform rt, float pad = 0)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(pad, pad); rt.offsetMax = new Vector2(-pad, -pad);
    }

    public static void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    public static Image MakeImage(string name, Transform parent, Sprite sprite, Color? color = null)
    {
        var rt = MakeRect(name, parent);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color ?? Color.white;
        if (sprite != null && sprite.border != Vector4.zero) img.type = Image.Type.Sliced;
        return img;
    }

    public static TextMeshProUGUI MakeText(string name, Transform parent, string text, float size, Color? color = null,
        TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        var rt = MakeRect(name, parent);
        var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
        var font = DemoConfig.Get().font;
        if (font != null) tmp.font = font;
        var mat = DemoConfig.Get().fontMaterial;
        if (mat != null) tmp.fontSharedMaterial = mat;
        tmp.fontStyle = FontStyles.Bold;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color ?? TextDark;
        tmp.alignment = align;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;
        return tmp;
    }

    public static Button MakeButton(Transform parent, string label, Vector2 size, float fontSize, UnityAction onClick)
    {
        var cfg = DemoConfig.Get();
        var img = MakeImage("Btn_" + label, parent, cfg.buttonSprite, cfg.buttonSprite != null ? ButtonTint / 0.85f : new Color(0.5f, 0.5f, 0.5f));
        img.rectTransform.sizeDelta = size;
        var btn = img.gameObject.AddComponent<Button>();
        var colors = btn.colors;
        // görsel rengi ButtonTint/0.85; normalde 0.85 ile çarpılır, üstüne gelince taş biraz açılır
        colors.normalColor = new Color(0.85f, 0.85f, 0.85f);
        colors.highlightedColor = Color.white;
        colors.selectedColor = new Color(0.85f, 0.85f, 0.85f);
        colors.pressedColor = new Color(0.7f, 0.7f, 0.7f);
        btn.colors = colors;
        if (onClick != null) btn.onClick.AddListener(onClick);
        btn.onClick.AddListener(() => AudioManager.Instance?.PlayClickSound());

        var txt = MakeText("Label", img.transform, label, fontSize);
        Stretch(txt.rectTransform, 8);
        txt.textWrappingMode = TextWrappingModes.NoWrap;
        txt.enableAutoSizing = true; txt.fontSizeMin = 18; txt.fontSizeMax = fontSize;
        return btn;
    }

    public static void SetLabel(Button b, string text)
    {
        var t = b.GetComponentInChildren<TextMeshProUGUI>();
        if (t != null) t.text = text;
    }

    public static Slider MakeSlider(Transform parent, Vector2 size, float value, Action<float> onChange)
    {
        var root = MakeRect("Slider", parent);
        root.sizeDelta = size;
        var bg = MakeImage("Bg", root, null, new Color(0.25f, 0.2f, 0.15f, 0.8f));
        bg.rectTransform.anchorMin = new Vector2(0, 0.35f); bg.rectTransform.anchorMax = new Vector2(1, 0.65f);
        bg.rectTransform.offsetMin = bg.rectTransform.offsetMax = Vector2.zero;

        var fillArea = MakeRect("Fill Area", root);
        fillArea.anchorMin = new Vector2(0, 0.35f); fillArea.anchorMax = new Vector2(1, 0.65f);
        fillArea.offsetMin = new Vector2(5, 0); fillArea.offsetMax = new Vector2(-15, 0);
        var fill = MakeImage("Fill", fillArea, null, new Color(0.35f, 0.6f, 0.95f));
        fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
        fill.rectTransform.sizeDelta = new Vector2(10, 0);

        var handleArea = MakeRect("Handle Slide Area", root);
        Stretch(handleArea);
        handleArea.offsetMin = new Vector2(10, 0); handleArea.offsetMax = new Vector2(-10, 0);
        var handle = MakeImage("Handle", handleArea, DemoConfig.Get().crystalSprite, Color.white);
        handle.preserveAspect = true;
        handle.rectTransform.sizeDelta = new Vector2(46, 0);

        var slider = root.gameObject.AddComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.minValue = 0; slider.maxValue = 1;
        slider.value = value;
        slider.onValueChanged.AddListener(v => onChange?.Invoke(v));
        return slider;
    }
}
