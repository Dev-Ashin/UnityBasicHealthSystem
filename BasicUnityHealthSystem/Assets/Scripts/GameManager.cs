using UnityEngine;

public class GameManager : MonoBehaviour
{
    public HealthBar healthBar;

    private HealthSystem healthSystem;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthSystem = new HealthSystem(100);

        healthBar.SetMaxHealth(healthSystem.GetHealth());

        DamagePlayer(25);
        HealPlayer(20);
        DamagePlayer(50);
    }

    public void DamagePlayer(int damageAmount)
    {
        healthSystem.Damage(damageAmount);
        healthBar.SetHealth(healthSystem.GetHealth());
        Debug.Log("Player took damage. Current health: " + healthSystem.GetHealth());
    }

    public void HealPlayer(int healAmount)
    {
        healthSystem.Heal(healAmount);
        healthBar.SetHealth(healthSystem.GetHealth());
        Debug.Log("Player healed. Current health: " + healthSystem.GetHealth());
    }
}
