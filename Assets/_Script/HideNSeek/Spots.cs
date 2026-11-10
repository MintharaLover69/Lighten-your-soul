using System.Security.Cryptography;
using UnityEditor.UI;
using UnityEngine;

public class Spots : MonoBehaviour
{


    [SerializeField] private HideNSeek hideNSeekScript;
    [SerializeField] private GameObject normalHider;
    [SerializeField] private GameObject runAway;

    private GameObject normalHiderGO;   

    private bool isActive = false;
    private bool hasPlayed = false;

    private void Update()
    {
        if (!isActive)
        {
            isActive = true;
            GameObject hider = Instantiate(normalHider);
            normalHiderGO = hider;
        }

        if (hideNSeekScript.pressedPlayAgain && !hasPlayed)
        {
            Destroy(normalHiderGO.gameObject);
            hasPlayed = true;

        }
    }

}
