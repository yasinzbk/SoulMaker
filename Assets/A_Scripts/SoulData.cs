using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ChoiceLife
{
    public string lifeLabel; // Parşömenin üstünde ne yazıyor? (Örn: "Zengin Tüccar")
    [TextArea(3, 10)] public string lifeDescription; // Fare ile üzerine gelince üst panelde ne yazacak?
    [TextArea(3, 10)] public string lifeDescriptionEN; // İngilizce
    public int coinCost; // Bu hayatın maliyeti

    [Header("Gelecek Etkisi")]
    public SoulData bonusSoul; // Bu seçilirse gelecek olan yeni ruh
    public int appearanceDayOffset; // Kaç gün sonra gelecek? (1 ise yarın, 2 ise öbür gün)

    [Header("Oyun Sonu Bilgileri")]
    public Sprite endingSprite; // Karakterin son durum görseli
    [TextArea(5, 10)] public string endingText; // Karakterin başına ne geldi?
    [TextArea(5, 10)] public string endingTextEN; // İngilizce

    public string Description => Loc.Pick(lifeDescription, lifeDescriptionEN);
    public string Ending => Loc.Pick(endingText, endingTextEN);
}

[System.Serializable]
public class DialogueLine
{
    [TextArea(3, 5)] public string text; // Ne söylüyor?
    [TextArea(3, 5)] public string textEN; // İngilizce
    public SoulEmotion emotion;          // Hangi duyguyla?
    public Sprite expression;      // O anki yüz ifadesi (Opsiyonel)
    public AudioClip voiceLine; // Ruhun konuşma mırıltısı

    public string Text => Loc.Pick(text, textEN);
}

[System.Serializable]
public class SoulResult
{
    public SoulData soul;
    public ChoiceLife selectedLife;
    public int day; // Hangi gün karar verildi?
}

[CreateAssetMenu(fileName = "NewSoulData", menuName = "Game/Soul Data")]
public class SoulData : ScriptableObject
{
    public string soulName;
    public string soulNameEN;
    public Sprite baseSprite;            // Ruhun varsayılan hali
    [TextArea(10, 20)] public string fullBackstory; // Detaylı geçmiş hikaye
    [TextArea(10, 20)] public string fullBackstoryEN;
    public int soulCoins; // Ruhun sahip olduğu iyilik parası
    public List<DialogueLine> dialogueLines;

    [Header("---- Diyalog Sonrası Karar ----")]
    public ChoiceLife optionA; // Sol parşömen
    public ChoiceLife optionB; // Sağ parşömen

    public string DisplayName => Loc.Pick(soulName, soulNameEN);
    public string Backstory => Loc.Pick(fullBackstory, fullBackstoryEN);
}
