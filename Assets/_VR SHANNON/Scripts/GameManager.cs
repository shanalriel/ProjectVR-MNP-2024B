
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Menu Panels")]
    public GameObject pausePanel;
    public GameObject optionsPanel;
    public GameObject controllerPanel;
    public GameObject galleryPanel;

    [Header("XR Input")]
    public InputActionReference leftMenuButton;

    [Header("Canvas Summoning")]
    public Transform playerCamera;
    public Transform pauseCanvas;
    public float distanceFromPlayer = 1.5f;
    public float heightOffset = -0.1f;

    [Header("Gameplay Components")]
    public Behaviour[] gameplayComponents;

    private bool isPaused = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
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
        ResumeGame();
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

    public void PauseGame()
    {
        isPaused = true;

        SetGameplayEnabled(false);

        pauseCanvas.gameObject.SetActive(true);
        PositionCanvas();

        pausePanel.SetActive(true);
        optionsPanel.SetActive(false);
        controllerPanel.SetActive(false);
        galleryPanel.SetActive(false);
    }

    public void ResumeGame()
    {
        isPaused = false;

        SetGameplayEnabled(true);

        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);
        controllerPanel.SetActive(false);
        galleryPanel.SetActive(false);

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
        SetGameplayEnabled(true);
        SceneManager.LoadScene("Start Scene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
