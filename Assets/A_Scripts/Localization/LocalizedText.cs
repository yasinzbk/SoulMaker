using TMPro;
using UnityEngine;

// Sahnedeki sabit yazilar icin: key'e gore TMP metnini secili dile ceker.
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    public string key;
    TMP_Text label;

    void Awake() { label = GetComponent<TMP_Text>(); }

    void OnEnable()
    {
        Loc.OnLanguageChanged += Refresh;
        Refresh();
    }

    void OnDisable() { Loc.OnLanguageChanged -= Refresh; }

    public void Refresh()
    {
        if (label == null) label = GetComponent<TMP_Text>();
        if (!string.IsNullOrEmpty(key)) label.text = Loc.Get(key);
    }
}
