using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManger : MonoBehaviour
{
    [SerializeField] private EventSystem eventsystem;

    [Header("Panels")]
    [SerializeField] private GameObject startPanel, optionsPanel, controlsPanel, levelsPanel;

    [Header("Eventsystem Buttons")]
    [SerializeField] private GameObject startFirstBTN, optionsFirstBTN, controlsFirstBTN, levelsFirstBTN;

    [SerializeField] private GameObject optionsCloseBTN, controlsCloseBTN, levelsCloseBTN;

    private string _sceneToLoad;


    private void Awake()
    {
        startPage();
    }

    public void LoadScene(string sceneToLoad)
    {
        if (_sceneToLoad != "")
        {
            _sceneToLoad = sceneToLoad;
            Debug.Log("Loading scene: " + _sceneToLoad);
            SceneManager.LoadScene(_sceneToLoad);
        }

        if (_sceneToLoad == "")
        {
            Debug.LogError("Scene name is empty. Please provide a valid scene name.");
            SceneManager.LoadScene("MainMenu");
        }

    }

    public void startPage()
    {
        eventsystem.SetSelectedGameObject(startFirstBTN);

        startPanel.SetActive(true);
        optionsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        levelsPanel.SetActive(false);
    }

    public void optionsPage()
    {
        eventsystem.SetSelectedGameObject(optionsFirstBTN);

        startPanel.SetActive(false);
        optionsPanel.SetActive(true);
        controlsPanel.SetActive(false);
        levelsPanel.SetActive(false);
    }

    public void quitOptionsPage()
    {
         eventsystem.SetSelectedGameObject(optionsCloseBTN);

        startPanel.SetActive(true);
        optionsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        levelsPanel.SetActive(false);
    }

    public void controlsPage()
    {
        eventsystem.SetSelectedGameObject(controlsFirstBTN);

        startPanel.SetActive(false);
        optionsPanel.SetActive(false);
        controlsPanel.SetActive(true);
        levelsPanel.SetActive(false);
    }

    public void quitControlsPage()
    {
        eventsystem.SetSelectedGameObject(controlsCloseBTN);

        startPanel.SetActive(true);
        optionsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        levelsPanel.SetActive(false);
    }

    public void LevelsPage()
    {
        eventsystem.SetSelectedGameObject(levelsFirstBTN);

        startPanel.SetActive(false);
        optionsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        levelsPanel.SetActive(true);
    }

    public void closeLevelPage()
    {
        eventsystem.SetSelectedGameObject(levelsCloseBTN);

        startPanel.SetActive(true);
        optionsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        levelsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}
