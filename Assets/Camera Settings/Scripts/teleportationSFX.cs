using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

[RequireComponent(typeof(TeleportationProvider), typeof(AudioSource))]
public class TeleportationSFX : MonoBehaviour
{
    [SerializeField] private bool randomizePitch = true;

    private TeleportationProvider _teleportProvider;
    private AudioSource _audioSource;

    private void Awake()
    {
        _teleportProvider = GetComponent<TeleportationProvider>();
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        _teleportProvider.locomotionEnded += PlayTeleportSFX;
    }

    private void OnDisable()
    {
        _teleportProvider.locomotionEnded -= PlayTeleportSFX;
    }

    private void PlayTeleportSFX(LocomotionProvider provider)
    {
        if (_audioSource.resource == null) return;

        _audioSource.pitch = randomizePitch ? Random.Range(0.95f, 1.05f) : 1f;
        _audioSource.Play();
    }
}