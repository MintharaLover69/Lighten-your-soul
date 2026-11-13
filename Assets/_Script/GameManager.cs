using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] RealUIManager Uimanager;
    [SerializeField] MovementScript movementScript;

    [Header("Collecting Items")]
    public int fireWoodCounter = 0;
    [SerializeField] private Image fireWoodImage;
    [SerializeField] private Sprite fireWood;
    [SerializeField] private TMP_Text fireWoodText;
    public int paperCounter;
    [SerializeField] private Image drawingImage;
    [SerializeField] private Sprite drawing;
    [SerializeField] private TMP_Text drawingText;


    [Header("DeathUI & Damage")]
    [SerializeField] private Image heart1;
    [SerializeField] private Image heart2;
    [SerializeField] private Image heart3;
    public int playerHealth = 3;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    [Header("Abilities")]
    public bool unlockedClimbing = false;
    public bool unlockedDashing = false;
    public bool unlockedShield = false;

    [Header("Cut Scene Manager")]
    public bool cutSceneOver = false;
    [SerializeField] private GameObject ball;
    [SerializeField] private GameObject section3CutScene;
    private bool hasTurnedOn = false;


    private void Awake()
    {
        heart1.sprite = fullHeart;
        heart2.sprite = fullHeart;
        heart3.sprite = fullHeart;

        drawingImage.color = new Color(drawingImage.color.r, drawingImage.color.g, drawingImage.color.b, 0f);
        drawingText.text = null;
        fireWoodImage.sprite = fireWood;
        fireWoodText.text = null;

        fireWoodText.text = null;
        playerHealth = 3;
        fireWoodCounter = 0;
        ball.SetActive(false);
        section3CutScene.SetActive(false);
        hasTurnedOn = false;
        Unpause();
    }

    private void Update()
    {
        if (!Uimanager.pausePanel.activeSelf)
        {
            if (Keyboard.current[Key.Escape].wasPressedThisFrame)
            {
                Pause();
            }
        }
        else
        {
            if (Keyboard.current[Key.Escape].wasPressedThisFrame)
            {
                Unpause();
            }
        }

        if (cutSceneOver & !hasTurnedOn)
        {
            hasTurnedOn |= true;
            ball.SetActive(true);
            section3CutScene.SetActive(true);
        }

    }

    public void Pause()
    {
        Time.timeScale = 0;
        Uimanager.PauseGame();
    }

    public void Unpause()
    {
        Time.timeScale = 1;
        Uimanager.UnpauseGame();
    }

    public void FireWood()
    {
        fireWoodCounter++;

        string UIFireText = fireWoodCounter.ToString();
        fireWoodText.text = UIFireText;
    }

    public void PickUpPaperDrawing()
    {
        paperCounter++;
        Debug.Log("Picked up " + paperCounter + " drawings");
        drawingImage.color = new Color(drawingImage.color.r, drawingImage.color.g, drawingImage.color.b, 1f);
        drawingImage.sprite = drawing;

        string UIdrawingText = paperCounter.ToString();
        drawingText.text = UIdrawingText + "/3";

    }

    public void PlayerHit()
    {
        movementScript.StunnedPlayer();
        TakeDamage();
    }

    public void UpdateHealth()
    {
        if (playerHealth == 3)
        {
            heart1.sprite = fullHeart;
            heart2.sprite = fullHeart;
            heart3.sprite = fullHeart;
        }
        else if (playerHealth == 2)
        {
            heart1.sprite = fullHeart;
            heart2.sprite = fullHeart;
            heart3.sprite = emptyHeart;
        }
        else if (playerHealth == 1)
        {
            heart1.sprite = fullHeart;
            heart2.sprite = emptyHeart;
            heart3.sprite = emptyHeart;
        }
    }

    public void TakeDamage()
    {
        playerHealth--;
        
        if (playerHealth == 3)
        {
            heart1.sprite = fullHeart;
            heart2.sprite = fullHeart;
            heart3.sprite = fullHeart;
        }
        else if (playerHealth == 2)
        {
            heart1.sprite = fullHeart;
            heart2.sprite = fullHeart;
            heart3.sprite = emptyHeart;
        }
        else if (playerHealth == 1) 
        {
            heart1.sprite = fullHeart;
            heart2.sprite = emptyHeart;
            heart3.sprite = emptyHeart;
        }

        if (playerHealth <= 0)
            {
            heart1.sprite = emptyHeart;
            heart2.sprite = emptyHeart;
            heart3.sprite = emptyHeart;
            Dead();
            }
    }

    public void Dead()
    {
        Debug.Log("Player is dead. Health: " + playerHealth);
        Time.timeScale = 0;
        Uimanager.Death();
    }
}
