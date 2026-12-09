using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Ana menüdeki taş butonlar: Türkçede yazısı çizili görsel, diğer dillerde yazısız taş + metin
public class MenuStoneLabel : MonoBehaviour
{
    public Sprite turkish;
    public Sprite blank;
    public TextMeshProUGUI label;

    void OnEnable() { Loc.OnLanguageChanged += Refresh; Refresh(); }
    void OnDisable() { Loc.OnLanguageChanged -= Refresh; }

    void Refresh()
    {
        bool tr = Loc.Current == GameLanguage.TR || blank == null;
        var img = GetComponent<Image>();
        if (img != null) img.sprite = tr ? turkish : blank;
        if (label != null) label.gameObject.SetActive(!tr);
    }
}
