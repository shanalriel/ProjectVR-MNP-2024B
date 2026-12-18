
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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

    [Header("Animal Reset")]
    public DogController[] dogs;
    public CatController[] cats;

    [Header("Ball Reset")]
    public VRBallTarget[] balls;

    [Header("Food Bowl Reset")]
    public VRFoodBowl[] foodBowls;

    [Header("Animal Animations")]
    public Animator[] animalAnimators;

    [Header("Animal Sounds")]
    public AudioSource[] animalAudioSources;

    [Header("Start Menu Positioning")]
    public Transform startMenuCanvasTransform;
    public float startMenuDistance = 1.5f;
    public float startMenuHeightOffset = -0.1f;

    private void PositionStartMenuCanvas()
    {
        if (playerCamera == null || startMenuCanvasTransform == null)
            return;

        Vector3 forward = Vector3.ProjectOnPlane(
            playerCamera.forward,
            Vector3.up
        ).normalized;

        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.forward;

        startMenuCanvasTransform.position =
            playerCamera.position +
            forward * startMenuDistance +
            Vector3.up * startMenuHeightOffset;

        startMenuCanvasTransform.rotation =
            Quaternion.LookRotation(forward, Vector3.up);
    }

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
            Debug.LogWarning("XR Origin or Starting Position is not assigned!");
            return;
        }

        if (characterController != null)
            characterController.enabled = false;

        // Rotate the XR Origin so the headset faces the spawn marker's direction.
        Vector3 cameraForward = playerCamera != null
            ? Vector3.ProjectOnPlane(playerCamera.forward, Vector3.up).normalized
            : Vector3.forward;

        Vector3 targetForward = Vector3.ProjectOnPlane(
            startingPosition.forward,
            Vector3.up
        ).normalized;

        if (cameraForward.sqrMagnitude > 0.001f &&
            targetForward.sqrMagnitude > 0.001f)
        {
            float rotationDifference = Vector3.SignedAngle(
                cameraForward,
                targetForward,
                Vector3.up
            );

            xrOrigin.RotateAround(
                playerCamera.position,
                Vector3.up,
                rotationDifference
            );
        }

        // Move the XR Origin so the headset's horizontal position
        // aligns with the spawn marker.
        Vector3 cameraOffset = playerCamera != null
            ? playerCamera.position - xrOrigin.position
            : Vector3.zero;

        cameraOffset.y = 0f;

        xrOrigin.position = startingPosition.position - cameraOffset;

        if (characterController != null)
            characterController.enabled = true;

        Debug.Log("Player reset to starting position!");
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
        //isPaused = false;

        //// Stop gameplay.
        //SetGameplayEnabled(false);
        //SetAnimalAnimationsPaused(true);
        //SetAnimalAudioPaused(true);

        //// Reset all dogs.
        //if (dogs != null)
        //{
        //    foreach (DogController dog in dogs)
        //    {
        //        if (dog != null)
        //            dog.ResetDogToStart();
        //    }
        //}

        //// Reset all cats.
        //if (cats != null)
        //{
        //    foreach (CatController cat in cats)
        //    {
        //        if (cat != null)
        //            cat.ResetCatToStart();
        //    }
        //}

        //// Reset all balls after animals have released them.
        //if (balls != null)
        //{
        //    foreach (VRBallTarget ball in balls)
        //    {
        //        if (ball != null)
        //            ball.ResetBallToStart();
        //    }
        //}

        //// Reset all food and water bowls.
        //if (foodBowls != null)
        //{
        //    foreach (VRFoodBowl bowl in foodBowls)
        //    {
        //        if (bowl != null)
        //            bowl.ResetBowl();
        //    }
        //}

        //// Close pause menu.
        //if (pauseCanvas != null)
        //    pauseCanvas.gameObject.SetActive(false);

        //// Reset the player.
        //ResetPlayerPosition();

        //// Return to the Start Menu.
        //if (startMenuManager != null)
        //    startMenuManager.ReturnToStartMenu();

        //// Position the Start Menu in front of the player.
        //if (startMenuCanvas != null)
        //{
        //    startMenuCanvas.SetActive(true);
        //    PositionStartMenuCanvas();
        //}

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        Debug.Log("Returned to Start Menu and reset gameplay!");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
