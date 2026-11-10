using UnityEngine;
using UnityEngine.InputSystem;

public class HideNSeek : MonoBehaviour
{
    public bool playAgain = false;
    public bool _isOver = false;
    public bool pressedPlayAgain = false;

    [SerializeField] private GameObject _cutScene;
    [SerializeField] private MovementScript movement;
    [SerializeField] private NomralHiding hidingScript;

    [SerializeField] private GameObject ground;

    [Header("Scripts")]
    [SerializeField] private Sec3_CutSceneController cutSceneController;

    [Header("Hiding Spot")]
    [SerializeField] private GameObject hidingSpot1;
    [SerializeField] private GameObject hidingSpot2;
    [SerializeField] private GameObject hidingSpot3;
    [SerializeField] private GameObject hidingSpot4;
    [SerializeField] private GameObject hidingSpot5;
    [SerializeField] private GameObject finalHidingSpot;

    [Header("Runaway Anim")]
    [SerializeField] private float delayTime = 5f;

    private int randomIndex = 0;
    private Transform randomHidingSpot;
    public bool isHiding = false;
    [SerializeField]  private int counter = 3;
    private int previousNum = 0;
    void Start()
    {
        _cutScene.SetActive(false);
        _isOver = false;

        hidingSpot1.SetActive(false);
        hidingSpot2.SetActive(false);
        hidingSpot3.SetActive(false);
        hidingSpot4.SetActive(false);
        hidingSpot5.SetActive(false);
        finalHidingSpot.SetActive(false);
    }

    private void Update()
    {
        if (cutSceneController.isOver && !isHiding)
        {
            StartHideNSeek();
        }


        if (counter == 0)
        {
            Finalhiding();
        }
        else if (counter == -1)
        {
            HideNSeekOver();
        }

        if (playAgain && Keyboard.current[Key.E].wasPressedThisFrame && isHiding && !pressedPlayAgain)
        {
            Invoke("PlayAgain", 0.5f);
            pressedPlayAgain = true;
        }
    }

    private void PlayAgain()
    {
        PlayAgainAfterDelay();
    }

    private void PlayAgainAfterDelay()
    {
        movement.Frozen = false;
        counter--;
        StartHideNSeek();
        playAgain = false;
    }

    private void StartHideNSeek()
    {
        isHiding = true;
        if (counter != 0)
        {
            randomIndex = Random.Range(0, 5);

            if (randomIndex == 0)
            {
                hidingSpot1.SetActive(true);
                hidingSpot2.SetActive(false);
                hidingSpot3.SetActive(false);
                hidingSpot4.SetActive(false);
                hidingSpot5.SetActive(false);


            }
            else if (randomIndex == 1)
            {
                hidingSpot1.SetActive(false);
                hidingSpot2.SetActive(true);
                hidingSpot3.SetActive(false);
                hidingSpot4.SetActive(false);
                hidingSpot5.SetActive(false);

            }
            else if (randomIndex == 2)
            {
                hidingSpot1.SetActive(false);
                hidingSpot2.SetActive(false);
                hidingSpot3.SetActive(true);
                hidingSpot4.SetActive(false);
                hidingSpot5.SetActive(false);

            }
            else if (randomIndex == 3)
            {
                hidingSpot1.SetActive(false);
                hidingSpot2.SetActive(false);
                hidingSpot3.SetActive(false);
                hidingSpot4.SetActive(true);
                hidingSpot5.SetActive(false);

            }
            else if (randomIndex == 4)
            {
                hidingSpot1.SetActive(false);
                hidingSpot2.SetActive(false);
                hidingSpot3.SetActive(false);
                hidingSpot4.SetActive(false);
                hidingSpot5.SetActive(true);

            }
            else
            {
                Debug.Log("Wrong numer?");
                hidingSpot1.SetActive(false);
                hidingSpot2.SetActive(false);
                hidingSpot3.SetActive(false);
                hidingSpot4.SetActive(false);
                hidingSpot5.SetActive(false);
            }

                pressedPlayAgain = false;
        }
    }

    public void Finalhiding()
    {
        hidingSpot1.SetActive(false);
        hidingSpot2.SetActive(false);
        hidingSpot3.SetActive(false);
        hidingSpot4.SetActive(false);
        hidingSpot5.SetActive(false);

        finalHidingSpot.SetActive(true);
        
    }

    public void HideNSeekOver()
    {
        finalHidingSpot.SetActive(false);
        ground.SetActive(false);
        _isOver = true;
        _cutScene.SetActive(true);
        hidingSpot1.SetActive(false);
        hidingSpot2.SetActive(false);
        hidingSpot3.SetActive(false);
        hidingSpot4.SetActive(false);
        hidingSpot5.SetActive(false);
    }
}
