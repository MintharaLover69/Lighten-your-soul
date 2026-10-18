using UnityEngine;
using UnityEngine.InputSystem;

public class Shield : MonoBehaviour
{
    [Header("Shield Settings")]
    [SerializeField] private bool shielded;
    [SerializeField] private float shieldedTime = 3f;
    [SerializeField] private float shieldCooldown = 30f;
    private float shieldCounter;
    [SerializeField] private GameObject shield;

    private void Awake()
    {
        shieldCounter = shieldCooldown;
        shielded = false;
        shieldCooldown = 0f;
    }

    void Update()
    {
        if (Keyboard.current[Key.Q].wasPressedThisFrame && !shielded && shieldCooldown == 0f)
        {
            CheckShield();
        }
    }

    public void CheckShield()
    {
        Instantiate(shield, transform.position, Quaternion.identity);
        Placement(transform.localScale.x > 0);

        shielded = true;
        shieldCooldown = shieldCounter;
        Invoke(nameof(DisableShield), shieldedTime);
    }

    public void Placement(bool facingRight)
    {
        if (facingRight)
        {
            shield.transform.localPosition = new Vector3(0.5f, 0f, 0f);
        }
        else
        {
            shield.transform.localPosition = new Vector3(-0.5f, 0f, 0f);
        }
    }

    private void DisableShield()
    {
        shielded = false;
        Invoke(nameof(ResetShieldCooldown), shieldCooldown);
    }

    void ResetShieldCooldown()
    {
        shieldCooldown = 0f;
    }
}
