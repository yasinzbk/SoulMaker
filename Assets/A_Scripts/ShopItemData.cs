using UnityEngine;

// Ýleride eþyanýn ne iþe yarayacaðýný belirlemek için bir kategori (Enum) ekliyoruz
public enum ItemType { Cosmetic, Buff, Story }

[CreateAssetMenu(fileName = "NewShopItem", menuName = "Game/Shop Item")]
public class ShopItemData : ScriptableObject
{
    public string itemName;
    [TextArea(3, 5)] public string itemDescription;
    public int price;
    public Sprite itemIcon;
    public ItemType type;

    // Ýleride "Ruhun geçmiþini gösterir", "Eksi puaný azaltýr" gibi 
    // özel efektleri yönetmek için buraya yeni deðiþkenler ekleyeceðiz.
}