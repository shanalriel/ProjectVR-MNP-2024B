
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public class MixerTest : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            mixer.SetFloat("AmbienceVolume", 0f);
            mixer.SetFloat("SFXVolume", 0f);

            Debug.Log("Both volumes set to 0 dB");
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            mixer.SetFloat("AmbienceVolume", -10f);

            Debug.Log("Ambience set to -10 dB");
        }

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            mixer.SetFloat("SFXVolume", -10f);

            Debug.Log("SFX set to -10 dB");
        }
    }
}
