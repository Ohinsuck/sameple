using System.Collections.Generic;
using UnityEngine;
using CardGameTutorial;

public class HandManager : MonoBehaviour
{
    [Header("Refs")]
    public DeckManager deckManager;        // 플레이어 덱(묘지 기록용)
    public GameObject cardPrefab;          // PlayerPrefab (RectTransform 포함)
    public Transform handTransform;        // HandPosition (Canvas 하위)

    [Header("Layout")]
    public float fanSpread = 7.5f;
    public float cardSpacing = -100f;
    public float verticalSpacing = 60f;

    readonly List<GameObject> cardsInHand = new();

    void Awake()
    {
        if (!handTransform) handTransform = transform;
    }

    public void AddCardToHand(Card cardData)
    {
        if (!cardData) return;
        if (!cardPrefab || cardPrefab.GetComponent<RectTransform>() == null)
        {
            Debug.LogError("[HandManager] cardPrefab 루트가 RectTransform이 아닙니다. PlayerPrefab를 지정하세요.");
            return;
        }

        var go = Instantiate(cardPrefab, handTransform);
        go.name = $"{cardData.cardName}_InHand";

        // CardDisplay에 데이터 주입(메서드 여부와 무관하게 안전 처리)
        var disp = go.GetComponent<CardDisplay>();
        if (disp != null)
        {
            // 가장 안전한 방식: public 필드라면 직접 대입
            try { disp.cardData = cardData; } catch { /* 무시 */ }

            // Refresh/Bind/Apply 등 이름이 다를 수 있으므로 존재할 때만 호출
            var m = disp.GetType().GetMethod("Refresh");
            if (m != null) m.Invoke(disp, null);
        }

        // 드래그 핸들러가 있으면 보드/웨이브/핸드 참조 연결
        var drag = go.GetComponent<SummonDragHandler>();
        if (drag)
        {
            if (!drag.board) drag.board = FindFirstObjectByType<BoardManager>();
            if (!drag.wave) drag.wave = FindFirstObjectByType<WaveTurnManager>();
            if (!drag.hand) drag.hand = this;
        }

        cardsInHand.Add(go);
        UpdateHandVisuals();
    }

    // 호환용(기존 호출 지점에서 인자 없이 불렀던 케이스)
    public void RemoveFromHand(GameObject go) => RemoveFromHand(go, true);

    // 새 표준: toGrave = true면 묘지로 기록
    public void RemoveFromHand(GameObject go, bool toGrave)
    {
        if (!go) return;
        int idx = cardsInHand.IndexOf(go);
        if (idx >= 0) cardsInHand.RemoveAt(idx);

        // 묘지 기록
        if (toGrave && deckManager)
        {
            var disp = go.GetComponent<CardDisplay>();
            if (disp && disp.cardData) deckManager.Discard(disp.cardData);
        }

        Destroy(go);
        UpdateHandVisuals();
    }

    void LateUpdate() => UpdateHandVisuals();

    public void UpdateHandVisuals()
    {
        int n = cardsInHand.Count;
        if (n == 0) return;

        float startX = -(n - 1) * 0.5f * Mathf.Abs(cardSpacing);
        for (int i = 0; i < n; i++)
        {
            var rt = cardsInHand[i].GetComponent<RectTransform>();
            if (!rt) continue;

            float x = startX + i * cardSpacing;
            float y = Mathf.Abs(i - (n - 1) * 0.5f) * -verticalSpacing * 0.03f;

            rt.anchoredPosition = Vector2.Lerp(rt.anchoredPosition, new Vector2(x, y), 0.25f);
            float angle = -(i - (n - 1) * 0.5f) * fanSpread;
            rt.localRotation = Quaternion.Lerp(rt.localRotation, Quaternion.Euler(0, 0, angle), 0.25f);
        }
    }
}
