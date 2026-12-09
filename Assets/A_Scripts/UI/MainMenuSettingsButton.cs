using UnityEngine;
using UnityEngine.EventSystems;

// Ana menüdeki çizili dişli: tıklanınca ayarlar paneli açılır. Sahnede varsa GameOverlay kendi AYARLAR butonunu gizler.
public class MainMenuSettingsButton : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        GameOverlay.OpenSettingsPanel();
    }
}
