using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameLanguage { TR = 0, EN = 1 }

// Basit iki dilli (TR/EN) yerellestirme. Arayuz metinleri bu tabloda,
// ruh / esya metinleri ise kendi ScriptableObject'lerindeki "EN" alanlarinda durur.
public static class Loc
{
    const string PrefKey = "Language";
    static bool loaded;
    static GameLanguage current;

    public static event Action OnLanguageChanged;

    public static GameLanguage Current
    {
        get
        {
            if (!loaded)
            {
                loaded = true;
                // Ilk acilista sistem dili Turkce ise TR, degilse EN
                int def = Application.systemLanguage == SystemLanguage.Turkish ? 0 : 1;
                current = (GameLanguage)PlayerPrefs.GetInt(PrefKey, def);
            }
            return current;
        }
        set
        {
            loaded = true;
            if (current == value) return;
            current = value;
            PlayerPrefs.SetInt(PrefKey, (int)value);
            PlayerPrefs.Save();
            OnLanguageChanged?.Invoke();
        }
    }

    public static bool IsEnglish => Current == GameLanguage.EN;

    // Ingilizce secili ve ceviri doluysa onu, degilse Turkce metni dondurur
    public static string Pick(string tr, string en)
    {
        if (IsEnglish && !string.IsNullOrEmpty(en)) return en;
        return tr;
    }

    public static string Get(string key)
    {
        if (Table.TryGetValue(key, out var pair)) return IsEnglish ? pair[1] : pair[0];
        return key;
    }

    public static string Format(string key, params object[] args) => string.Format(Get(key), args);

    static readonly System.Globalization.CultureInfo TrCulture = new System.Globalization.CultureInfo("tr-TR");

    // Dile göre büyük harf: TR'de i->İ, EN'de i->I (sistem dilinden bağımsız)
    public static string Upper(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        return IsEnglish ? s.ToUpperInvariant() : s.ToUpper(TrCulture);
    }

    static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
    {
        // Ana menu
        { "menu.play",        new[] { "OYNA", "PLAY" } },
        { "menu.quit",        new[] { "ÇIKIŞ", "QUIT" } },
        { "menu.settings",    new[] { "AYARLAR", "SETTINGS" } },
        { "menu.close",       new[] { "Kapat", "Close" } },
        { "menu.demo",        new[] { "DEMO", "DEMO" } },

        // Ayarlar / duraklatma
        { "set.title",        new[] { "AYARLAR", "SETTINGS" } },
        { "set.pause",        new[] { "DURAKLATILDI", "PAUSED" } },
        { "set.music",        new[] { "Müzik", "Music" } },
        { "set.sfx",          new[] { "Efektler", "Effects" } },
        { "set.voice",        new[] { "Seslendirme", "Voices" } },
        { "set.language",     new[] { "Dil", "Language" } },
        { "set.langname",     new[] { "Türkçe", "English" } },
        { "set.fullscreen",   new[] { "Tam Ekran", "Fullscreen" } },
        { "set.on",           new[] { "Açık", "On" } },
        { "set.off",          new[] { "Kapalı", "Off" } },
        { "set.resume",       new[] { "Devam Et", "Resume" } },
        { "set.mainmenu",     new[] { "Ana Menü", "Main Menu" } },
        { "set.quit",         new[] { "Oyundan Çık", "Quit Game" } },
        { "set.close",        new[] { "Kapat", "Close" } },
        { "set.motion",       new[] { "Animasyonlar", "Animations" } },
        { "set.motion.low",   new[] { "Az", "Reduced" } },
        { "set.motion.normal",new[] { "Normal", "Normal" } },
        { "set.howto",        new[] { "Nasıl Oynanır", "How to Play" } },

        // Tutorial
        { "tut.prev",         new[] { "Geri", "Back" } },
        { "tut.next",         new[] { "İleri", "Next" } },
        { "tut.done",         new[] { "Anladım!", "Got it!" } },
        { "tut.1.title",      new[] { "Reenkarnasyon A.Ş.'ye Hoş Geldin!", "Welcome to Reincarnation Inc.!" } },
        { "tut.1.body",       new[] {
            "Artık bir <b>Kadim Yargıç</b> adayısın. Her gün kapına <b>3 ruh</b> gelir.\n\nRuhları dinle: konuşmayı ilerletmek için <b>tıkla</b> ya da <b>BOŞLUK</b>'a bas.\n\n3 günlük deneme sürenin sonunda Baş Melek seni değerlendirecek: ya kadroya alınırsın ya da kovulursun.",
            "You are now a candidate <b>Ancient Judge</b>. Every day <b>3 souls</b> come to your desk.\n\nListen to them: <b>click</b> or press <b>SPACE</b> to advance the conversation.\n\nAt the end of your 3-day trial, the Archangel will evaluate you: you'll either join the staff or get fired." } },
        { "tut.2.title",      new[] { "Yargı Sütunu ve Hayat Tabletleri", "The Pillar of Judgement and Life Tablets" } },
        { "tut.2.body",       new[] {
            "Konuşma bitince <b>Yargı Sütunu</b> yükselir. Ona tıkla, iki <b>hayat tableti</b> çıksın.\n\nTabletin <b>üzerine gel</b>: o hayatın ne olduğu yukarıda yazar.\nTablete <b>tıkla</b>: ruh o hayata reenkarne olur.\n\nBazı seçimler ileride yeni ruhların kapına gelmesine yol açar...",
            "When the conversation ends, the <b>Pillar of Judgement</b> rises. Click it to reveal two <b>life tablets</b>.\n\n<b>Hover</b> a tablet to read what that life is.\n<b>Click</b> a tablet to reincarnate the soul into it.\n\nSome choices will bring new souls to your door later on..." } },
        { "tut.3.title",      new[] { "Ekonomi: İyilik Kristalleri", "Economy: Kindness Crystals" } },
        { "tut.3.body",       new[] {
            "Her ruhun geçmiş hayatında biriktirdiği <b>İyilik Kristali</b> vardır. Her tabletin altında o hayatın <b>bedeli</b> yazar.\n\n• Ruhun kristali bedele <b>yetiyorsa</b>: artan kristal + <b>1 ödül</b> senin maaşın olur.\n• <b>Yetmiyorsa</b>: aradaki fark <b>senin kasandan</b> çıkar!\n\nKasan sol üstte görünür. Biriktirdiğin kristalleri markette harcayabilirsin.",
            "Every soul carries <b>Kindness Crystals</b> earned in its past life. Each tablet shows the <b>cost</b> of that life.\n\n• If the soul's crystals <b>cover</b> the cost: the leftover + <b>1 bonus</b> becomes your wage.\n• If they <b>don't</b>: the difference comes out of <b>your vault</b>!\n\nYour vault is shown top-left. Spend your savings at the shop." } },
        { "tut.4.title",      new[] { "Sol Ok: Ruh Kartı", "Left Arrow: Soul Card" } },
        { "tut.4.body",       new[] {
            "Ekranın solundaki <b>ok</b> seni ruhun <b>kartına</b> götürür.\n\nKartta ruhun geçmişi, nasıl öldüğü, son sözü ve kaç <b>İyilik Kristali</b> olduğu yazar.\n\nKarar vermeden önce kartı okumak, kasanı korumanın en iyi yoludur.",
            "The <b>arrow</b> on the left side of the screen takes you to the soul's <b>card</b>.\n\nThe card shows the soul's past, how it died, its last words and how many <b>Kindness Crystals</b> it has.\n\nReading the card before you decide is the best way to protect your vault." } },
        { "tut.5.title",      new[] { "Sağ Ok: Market", "Right Arrow: Shop" } },
        { "tut.5.body",       new[] {
            "Ekranın sağındaki <b>ok</b> seni <b>Market</b>'e götürür.\n\nKristallerinle işini kolaylaştıran eşyalar alabilirsin. Eşyanın üzerine gelince adı, fiyatı ve ne işe yaradığı görünür.\n\nSatın aldığın eşyalar sol alttaki <b>envanter slotlarında</b> durur.",
            "The <b>arrow</b> on the right side of the screen takes you to the <b>Shop</b>.\n\nSpend your crystals on items that make the job easier. Hover an item to see its name, price and what it does.\n\nItems you buy appear in the <b>inventory slots</b> at the bottom-left." } },

        // Oyun ici
        { "game.sold",        new[] { "SATILDI", "SOLD" } },
        { "game.buy",         new[] { "SATIN AL", "BUY" } },
        { "game.owned",       new[] { "SAHİPSİN", "OWNED" } },
        { "game.nextday",     new[] { "Sonraki Güne Geç", "Next Day" } },
        { "game.exit",        new[] { "ÇIKIŞ", "EXIT" } },
        { "game.card",        new[] { "RUH KARTI", "SOUL CARD" } },
        { "game.shop",        new[] { "MARKET", "SHOP" } },
        { "game.back",        new[] { "GERİ", "BACK" } },
        { "game.shoptitle",   new[] { "MARKET", "SHOP" } },
        { "game.coins",       new[] { "{0} Kristal", "{0} Crystals" } },
        { "game.notenough",   new[] { "Yeterli kristalin yok!", "Not enough crystals!" } },
        { "game.bought",      new[] { "{0} satın alındı!", "Bought {0}!" } },

        // Gun ozeti
        { "sum.title",        new[] { "GÜN {0} ÖZETİ", "DAY {0} SUMMARY" } },
        { "sum.daily",        new[] { "Günlük Maaş: {0} Kristal", "Daily Wage: {0} Crystals" } },
        { "sum.total",        new[] { "Toplam Kasa: {0} Kristal", "Total Vault: {0} Crystals" } },
        { "sum.success",      new[] { "{0}: Başarılı Eşleşme (+{1}) ve (+{2} Ödül)", "{0}: Good Match (+{1}) and (+{2} Bonus)" } },
        { "sum.fail",         new[] { "{0}: Bütçe Yetersiz ({1})", "{0}: Over Budget ({1})" } },
        { "sum.mercy",        new[] { "{0}: Bütçe Yetersiz, Merhamet Muskası cezayı sildi (0)", "{0}: Over Budget, the Amulet of Mercy waived it (0)" } },

        // Ipuclari (ilk gun)
        { "hint.dialogue",    new[] { "Devam etmek için tıkla veya BOŞLUK tuşuna bas", "Click or press SPACE to continue" } },
        { "hint.column",      new[] { "Yargı Sütunu'na tıkla ve kaderi belirle", "Click the Pillar of Judgement to decide a fate" } },
        { "hint.scrolls",     new[] { "Tabletlerin üzerine gelip hayatları oku. Ruhun kristali yetmeyen hayatın farkı senin kasandan çıkar!", "Hover the tablets to read each life. If a life costs more than the soul's crystals, you pay the difference!" } },
        { "hint.arrows",      new[] { "Sol ok: ruhun geçmişi  •  Sağ ok: dükkan", "Left arrow: soul's past  •  Right arrow: shop" } },

        // Oyun sonu / demo
        { "end.title",        new[] { "Değerlendirme Sonuçları", "Evaluation Results" } },
        { "end.thanks",       new[] { "<b>Demoyu oynadığın için teşekkürler!</b>\nTam sürümde daha fazla ruh, daha fazla gün ve senin kaderin seni bekliyor.", "<b>Thanks for playing the demo!</b>\nThe full game brings more souls, more days, and a fate of your own." } },
        { "end.wishlist",     new[] { "Steam'de İstek Listene Ekle", "Wishlist on Steam" } },
        { "end.verdict.good", new[] { "Baş Melek: \"Fena değil çaylak. Kalıcı kadroya alındın!\"", "Archangel: \"Not bad, rookie. You're on the permanent staff!\"" } },
        { "end.verdict.bad",  new[] { "Baş Melek: \"Kasada para kalmamış... Kovuldun çaylak!\"", "Archangel: \"The vault is empty... You're fired, rookie!\"" } },
    };
}
