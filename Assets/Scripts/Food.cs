using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class Food : MonoBehaviour
{
    private int maxHealth = 3;
    public int health;
    public int healing = 1;

    private void Awake()
    {
        health = maxHealth;
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void TakeHealing(int healing)
    {
        if (health >= maxHealth) return;

        if (health + healing > maxHealth)
        {
            health = maxHealth;
            return;
        }
    }

    public int Heal()
    {
        return healing;
    }
}
