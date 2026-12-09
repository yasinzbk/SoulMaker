using UnityEngine;

// Eşyanın kategorisi
public enum ItemType { Cosmetic, Buff, Story }

// Eşyanın oyuna etkisi (GameFlowManager / DecisionManager okur)
public enum ItemEffect
{
    None,
    SeerGlasses,   // Tabletlerdeki maliyet, ruhun bütçesine göre yeşil/kırmızı görünür
    MercyAmulet,   // Bir sonraki "Bütçe Yetersiz" cezasını siler (tek kullanımlık)
    GoldenScales   // Başarılı eşleşme ödülü +1 yerine +2 olur
}

[CreateAssetMenu(fileName = "NewShopItem", menuName = "Game/Shop Item")]
public class ShopItemData : ScriptableObject
{
    public string itemName;
    public string itemNameEN;
    [TextArea(3, 5)] public string itemDescription;
    [TextArea(3, 5)] public string itemDescriptionEN;
    public int price;
    public Sprite itemIcon;
    public ItemType type;
    public ItemEffect effect;

    public string DisplayName => Loc.Pick(itemName, itemNameEN);
    public string Description => Loc.Pick(itemDescription, itemDescriptionEN);
}
