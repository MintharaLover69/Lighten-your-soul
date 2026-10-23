using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int playerHealth = 3;

    [Header("Pause Menu")]
    [SerializeField] private GameObject UIPanel;

    [Header("Collectiong Fire Wood")]
    public int fireWoodCounter = 0;
    [SerializeField] TMP_Text fireWoodText;

    [Header("DeathUI & Damage")]
    [SerializeField] DeathMenuUI deathUI;
    [SerializeField] TMP_Text healthText;

    private void Awake()
    {
        fireWoodText.text = null;
        playerHealth = 3;
        fireWoodCounter = 0;
        Unpause();
        deathUI.Alive();
    }

    public void Pause()
    {
        Time.timeScale = 0;
        UIPanel.SetActive(false);
    }

    public void Unpause()
    {
        Time.timeScale = 1;
        UIPanel.SetActive(true);
    }

    public void FireWood()
    {
        fireWoodCounter++;
        // Update the UI
        string UItext = fireWoodCounter.ToString();
        fireWoodText.text = "Fire Wood: " + UItext;
    }

    public void TakeDamage()
    {
        playerHealth--;
        string currentHealth = playerHealth.ToString();
        healthText.text = "Health: " + currentHealth;

        if (playerHealth <= 0)
        {
            Dead();
            UIPanel.SetActive(false);
        }
    }

    public void Dead()
    {
        Debug.Log("Player is dead. Health: " + playerHealth);
        Time.timeScale = 0;
        deathUI.Dead();
    }
}
