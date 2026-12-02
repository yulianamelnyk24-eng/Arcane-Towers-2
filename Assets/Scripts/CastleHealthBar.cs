
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CastleHealthBar : MonoBehaviour
{
    [Header("Castle")]
    public BuildingHealth castle;

    [Header("UI")]
    public Slider healthSlider;
    public TMP_Text healthText;

    private void Start()
    {
        if (castle == null)
        {
            Debug.LogWarning(
                "CastleHealthBar: замок не призначений!"
            );

            return;
        }

        if (healthSlider != null)
        {
            healthSlider.minValue = 0;
            healthSlider.maxValue = castle.maxHealth;
            healthSlider.value = castle.CurrentHealth;
        }

        UpdateHealthUI(castle);

        castle.OnHealthChanged += UpdateHealthUI;
        castle.OnBuildingDestroyed += HandleBuildingDestroyed;
    }

    private void UpdateHealthUI(BuildingHealth building)
    {
        if (building == null)
            return;

        if (healthSlider != null)
        {
            healthSlider.maxValue = building.maxHealth;
            healthSlider.value = building.CurrentHealth;
        }

        if (healthText != null)
        {
            healthText.text =
                building.CurrentHealth + " / " +
                building.maxHealth;
        }
    }

    private void HandleBuildingDestroyed(BuildingHealth building)
    {
        if (building == null)
            return;

        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (castle != null)
        {
            castle.OnHealthChanged -= UpdateHealthUI;
            castle.OnBuildingDestroyed -= HandleBuildingDestroyed;
        }
    }
}
