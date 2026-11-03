using UnityEngine;
using UnityEngine.InputSystem;

public class HideNSeek : MonoBehaviour
{
    public bool playAgain = false;
    public bool isOver = false;

    [Header("Scripts")]
    [SerializeField] private Sec3_CutSceneController cutSceneController;

    [SerializeField] private ChildHidingPose poseScript;

    [Header("Hiding Spot")]
    [SerializeField] private Transform[] hidingSpot;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite child;
    [SerializeField] private GameObject wall;
    [SerializeField] private GameObject childCreature;

    public bool isHiding = false;
    [SerializeField]  private int counter = 4;

    void Start()
    {
        isOver = false;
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

        if (counter <= 0)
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
        if (counter > 0)
        {
            poseScript.RandomPose();
            int randomIndex = Random.Range(0, hidingSpot.Length);
            Transform randomHidingSpot = hidingSpot[randomIndex];
            childCreature.transform.position = randomHidingSpot.position;
            counter--;
        }
    }

    private void HideNSeekOver()
    {
        spriteRenderer.sprite = null;
        poseScript.ResetPose();
        wall.SetActive(false);
        isOver = true;
    }
}
