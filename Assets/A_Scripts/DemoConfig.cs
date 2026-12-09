using TMPro;
using UnityEngine;

// Assets/Resources/DemoConfig.asset — kodla oluşturulan arayüzün (ayarlar, tutorial, slot çubuğu)
// görselleri ve Steam bağlantısı burada. Inspector'dan değiştirilebilir.
[CreateAssetMenu(fileName = "DemoConfig", menuName = "Game/Demo Config")]
public class DemoConfig : ScriptableObject
{
    [Header("Steam")]
    [Tooltip("Boş bırakılırsa 'İstek listesine ekle' butonu gizlenir. Örn: https://store.steampowered.com/app/APPID/")]
    public string steamStoreUrl = "";

    [Header("Arayüz Görselleri")]
    public TMP_FontAsset font;
    public Material fontMaterial;  // OYNA/ÇIKIŞ butonlarındaki dış hatlı (outline) materyal
    public Sprite roundedSprite;  // yuvarlak köşeli panel (tooltip, kristal sayacı)
    public Sprite buttonSprite;   // Panels_2 (taş buton)
    public Sprite panelSprite;    // Panels_1 (büyük panel)
    public Sprite slotSprite;     // envanter slotu
    public Sprite crystalSprite;  // kristal ikonu
    public Sprite leftArrowSprite;
    public Sprite rightArrowSprite;

    [Header("Tutorial Görselleri")]
    public Sprite tutorialSoul;       // ruh / diyalog
    public Sprite tutorialPillar;     // yargı sütunu
    public Sprite tutorialTablet;     // hayat tableti
    public Sprite tutorialCard;       // sol taraftaki kart (geçmiş)
    public Sprite tutorialShop;       // sağ taraftaki market

    static DemoConfig cached;
    public static DemoConfig Get()
    {
        if (cached == null) cached = Resources.Load<DemoConfig>("DemoConfig");
        if (cached == null) cached = CreateInstance<DemoConfig>();
        return cached;
    }
}
