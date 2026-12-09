using UnityEngine;
using UnityEngine.UI;

// Kimlik fotoğrafı: görsel çerçeveyi (maskeli ebeveyn) tamamen doldurur.
// Uzun çizimlerde üstten (kafa görünsün), geniş çizimlerde ortadan hizalanır.
[ExecuteAlways, RequireComponent(typeof(Image))]
public class PortraitCover : MonoBehaviour
{
    Image img;
    Sprite last;
    Vector2 lastParent;

    void OnEnable() { img = GetComponent<Image>(); last = null; }

    void LateUpdate()
    {
        var parent = transform.parent as RectTransform;
        if (img == null || parent == null || img.sprite == null) return;
        Vector2 ps = parent.rect.size;
        if (img.sprite == last && ps == lastParent) return;
        last = img.sprite; lastParent = ps;

        var rt = (RectTransform)transform;
        float spriteAspect = img.sprite.rect.width / img.sprite.rect.height;
        float boxAspect = ps.x / Mathf.Max(1f, ps.y);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        if (spriteAspect < boxAspect)
        {
            // uzun çizim: genişlik doldurur, üstten hizala
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(ps.x, ps.x / spriteAspect);
            rt.anchoredPosition = Vector2.zero;
        }
        else
        {
            // geniş çizim: yükseklik doldurur, yatayda ortala
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(ps.y * spriteAspect, ps.y);
            rt.anchoredPosition = Vector2.zero;
        }
    }
}
