using UnityEngine;
using UnityEngine.InputSystem;

public class HideNSeek : MonoBehaviour
{
    public bool playAgain = false;
    public bool _isOver = false;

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

    public bool isHiding = false;
    [SerializeField]  private int counter = 4;
    private int previousNum = 0;

    void Start()
    {
        _isOver = false;
        childCreature.SetActive(false);
        counter = 4;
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

        if (counter == 0 )
        {
            FinalHidingSpot();
        }
        else if (counter == -1)
        {
            spriteRenderer.sprite = null;
            HideNSeekOver();
        }

        if (playAgain && Keyboard.current[Key.E].wasPressedThisFrame && isHiding)
        {
            Invoke("PlayAgain", 0.5f);
        }
    }

    private void PlayAgain()
    {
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
            counter--;
        }
    }

    public void HideNSeekOver()
    {
        _isOver = true;
        Debug.Log("Start CutScene");
    }

    void FinalHidingSpot()
    { 
        poseScript.FinalPose();
        childCreature.transform.position = finalHidingSpot.position;
    }
}
