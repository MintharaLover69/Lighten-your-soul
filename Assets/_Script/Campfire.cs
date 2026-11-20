using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// CampFireHeals.cs functionality was moved here
/// </summary>
public class Campfire : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject fireFlies;
    [SerializeField] private RealUIManager ui;
    private void Start()
    {
        fireFlies.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Collision filtering is done via layers
        fireFlies.SetActive(true);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        //Collision filtering is done via layers
        fireFlies.SetActive(true);
        ui.NoUI();
        ui.gameUIPanel.SetActive(true);
    }
    void OnTriggerStay2D(Collider2D collision)
    {
        if (Keyboard.current[Key.E].isPressed)
        {
            ui.FireMenu();
        }

        //Heals the player to full health
        if (gameManager.PlayerHealth < 3)
        {
            gameManager.PlayerHealth += 1;
        }
    }
}
