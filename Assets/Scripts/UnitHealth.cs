
using UnityEngine;

public class UnitHealth : MonoBehaviour
{
    [Header("Unit Health")]
    public int maxHealth = 500;

    public int CurrentHealth { get; private set; }

    private bool isDestroyed = false;

    private void Awake()
    {
        CurrentHealth = maxHealth;

        Debug.Log(
            "UNIT CREATED: " + gameObject.name +
            " | HP: " + CurrentHealth
        );
    }

    // DAMAGE
    public void TakeDamage(int damage)
    {
        if (isDestroyed || damage <= 0)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);

        Debug.Log(
            gameObject.name + " HP: " +
            CurrentHealth + "/" + maxHealth
        );

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    // HEAL
    public void Heal(int healAmount)
    {
        if (isDestroyed || healAmount <= 0)
            return;

        int previousHealth = CurrentHealth;

        CurrentHealth = Mathf.Min(
            maxHealth,
            CurrentHealth + healAmount
        );

        int actualHeal = CurrentHealth - previousHealth;

        if (actualHeal > 0)
        {
            Debug.Log(
                gameObject.name + " healed for " +
                actualHeal + " HP! Current HP: " +
                CurrentHealth + "/" + maxHealth
            );
        }
        else
        {
            Debug.Log(
                gameObject.name + " already has full HP!"
            );
        }
    }

    // DEATH
    private void Die()
    {
        if (isDestroyed)
            return;

        isDestroyed = true;

        Debug.LogError(
            "UNIT DIED: " + gameObject.name +
            " | Health: " + CurrentHealth
        );

        Destroy(gameObject);
    }
}
