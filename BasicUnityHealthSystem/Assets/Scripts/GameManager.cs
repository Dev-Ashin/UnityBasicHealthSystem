using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HealthSystem healthSystem = new HealthSystem(100);
        Debug.Log("Health :" + healthSystem.GetHealth());
        healthSystem.Damage(25);
        Debug.Log(healthSystem.GetHealth());
        healthSystem.Heal(20);
        Debug.Log(healthSystem.GetHealth());
    }

}
