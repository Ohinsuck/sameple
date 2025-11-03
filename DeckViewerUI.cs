using UnityEngine;
using TMPro;

public class DeckViewerUI : MonoBehaviour
{
    public RectTransform contentRoot;   // VerticalLayoutGroup Æ÷ÇÔ
    public GameObject rowPrefab;        // Assets/Prefabs/RowLabel
    public TMP_Text titleText;

    public void Open(DeckBase deck)
    {
        if (!contentRoot || !rowPrefab) return;

        foreach (Transform c in contentRoot) Destroy(c.gameObject);
        if (titleText) titleText.text = deck ? deck.name : "Deck";

        if (deck != null)
        {
            foreach (var c in deck.allCards)
            {
                if (!c) continue;
                var row = Instantiate(rowPrefab, contentRoot);
                var tmp = row.GetComponentInChildren<TMP_Text>();
                if (tmp) tmp.text = c.cardName;
            }
        }

        gameObject.SetActive(true);
    }

    public void Close() => Destroy(gameObject);
}
