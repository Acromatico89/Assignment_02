using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;

    private int currentHealth;

    void Awake()
    {
        if (maxHealth <= 0)
        {
            Debug.LogWarning(gameObject.name + ": max health must be above 0, using 100");
            maxHealth = 100;
        }

        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            Debug.LogWarning(gameObject.name + ": damage must be above 0");
            return;
        }

        if (IsDead()) return;

        currentHealth -= damage;
        if (currentHealth < 0)
            currentHealth = 0;

        Debug.Log(gameObject.name + " health: " + currentHealth);
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }
}
