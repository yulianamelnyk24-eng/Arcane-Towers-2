
using UnityEngine;
using System.Collections.Generic;

public class HealSpell : MonoBehaviour
{
    [Header("Heal Settings")]
    public int healAmount = 300;
    public float healRadius = 2.5f;
    public float spellDuration = 0.5f;

    [Header("Team")]
    public Team team = Team.Player;

    private bool hasHealed = false;

    private void Start()
    {
        HealUnits();
    }

    private void HealUnits()
    {
        if (hasHealed)
            return;

        hasHealed = true;

        // Створюємо візуальний ефект.
        CreateHealEffect();

        // Відтворюємо звук лікування.
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayHeal();

        // Знаходимо всіх юнітів на арені.
        UnitCombat[] allUnits =
            FindObjectsByType<UnitCombat>(
                FindObjectsSortMode.None
            );

        HashSet<UnitHealth> healedUnits =
            new HashSet<UnitHealth>();

        int healedCount = 0;

        foreach (UnitCombat unit in allUnits)
        {
            if (unit == null)
                continue;

            // Лікуємо тільки союзників.
            if (unit.team != team)
                continue;

            UnitHealth unitHealth =
                unit.GetComponent<UnitHealth>();

            if (unitHealth == null)
                unitHealth =
                    unit.GetComponentInChildren<UnitHealth>();

            if (unitHealth == null)
                unitHealth =
                    unit.GetComponentInParent<UnitHealth>();

            if (unitHealth == null)
            {
                Debug.LogWarning(
                    "Heal: UnitHealth не знайдено для " +
                    unit.gameObject.name
                );

                continue;
            }

            // Не лікуємо одного юніта двічі.
            if (healedUnits.Contains(unitHealth))
                continue;

            float distance = Vector2.Distance(
                transform.position,
                unit.transform.position
            );

            if (distance > healRadius)
                continue;

            int oldHealth = unitHealth.CurrentHealth;

            unitHealth.Heal(healAmount);

            int newHealth = unitHealth.CurrentHealth;

            healedUnits.Add(unitHealth);

            if (newHealth > oldHealth)
            {
                healedCount++;

                Debug.Log(
                    "HEAL SUCCESS: " +
                    unit.gameObject.name +
                    " | HP: " + oldHealth +
                    " -> " + newHealth
                );
            }
            else
            {
                Debug.Log(
                    "HEAL: " +
                    unit.gameObject.name +
                    " вже має максимальне HP: " +
                    newHealth
                );
            }
        }

        Debug.Log(
            "HEAL SPELL ACTIVATED! " +
            "Healed units: " + healedCount +
            " | Heal amount: " + healAmount
        );

        Destroy(gameObject, spellDuration);
    }

    // =================================
    // HEAL VISUAL EFFECT
    // =================================

    private void CreateHealEffect()
    {
        GameObject effect =
            new GameObject("Heal_Spell_VFX");

        effect.transform.position = transform.position;
        effect.SetActive(false);

        ParticleSystem particles =
            effect.AddComponent<ParticleSystem>();

        var main = particles.main;

        main.playOnAwake = false;
        main.duration = 0.8f;
        main.loop = false;

        main.startLifetime =
            new ParticleSystem.MinMaxCurve(0.6f, 1.2f);

        main.startSpeed =
            new ParticleSystem.MinMaxCurve(0.5f, 1.5f);

        main.startSize =
            new ParticleSystem.MinMaxCurve(0.1f, 0.25f);

        main.maxParticles = 100;
        main.gravityModifier = -0.15f;

        main.simulationSpace =
            ParticleSystemSimulationSpace.World;

        Gradient gradient = new Gradient();

        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(
                    new Color(0.2f, 1f, 0.45f), 0.5f),
                new GradientColorKey(
                    new Color(0.1f, 0.8f, 1f), 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 0.6f),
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
                new ParticleSystem.Burst(0f, 45)
            }
        );

        var shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = healRadius * 0.7f;

        var velocity = particles.velocityOverLifetime;
        velocity.enabled = true;

        velocity.space =
            ParticleSystemSimulationSpace.Local;

        velocity.x =
            new ParticleSystem.MinMaxCurve(0f, 0f);

        velocity.y =
            new ParticleSystem.MinMaxCurve(0.8f, 1.5f);

        velocity.z =
            new ParticleSystem.MinMaxCurve(0f, 0f);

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

        Destroy(effect, 2f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            transform.position,
            healRadius
        );
    }
}
