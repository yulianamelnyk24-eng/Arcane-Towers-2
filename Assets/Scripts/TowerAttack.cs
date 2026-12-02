
using UnityEngine;

public class TowerAttack : MonoBehaviour
{
    [Header("Team")]
    public Team team = Team.Player;

    [Header("Tower Attack Settings")]
    public int damage = 15;
    public float attackRange = 6f;
    public float attackCooldown = 1.2f;

    [Header("Projectile")]
    public float projectileSpeed = 12f;

    [Header("Shooting Point")]
    public Transform shootingPoint;

    private float attackTimer = 0f;

    private void Update()
    {
        attackTimer -= Time.deltaTime;

        UnitCombat target = FindClosestEnemy();

        if (target == null)
            return;

        if (attackTimer > 0f)
            return;

        Shoot(target);
        attackTimer = attackCooldown;
    }

    private UnitCombat FindClosestEnemy()
    {
        UnitCombat[] units =
            FindObjectsByType<UnitCombat>(
                FindObjectsSortMode.None
            );

        UnitCombat closestEnemy = null;
        float closestDistance = attackRange;

        foreach (UnitCombat unit in units)
        {
            if (unit == null || unit.team == team)
                continue;

            UnitHealth health =
                unit.GetComponent<UnitHealth>();

            if (health == null)
                health = unit.GetComponentInParent<UnitHealth>();

            if (health == null)
                health = unit.GetComponentInChildren<UnitHealth>();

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

    private void Shoot(UnitCombat target)
    {
        if (target == null)
            return;

        Transform origin = shootingPoint != null
            ? shootingPoint
            : transform;

        TowerProjectile.Launch(
            origin,
            target.transform,
            damage,
            projectileSpeed
        );

        Debug.Log(
            gameObject.name + " стріляє в " +
            target.gameObject.name
        );
    }
}
