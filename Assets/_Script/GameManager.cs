using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField] RealUIManager Uimanager;
    [SerializeField] MovementScript movementScript;

    [Header("Collectiong Fire Wood")]
    [SerializeField] private int maxFireWood = 6;
    public int fireWoodCounter = 0;
    [SerializeField] TMP_Text fireWoodText;

    [Header("DeathUI & Damage")]
    [SerializeField] TMP_Text healthText;
    public int playerHealth = 3;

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

        string UItext = fireWoodCounter.ToString();
        fireWoodText.text = "Fire Wood: " + UItext;

        if (fireWoodCounter == maxFireWood)
        {
            Uimanager.WinScreen();
        }

    }

    public void PlayerHit()
    {
        movementScript.StunnedPlayer();
        TakeDamage();
    }

    public void TakeDamage()
    {
        playerHealth--;
        string currentHealth = playerHealth.ToString();
        healthText.text = "Health: " + currentHealth;

        if (playerHealth <= 0)
        {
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
