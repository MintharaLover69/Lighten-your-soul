using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class RealUIManager : MonoBehaviour
{
    [Header("Game Manager")]
    [SerializeField] private GameManager gameManager;

    [Header("EventSystem")]
    [SerializeField] private EventSystem eventsystem;
    [SerializeField] private GameObject deathFirstBTN, pauseFirstBTN, winFirstBTN, optionsCloseBTN, optionsPauseFirstButton;

    [Header("Panels")]
    public GameObject deathPanel, pausePanel, optionPanel, winPanel, gameUIPanel;

    private string _levelToOpen;
    private string _sceneToLoad;

    private void Awake()
    {
        if (gameManager == null)
        {
            gameManager = GetComponent<GameManager>();
        }
        NoUI();
    }

    public void NoUI() // Truns off all UI elements
    {
        eventsystem.SetSelectedGameObject(null);
        
        pausePanel.SetActive(false);
        optionPanel.SetActive(false);
        deathPanel.SetActive(false);
        winPanel.SetActive(false);
        gameUIPanel.SetActive(false);
    }

    public void PauseGame() // turns on the pause manu when paused
    {
        NoUI();
        pausePanel.SetActive(true);
        eventsystem.SetSelectedGameObject(pauseFirstBTN);
    }

    public void OpenOptions() // opens the pause options menu
    {
        NoUI();
        optionPanel.SetActive(true);

        eventsystem.SetSelectedGameObject(optionsPauseFirstButton);
    }

    public void CloseOptions() // closes the pause options menu
    {
        NoUI();
        pausePanel.SetActive(true);

        eventsystem.SetSelectedGameObject(optionsCloseBTN);
    }

    public void UnpauseGame() // unpauses the game
    {
        NoUI();
        gameUIPanel.SetActive(true);

        eventsystem.SetSelectedGameObject(null);
    }

    public void Death() // opens the death panel when player dies.
    {
        NoUI();
        deathPanel.SetActive(true);
        eventsystem.SetSelectedGameObject(deathFirstBTN);
    }

    public void RestartGame()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    public void WinScreen()
    {
        gameManager.Pause();
        NoUI();
        winPanel.SetActive(true);
        eventsystem.SetSelectedGameObject(winFirstBTN);
    }


    public void LoadScene(string sceneToLoad)
    {
        if (sceneToLoad == "")
        {
            SceneManager.LoadScene("Level 1");
        }
        else
        {
            _sceneToLoad = sceneToLoad;
            SceneManager.LoadScene(_sceneToLoad);
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
