
using UnityEngine;
using UnityEngine.UI;

public class UnitSpawner : MonoBehaviour
{
    [Header("Unit Prefabs")]
    public GameObject warriorPrefab;
    public GameObject archerPrefab;
    public GameObject golemPrefab;
    public GameObject dronePrefab;

    [Header("Spell Prefabs")]
    public GameObject fireballPrefab;
    public GameObject healPrefab;

    [Header("Spawn Settings")]
    public Transform spawnPoint;

    [Header("Energy Settings")]
    public int maxEnergy = 10;
    public int startingEnergy = 5;

    public int warriorCost = 3;
    public int archerCost = 3;
    public int golemCost = 5;
    public int droneCost = 4;
    public int fireballCost = 4;
    public int healCost = 3;

    public float energyRegenInterval = 2f;

    [Header("UI Settings")]
    public Text energyText;

    [Header("Card Deck UI")]
    public CardDeckUI cardDeckUI;

    private int currentEnergy;
    private float regenTimer;
    private float matchElapsedTime;

    private GameObject selectedPrefab;
    private int selectedCost;
    private string selectedUnitName;

    private bool selectedFireball;
    private bool selectedHeal;

    public int GetCurrentEnergy()
    {
        return currentEnergy;
    }

    private void Start()
    {
        currentEnergy = Mathf.Clamp(
            startingEnergy, 0, maxEnergy
        );

        regenTimer = 0f;
        matchElapsedTime = 0f;

        UpdateEnergyUI();
    }

    private void Update()
    {
        matchElapsedTime += Time.deltaTime;
        RegenerateEnergy();
    }

    private void RegenerateEnergy()
    {
        if (currentEnergy >= maxEnergy)
        {
            regenTimer = 0f;
            return;
        }

        float interval = matchElapsedTime >= 180f
            ? 1f
            : energyRegenInterval;

        regenTimer += Time.deltaTime;

        if (regenTimer >= interval)
        {
            regenTimer -= interval;

            currentEnergy = Mathf.Min(
                currentEnergy + 1,
                maxEnergy
            );

            UpdateEnergyUI();
        }
    }

    // UNIT CARDS

    public void SpawnWarrior()
    {
        SelectUnit(warriorPrefab, warriorCost, "Воїн");
    }

    public void SpawnArcher()
    {
        SelectUnit(archerPrefab, archerCost, "Лучник");
    }

    public void SpawnGolem()
    {
        SelectUnit(golemPrefab, golemCost, "Голем");
    }

    public void SpawnDrone()
    {
        SelectUnit(dronePrefab, droneCost, "Дрон");
    }

    // SPELL CARDS

    public void SpawnFireball()
    {
        SelectSpell(
            fireballPrefab,
            fireballCost,
            "Вогняна куля",
            true
        );
    }

    public void SpawnHeal()
    {
        SelectSpell(
            healPrefab,
            healCost,
            "Лікування",
            false
        );
    }

    private void SelectSpell(
        GameObject prefab,
        int cost,
        string spellName,
        bool isFireball)
    {
        if (prefab == null)
        {
            Debug.LogWarning(
                spellName + ": префаб не призначений!"
            );
            return;
        }

        if (currentEnergy < cost)
        {
            Debug.Log(
                "Недостатньо енергії для " + spellName + "!"
            );
            return;
        }

        selectedPrefab = prefab;
        selectedCost = cost;
        selectedUnitName = spellName;

        selectedFireball = isFireball;
        selectedHeal = !isFireball;

        Debug.Log(
            "Вибрано " + spellName +
            ". Натисни на точку арени."
        );
    }

    private void SelectUnit(
        GameObject prefab,
        int cost,
        string unitName)
    {
        if (prefab == null)
        {
            Debug.LogWarning(
                unitName + ": префаб не призначений!"
            );
            return;
        }

        if (currentEnergy < cost)
        {
            Debug.Log("Недостатньо енергії!");
            return;
        }

        selectedPrefab = prefab;
        selectedCost = cost;
        selectedUnitName = unitName;

        selectedFireball = false;
        selectedHeal = false;

        Debug.Log(
            "Вибрано " + unitName +
            ". Натисни на свою половину арени."
        );
    }

    // PLACE UNIT OR SPELL

    public void PlaceSelectedUnit(Vector3 position)
    {
        if (selectedPrefab == null)
        {
            Debug.Log("Спочатку вибери картку!");
            return;
        }

        if (currentEnergy < selectedCost)
        {
            Debug.Log("Недостатньо енергії!");
            return;
        }

        GameObject spawnedObject = Instantiate(
            selectedPrefab,
            position,
            Quaternion.identity
        );

        if (spawnedObject == null)
        {
            Debug.LogError(
                "Не вдалося створити " + selectedUnitName
            );
            return;
        }

        // FIREBALL
        if (selectedFireball)
        {
            Fireball fireball =
                spawnedObject.GetComponent<Fireball>();

            if (fireball != null)
            {
                fireball.team = Team.Player;
            }
            else
            {
                Debug.LogWarning(
                    "На Fireball Prefab немає Fireball!"
                );
            }
        }
        // HEAL
        else if (selectedHeal)
        {
            HealSpell healSpell =
                spawnedObject.GetComponent<HealSpell>();

            if (healSpell != null)
            {
                healSpell.team = Team.Player;
            }
            else
            {
                Debug.LogWarning(
                    "На Heal Prefab немає HealSpell!"
                );
            }
        }
        // UNITS
        else
        {
            UnitCombat combat =
                spawnedObject.GetComponent<UnitCombat>();

            if (combat != null)
            {
                combat.team = Team.Player;
            }
        }

        // СПИСУЄМО ЕНЕРГІЮ
        currentEnergy -= selectedCost;
        UpdateEnergyUI();

        Debug.Log(
            selectedUnitName +
            " розіграно! Енергія: " +
            currentEnergy + "/" + maxEnergy
        );

        // ЗВУК УСПІШНОГО РОЗІГРАШУ КАРТКИ
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCardPlay();
        }

        // ОЧИЩАЄМО ВИБІР
        selectedPrefab = null;
        selectedFireball = false;
        selectedHeal = false;

        // ОНОВЛЮЄМО ЦИКЛ КОЛОДИ
        if (cardDeckUI != null)
        {
            cardDeckUI.CardWasPlayed();
        }
    }

    // SELECTION CHECKS

    public bool HasSelectedUnit()
    {
        return selectedPrefab != null;
    }

    public bool IsSelectedSpell()
    {
        return selectedFireball || selectedHeal;
    }

    // ENERGY UI

    private void UpdateEnergyUI()
    {
        if (energyText != null)
        {
            energyText.text =
                "Енергія: " +
                currentEnergy + "/" + maxEnergy;
        }
    }
}
