using System.Collections.Generic;
using UnityEngine;
using CardGameTutorial;

public class DeckManager : DeckBase
{
    public List<Card> discard = new();
    private int currentIndex = 0;

    void Start() { resourcesPath = "Cards/Player"; LoadAll(); Shuffle(allCards); }

    public void DrawCard(HandManager hand)
    {
        if (!hand)
        {
            Debug.LogError("[DeckManager] HandManager가 없습니다.");
            return;
        }

        if (allCards.Count == 0) RefillFromDiscard();
        if (allCards.Count == 0) return;

        currentIndex = Mathf.Clamp(currentIndex, 0, Mathf.Max(0, allCards.Count - 1));
        var next = allCards[currentIndex];
        if (!next)
        {
            allCards.RemoveAt(currentIndex);
            return;
        }

        hand.AddCardToHand(next);
        allCards.RemoveAt(currentIndex);
        if (currentIndex >= allCards.Count) currentIndex = 0;
    }

    public void Discard(Card c) { if (c) discard.Add(c); }

    public void ShuffleFromGrave() { RefillFromDiscard(); }

    void RefillFromDiscard()
    {
        if (discard.Count == 0) return;
        allCards.AddRange(discard);
        discard.Clear();
        Shuffle(allCards);
        currentIndex = 0;
    }

    void Shuffle(List<Card> list)
    {
        for (int i = list.Count - 1; i > 0; --i)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    protected override void LoadAll()
    {
        resourcesPath = "Cards/Player";
        base.LoadAll();
        discard.Clear();
        currentIndex = 0;
    }
}
