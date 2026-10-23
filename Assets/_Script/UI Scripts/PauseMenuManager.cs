using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PauseMenuManager : MonoBehaviour
{
    [Header("Game Manager")]
    [SerializeField] private GameManager gameManager;

    [Header("Panels")]
    [SerializeField] private GameObject pausePanel, optionsPanel;


    [Header("EventSystem")]
    [SerializeField] private EventSystem eventsystem;
    [SerializeField] private GameObject optionsCloseBTN, pauseMenuFirstButton, optionsPauseFirstButton;

    private void Awake()
    {
        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);
    }

    private void Update()
    {
        
        if (!pausePanel.activeSelf)
        {
            if (Keyboard.current[Key.Escape].wasPressedThisFrame)
            {
                PauseGame();
            }
        }
        else
        {
            if (Keyboard.current[Key.Escape].wasPressedThisFrame)
            {
                UnpauseGame();
            }
        }
    }

    public void PauseGame()
    {
        gameManager.Pause();
        pausePanel.SetActive(true);
        eventsystem.SetSelectedGameObject(pauseMenuFirstButton);
    }

    public void UnpauseGame()
    {
        gameManager.Unpause();
        pausePanel.SetActive(false);
        eventsystem.SetSelectedGameObject(null);
    }

    public void OptionsPauseMenu()
    {
        pausePanel.SetActive(false);
        optionsPanel.SetActive(true);

        eventsystem.SetSelectedGameObject(optionsPauseFirstButton);
    }

    public void CloseOptionsPause()
    {
        pausePanel.SetActive(true);
        optionsPanel.SetActive(false);

        eventsystem.SetSelectedGameObject(optionsCloseBTN);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
