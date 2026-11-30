
using UnityEngine;

public class TowerAttack : MonoBehaviour
{
    [Header("Team")]
    public Team team = Team.Player;

    [Header("Tower Attack Settings")]
    public int damage = 15;
    public float attackRange = 6f;
    public float attackCooldown = 1.2f;

    private float attackTimer = 0f;

    private void Update()
    {
        attackTimer -= Time.deltaTime;

        UnitCombat target = FindClosestEnemy();

        if (target == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            target.transform.position
        );

        if (distance <= attackRange && attackTimer <= 0f)
        {
            Attack(target);
            attackTimer = attackCooldown;
        }
    }

    private UnitCombat FindClosestEnemy()
    {
        UnitCombat[] units = FindObjectsByType<UnitCombat>(
            FindObjectsSortMode.None
        );

        UnitCombat closestEnemy = null;
        float closestDistance = attackRange;

        foreach (UnitCombat unit in units)
        {
            if (unit == null)
                continue;

            if (unit.team == team)
                continue;

            // Башта атакує лише ворогів,
            // які мають компонент здоров'я.
            UnitHealth health = unit.GetComponent<UnitHealth>();

            if (health == null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                unit.transform.position
            );

            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closestEnemy = unit;
            }
        }

        return closestEnemy;
    }

    private void Attack(UnitCombat target)
    {
        if (target == null)
            return;

        UnitHealth health = target.GetComponent<UnitHealth>();

        if (health == null)
            return;

        health.TakeDamage(damage);

        Debug.Log(
            gameObject.name + " атакує " +
            target.gameObject.name +
            " на " + damage + " урону!"
        );
    }
}
