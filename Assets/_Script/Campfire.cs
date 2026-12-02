using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// CampFireHeals.cs functionality was moved here
/// </summary>
public class Campfire : MonoBehaviour
{
    [SerializeField] private EndAnim endAnim;

    [SerializeField] private GameObject player;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject fireFlies;
    [SerializeField] private RealUIManager ui;


    private bool _isClose = false;
    [SerializeField] private bool _isOpen = false;
    private void Start()
    {
        fireFlies.SetActive(false);
        _isOpen = false;
    }

    private void Update()
    {

        if (Keyboard.current[Key.E].wasPressedThisFrame && _isClose)
        {
            Interact();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Collision filtering is done via layers
        fireFlies.SetActive(true);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        //Collision filtering is done via layers
        fireFlies.SetActive(false);
        _isClose = false;
        ui.NoUI();
        ui.gameUIPanel.SetActive(true);
    }
    void OnTriggerStay2D(Collider2D collision)
    {
        _isClose = true;

        //Heals the player to full health
        if (gameManager.PlayerHealth < 3)
        {
            gameManager.PlayerHealth += 1;
        }
    }

    public void Interact()
    {
        if (endAnim.ending)
        { 
            endAnim.StartAnim();
        }
        else
        {
            if (_isOpen)
            {
                CloseFireMenu();
            }
            else if (!_isOpen)
            {
                ui.FireMenu();
                _isOpen = true;
            }
        }
    }

    public void CloseFireMenu()
    {
        Debug.Log("Closing Fire Menu");
        ui.NoUI();
        

        if (ui.isMobile)
        {
            ui.mobilePanel.SetActive(true);
        }
        Invoke("TurnOffisOpen", 0.2f);
    }

    private void TurnOffisOpen()
    {
        _isOpen = false;
    }
}
