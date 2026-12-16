
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioMixer mainMixer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadAudioSettings();
    }

    public void LoadAudioSettings()
    {
        float ambience = PlayerPrefs.GetFloat("AmbienceVolume", 1f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 1f);
        float music = PlayerPrefs.GetFloat("MusicVolume", 1f);

        mainMixer.SetFloat("AmbienceVolume", ConvertToDB(ambience));
        mainMixer.SetFloat("SFXVolume", ConvertToDB(sfx));
        mainMixer.SetFloat("MusicVolume", ConvertToDB(music));
    }

    public void SetAmbience(float value)
    {
        mainMixer.SetFloat("AmbienceVolume", ConvertToDB(value));
        PlayerPrefs.SetFloat("AmbienceVolume", value);
    }

    public void SetSFX(float value)
    {
        mainMixer.SetFloat("SFXVolume", ConvertToDB(value));
        PlayerPrefs.SetFloat("SFXVolume", value);
    }
    public void SetMusic(float value)
    {
        mainMixer.SetFloat("MusicVolume", ConvertToDB(value));
        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    private float ConvertToDB(float value)
    {
        return value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
    }
}
