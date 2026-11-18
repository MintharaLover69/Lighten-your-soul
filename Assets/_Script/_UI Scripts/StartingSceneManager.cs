using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class StartingSceneManager : MonoBehaviour
{
    private string textOne = "???: Hello there, welcome to- \n";
    private string textTwo = "???: Hm? Your soul.. it's empty. \n";
    private string textThree = "???: Why don't you try to.. find it? \n";
    private string textFour = "???: I will give you a piece to begin with, \n try to find other parts of yourself. \n";

    private string currentText;

    [Header("Text script stuff")]
    [SerializeField] private TMP_Text textBox;

    [Header("Typewriter Settings")]
    [SerializeField] private float typingSpeed = 0.04f;
    [SerializeField] private float waitBetween = 3f;
    [SerializeField] private float levelLoadWait = 3f;

    private int counter;
    private bool coroutineHasStarted = false;
    

    private void Start()
    {
        Time.timeScale = 1.0f;
        textBox.text = "";
        currentText = "";
        counter = 0;

        coroutineHasStarted = false;

        typingSpeed = 0.04f;
        waitBetween = 3f;
    }


    private void Update()
    {
        if (!coroutineHasStarted && counter == 4)
        {
            Invoke("LoadScene", levelLoadWait);
        }

        if (!coroutineHasStarted && counter <= 3)
        {
            Debug.Log(counter);
            coroutineHasStarted = true;

            if (counter == 0)
            {
                currentText = textOne;
            }
            else if (counter == 1) 
            {
                currentText = textTwo;
            }
            else if (counter == 2)
            {
                currentText = textThree;
            }
            else if (counter == 3)
            {
                currentText = textFour;
            }
                StartCoroutine(DisplayLine(currentText));
        }
    }


    private IEnumerator DisplayLine(string line)
    {
        if (counter >= 1)
        {
            yield return new WaitForSeconds(waitBetween);
        }

        foreach (char letter in line.ToCharArray())
        {
            textBox.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        coroutineHasStarted = false;
        counter++;
    }

    void LoadScene()
    {
        SceneManager.LoadScene("HenriksenLevel1");
    }

    public void SkipScene()
    {
        StopAllCoroutines();

        textBox.text = "";
        textBox.text = textOne + textTwo + textThree + textFour;


        Invoke("LoadScene", levelLoadWait);

        // SceneManager.LoadScene("HenriksenLevel1");
    }
}