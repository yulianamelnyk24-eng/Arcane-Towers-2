
using System;
using UnityEngine;

public enum Team
{
    Player,
    Enemy
}

public class BuildingHealth : MonoBehaviour
{
    [Header("Building Settings")]
    public Team team = Team.Player;
    public bool isMainCastle = false;

    [Header("Health")]
    public int maxHealth = 1500;

    public int CurrentHealth { get; private set; }

    public event Action<BuildingHealth> OnHealthChanged;
    public event Action<BuildingHealth> OnBuildingDestroyed;

    private bool isDestroyed = false;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDestroyed || damage <= 0)
            return;

        CurrentHealth -= damage;
        CurrentHealth = Mathf.Max(CurrentHealth, 0);

        Debug.Log(
            gameObject.name + " HP: " +
            CurrentHealth + "/" + maxHealth
        );

        OnHealthChanged?.Invoke(this);

        if (CurrentHealth <= 0)
        {
            DestroyBuilding();
        }
    }

    private void DestroyBuilding()
    {
        if (isDestroyed)
            return;

        isDestroyed = true;

        Debug.Log(gameObject.name + " знищено!");

        OnBuildingDestroyed?.Invoke(this);

        if (isMainCastle && GameManager.Instance != null)
        {
            Team winner = team == Team.Player
                ? Team.Enemy
                : Team.Player;

            GameManager.Instance.EndGame(winner);
        }

        Destroy(gameObject);
    }
}
