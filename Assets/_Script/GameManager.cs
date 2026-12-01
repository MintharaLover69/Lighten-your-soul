using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] RealUIManager Uimanager;
    [SerializeField] MovementScript movementScript;
    [SerializeField] private Transform player;
    [SerializeField] private Transform playerStartPos;

    [Header("Collecting Items")]
    public int FireWoodCounter
    {
        get { return _firewoodCounter; }
        set
        {
            _firewoodCounter = value;
            fireWoodText.text = FireWoodCounter.ToString();
        }
    }
    public int _firewoodCounter = 0;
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
    [SerializeField] private int _playerHealth = 3;
    public int PlayerHealth
    {
        get { return _playerHealth; }
        set
        {
            _playerHealth = value;
            UpdateHealth();
            Debug.Log("Player Health: " + _playerHealth);
        }
    }
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    [Header("Abilities")]
    public bool unlockedClimbing = false;
    public bool unlockedDashing = false;
    public bool unlockedShield = false;

    [Header("Cut Scene Manager")]
    public bool cutSceneOver = false;
    [SerializeField] private GameObject ball;
    [SerializeField] private GameObject wall;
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
        _playerHealth = 3;
        FireWoodCounter = 0;
        ball.SetActive(false);
        wall.SetActive(true); //making sure that the damn wall is active at the start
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
                if (!Uimanager.firePanel.activeSelf)
                {
                    Pause();
                }
                else
                {
                    Uimanager.firePanel.SetActive(false);
                    Uimanager.gameUIPanel.SetActive(true);
                }
            }
        }
        else
        {
            if (Keyboard.current[Key.Escape].wasPressedThisFrame)
            {
                Unpause();
            }
        }

        if (Keyboard.current[Key.I].wasPressedThisFrame)
        {
            Debug.Log("Cheating detected");
            FireWoodCounter = 15;
            unlockedClimbing = true;
        }

        if (cutSceneOver & !hasTurnedOn)
        {
            hasTurnedOn |= true;
            ball.SetActive(true);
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

    public void PickUpFirewood()
    {
        FireWoodCounter++;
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
        UpdateHealth();
    }

    public void UpdateHealth()
    {
        heart1.sprite = _playerHealth >= 1 ? fullHeart : emptyHeart;
        heart2.sprite = _playerHealth >= 2 ? fullHeart : emptyHeart;
        heart3.sprite = _playerHealth >= 3 ? fullHeart : emptyHeart;
    }

    public void TakeDamage()
    {
        _playerHealth--;

        if (_playerHealth <= 0)
        {
            Dead();
            movementScript.Frozen = true;
        }

    }

    public void Dead()
    {
        Debug.Log("Player is dead. Health: " + _playerHealth);
        Uimanager.Death();
    }

    public void Respawn()
    {
        _playerHealth = 3;
        movementScript.Frozen = false;
        player.position = playerStartPos.position;
        UpdateHealth();
    }
}
