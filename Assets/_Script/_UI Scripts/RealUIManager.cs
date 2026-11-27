using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class RealUIManager : MonoBehaviour
{
    [Header("Game Manager")]
    [SerializeField] private GameManager gameManager;

    [Header("EventSystem")]
    [SerializeField] private EventSystem eventsystem;
    [SerializeField] private GameObject pauseFirstBTN, winFirstBTN, optionsCloseBTN, optionsPauseFirstButton, firePanelFirstButton;

    [Header("Panels")]

    public GameObject pausePanel, optionPanel, winPanel, gameUIPanel, faintedPanel, firePanel;
    public GameObject mobilePanel;

    public bool isMobile = false;
    private string _levelToOpen;
    private string _sceneToLoad;
    private Image fadeRender;

    private void Awake()
    {
        if (gameManager == null)
        {
            gameManager = GetComponent<GameManager>();
        }
        NoUI();
        gameUIPanel.SetActive(true);
        if (isMobile)
        {
            mobilePanel.SetActive(true);
        }
        else
        {
            mobilePanel.SetActive(false);
        }
    }


    public void NoUI() // Truns off all UI elements
    {
        eventsystem.SetSelectedGameObject(null);
        
        pausePanel.SetActive(false);
        optionPanel.SetActive(false);
        winPanel.SetActive(false);
        firePanel.SetActive(false);
    }

    public void PauseGame() // turns on the pause manu when paused
    {
        NoUI();
        mobilePanel.SetActive(false);
        gameUIPanel.SetActive(false);
        pausePanel.SetActive(true);
        eventsystem.SetSelectedGameObject(pauseFirstBTN);
    }
    public void FireMenu()
    {
        mobilePanel.SetActive(false);
        gameUIPanel.SetActive(false);
        firePanel.SetActive(true);
        eventsystem.SetSelectedGameObject(firePanelFirstButton);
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
        if (isMobile)
        {
            mobilePanel.SetActive(true);
        }

        eventsystem.SetSelectedGameObject(null);
    }

    public void Death() // opens the death panel when player dies.
    {
        NoUI();

        faintedPanel.SetActive(true);
        fadeRender = faintedPanel.GetComponent<Image>();
        StartCoroutine(FadeIn());

    }


    private IEnumerator FadeIn()
    {
        Debug.Log("Started");
        float alphaVal = fadeRender.color.a;
        Color tmp = fadeRender.color;

        while (fadeRender.color.a < 1)
        {
            alphaVal += 0.05f;
            tmp.a = alphaVal;
            fadeRender.color = tmp;

            yield return new WaitForSeconds(0.05f); // update interval
        }
        gameManager.Respawn();
        StartCoroutine(FadeOut());
    }


    private IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(1.5f);

        float alphaVal = fadeRender.color.a;
        Color tmp = fadeRender.color;

        while (fadeRender.color.a > 0)
        {
            alphaVal -= 0.05f;
            tmp.a = alphaVal;
            fadeRender.color = tmp;

            yield return new WaitForSeconds(0.05f); // update interval

        } 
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
