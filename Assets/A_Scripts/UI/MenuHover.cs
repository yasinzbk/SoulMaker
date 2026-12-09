using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

// Menüdeki çizili butonlar için hafif büyüme (animasyon ayarına göre)
public class MenuHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float hoverScale = 1.06f;
    Vector3 baseScale = Vector3.one;

    void Awake() => baseScale = transform.localScale;
    void OnDisable() { transform.DOKill(); transform.localScale = baseScale; }

    float Target(float s) => 1f + (s - 1f) * Mathf.Max(0.5f, UIMotion.Factor);

    public void OnPointerEnter(PointerEventData e) => transform.DOScale(baseScale * Target(hoverScale), 0.15f).SetUpdate(true);
    public void OnPointerExit(PointerEventData e) => transform.DOScale(baseScale, 0.15f).SetUpdate(true);
    public void OnPointerDown(PointerEventData e) => transform.DOScale(baseScale * 0.97f, 0.08f).SetUpdate(true);
    public void OnPointerUp(PointerEventData e) => transform.DOScale(baseScale * Target(hoverScale), 0.1f).SetUpdate(true);
}
