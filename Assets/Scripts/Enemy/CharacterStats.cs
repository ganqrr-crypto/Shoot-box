using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    public int maxHealth = 100;
    public int damage = 10;

    public int CurrentHealth { get; private set; }

    void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        CurrentHealth -= amount;
        Debug.Log(name + " took " + amount + " damage");

        if (CurrentHealth <= 0)
            Die();
    }

    protected virtual void Die()
    {
        Debug.Log(name + " died");
        Destroy(gameObject);
    }
}