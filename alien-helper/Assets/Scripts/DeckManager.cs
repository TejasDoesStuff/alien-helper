using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DeckManager : MonoBehaviour
{
    public List<Card> deck = new List<Card>();
    public List<Card> hand = new List<Card>();
    public List<Card> discardPile = new List<Card>();
    public int handSize = 5;
    public int currentIndex = 0;
    public int deckSize = 20;

    public CardManager cardManager;

    public TMP_Text deckText;
    public TMP_Text discardText;

    void Start()
    {
        createDeck();
    }

    public void drawHand()
    {
        discardPile.AddRange(hand);
        hand.Clear();

        while (hand.Count < handSize)
        {
            if (deck.Count == 0)
            {
                reshuffle();
            }

            hand.Add(deck[0]);
            deck.RemoveAt(0);

            refreshUI();
        }
    }

    public Card getCard()
    {
        return currentIndex < hand.Count ? hand[currentIndex] : null;
    }

    public void removeUsedCards()
    {
        if (hand.Count > 0 && hand.TrueForAll(c => c.isUsed()))
            drawHand();
        else
            refreshUI();
    }

    void reshuffle()
    {
        foreach (Card c in discardPile) c.ResetUses();
        deck.AddRange(discardPile);
        discardPile.Clear();

        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (deck[i], deck[j]) = (deck[j], deck[i]);
        }
    }

    void refreshUI()
    {
        cardManager.UpdateHandUI();
        deckText.text = deck.Count.ToString();
        discardText.text = discardPile.Count.ToString();
    }

    public void printHand()
    {
        Debug.Log("=== Current Hand ===");
        for (int i = 0; i < hand.Count; i++)
        {
            Debug.Log($"Slot {i + 1}: {hand[i].cardType} - Uses Left: {hand[i].uses}");
        }
    }

    public void createDeck()
    {
        for (int i = 0; i < deckSize; i++)
        {
            int rand = UnityEngine.Random.Range(0, System.Enum.GetValues(typeof(CardType)).Length);
            CardType type = (CardType)rand;
            deck.Add(new Card(type));
        }

        drawHand();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            printHand();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            drawHand();
        }

        if (Input.GetKeyDown(KeyCode.Alpha1)) { currentIndex = 0; cardManager.UpdateHandUI(); }
        if (Input.GetKeyDown(KeyCode.Alpha2)) { currentIndex = 1; cardManager.UpdateHandUI(); }
        if (Input.GetKeyDown(KeyCode.Alpha3)) { currentIndex = 2; cardManager.UpdateHandUI(); }
        if (Input.GetKeyDown(KeyCode.Alpha4)) { currentIndex = 3; cardManager.UpdateHandUI(); }
        if (Input.GetKeyDown(KeyCode.Alpha5)) { currentIndex = 4; cardManager.UpdateHandUI(); }

        if (hand.Count == 0)
        {
            drawHand();
        }

        if(deck.Count == 0 && hand.Count == 0)
        {
            createDeck();
        }
    }
}