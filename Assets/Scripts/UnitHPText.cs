
using UnityEngine;
using TMPro;

[RequireComponent(typeof(UnitHealth))]
public class UnitHPText : MonoBehaviour
{
    [Header("HP Text Settings")]
    public float heightAboveUnit = 0.8f;
    public float canvasScale = 0.32f;
    public int fontSize = 768;

    [Header("Colors")]
    public Color highHealthColor = Color.green;
    public Color mediumHealthColor = Color.yellow;
    public Color lowHealthColor = Color.red;

    private UnitHealth unitHealth;
    private TextMeshProUGUI hpText;
    private Canvas hpCanvas;

    private void Awake()
    {
        unitHealth = GetComponent<UnitHealth>();
        CreateHPText();
    }

    private void LateUpdate()
    {
        if (unitHealth == null || hpText == null || hpCanvas == null)
            return;

        hpCanvas.transform.position =
            transform.position + Vector3.up * heightAboveUnit;

        int currentHP = unitHealth.CurrentHealth;
        int maxHP = unitHealth.maxHealth;

        hpText.text = currentHP + " / " + maxHP;

        if (maxHP <= 0)
            return;

        float healthPercent = (float)currentHP / maxHP;

        if (healthPercent > 0.6f)
            hpText.color = highHealthColor;
        else if (healthPercent > 0.3f)
            hpText.color = mediumHealthColor;
        else
            hpText.color = lowHealthColor;
    }

    private void CreateHPText()
    {
        GameObject canvasObject = new GameObject("Unit HP Canvas");

        canvasObject.transform.SetParent(transform);
        canvasObject.transform.position =
            transform.position + Vector3.up * heightAboveUnit;

        canvasObject.transform.localScale =
            Vector3.one * canvasScale;

        hpCanvas = canvasObject.AddComponent<Canvas>();
        hpCanvas.renderMode = RenderMode.WorldSpace;
        hpCanvas.sortingOrder = 50;

        GameObject textObject = new GameObject("HP Text");

        textObject.transform.SetParent(canvasObject.transform, false);

        RectTransform rect = textObject.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(2400f, 600f);
        rect.localPosition = Vector3.zero;

        hpText = textObject.AddComponent<TextMeshProUGUI>();

        hpText.fontSize = fontSize;
        hpText.alignment = TextAlignmentOptions.Center;
        hpText.textWrappingMode = TextWrappingModes.NoWrap;
        hpText.overflowMode = TextOverflowModes.Overflow;
        hpText.color = highHealthColor;

        hpText.text =
            unitHealth.CurrentHealth + " / " + unitHealth.maxHealth;
    }
}
