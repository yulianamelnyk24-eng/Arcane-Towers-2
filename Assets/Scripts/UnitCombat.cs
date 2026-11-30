
using UnityEngine;

public class UnitCombat : MonoBehaviour
{
    [Header("Team")]
    public Team team = Team.Player;

    [Header("Unit Type")]
    public UnitType unitType = UnitType.Warrior;

    [Header("Combat")]
    public int damage = 100;
    public float attackRange = 1.2f;
    public float attackCooldown = 1f;

    [Header("Attack Visual")]
    private UnitAttackVisual attackVisual;
    private GolemAttackVisual golemAttackVisual;

    public Transform CurrentTarget { get; private set; }

    private float attackTimer;
    private bool isAttacking;

    private void Awake()
    {
        attackVisual = GetComponent<UnitAttackVisual>();

        if (attackVisual == null)
            attackVisual = GetComponentInChildren<UnitAttackVisual>();

        golemAttackVisual = GetComponent<GolemAttackVisual>();

        if (golemAttackVisual == null)
            golemAttackVisual = GetComponentInChildren<GolemAttackVisual>();
    }

    private void Update()
    {
        if (CurrentTarget != null &&
            !IsValidTarget(CurrentTarget))
        {
            CurrentTarget = null;
        }

        if (CurrentTarget == null)
        {
            FindTarget();

            if (CurrentTarget == null)
                return;
        }

        float distance = Vector2.Distance(
            transform.position,
            CurrentTarget.position
        );

        if (distance > attackRange)
            return;

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f && !isAttacking)
        {
            AttackTarget();
            attackTimer = attackCooldown;
        }
    }

    private bool IsValidTarget(Transform target)
    {
        if (target == null)
            return false;

        BuildingHealth building =
            target.GetComponent<BuildingHealth>();

        if (building != null)
            return building.team != team;

        UnitCombat enemy =
            target.GetComponent<UnitCombat>();

        UnitHealth health =
            target.GetComponent<UnitHealth>();

        if (enemy == null || health == null)
            return false;

        if (enemy.team == team)
            return false;

        // Голем і Дрон атакують тільки споруди
        if (unitType == UnitType.Golem ||
            unitType == UnitType.Drone)
            return false;

        // Воїн не атакує Дрона
        if (unitType == UnitType.Warrior &&
            enemy.unitType == UnitType.Drone)
            return false;

        return true;
    }

    private void FindTarget()
    {
        CurrentTarget = null;

        float closestDistance = float.MaxValue;

        // Пошук ворожих споруд
        BuildingHealth[] buildings =
            FindObjectsByType<BuildingHealth>(
                FindObjectsSortMode.None
            );

        foreach (BuildingHealth building in buildings)
        {
            if (building == null || building.team == team)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                building.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                CurrentTarget = building.transform;
            }
        }

        // Голем і Дрон не шукають юнітів
        if (unitType == UnitType.Golem ||
            unitType == UnitType.Drone)
            return;

        // Пошук ворожих юнітів
        UnitCombat[] enemies =
            FindObjectsByType<UnitCombat>(
                FindObjectsSortMode.None
            );

        foreach (UnitCombat enemy in enemies)
        {
            if (enemy == null || enemy == this)
                continue;

            if (!IsValidTarget(enemy.transform))
                continue;

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                CurrentTarget = enemy.transform;
            }
        }
    }

    private void AttackTarget()
    {
        if (CurrentTarget == null)
            return;

        if (!IsValidTarget(CurrentTarget))
        {
            CurrentTarget = null;
            return;
        }

        // ДРОН: енергетичний постріл
        if (unitType == UnitType.Drone)
        {
            DroneProjectile.Launch(
                transform,
                CurrentTarget,
                damage
            );

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayDroneAttack();

            return;
        }

        // ЛУЧНИК: стріла
        if (unitType == UnitType.Archer)
        {
            ArcherProjectile.Launch(
                transform,
                CurrentTarget,
                damage
            );

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayArcherAttack();

            return;
        }

        // ГОЛЕМ: удар кулаком
        if (unitType == UnitType.Golem)
        {
            if (golemAttackVisual != null)
                golemAttackVisual.PlayPunch();

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayGolemAttack();
        }
        else
        {
            // ВОЇН: атака мечем
            if (attackVisual != null)
                attackVisual.PlayAttack();

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayWarriorAttack();
        }

        // Перевірка ворожої будівлі
        BuildingHealth building =
            CurrentTarget.GetComponent<BuildingHealth>();

        if (building != null)
        {
            if (building.team != team)
                building.TakeDamage(damage);

            return;
        }

        // Перевірка ворожого юніта
        UnitHealth unit =
            CurrentTarget.GetComponent<UnitHealth>();

        if (unit != null)
        {
            UnitCombat enemy =
                CurrentTarget.GetComponent<UnitCombat>();

            if (enemy != null && enemy.team != team)
                unit.TakeDamage(damage);
        }
    }
}
