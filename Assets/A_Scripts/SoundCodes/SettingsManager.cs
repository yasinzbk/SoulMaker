using UnityEngine;
using UnityEngine.UI;

// Ses seviyelerini yükler/kaydeder. Asıl ayar menüsü artık GameOverlay'de;
// eski slider referansları boş olabilir.
public class SettingsManager : MonoBehaviour
{
    [Header("UI Sliders (opsiyonel)")]
    public Slider musicSlider;
    public Slider sfxSlider;
    public Slider voiceSlider;

    private void Start()
    {
        float savedMusic = PlayerPrefs.GetFloat("MusicVol", 1f);
        float savedSFX = PlayerPrefs.GetFloat("SFXVol", 1f);
        float savedVoice = PlayerPrefs.GetFloat("VoiceVol", 1f);

        if (musicSlider) musicSlider.SetValueWithoutNotify(savedMusic);
        if (sfxSlider) sfxSlider.SetValueWithoutNotify(savedSFX);
        if (voiceSlider) voiceSlider.SetValueWithoutNotify(savedVoice);

        SetMusicVolume(savedMusic);
        SetSFXVolume(savedSFX);
        SetVoiceVolume(savedVoice);
    }

    public void SetMusicVolume(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.bgmSource.volume = value;
        PlayerPrefs.SetFloat("MusicVol", value);
    }

    public void SetSFXVolume(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.sfxSource.volume = value;
        PlayerPrefs.SetFloat("SFXVol", value);
    }

    public void SetVoiceVolume(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.voSource.volume = value;
        PlayerPrefs.SetFloat("VoiceVol", value);
    }
}
