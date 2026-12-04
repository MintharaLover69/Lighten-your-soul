using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class StoryManager : MonoBehaviour
{
    [SerializeField] private EndAnim _endAnim;
    [SerializeField] private GameObject _player;
    [SerializeField] private float _waitTime = 4.5f;

    public bool shouldStart = false;
    public bool shouldStop = false;

    [SerializeField] private StartingSceneManager _typewriter;
    [SerializeField] private RealUIManager _uiManager;
    [SerializeField] private MovementScript movement;

    [SerializeField] private Image fadeRender;
    [SerializeField] private GameObject storyText;

    [SerializeField] private GameObject _treeHouseSkip;
    [SerializeField] private GameObject _lightHouseSkip;

    private bool hasStarted;
    private void Start()
    {
        _typewriter.coroutineHasStarted = true;
        storyText.SetActive(false);
        shouldStop = false;
        shouldStart = false;

    }

    public void StartingSoon()
    {
        Invoke("TurnTrue", _waitTime);
    }

    private void TurnTrue()
    {
        shouldStart = true;
    }

    private void Update()
    {
        if (shouldStart && !hasStarted)
        {
            if (_endAnim != null)
            {
                _treeHouseSkip.SetActive(false);
                _lightHouseSkip.SetActive(true);
            }
            else
            {
                _treeHouseSkip.SetActive(true);
                _lightHouseSkip.SetActive(false);
            }

            Debug.Log("Started");
            hasStarted = true;
            StartCoroutine(FadeIn());
            _uiManager.gameUIPanel.SetActive(false);
        }

        if (shouldStop)
        {
            StartCoroutine(FadeOut());
        }
    }

    private IEnumerator FadeIn()
    {
        movement.Frozen = true;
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
        Invoke("StartTypeWriter", 2f);
    }

    private void StartTypeWriter()
    {
        storyText.SetActive(true);
        _typewriter.counter = 0;
        _typewriter.coroutineHasStarted = false;
    }


    private IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(2.5f);
        storyText.SetActive(false);

        float alphaVal = fadeRender.color.a;
        Color tmp = fadeRender.color;

        while (fadeRender.color.a > 0)
        {
            alphaVal -= 0.05f;
            tmp.a = alphaVal;
            fadeRender.color = tmp;

            yield return new WaitForSeconds(0.05f); // update interval

        }
        _uiManager.gameUIPanel.SetActive(true);
        movement.Frozen = false;

        if (_endAnim != null)
        {
            _endAnim.lightHouseAnimDone = true;
            _player.SetActive(true);
            movement.Frozen = false;
        }
    }
}
