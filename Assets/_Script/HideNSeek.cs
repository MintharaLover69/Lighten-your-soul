using UnityEngine;
using UnityEngine.InputSystem;

public class HideNSeek : MonoBehaviour
{
    public bool playAgain = false;
    public bool _isOver = false;
    public bool pressedPlayAgain = false;

    [SerializeField] private GameObject _cutScene;

    [Header("Scripts")]
    [SerializeField] private Sec3_CutSceneController cutSceneController;

    [SerializeField] private ChildHidingPose poseScript;

    [Header("Hiding Spot")]
    [SerializeField] private Transform[] hidingSpot;
    [SerializeField] private Transform finalHidingSpot;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite child;
    [SerializeField] private GameObject wall;
    [SerializeField] private GameObject childCreature;
    [SerializeField] private GameObject player;

    public bool isHiding = false;
    [SerializeField]  private int counter = 3;
    private int previousNum = 0;
    void Start()
    {
        _cutScene.SetActive(false);
        _isOver = false;
        childCreature.SetActive(false);
        hidingSpot = new Transform[transform.childCount];


        for (int i = 0; i < transform.childCount; i++)
        {
            hidingSpot[i] = transform.GetChild(i);
        }

        spriteRenderer.sprite = null;
    }

    private void Update()
    {
        if (cutSceneController.isOver && !isHiding)
        {
            childCreature.SetActive(true);
            spriteRenderer.sprite = child;
            StartHideNSeek();
        }

        if (counter == 0)
        {
            FinalHidingSpot();
        }
        else if (counter == -1)
        {
            spriteRenderer.sprite = null;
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
        counter--;
        spriteRenderer.sprite = child;
        poseScript.ResetPose();
        StartHideNSeek();
        playAgain = false;
    }

    private void StartHideNSeek()
    {
        isHiding = true;
        if (counter != 0)
        {
            poseScript.RandomPose();
            int randomIndex = Random.Range(0, hidingSpot.Length - 1);

            if (previousNum != 0)
            {
                if (randomIndex == previousNum)
                {
                    randomIndex = Random.Range(0, hidingSpot.Length - 1);
                }
            }

            previousNum = randomIndex;

            Transform randomHidingSpot = hidingSpot[randomIndex];
            childCreature.transform.position = randomHidingSpot.position;
            Destroy(hidingSpot[randomIndex]);
            pressedPlayAgain = false;
        }
    }

    public void HideNSeekOver()
    {
        _isOver = true;
        wall.SetActive(false);
        player.SetActive(false);
        childCreature.SetActive(false);
        _cutScene.SetActive(true);
    }

    void FinalHidingSpot()
    {
        poseScript.FinalPose();
        childCreature.transform.position = finalHidingSpot.position;
    }
}
