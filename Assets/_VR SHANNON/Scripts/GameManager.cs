
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Menu Panels")]
    public GameObject pausePanel;
    public GameObject optionsPanel;
    public GameObject controllerPanel;
    public GameObject galleryPanel;

    [Header("Start Menu")]
    public GameObject startMenuCanvas;
    public StartMenuManager startMenuManager;

    [Header("Player Reset")]
    public Transform xrOrigin;
    public Transform startingPosition;

    [Header("XR Input")]
    public InputActionReference leftMenuButton;

    [Header("Canvas Summoning")]
    public Transform playerCamera;
    public Transform pauseCanvas;
    public float distanceFromPlayer = 1.5f;
    public float heightOffset = -0.1f;

    [Header("Gameplay Components")]
    public Behaviour[] gameplayComponents;

    [Header("Animal Animations")]
    public Animator[] animalAnimators;

    [Header("Animal Sounds")]
    public AudioSource[] animalAudioSources;

    private bool isPaused = false;

    private CharacterController characterController;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (xrOrigin != null)
        {
            characterController =
                xrOrigin.GetComponent<CharacterController>();
        }
    }

    private void OnEnable()
    {
        if (leftMenuButton != null)
            leftMenuButton.action.performed += OnMenuPressed;
    }

    private void OnDisable()
    {
        if (leftMenuButton != null)
            leftMenuButton.action.performed -= OnMenuPressed;
    }

    private void Start()
    {
        // Application starts in the Start Menu.
        isPaused = false;

        SetGameplayEnabled(false);
        SetAnimalAnimationsPaused(true);
        SetAnimalAudioPaused(true);

        if (pauseCanvas != null)
            pauseCanvas.gameObject.SetActive(false);
    }

    private void OnMenuPressed(InputAction.CallbackContext context)
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    private void PositionCanvas()
    {
        if (playerCamera == null || pauseCanvas == null)
            return;

        Vector3 forward = Vector3.ProjectOnPlane(
            playerCamera.forward,
            Vector3.up
        ).normalized;

        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.forward;

        pauseCanvas.position =
            playerCamera.position +
            forward * distanceFromPlayer +
            Vector3.up * heightOffset;

        pauseCanvas.rotation = Quaternion.LookRotation(
            forward,
            Vector3.up
        );
    }

    private void SetGameplayEnabled(bool enabled)
    {
        foreach (Behaviour component in gameplayComponents)
        {
            if (component != null)
                component.enabled = enabled;
        }
    }

    private void SetAnimalAnimationsPaused(bool paused)
    {
        foreach (Animator animator in animalAnimators)
        {
            if (animator != null)
                animator.speed = paused ? 0f : 1f;
        }
    }

    private void SetAnimalAudioPaused(bool paused)
    {
        foreach (AudioSource audioSource in animalAudioSources)
        {
            if (audioSource == null)
                continue;

            if (paused)
                audioSource.Pause();
            else
                audioSource.UnPause();
        }
    }

    public void ResetPlayerPosition()
    {
        if (xrOrigin == null || startingPosition == null)
        {
            Debug.LogWarning(
                "XR Origin or Starting Position is not assigned!"
            );
            return;
        }

        // Temporarily disable Character Controller.
        if (characterController != null)
            characterController.enabled = false;

        // Reset XR Origin position and rotation.
        xrOrigin.SetPositionAndRotation(
            startingPosition.position,
            startingPosition.rotation
        );

        // Re-enable Character Controller.
        if (characterController != null)
            characterController.enabled = true;

        Debug.Log("Player returned to starting position!");
    }

    public void PauseGame()
    {
        isPaused = true;

        SetGameplayEnabled(false);
        SetAnimalAnimationsPaused(true);
        SetAnimalAudioPaused(true);

        if (pauseCanvas != null)
        {
            pauseCanvas.gameObject.SetActive(true);
            PositionCanvas();
        }

        pausePanel.SetActive(true);
        optionsPanel.SetActive(false);
        controllerPanel.SetActive(false);
        galleryPanel.SetActive(false);
    }

    public void ResumeGame()
    {
        isPaused = false;

        SetGameplayEnabled(true);
        SetAnimalAnimationsPaused(false);
        SetAnimalAudioPaused(false);

        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);
        controllerPanel.SetActive(false);
        galleryPanel.SetActive(false);

        if (pauseCanvas != null)
            pauseCanvas.gameObject.SetActive(false);
    }

    public void OpenOptions()
    {
        pausePanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void OpenController()
    {
        pausePanel.SetActive(false);
        controllerPanel.SetActive(true);
    }

    public void OpenGallery()
    {
        pausePanel.SetActive(false);
        galleryPanel.SetActive(true);
    }

    public void ReturnToPausePanel()
    {
        pausePanel.SetActive(true);
        optionsPanel.SetActive(false);
        controllerPanel.SetActive(false);
        galleryPanel.SetActive(false);
    }

    public void ReturnToMainMenu()
    {
        isPaused = false;

        // Stop gameplay systems.
        SetGameplayEnabled(false);
        SetAnimalAnimationsPaused(true);
        SetAnimalAudioPaused(true);

        // Close pause menu.
        if (pauseCanvas != null)
            pauseCanvas.gameObject.SetActive(false);

        // Reset player to original spawn position.
        ResetPlayerPosition();

        // Activate Start Menu Canvas.
        if (startMenuCanvas != null)
            startMenuCanvas.SetActive(true);

        // Tell StartMenuManager to hide gameplay objects
        // and display the Main Menu panel.
        if (startMenuManager != null)
            startMenuManager.ReturnToStartMenu();
        else
            Debug.LogWarning("StartMenuManager is not assigned!");

        Debug.Log("Returned to Start Menu!");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
