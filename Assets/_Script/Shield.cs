using UnityEngine;
using UnityEngine.InputSystem;

public class Shield : MonoBehaviour
{
    [Header("Shield Settings")]
    [SerializeField] private bool shielded;
    private float shieldedTime = 3f;
    [SerializeField] private float shieldCooldown = 30f;
    private float shieldCounter;
    [SerializeField] private GameObject rightShield;
    [SerializeField] private GameObject leftShield;

    private void Awake()
    {
        shieldCounter = shieldCooldown;
        shielded = false;
        rightShield.SetActive(false);
        leftShield.SetActive(false);
        shieldCooldown = 0f;
    }

    void Update()
    {
        if (Keyboard.current[Key.E].wasPressedThisFrame && !shielded && shieldCooldown == 0f)
        {
            CheckShield();
        }
    }

    public void CheckShield()
    {
        // check if the player is facing right or left
        if (transform.localScale.x > 0)
        {
            rightShield.SetActive(true);
        }
        else
        {
            leftShield.SetActive(true);
        }
        Debug.Log("Shield activated");
        shielded = true;
        shieldCooldown = shieldCounter;
        Invoke("DisableShield", shieldedTime);
    }

    private void DisableShield()
    {
        Debug.Log("Shield deactivated");
        rightShield.SetActive(false);
        leftShield.SetActive(false);
        shielded = false;
        Invoke("ResetShieldCooldown", shieldCooldown);
    }

    void ResetShieldCooldown()
    {
        shieldCooldown = 0f;
        Debug.Log("Shield cooldown reset");
    }
}
