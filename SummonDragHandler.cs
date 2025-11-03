using UnityEngine;
using UnityEngine.EventSystems;
using CardGameTutorial;   // ★ Card SO 네임스페이스

public class SummonDragHandler : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Refs")]
    public BoardManager board;
    public HandManager hand;
    public WaveTurnManager wave;

    [Header("Data")]
    public Card card;                 // 카드 SO (PlayerPrefab의 CardDisplay가 채움)

    RectTransform rt;
    Canvas canvas;
    Vector3 startPos;
    Transform startParent;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        if (!hand) hand = FindFirstObjectByType<HandManager>();
        if (!board) board = FindFirstObjectByType<BoardManager>();
        if (!wave) wave = FindFirstObjectByType<WaveTurnManager>();
    }

    public void OnBeginDrag(PointerEventData e)
    {
        startPos = rt.position;
        startParent = rt.parent;
        rt.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData e)
    {
        if (!canvas) return;
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvas.transform as RectTransform, e.position, e.pressEventCamera, out var w);
        rt.position = w;
    }

    public void OnEndDrag(PointerEventData e)
    {
        // 드롭 실패 → 제자리
        rt.position = startPos;
        rt.SetParent(startParent, true);
    }

    // TileDropTarget에서 호출
    public void TryDropOn(int lane, int col)
    {
        if (card == null || board == null || wave == null) return;

        // ★ 비용 체크: 필드(프로퍼티)로 접근, 괄호 X
        if (wave.playerAP < card.AP) return;
        if (wave.playerFaith < card.Faith) return;

        // ★ 칸 수용 가능?
        if (!board.CanEnter(false, lane, col)) return;

        // 자원 지불
        wave.AddAP(-card.AP);
        wave.AddFaith(-card.Faith);

        // 소환 (정확한 위치)
        wave.SpawnUnitAt(card, enemy: false, lane: lane, col: col);

        // 손패에서 제거(+묘지)
        if (hand) hand.RemoveFromHand(gameObject, toGrave: true);
    }

}
