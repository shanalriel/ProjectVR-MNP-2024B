
using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsManager : MonoBehaviour
{
    [Header("UI Sliders")]
    [SerializeField] private Slider ambienceSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private const string AMBIENCE_KEY = "AmbienceVolume";
    private const string MUSIC_KEY = "MusicVolume";
    private const string SFX_KEY = "SFXVolume";

    private void Start()
    {
        // Load saved settings
        float ambience = PlayerPrefs.GetFloat(AMBIENCE_KEY, 1f);
        float music = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        float sfx = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        // Update slider positions without triggering their events
        ambienceSlider.SetValueWithoutNotify(ambience);
        musicSlider.SetValueWithoutNotify(music);
        sfxSlider.SetValueWithoutNotify(sfx);

        // Apply saved settings to the Audio Mixer
        AudioManager.Instance.SetAmbience(ambience);
        AudioManager.Instance.SetMusic(music);
        AudioManager.Instance.SetSFX(sfx);
    }

    public void SetAmbienceVolume(float value)
    {
        AudioManager.Instance.SetAmbience(value);
    }

    public void SetMusicVolume(float value)
    {
        AudioManager.Instance.SetMusic(value);
    }

    public void SetSFXVolume(float value)
    {
        AudioManager.Instance.SetSFX(value);
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}
