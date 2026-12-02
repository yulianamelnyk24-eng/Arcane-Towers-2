
using UnityEngine;
using System.Collections.Generic;

public class CardDeckManager : MonoBehaviour
{
    public enum CardType
    {
        Warrior,
        Archer,
        Golem,
        Drone,
        Fireball,
        Heal
    }

    [Header("Deck Settings")]
    public int cardsInHand = 4;

    private List<CardType> deck = new List<CardType>();
    private List<CardType> hand = new List<CardType>();

    private void Start()
    {
        InitializeDeck();
        Debug.Log("Card Deck Manager started!");
    }

    private void InitializeDeck()
    {
        deck.Clear();
        hand.Clear();

        // Усі шість карт колоди
        deck.Add(CardType.Warrior);
        deck.Add(CardType.Archer);
        deck.Add(CardType.Golem);
        deck.Add(CardType.Drone);
        deck.Add(CardType.Fireball);
        deck.Add(CardType.Heal);

        // Перемішуємо колоду
        ShuffleDeck();

        // Беремо 4 карти в руку
        for (int i = 0; i < cardsInHand; i++)
        {
            hand.Add(deck[0]);
            deck.RemoveAt(0);
        }

        PrintHand();
    }

    private void ShuffleDeck()
    {
        for (int i = 0; i < deck.Count; i++)
        {
            int randomIndex = Random.Range(i, deck.Count);

            CardType temp = deck[i];
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
    }

    public CardType GetCardInHand(int index)
    {
        if (index < 0 || index >= hand.Count)
        {
            Debug.LogWarning("Неправильний індекс карти!");
            return CardType.Warrior;
        }

        return hand[index];
    }

    public void UseCard(int index)
    {
        if (index < 0 || index >= hand.Count)
        {
            Debug.LogWarning("Неправильний індекс карти!");
            return;
        }

        // Використана карта переходить у кінець черги
        CardType usedCard = hand[index];

        hand.RemoveAt(index);
        deck.Add(usedCard);

        // Беремо наступну карту з колоди
        if (deck.Count > 0)
        {
            hand.Insert(index, deck[0]);
            deck.RemoveAt(0);
        }

        Debug.Log("Використано карту: " + usedCard);

        PrintHand();
    }

    public int GetHandCount()
    {
        return hand.Count;
    }

    private void PrintHand()
    {
        string handText = "Карти в руці: ";

        for (int i = 0; i < hand.Count; i++)
        {
            handText += hand[i] + " | ";
        }

        Debug.Log(handText);
    }
}
