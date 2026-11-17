using UnityEngine;
using UnityEngine.InputSystem;

public class Shield : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    [Header("Shield Settings")]
    private bool _cooldown = false;
    [SerializeField] private Animator _shieldAnim;
    [SerializeField] private float _cooldownTime;

    void Update()
    {
        if (Keyboard.current[Key.Q].wasPressedThisFrame && !_cooldown && gameManager.unlockedShield)
        {
            SpawnShield();
        }
    }

    public void SpawnShield()
    {
        _shieldAnim.SetTrigger("Shield");
        _cooldown = true; 
        Invoke(nameof(ResetShieldCooldown), _cooldownTime);
    }

    private void ResetShieldCooldown()
    {
        _cooldown = false;
    }
}
