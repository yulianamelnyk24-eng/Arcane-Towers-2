
using UnityEngine;
using UnityEngine.UI;

public class CardDeckUI : MonoBehaviour
{
    [Header("References")]
    public UnitSpawner unitSpawner;
    public RectTransform cardPanel;

    [Header("Card Images")]
    public Sprite warriorImage;
    public Sprite archerImage;
    public Sprite golemImage;
    public Sprite droneImage;
    public Sprite fireballImage;
    public Sprite healImage;

    [Header("Card Settings")]
    public float cardHeight = 88f;
    public float spacing = 6f;

    private string[] cardNames =
    {
        "ВОЇН",
        "ЛУЧНИК",
        "ГОЛЕМ",
        "ДРОН",
        "ВОГНЯНА КУЛЯ",
        "ЛІКУВАННЯ"
    };

    private int[] cardCosts = { 3, 3, 5, 4, 4, 3 };

    private Sprite[] cardSprites;

    // 4 картки в руці + 2 в черзі
    private int[] cardOrder = { 0, 1, 2, 3, 4, 5 };

    private Button[] cardButtons;
    private Text[] cardNameTexts;
    private Text[] cardCostTexts;
    private Image[] cardBackgrounds;
    private Image[] cardArtImages;

    private Text[] nextCardTexts;
    private Image[] nextCardBackgrounds;
    private Image[] nextCardArtImages;

    private int selectedHandIndex = 0;

    private Font gameFont;

    private Color goldColor =
        new Color(1f, 0.72f, 0.20f);

    private Color darkColor =
        new Color(0.055f, 0.075f, 0.11f);

    private Color innerDarkColor =
        new Color(0.10f, 0.13f, 0.18f);

    private Color textColor =
        new Color(1f, 0.92f, 0.75f);

    private void Start()
    {
        if (unitSpawner == null || cardPanel == null)
        {
            Debug.LogError(
                "CardDeckUI: не призначено UnitSpawner або CardPanel!"
            );
            return;
        }

        gameFont =
            Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        cardSprites = new Sprite[]
        {
            warriorImage,
            archerImage,
            golemImage,
            droneImage,
            fireballImage,
            healImage
        };

        // Перевірка призначених іконок
        for (int i = 0; i < cardSprites.Length; i++)
        {
            if (cardSprites[i] == null)
            {
                Debug.LogWarning(
                    "CardDeckUI: не призначена іконка " +
                    cardNames[i]
                );
            }
        }

        CreateHandCards();
        CreateNextCards();
        UpdateCards();
    }

    private GameObject CreateUIObject(
        string objectName,
        Transform parent)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image)
        );

        obj.transform.SetParent(parent, false);

        return obj;
    }

    private Text CreateText(
        string objectName,
        Transform parent,
        int fontSize)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Text)
        );

        obj.transform.SetParent(parent, false);

        Text text = obj.GetComponent<Text>();

        text.font = gameFont;
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleLeft;
        text.color = textColor;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        return text;
    }

    private void CreateHandCards()
    {
        cardButtons = new Button[4];
        cardNameTexts = new Text[4];
        cardCostTexts = new Text[4];
        cardBackgrounds = new Image[4];
        cardArtImages = new Image[4];

        for (int i = 0; i < 4; i++)
        {
            GameObject card =
                CreateUIObject("FantasyCard_" + i, cardPanel);

            RectTransform rect =
                card.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(0.5f, 1);

            rect.sizeDelta = new Vector2(0, cardHeight);

            rect.anchoredPosition = new Vector2(
                0,
                -i * (cardHeight + spacing)
            );

            Image outerImage = card.GetComponent<Image>();
            outerImage.color = goldColor;

            Button button = card.AddComponent<Button>();
            button.targetGraphic = outerImage;

            int index = i;

            button.onClick.AddListener(
                () => SelectCard(index)
            );

            // Внутрішня темна частина
            GameObject inner =
                CreateUIObject("InnerBackground", card.transform);

            RectTransform innerRect =
                inner.GetComponent<RectTransform>();

            innerRect.anchorMin = Vector2.zero;
            innerRect.anchorMax = Vector2.one;
            innerRect.offsetMin = new Vector2(3, 3);
            innerRect.offsetMax = new Vector2(-3, -3);

            Image innerImage = inner.GetComponent<Image>();
            innerImage.color = darkColor;
            innerImage.raycastTarget = false;

            // Рамка іконки
            GameObject artFrame =
                CreateUIObject("ArtFrame", card.transform);

            RectTransform artFrameRect =
                artFrame.GetComponent<RectTransform>();

            artFrameRect.anchorMin = new Vector2(0, 0.1f);
            artFrameRect.anchorMax = new Vector2(0, 0.9f);
            artFrameRect.pivot = new Vector2(0, 0.5f);

            artFrameRect.sizeDelta =
                new Vector2(cardHeight * 0.78f, 0);

            artFrameRect.anchoredPosition =
                new Vector2(7, 0);

            Image artFrameImage =
                artFrame.GetComponent<Image>();

            artFrameImage.color = GetCardAccent(i);
            artFrameImage.raycastTarget = false;

            // Темний фон іконки
            GameObject artBackground = CreateUIObject(
                "ArtBackground",
                artFrame.transform
            );

            RectTransform artBackgroundRect =
                artBackground.GetComponent<RectTransform>();

            artBackgroundRect.anchorMin = Vector2.zero;
            artBackgroundRect.anchorMax = Vector2.one;
            artBackgroundRect.offsetMin = new Vector2(2, 2);
            artBackgroundRect.offsetMax = new Vector2(-2, -2);

            Image artBackgroundImage =
                artBackground.GetComponent<Image>();

            artBackgroundImage.color = innerDarkColor;
            artBackgroundImage.raycastTarget = false;

            // Зображення картки
            GameObject artObject =
                CreateUIObject("CardArt", card.transform);

            RectTransform artRect =
                artObject.GetComponent<RectTransform>();

            artRect.anchorMin = new Vector2(0, 0.1f);
            artRect.anchorMax = new Vector2(0, 0.9f);
            artRect.pivot = new Vector2(0, 0.5f);

            artRect.sizeDelta =
                new Vector2(cardHeight * 0.70f, 0);

            artRect.anchoredPosition =
                new Vector2(11, 0);

            Image artImage = artObject.GetComponent<Image>();

            artImage.sprite = cardSprites[i];
            artImage.preserveAspect = true;
            artImage.raycastTarget = false;
            artImage.enabled = artImage.sprite != null;
            artImage.color = Color.white;

            // Назва картки
            Text nameText =
                CreateText("CardName", card.transform, 19);

            RectTransform nameRect =
                nameText.GetComponent<RectTransform>();

            nameRect.anchorMin = new Vector2(0.35f, 0.48f);
            nameRect.anchorMax = new Vector2(1, 0.95f);

            nameRect.offsetMin = new Vector2(4, 0);
            nameRect.offsetMax = new Vector2(-8, 0);

            nameText.color = Color.white;
            nameText.alignment = TextAnchor.MiddleLeft;

            // Ціна енергії
            Text costText =
                CreateText("CardCost", card.transform, 18);

            RectTransform costRect =
                costText.GetComponent<RectTransform>();

            costRect.anchorMin = new Vector2(0.35f, 0.05f);
            costRect.anchorMax = new Vector2(1, 0.5f);

            costRect.offsetMin = new Vector2(4, 0);
            costRect.offsetMax = new Vector2(-8, 0);

            costText.color = goldColor;
            costText.alignment = TextAnchor.MiddleLeft;

            cardButtons[i] = button;
            cardNameTexts[i] = nameText;
            cardCostTexts[i] = costText;
            cardBackgrounds[i] = outerImage;
            cardArtImages[i] = artImage;
        }
    }

    private Color GetCardAccent(int card)
    {
        switch (card)
        {
            case 0:
                return new Color(0.85f, 0.58f, 0.18f);

            case 1:
                return new Color(0.85f, 0.68f, 0.28f);

            case 2:
                return new Color(0.65f, 0.68f, 0.72f);

            case 3:
                return new Color(0.25f, 0.65f, 1f);

            case 4:
                return new Color(1f, 0.35f, 0.08f);

            case 5:
                return new Color(0.25f, 1f, 0.25f);

            default:
                return goldColor;
        }
    }

    private void CreateNextCards()
    {
        nextCardTexts = new Text[2];
        nextCardBackgrounds = new Image[2];
        nextCardArtImages = new Image[2];

        float startY = -4 * (cardHeight + spacing);

        for (int i = 0; i < 2; i++)
        {
            GameObject preview =
                CreateUIObject("NextCard_" + i, cardPanel);

            RectTransform rect =
                preview.GetComponent<RectTransform>();

            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(0.5f, 1);

            rect.sizeDelta = new Vector2(0, 42);

            rect.anchoredPosition = new Vector2(
                0,
                startY - i * 46
            );

            Image background = preview.GetComponent<Image>();

            background.color =
                new Color(0.25f, 0.28f, 0.32f, 0.9f);

            GameObject artObject = CreateUIObject(
                "PreviewArt",
                preview.transform
            );

            RectTransform artRect =
                artObject.GetComponent<RectTransform>();

            artRect.anchorMin = new Vector2(0, 0.1f);
            artRect.anchorMax = new Vector2(0.25f, 0.9f);

            artRect.offsetMin = new Vector2(4, 0);
            artRect.offsetMax = new Vector2(-2, 0);

            Image artImage = artObject.GetComponent<Image>();

            artImage.preserveAspect = true;
            artImage.raycastTarget = false;

            Text text =
                CreateText("PreviewText", preview.transform, 13);

            RectTransform textRect =
                text.GetComponent<RectTransform>();

            textRect.anchorMin = new Vector2(0.25f, 0);
            textRect.anchorMax = Vector2.one;

            textRect.offsetMin = new Vector2(2, 0);
            textRect.offsetMax = new Vector2(-2, 0);

            text.alignment = TextAnchor.MiddleCenter;

            nextCardTexts[i] = text;
            nextCardBackgrounds[i] = background;
            nextCardArtImages[i] = artImage;
        }
    }

    // ВИБІР КАРТКИ
    private void SelectCard(int index)
    {
        if (unitSpawner == null)
            return;

        int selectedCard = cardOrder[index];

        if (unitSpawner.GetCurrentEnergy() < cardCosts[selectedCard])
        {
            Debug.Log("Недостатньо енергії!");
            return;
        }

        selectedHandIndex = index;

        // Звук успішного вибору картки
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCardSelect();
        }

        switch (selectedCard)
        {
            case 0:
                unitSpawner.SpawnWarrior();
                break;

            case 1:
                unitSpawner.SpawnArcher();
                break;

            case 2:
                unitSpawner.SpawnGolem();
                break;

            case 3:
                unitSpawner.SpawnDrone();
                break;

            case 4:
                unitSpawner.SpawnFireball();
                break;

            case 5:
                unitSpawner.SpawnHeal();
                break;
        }
    }

    // Викликається UnitSpawner після успішного розіграшу
    public void CardWasPlayed()
    {
        int playedCard = cardOrder[selectedHandIndex];

        for (int i = selectedHandIndex; i < 5; i++)
        {
            cardOrder[i] = cardOrder[i + 1];
        }

        cardOrder[5] = playedCard;

        selectedHandIndex = 0;

        UpdateCards();
    }

    private void Update()
    {
        UpdateCards();
    }

    private void UpdateCards()
    {
        if (cardNameTexts == null ||
            cardBackgrounds == null ||
            cardArtImages == null ||
            nextCardTexts == null ||
            unitSpawner == null)
        {
            return;
        }

        // Чотири картки в руці
        for (int i = 0; i < 4; i++)
        {
            int card = cardOrder[i];

            if (cardNameTexts[i] == null ||
                cardCostTexts[i] == null ||
                cardBackgrounds[i] == null ||
                cardArtImages[i] == null)
            {
                continue;
            }

            cardNameTexts[i].text = cardNames[card];

            cardCostTexts[i].text =
                "⚡ " + cardCosts[card];

            bool enoughEnergy =
                unitSpawner.GetCurrentEnergy() >= cardCosts[card];

            cardBackgrounds[i].color = enoughEnergy
                ? GetCardAccent(card)
                : new Color(0.35f, 0.35f, 0.35f);

            Sprite currentSprite = cardSprites[card];

            cardArtImages[i].sprite = currentSprite;
            cardArtImages[i].enabled = currentSprite != null;
            cardArtImages[i].color = Color.white;

            if (card == 3 && currentSprite == null)
            {
                Debug.LogError(
                    "DRONE IMAGE IS NULL! Перевір Drone Image в Inspector."
                );
            }
        }

        // Дві картки в черзі
        for (int i = 0; i < 2; i++)
        {
            int card = cardOrder[i + 4];

            if (nextCardTexts[i] == null ||
                nextCardBackgrounds[i] == null ||
                nextCardArtImages[i] == null)
            {
                continue;
            }

            nextCardTexts[i].text =
                cardNames[card] + "  ⚡ " + cardCosts[card];

            Sprite currentSprite = cardSprites[card];

            nextCardArtImages[i].sprite = currentSprite;
            nextCardArtImages[i].enabled = currentSprite != null;
            nextCardArtImages[i].color = Color.white;
        }
    }
}
