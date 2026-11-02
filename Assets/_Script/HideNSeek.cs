using UnityEngine;
using UnityEngine.InputSystem;

public class HideNSeek : MonoBehaviour
{
    public bool playAgain = false;

    [Header("CutScene")]
    [SerializeField] private Sec3_CutSceneController cutSceneController;

    //[SerializeField] private Animator animator;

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
            spriteRenderer.sprite = child;
            StartHideNSeek();
            playAgain = false;
        }
    }

    private void StartHideNSeek()
    {
        isHiding = true;
        if (counter > 0)
        {
            int randomIndex = Random.Range(0, hidingSpot.Length);
            Transform randomHidingSpot = hidingSpot[randomIndex];
            childCreature.transform.position = randomHidingSpot.position;
            counter--;
        }
    }

    private void HideNSeekOver()
    {
        wall.SetActive(false);
    }
}
