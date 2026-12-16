
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject controllerPanel;
    [SerializeField] private GameObject creditsPanel;

    // Show Main Menu
    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        optionsPanel.SetActive(false);
        controllerPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }

    // Show Options
    public void ShowOptions()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(true);
        controllerPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }

    // Show Controller Guide
    public void ShowController()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(false);
        controllerPanel.SetActive(true);
        creditsPanel.SetActive(false);
    }

    // Show Credits
    public void ShowCredits()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(false);
        controllerPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    // Load Main Scene
    public void PlayGame()
    {
        SceneManager.LoadScene("LowPolyVR");
    }

    // Quit Application
    public void QuitGame()
    {
        Application.Quit();
    }
}
