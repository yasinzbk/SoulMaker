#if UNITY_EDITOR
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor.U2D;
using UnityEngine.U2D;

// Steam demo kurulumu. Tekrar tekrar çalıştırılabilir (idempotent).
// Menü: Reenkarnasyon > Demo Kurulumunu Uygula
// Batch: Unity.exe -batchmode -quit -projectPath <p> -executeMethod DemoSetup.RunAll
public static class DemoSetup
{
    const string MainMenuScene = "Assets/Scenes/MainMenu.unity";
    const string GameScene = "Assets/Scenes/SampleScene.unity";
    const string ItemIconDir = "Assets/Images/Items";

    [MenuItem("Reenkarnasyon/Demo Kurulumunu Uygula")]
    public static void RunAll()
    {
        ConfigureTextures();
        CreateItemIcons();
        CreateAtlases();
        ApplyTranslations(false);
        SetupItems();
        CreateDemoConfig();
        SetupMainMenu();
        SetupGameScene();
        ConfigurePlayer();
        AssetDatabase.SaveAssets();
        Debug.Log("[DemoSetup] Tamamlandı.");
    }

    [MenuItem("Reenkarnasyon/Çevirileri Zorla Yeniden Yaz")]
    public static void ForceTranslations() { ApplyTranslations(true); AssetDatabase.SaveAssets(); }

    // ---------------- Proje ayarları ----------------
    static void ConfigurePlayer()
    {
        PlayerSettings.companyName = "SoulMaker";
        PlayerSettings.productName = "Reenkarnasyon A.Ş.";
        PlayerSettings.bundleVersion = "0.9.0-demo";
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = true;
        PlayerSettings.visibleInBackground = true;
    }

    // Görseller sıkıştırılmadan build ~680MB oluyordu. Karakterler ekranda ~700px, 1024 yeterli.
    static void ConfigureTextures()
    {
        var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Images" });
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var g in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(g);
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp == null) continue;
                bool character = path.Contains("/Characters/");
                int max = character ? 1024 : 2048;
                bool changed = false;

                var def = imp.GetDefaultPlatformTextureSettings();
                if (def.maxTextureSize != max || def.textureCompression != TextureImporterCompression.Compressed || !def.crunchedCompression)
                {
                    def.maxTextureSize = max;
                    def.textureCompression = TextureImporterCompression.Compressed;
                    def.crunchedCompression = true; // NPOT sprite'lar da küçülsün
                    def.compressionQuality = 70;
                    imp.SetPlatformTextureSettings(def);
                    changed = true;
                }
                var sa = imp.GetPlatformTextureSettings("Standalone");
                if (sa.overridden) { sa.overridden = false; imp.SetPlatformTextureSettings(sa); changed = true; }
                if (imp.mipmapEnabled) { imp.mipmapEnabled = false; changed = true; }
                if (changed) imp.SaveAndReimport();
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
    }

    // NPOT (4'ün katı olmayan) sprite'lar tek başına sıkıştırılamıyor; atlas dokuları sıkıştırılabilir.
    static void CreateAtlases()
    {
        Directory.CreateDirectory("Assets/Atlases");
        foreach (var folder in new[] { "UI", "Characters", "Screen", "Backgrounds", "Items", "Tutorial" })
        {
            string folderPath = "Assets/Images/" + folder;
            if (!AssetDatabase.IsValidFolder(folderPath)) continue;
            string path = $"Assets/Atlases/{folder}.spriteatlasv2";
            if (!File.Exists(path))
            {
                var atlas = new SpriteAtlasAsset();
                atlas.Add(new Object[] { AssetDatabase.LoadAssetAtPath<DefaultAsset>(folderPath) });
                SpriteAtlasAsset.Save(atlas, path);
                AssetDatabase.ImportAsset(path);
            }
            var imp = AssetImporter.GetAtPath(path) as SpriteAtlasImporter;
            if (imp == null) { Debug.LogWarning("[DemoSetup] Atlas importer yok: " + path); continue; }
            imp.includeInBuild = true;
            imp.packingSettings = new SpriteAtlasPackingSettings { enableRotation = false, enableTightPacking = false, enableAlphaDilation = true, padding = 4 };
            imp.textureSettings = new SpriteAtlasTextureSettings { readable = false, generateMipMaps = false, sRGB = true, filterMode = FilterMode.Bilinear };
            imp.SetPlatformSettings(new TextureImporterPlatformSettings
            {
                name = "DefaultTexturePlatform", maxTextureSize = 4096,
                textureCompression = TextureImporterCompression.Compressed, crunchedCompression = true, compressionQuality = 60
            });
            imp.SaveAndReimport();
        }
    }

    // ---------------- Geçici eşya ikonları (prosedürel) ----------------
    static void CreateItemIcons()
    {
        Directory.CreateDirectory(ItemIconDir);
        WriteIcon("item_glasses", DrawGlasses);
        WriteIcon("item_amulet", DrawAmulet);
        WriteIcon("item_scales", DrawScales);
        AssetDatabase.Refresh();
        foreach (var n in new[] { "item_glasses", "item_amulet", "item_scales" })
        {
            var imp = (TextureImporter)AssetImporter.GetAtPath($"{ItemIconDir}/{n}.png");
            if (imp.textureType != TextureImporterType.Sprite)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.alphaIsTransparency = true;
                imp.mipmapEnabled = false;
                imp.SaveAndReimport();
            }
        }
    }

    delegate void Painter(Color[] px, int s);

    static void WriteIcon(string name, Painter paint)
    {
        string path = $"{ItemIconDir}/{name}.png";
        if (File.Exists(path)) return;
        const int s = 256;
        var px = new Color[s * s];
        paint(px, s);
        var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
        tex.SetPixels(px);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    static readonly Color Gold = new Color(0.95f, 0.75f, 0.25f);
    static readonly Color Ink = new Color(0.25f, 0.16f, 0.08f);

    static void Blend(Color[] px, int s, int x, int y, Color c, float a)
    {
        if (x < 0 || y < 0 || x >= s || y >= s || a <= 0) return;
        var d = px[y * s + x];
        float outA = a + d.a * (1 - a);
        if (outA <= 0) return;
        px[y * s + x] = new Color((c.r * a + d.r * d.a * (1 - a)) / outA, (c.g * a + d.g * d.a * (1 - a)) / outA, (c.b * a + d.b * d.a * (1 - a)) / outA, outA);
    }

    // Kenarları yumuşatılmış daire halkası / dolu daire
    static void Ring(Color[] px, int s, float cx, float cy, float r, float w, Color c, bool fill = false)
    {
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                float a = fill ? Mathf.Clamp01(r - d + 0.5f) : Mathf.Clamp01(w / 2 - Mathf.Abs(d - r) + 0.5f);
                Blend(px, s, x, y, c, a);
            }
    }

    static void Line(Color[] px, int s, Vector2 p0, Vector2 p1, float w, Color c)
    {
        Vector2 dir = p1 - p0; float len2 = dir.sqrMagnitude;
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                var p = new Vector2(x, y);
                float t = Mathf.Clamp01(Vector2.Dot(p - p0, dir) / len2);
                float d = Vector2.Distance(p, p0 + dir * t);
                Blend(px, s, x, y, c, Mathf.Clamp01(w / 2 - d + 0.5f));
            }
    }

    static void DrawGlasses(Color[] px, int s)
    {
        Ring(px, s, 78, 120, 46, 0, new Color(0.6f, 0.85f, 1f, 0.45f), true);
        Ring(px, s, 178, 120, 46, 0, new Color(0.6f, 0.85f, 1f, 0.45f), true);
        Ring(px, s, 78, 120, 46, 14, Gold);
        Ring(px, s, 178, 120, 46, 14, Gold);
        Line(px, s, new Vector2(118, 138), new Vector2(138, 138), 12, Gold);
        Line(px, s, new Vector2(34, 132), new Vector2(10, 170), 10, Gold);
        Line(px, s, new Vector2(222, 132), new Vector2(246, 170), 10, Gold);
        Ring(px, s, 64, 136, 10, 0, new Color(1, 1, 1, 0.8f), true);
    }

    static void DrawAmulet(Color[] px, int s)
    {
        Line(px, s, new Vector2(128, 230), new Vector2(70, 150), 7, Ink);
        Line(px, s, new Vector2(128, 230), new Vector2(186, 150), 7, Ink);
        Ring(px, s, 128, 100, 70, 0, Gold, true);
        Ring(px, s, 128, 100, 70, 10, Ink);
        Ring(px, s, 128, 100, 38, 0, new Color(0.35f, 0.6f, 0.95f), true);
        Ring(px, s, 128, 100, 16, 0, Color.white, true);
        Ring(px, s, 128, 100, 7, 0, Ink, true);
    }

    static void DrawScales(Color[] px, int s)
    {
        Line(px, s, new Vector2(128, 30), new Vector2(128, 210), 12, Gold);
        Line(px, s, new Vector2(60, 30), new Vector2(196, 30), 12, Gold);
        Line(px, s, new Vector2(40, 200), new Vector2(216, 200), 14, Gold);
        foreach (float cx in new[] { 40f, 216f })
        {
            Line(px, s, new Vector2(cx, 200), new Vector2(cx - 34, 120), 4, Ink);
            Line(px, s, new Vector2(cx, 200), new Vector2(cx + 34, 120), 4, Ink);
            Line(px, s, new Vector2(cx - 40, 116), new Vector2(cx + 40, 116), 14, Gold);
        }
        Ring(px, s, 128, 214, 14, 0, Gold, true);
    }

    // ---------------- Çeviriler ----------------
    static void ApplyTranslations(bool force)
    {
        foreach (var g in AssetDatabase.FindAssets("t:SoulData", new[] { "Assets/Data_Souls" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            var soul = AssetDatabase.LoadAssetAtPath<SoulData>(path);
            if (!Translations_EN.Souls.TryGetValue(soul.name, out var t)) { Debug.LogWarning("[DemoSetup] Çeviri yok: " + soul.name); continue; }

            Undo.RecordObject(soul, "EN translation");
            Set(ref soul.soulNameEN, t.name, force);
            Set(ref soul.fullBackstoryEN, t.backstory, force);
            for (int i = 0; i < soul.dialogueLines.Count && i < t.lines.Length; i++)
                Set(ref soul.dialogueLines[i].textEN, t.lines[i], force);
            if (soul.dialogueLines.Count != t.lines.Length)
                Debug.LogWarning($"[DemoSetup] {soul.name}: {soul.dialogueLines.Count} satır var, {t.lines.Length} çeviri var");
            Set(ref soul.optionA.lifeDescriptionEN, t.descA, force);
            Set(ref soul.optionA.endingTextEN, t.endA, force);
            Set(ref soul.optionB.lifeDescriptionEN, t.descB, force);
            Set(ref soul.optionB.endingTextEN, t.endB, force);
            EditorUtility.SetDirty(soul);
        }
    }

    static void Set(ref string field, string value, bool force)
    {
        if (force || string.IsNullOrEmpty(field)) field = value;
    }

    static void SetupItems()
    {
        foreach (var kv in Translations_EN.Items)
        {
            var item = AssetDatabase.LoadAssetAtPath<ShopItemData>($"Assets/DATAS/{kv.Key}.asset");
            if (item == null) continue;
            var t = kv.Value;
            // Sadece placeholder (efektsiz) eşyaları doldur, elle düzenlenmişleri bozma
            if (item.effect != ItemEffect.None && !string.IsNullOrEmpty(item.itemNameEN)) continue;
            item.itemName = t.trName; item.itemNameEN = t.enName;
            item.itemDescription = t.trDesc; item.itemDescriptionEN = t.enDesc;
            item.price = t.price; item.effect = t.effect; item.type = t.type;
            item.itemIcon = AssetDatabase.LoadAssetAtPath<Sprite>($"{ItemIconDir}/{t.icon}.png");
            EditorUtility.SetDirty(item);
        }
    }

    // ---------------- DemoConfig ----------------
    static Sprite FindSprite(string name)
    {
        foreach (var g in AssetDatabase.FindAssets(name.Split('_')[0] + " t:Sprite", new[] { "Assets/Images" }))
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            var s = AssetDatabase.LoadAllAssetsAtPath(p).OfType<Sprite>().FirstOrDefault(x => x.name == name);
            if (s != null) return s;
        }
        foreach (var g in AssetDatabase.FindAssets("t:Sprite", new[] { "Assets/Images" }))
        {
            var s = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(g)).OfType<Sprite>().FirstOrDefault(x => x.name == name);
            if (s != null) return s;
        }
        Debug.LogWarning("[DemoSetup] Sprite bulunamadı: " + name);
        return null;
    }

    static void CreateDemoConfig()
    {
        Directory.CreateDirectory("Assets/Resources");
        const string path = "Assets/Resources/DemoConfig.asset";
        var cfg = AssetDatabase.LoadAssetAtPath<DemoConfig>(path);
        if (cfg == null) { cfg = ScriptableObject.CreateInstance<DemoConfig>(); AssetDatabase.CreateAsset(cfg, path); }

        if (cfg.font == null) cfg.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if (cfg.buttonSprite == null) cfg.buttonSprite = FindSprite("Panels_2");
        if (cfg.panelSprite == null) cfg.panelSprite = FindSprite("Panels_1");
        if (cfg.slotSprite == null) cfg.slotSprite = FindSprite("Panels_2");
        if (cfg.crystalSprite == null) cfg.crystalSprite = FindSprite("kristal_0");
        ImportTutorialImages();
        cfg.tutorialSoul = Tut("tut_soul") ?? cfg.tutorialSoul ?? FindSprite("angel-1_0");
        cfg.tutorialPillar = Tut("tut_judgement") ?? cfg.tutorialPillar ?? FindSprite("tablet-2_0");
        cfg.tutorialCard = Tut("tut_card") ?? cfg.tutorialCard ?? FindSprite("Parsomen_0");
        cfg.tutorialShop = Tut("tut_shop") ?? cfg.tutorialShop ?? FindSprite("Parsomen_0");
        EditorUtility.SetDirty(cfg);
    }

    static void ImportTutorialImages()
    {
        if (!Directory.Exists("Assets/Images/Tutorial")) return;
        AssetDatabase.Refresh();
        foreach (var f in Directory.GetFiles("Assets/Images/Tutorial", "*.png"))
        {
            var imp = AssetImporter.GetAtPath(f.Replace('\\', '/')) as TextureImporter;
            if (imp == null || imp.textureType == TextureImporterType.Sprite && imp.spriteImportMode == SpriteImportMode.Single) continue;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.mipmapEnabled = false;
            imp.SaveAndReimport();
        }
    }

    // Images/Tutorial altındaki ekran görüntüleri (varsa) tutorial görseli olur
    static Sprite Tut(string name) => AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Images/Tutorial/{name}.png");

    // ---------------- Sahneler ----------------
    static Transform Find(UnityEngine.SceneManagement.Scene scene, string path)
    {
        var parts = path.Split('/');
        var root = scene.GetRootGameObjects().FirstOrDefault(g => g.name == parts[0]);
        if (root == null) return null;
        Transform t = root.transform;
        for (int i = 1; i < parts.Length && t != null; i++) t = t.Find(parts[i]);
        if (t == null) Debug.LogWarning("[DemoSetup] Bulunamadı: " + path);
        return t;
    }

    static void Localize(UnityEngine.SceneManagement.Scene scene, string path, string key)
    {
        var t = Find(scene, path);
        if (t == null) return;
        var lt = t.GetComponent<LocalizedText>() ?? t.gameObject.AddComponent<LocalizedText>();
        lt.key = key;
        t.GetComponent<TMP_Text>().text = Loc.Get(key);
    }

    static void SetupMainMenu()
    {
        var scene = EditorSceneManager.OpenScene(MainMenuScene, OpenSceneMode.Single);
        Localize(scene, "Canvas/Butonlar/ParentButon/Buton/Text (TMP)", "menu.play");
        Localize(scene, "Canvas/Butonlar/ParentButon (1)/Buton/Text (TMP)", "menu.quit");

        // Eski küçük "Ayar" butonu ve paneli (AudioManager ile tüm sahnelere taşınıyordu) -> GameOverlay'e devredildi
        var oldCanvas = Find(scene, "AudioManager/Canvas");
        if (oldCanvas != null) oldCanvas.gameObject.SetActive(false);
        var sm = Find(scene, "AudioManager")?.GetComponent<SettingsManager>();
        if (sm != null) { sm.musicSlider = sm.sfxSlider = sm.voiceSlider = null; EditorUtility.SetDirty(sm); }

        // DEMO etiketi (logonun altında)
        var canvas = Find(scene, "Canvas");
        if (canvas != null)
        {
            var existing = canvas.Find("DemoTag");
            var tag = existing != null ? existing.GetComponent<TextMeshProUGUI>() : MakeLabel(canvas, "DemoTag", "menu.demo", 64, new Color(0.95f, 0.8f, 0.3f));
            var rt = (RectTransform)tag.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(480, -560);
            rt.sizeDelta = new Vector2(300, 90);
            rt.localRotation = Quaternion.Euler(0, 0, 8);
            tag.fontStyle = FontStyles.Bold;
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void SetupGameScene()
    {
        var scene = EditorSceneManager.OpenScene(GameScene, OpenSceneMode.Single);

        foreach (var slot in new[] { "SHopSlot", "SHopSlot (1)", "SHopSlot (2)" })
        {
            Localize(scene, $"Canvas/ShopScreen/ShopSlotlari/{slot}/Text (TMP)", "game.sold");
            // Satın al butonu: metni ShopSlotUI yazar, sadece büyüt
            var b = Find(scene, $"Canvas/ShopScreen/ShopSlotlari/{slot}/Button") as RectTransform;
            if (b != null)
            {
                b.sizeDelta = new Vector2(230, 56);
                var tmp = b.GetComponentInChildren<TextMeshProUGUI>();
                tmp.enableAutoSizing = true; tmp.fontSizeMin = 16; tmp.fontSizeMax = 30;
                tmp.text = Loc.Get("game.buy");
                var img = b.GetComponent<Image>();
                var btnSprite = FindSprite("Panels_2");
                if (btnSprite != null) img.sprite = btnSprite;
            }
            var icon = Find(scene, $"Canvas/ShopScreen/ShopSlotlari/{slot}/EsyaResmi") as RectTransform;
            if (icon != null) icon.sizeDelta = new Vector2(150, 150);
        }
        Localize(scene, "Canvas/DaySumPanel/NextDayButton/SonrakiGuneGec", "game.nextday");
        Localize(scene, "Canvas/EndScreen/ParentButon (1)/Buton/Text (TMP)", "game.exit");

        // Tooltip ikon referansı
        var shop = Find(scene, "ScreanTransitionManager")?.GetComponent<ShopManager>();
        var tipIcon = Find(scene, "Canvas/ShopScreen/TooltipPanel/IconItem");
        if (shop != null && tipIcon != null) { shop.tooltipIcon = tipIcon.GetComponent<Image>(); EditorUtility.SetDirty(shop); }

        // Ok etiketleri + market başlığı (geri bildirim: sağın market olduğu anlaşılmıyor)
        ArrowLabel(scene, "Canvas/SoulScreen/SolaGit/LeftARROW", "game.card");
        ArrowLabel(scene, "Canvas/SoulScreen/SagaGit/LeftARROW", "game.shop");
        ArrowLabel(scene, "Canvas/BackstoryScreen/SAGAGit/rightARROW", "game.back");
        ArrowLabel(scene, "Canvas/ShopScreen/SOLaGit/leftARROW", "game.back");
        var shopScreen = Find(scene, "Canvas/ShopScreen");
        if (shopScreen != null && shopScreen.Find("ShopTitle") == null)
        {
            var title = MakeLabel(shopScreen, "ShopTitle", "game.shoptitle", 90, new Color(0.25f, 0.16f, 0.08f));
            var rt = (RectTransform)title.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(0, -150);
            rt.sizeDelta = new Vector2(800, 120);
            title.fontStyle = FontStyles.Bold;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void ArrowLabel(UnityEngine.SceneManagement.Scene scene, string arrowPath, string key)
    {
        var arrow = Find(scene, arrowPath);
        if (arrow == null || arrow.Find("ArrowLabel") != null) return;
        var bg = new GameObject("ArrowLabel", typeof(RectTransform), typeof(Image));
        bg.transform.SetParent(arrow, false);
        var rt = (RectTransform)bg.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0);
        rt.anchoredPosition = new Vector2(0, -32);
        rt.sizeDelta = new Vector2(230, 50);
        var img = bg.GetComponent<Image>();
        img.color = new Color(0.08f, 0.06f, 0.05f, 0.7f);
        img.raycastTarget = false;
        var label = MakeLabel(bg.transform, "Text", key, 30, new Color(1f, 0.95f, 0.8f));
        var lrt = (RectTransform)label.transform;
        lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one; lrt.offsetMin = lrt.offsetMax = Vector2.zero;
        label.fontStyle = FontStyles.Bold;
    }

    static TextMeshProUGUI MakeLabel(Transform parent, string name, string key, float size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        tmp.text = Loc.Get(key);
        go.AddComponent<LocalizedText>().key = key;
        return tmp;
    }
}
#endif
