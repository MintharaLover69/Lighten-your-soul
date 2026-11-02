using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class StartingSceneManager : MonoBehaviour
{
    [SerializeField] private TMP_Text screenText;
    private string currentText;
    private string oldText;

    [SerializeField] private float waitTime = 3f;

    private void Start()
    {
        screenText.text = "";
        StartCoroutine(StartingSoon(waitTime));
    }

    private IEnumerator StartingSoon(float waitTime)
    {
        currentText = "???: Hello there, welcome to-";
        oldText = currentText;
        screenText.text = oldText;
        
        yield return new WaitForSeconds(waitTime);

        currentText = "???: Hm? Your soul.. it's empty ";
        oldText = oldText + "\n" + currentText;
        screenText.text = oldText;
        
        yield return new WaitForSeconds (waitTime);

        currentText = "???: Why don't you try to.. find it?";
        oldText = oldText + "\n" + currentText;
        screenText.text = oldText;
        
        yield return new WaitForSeconds(waitTime);

        currentText = "???: I will give you a piece to begin with, " + "\n" + "try to find other parts of yourself.";
        oldText = oldText + "\n" + currentText;
        screenText.text = oldText;
        
        yield return new WaitForSeconds(waitTime);
        SceneManager.LoadScene("HenriksenLevel1");
    }
}