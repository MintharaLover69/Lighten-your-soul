using UnityEngine;

public class creditUIManager : MonoBehaviour
{
   public void QuitGame()
    {
        Application.Quit();
    }
    
    public void LoadMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
