using UnityEngine;
using UnityEngine.UI;

public class DeckPileUI_View : MonoBehaviour
{
    public DeckBase deck;               // Ally/Enemy 공통
    public DeckViewerUI viewerPrefab;   // Assets/Prefabs/DeckViewerUI

    void Awake()
    {
        var btn = GetComponent<Button>();
        if (btn) btn.onClick.AddListener(OpenViewer);
    }

    void OpenViewer()
    {
        if (!deck || !viewerPrefab) return;

        // 중복 생성 방지
        var existing = FindAnyObjectByType<DeckViewerUI>();
        if (existing) Destroy(existing.gameObject);

        // Canvas 최상단에 붙이기
        var canvas = GetComponentInParent<Canvas>();
        var inst = Instantiate(viewerPrefab, canvas ? canvas.transform : null, false);
        inst.Open(deck);
    }
}
