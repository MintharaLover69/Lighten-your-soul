using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class EndAnim : MonoBehaviour
{

    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _player;
    [SerializeField] private GameObject _playerObject;
    [SerializeField] private GameObject _realPlayerObject;
    [SerializeField] private Transform _placement;
    [SerializeField] private MovementScript _movementScript;

    [SerializeField] private GameObject _gameUI;

    [SerializeField] private Image fadeRender;
    [SerializeField] private string endText = "Game Over";
    [SerializeField] private TMP_Text gameOverText;

    public bool lightHouseAnimDone = false;
    public bool lightHouseUnlocked = false;
    public bool ending = false;

    void Start()
    {
        _playerObject.SetActive(false);
        lightHouseAnimDone = false;
        lightHouseUnlocked = false;
        ending = false;
    }

    private void Update()
    {
        if (lightHouseAnimDone && lightHouseUnlocked)
        {
            ending = true;
        }
    }

    public void StartAnim()
    {
        _gameUI.SetActive(false);
        _movementScript.Frozen = true;

        _realPlayerObject.SetActive(false);
        _playerObject.SetActive(true);

        _animator.SetTrigger("Ending");

        Invoke("Faint", 4.5f);
    }

    private void Faint()
    {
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
        gameOverText.text = endText;
        Invoke("CreditScene", 1.5f);
    }

    private void CreditScene()
    {
        SceneManager.LoadScene("Credits");
    }

}

