
using UnityEngine;
using System.Collections.Generic;

public class Fireball : MonoBehaviour
{
    [Header("Fireball Settings")]
    public int damage = 500;
    public float explosionRadius = 2.5f;
    public float explosionDuration = 0.5f;

    [Header("Team")]
    public Team team = Team.Player;

    private bool hasExploded = false;

    private void Start()
    {
        Explode();
    }

    private void Explode()
    {
        if (hasExploded)
            return;

        hasExploded = true;

        Vector3 explosionPosition = transform.position;

        // Візуальний ефект
        CreateFireballEffect(explosionPosition);

        // Звук вибуху
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayFireball();

        // =================================
        // 1. ЗАВДАЄМО ШКОДИ БУДІВЛЯМ
        // =================================

        BuildingHealth[] buildings =
            FindObjectsByType<BuildingHealth>(
                FindObjectsSortMode.None
            );

        foreach (BuildingHealth building in buildings)
        {
            if (building == null)
                continue;

            if (building.team == team)
                continue;

            float distance = Vector2.Distance(
                explosionPosition,
                building.transform.position
            );

            if (distance <= explosionRadius)
            {
                building.TakeDamage(damage);

                Debug.Log(
                    "FIREBALL HIT BUILDING: " +
                    building.gameObject.name +
                    " | Damage: " + damage
                );
            }
        }

        // =================================
        // 2. ЗАВДАЄМО ШКОДИ ВОРОЖИМ ЮНІТАМ
        // =================================

        UnitCombat[] allUnits =
            FindObjectsByType<UnitCombat>(
                FindObjectsSortMode.None
            );

        HashSet<UnitHealth> damagedUnits =
            new HashSet<UnitHealth>();

        foreach (UnitCombat enemy in allUnits)
        {
            if (enemy == null)
                continue;

            if (enemy.team == team)
                continue;

            UnitHealth unitHealth =
                enemy.GetComponent<UnitHealth>();

            if (unitHealth == null)
                unitHealth =
                    enemy.GetComponentInChildren<UnitHealth>();

            if (unitHealth == null)
                unitHealth =
                    enemy.GetComponentInParent<UnitHealth>();

            if (unitHealth == null)
            {
                Debug.LogWarning(
                    "Fireball: UnitHealth не знайдено для " +
                    enemy.gameObject.name
                );

                continue;
            }

            if (damagedUnits.Contains(unitHealth))
                continue;

            float distance = Vector2.Distance(
                explosionPosition,
                enemy.transform.position
            );

            if (distance <= explosionRadius)
            {
                damagedUnits.Add(unitHealth);

                unitHealth.TakeDamage(damage);

                Debug.Log(
                    "FIREBALL HIT ENEMY UNIT: " +
                    enemy.gameObject.name +
                    " | Damage: " + damage
                );
            }
        }

        Debug.Log(
            "FIREBALL EXPLODED! Damage: " +
            damage +
            " | Radius: " + explosionRadius
        );

        Destroy(gameObject, explosionDuration);
    }

    // =================================
    // FIREBALL VISUAL EFFECT
    // =================================

    private void CreateFireballEffect(Vector3 position)
    {
        GameObject effect =
            new GameObject("Fireball_Explosion_VFX");

        effect.transform.position = position;
        effect.SetActive(false);

        ParticleSystem particles =
            effect.AddComponent<ParticleSystem>();

        var main = particles.main;

        main.playOnAwake = false;
        main.duration = 0.6f;
        main.loop = false;

        main.startLifetime =
            new ParticleSystem.MinMaxCurve(0.35f, 0.75f);

        main.startSpeed =
            new ParticleSystem.MinMaxCurve(2f, 4f);

        main.startSize =
            new ParticleSystem.MinMaxCurve(0.12f, 0.3f);

        main.maxParticles = 100;

        main.simulationSpace =
            ParticleSystemSimulationSpace.World;

        Gradient gradient = new Gradient();

        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(Color.yellow, 0f),
                new GradientColorKey(
                    new Color(1f, 0.35f, 0.02f), 0.45f),
                new GradientColorKey(Color.red, 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 0.65f),
                new GradientAlphaKey(0f, 1f)
            }
        );

        main.startColor =
            new ParticleSystem.MinMaxGradient(gradient);

        var emission = particles.emission;
        emission.enabled = true;

        emission.SetBursts(
            new ParticleSystem.Burst[]
            {
                new ParticleSystem.Burst(0f, 55)
            }
        );

        var shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.2f;

        var colorOverLifetime =
            particles.colorOverLifetime;

        colorOverLifetime.enabled = true;

        colorOverLifetime.color =
            new ParticleSystem.MinMaxGradient(gradient);

        var particleRenderer =
            particles.GetComponent<ParticleSystemRenderer>();

        particleRenderer.renderMode =
            ParticleSystemRenderMode.Billboard;

        Shader shader = Shader.Find("Sprites/Default");

        if (shader != null)
        {
            particleRenderer.material =
                new Material(shader);
        }

        particleRenderer.sortingOrder = 50;

        effect.SetActive(true);
        particles.Play();

        Destroy(effect, 1.5f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            explosionRadius
        );
    }
}
