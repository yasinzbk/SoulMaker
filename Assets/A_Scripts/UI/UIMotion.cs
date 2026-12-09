using UnityEngine;

// Arayüz "boşta sallanma" animasyonlarının şiddeti. Geri bildirim: UI çok hareket ediyordu.
// Ayarlar menüsünden "Az / Normal" seçilebilir, varsayılan Az.
public static class UIMotion
{
    const string PrefKey = "ReducedMotion";

    public static bool Reduced
    {
        get => PlayerPrefs.GetInt(PrefKey, 1) == 1;
        set { PlayerPrefs.SetInt(PrefKey, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    // Sallanma mesafesi / ölçek farkı bu katsayı ile çarpılır
    public static float Factor => Reduced ? 0.3f : 1f;
}
