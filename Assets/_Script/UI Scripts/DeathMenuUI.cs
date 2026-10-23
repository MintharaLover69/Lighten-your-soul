using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class DeathMenuUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject DeathUI;

    [Header("EventSystem")]
    [SerializeField] private EventSystem eventsystem;
    [SerializeField] private GameObject firstBTN;


    public void Dead()
    {
        DeathUI.SetActive(true);
        eventsystem.SetSelectedGameObject(firstBTN);
    }
    
    public void Alive()
    {
        DeathUI.SetActive(false);
        eventsystem.SetSelectedGameObject(null);
    }

    public void RestartGame()
    {
        Scene scene = SceneManager.GetActiveScene(); 
        SceneManager.LoadScene(scene.name);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
