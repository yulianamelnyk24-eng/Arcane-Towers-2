
using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Unit Prefabs")]
    public GameObject enemyWarriorPrefab;
    public GameObject enemyArcherPrefab;
    public GameObject enemyGolemPrefab;
    public GameObject enemyDronePrefab;

    [Header("Spawn Points")]
    public Transform leftSpawnPoint;
    public Transform rightSpawnPoint;

    [Header("Energy Settings")]
    public int maxEnergy = 10;
    public int startingEnergy = 5;

    public int warriorCost = 3;
    public int archerCost = 3;
    public int golemCost = 5;
    public int droneCost = 4;

    public float energyRegenInterval = 2f;

    [Header("AI Settings")]
    public float spawnInterval = 8f;

    private int currentEnergy;
    private float energyRegenTimer;
    private float spawnTimer;
    private float matchElapsedTime;

    private void Start()
    {
        currentEnergy = startingEnergy;

        spawnTimer = 0f;
        energyRegenTimer = 0f;
        matchElapsedTime = 0f;

        Debug.Log("Enemy AI started. Energy: " + currentEnergy);
    }

    private void Update()
    {
        matchElapsedTime += Time.deltaTime;

        RegenerateEnergy();

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            TrySpawnEnemy();
        }
    }

    private void RegenerateEnergy()
    {
        // First 3 minutes: 1 energy every 2 seconds.
        // Last minute: 1 energy every 1 second.

        float currentRegenInterval = matchElapsedTime >= 180f
            ? 1f
            : energyRegenInterval;

        energyRegenTimer += Time.deltaTime;

        if (energyRegenTimer >= currentRegenInterval)
        {
            energyRegenTimer -= currentRegenInterval;

            if (currentEnergy < maxEnergy)
            {
                currentEnergy++;

                Debug.Log("Enemy Energy: " + currentEnergy);
            }
        }
    }

    private void TrySpawnEnemy()
    {
        List<GameObject> affordableUnits = new List<GameObject>();

        if (enemyWarriorPrefab != null && currentEnergy >= warriorCost)
            affordableUnits.Add(enemyWarriorPrefab);

        if (enemyArcherPrefab != null && currentEnergy >= archerCost)
            affordableUnits.Add(enemyArcherPrefab);

        if (enemyGolemPrefab != null && currentEnergy >= golemCost)
            affordableUnits.Add(enemyGolemPrefab);

        if (enemyDronePrefab != null && currentEnergy >= droneCost)
            affordableUnits.Add(enemyDronePrefab);

        if (affordableUnits.Count == 0)
        {
            Debug.Log("Enemy AI: not enough energy to spawn a unit.");
            return;
        }

        GameObject selectedUnit =
            affordableUnits[Random.Range(0, affordableUnits.Count)];

        int selectedCost = GetUnitCost(selectedUnit);

        Transform selectedSpawnPoint =
            Random.value < 0.5f ? leftSpawnPoint : rightSpawnPoint;

        Vector3 spawnPosition = selectedSpawnPoint != null
            ? selectedSpawnPoint.position
            : transform.position;

        GameObject enemy = Instantiate(
            selectedUnit,
            spawnPosition,
            Quaternion.identity
        );

        UnitCombat combat = enemy.GetComponent<UnitCombat>();

        if (combat != null)
        {
            combat.team = Team.Enemy;
        }
        else
        {
            Debug.LogWarning("Enemy unit has no UnitCombat component!");
        }

        SpriteRenderer spriteRenderer =
            enemy.GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
        }

        currentEnergy -= selectedCost;

        Debug.Log(
            "Enemy spawned: " + selectedUnit.name +
            ". Energy left: " + currentEnergy
        );
    }

    private int GetUnitCost(GameObject unit)
    {
        if (unit == enemyWarriorPrefab)
            return warriorCost;

        if (unit == enemyArcherPrefab)
            return archerCost;

        if (unit == enemyGolemPrefab)
            return golemCost;

        if (unit == enemyDronePrefab)
            return droneCost;

        return 0;
    }
}
