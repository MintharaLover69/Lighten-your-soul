using UnityEngine;
using UnityEngine.InputSystem;

public class HideNSeek : MonoBehaviour
{
    public bool playAgain = false;
    public bool _isOver = false;
    public bool pressedPlayAgain = false;

    [SerializeField] private GameObject _cutScene;
    [SerializeField] private MovementScript movement;

    [Header("Scripts")]
    [SerializeField] private Sec3_CutSceneController cutSceneController;

    [SerializeField] private ChildHidingPose poseScript;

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

    }

    private void Update()
    {
        if (cutSceneController.isOver && !isHiding)
        {
            StartHideNSeek();
        }

        if (counter == 0)
        {
            FinalHidingSpot();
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
        movement.Frozen = true;
        PlayRunAwayAnim();
    }

    private void PlayAgainAfterDelay()
    {
        movement.Frozen = false;
        counter--;
        poseScript.ResetPose();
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
                hidingSpot1.SetActive(false);
            }
            else if (randomIndex == 1)
            {
                hidingSpot2.SetActive(true);    
            }



            poseScript.RandomPose();
            pressedPlayAgain = false;
        }
    }

    public void HideNSeekOver()
    {
        _isOver = true;
        _cutScene.SetActive(true);
    }

    void PlayRunAwayAnim()
    {


        Invoke("PlayAgainAfterDelay", delayTime);
    }

    void FinalHidingSpot()
    {
        poseScript.FinalPose();

    }
}
