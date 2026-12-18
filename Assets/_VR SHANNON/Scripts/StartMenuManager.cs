
using UnityEngine;

public class StartMenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject controllerPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Gameplay")]
    [SerializeField] private GameObject[] gameplayObjects;
    [SerializeField] private Behaviour[] gameplayBehaviours;

    private void Start()
    {
        ShowMainMenu();

        // Hide gameplay objects until Play is pressed.
        foreach (GameObject obj in gameplayObjects)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        // Disable gameplay scripts until Play is pressed.
        foreach (Behaviour behaviour in gameplayBehaviours)
        {
            if (behaviour != null)
                behaviour.enabled = false;
        }
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        optionsPanel.SetActive(false);
        controllerPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }

    public void ShowOptions()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(true);
        controllerPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }

    public void ShowController()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(false);
        controllerPanel.SetActive(true);
        creditsPanel.SetActive(false);
    }

    public void ShowCredits()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(false);
        controllerPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }


    public void ReturnToStartMenu()
    {
        // Hide gameplay objects.
        foreach (GameObject obj in gameplayObjects)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        // Disable gameplay behaviours.
        foreach (Behaviour behaviour in gameplayBehaviours)
        {
            if (behaviour != null)
                behaviour.enabled = false;
        }

        // Display the Start Menu.
        ShowMainMenu();

        Debug.Log("Start Menu opened!");

    }


    public void PlayGame()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(false);
        controllerPanel.SetActive(false);
        creditsPanel.SetActive(false);

        // Show gameplay objects, including animals.
        foreach (GameObject obj in gameplayObjects)
        {
            if (obj != null)
                obj.SetActive(true);
        }

        // Enable gameplay behaviours.
        foreach (Behaviour behaviour in gameplayBehaviours)
        {
            if (behaviour != null)
                behaviour.enabled = true;
        }

        // Resume gameplay, animal animations, and animal sounds.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResumeGame();
        }
        else
        {
            Debug.LogWarning("GameManager instance was not found!");
        }

        Debug.Log("Gameplay started!");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
