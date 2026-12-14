using UnityEngine;

public class PlayAnimationAudio : StateMachineBehaviour
{
    public AudioClip soundClip;
    [Range(0f, 1f)] public float volume = 1f;
    public bool loopSound = false;
    [Tooltip("Jeda detik sebelum suara diputar setelah masuk state")]
    public float delay = 0f;

    [Header("Potong Audio (Trim)")]
    [Tooltip("Detik mulai di dalam file audio (0 = dari awal)")]
    public float startTime = 0f;
    [Tooltip("Durasi bagian audio yang diputar dalam detik (0 = putar sampai habis)")]
    public float trimDuration = 0f;

    private AudioSource audioSource;
    private float delayTimer;
    private float playTimer;
    private bool hasPlayed;
    private bool isPlayingTrimmed;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (soundClip == null) return;

        audioSource = animator.GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = animator.gameObject.AddComponent<AudioSource>();

        audioSource.spatialBlend = 1f;
        delayTimer = 0f;
        playTimer = 0f;
        hasPlayed = false;
        isPlayingTrimmed = false;

        if (delay <= 0f)
        {
            TriggerSound();
        }
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (soundClip == null) return;

        if (!hasPlayed)
        {
            delayTimer += Time.deltaTime;
            if (delayTimer >= delay)
            {
                TriggerSound();
            }
            return;
        }

        if (isPlayingTrimmed && trimDuration > 0f && audioSource != null)
        {
            playTimer += Time.deltaTime;
            if (playTimer >= trimDuration)
            {
                if (loopSound)
                {
                    playTimer = 0f;
                    audioSource.time = Mathf.Clamp(startTime, 0f, soundClip.length - 0.01f);
                }
                else
                {
                    audioSource.Stop();
                    isPlayingTrimmed = false;
                }
            }
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (audioSource != null && audioSource.clip == soundClip)
        {
            audioSource.Stop();
            audioSource.loop = false;
        }
        isPlayingTrimmed = false;
    }

    private void TriggerSound()
    {
        hasPlayed = true;
        playTimer = 0f;
        isPlayingTrimmed = true;

        audioSource.clip = soundClip;
        audioSource.volume = volume;
        audioSource.loop = loopSound && trimDuration <= 0f;
        audioSource.time = Mathf.Clamp(startTime, 0f, Mathf.Max(0f, soundClip.length - 0.01f));
        audioSource.Play();
    }
}