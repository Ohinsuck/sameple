using System.Collections;
using System.Linq;
using UnityEngine;
using CardGameTutorial;

public class WaveTurnManager : MonoBehaviour
{
    [Header("Refs")]
    public BoardManager board;
    public EnemyDeckManager enemyDeck;
    public AllyDeckManager allyDeck;
    public DeckManager playerDeck;
    public HandManager handManager;
    public WaveTable waveTable;
    public BaseHealth baseHealth;

    [Header("Spawn Columns")]
    // 적: 0에서 출발 → 6으로 전진 / 아군: 6에서 출발 → 0으로 전진
    public int enemySpawnCol = 0;
    public int allySpawnCol = 6;

    [Header("Player Resources")]
    public int PlayerAP = 0;
    public int PlayerFaith = 0;
    [Range(0, 100)] public float dragonGauge = 0;

    [Header("Round Settings")]
    public int startDraw = 3;
    public int waveFaithGain = 2;
    public int waveAPGain = 2;

    void Start()
    {
        if (!board || !enemyDeck || !allyDeck || !playerDeck || !handManager || !waveTable)
        {
            Debug.LogError("WaveTurnManager: 참조가 비었습니다.");
            enabled = false;
            return;
        }
        StartCoroutine(MainLoop());
    }

    IEnumerator MainLoop()
    {
        if (waveTable.waves == null || waveTable.waves.Length == 0)
        {
            Debug.LogWarning("WaveTurnManager: WaveTable 비어있음.");
            yield break;
        }

        for (int w = 0; w < waveTable.waves.Length; w++)
        {
            // 0) 웨이브 시작 리소스 & 드로우
            PlayerFaith += waveFaithGain;
            PlayerAP += waveAPGain;
            for (int i = 0; i < startDraw; i++) playerDeck.DrawCard(handManager);

            // 1) 적 스폰
            SpawnEnemies(waveTable.waves[w]);

            // 2) 이동
            AdvanceAll(enemies: true);   // 적 → 오른쪽(+1)
            AdvanceAll(enemies: false);  // 아군 → 왼쪽(-1)

            // 3) 전투
            ResolveCombat();

            yield return null;
        }
    }

    void SpawnEnemies(WaveTable.Wave wave)
    {
        if (wave == null || wave.enemies == null) return;
        foreach (var e in wave.enemies)
        {
            if (!e.card || e.count <= 0) continue;
            for (int i = 0; i < e.count; i++)
                SpawnUnitAt(e.card, enemy: true, lane: 0, col: enemySpawnCol);
        }
    }

    public void SpawnUnitAt(Card c, bool enemy, int lane, int col)
    {
        if (!c || !board) return;
        if (!board.CanEnter(enemy, lane, col)) return;

        var go = new GameObject($"{(enemy ? "E" : "A")}_{c.cardName}");
        var u = go.AddComponent<UnitActor>();
        u.InitFromCard(c, enemy, board);
        board.Place(u, lane, col);
    }

    void AdvanceAll(bool enemies)
    {
        var grid = enemies ? board.enemies : board.allies;
        int lane = 0;
        int dir = enemies ? +1 : -1; // 적 +1(→), 아군 -1(←)

        int start = enemies ? board.columns - 1 : 0;
        int end = enemies ? -1 : board.columns;
        int step = enemies ? -1 : +1;

        for (int c = start; c != end; c += step)
        {
            var snapshot = grid[lane, c].ToArray();
            foreach (var u in snapshot)
            {
                if (u.ShouldHold()) continue;
                int target = Mathf.Clamp(u.col + dir * u.speed, 0, board.columns - 1);
                if (board.CanEnter(u.isEnemy, lane, target))
                    board.Move(u, target);
            }
        }
    }

    void ResolveCombat()
    {
        int lane = 0;
        for (int c = 0; c < board.columns; c++)
        {
            var A = board.allies[lane, c];
            var E = board.enemies[lane, c];
            if (A.Count == 0 || E.Count == 0) continue;

            int aDmg = A.Sum(x => x.atk);
            int eDmg = E.Sum(x => x.atk);

            Deal(A, eDmg);
            Deal(E, aDmg);

            // 감은사(오른쪽 끝)에서 적이 남아 있으면 체력 감소
            if (c == board.columns - 1 && E.Count > 0 && baseHealth)
                baseHealth.Damage(1);
        }
    }

    void Deal(System.Collections.Generic.List<UnitActor> list, int dmg)
    {
        while (dmg > 0 && list.Count > 0)
        {
            var t = list[0];
            int taken = Mathf.Min(dmg, t.hp);
            t.hp -= taken; dmg -= taken;
            if (t.hp <= 0)
            {
                list.RemoveAt(0);
                Destroy(t.gameObject);
            }
        }
    }

    public void AddDragonGauge(float d) => dragonGauge = Mathf.Clamp(dragonGauge + d, 0, 100);
    public void AddAP(int v) => PlayerAP = Mathf.Max(0, PlayerAP + v);
    public void AddFaith(int v) => PlayerFaith = Mathf.Max(0, PlayerFaith + v);

    // --- (필요 시) 소문자 호환용 프로퍼티. 전부 대문자로 바꿨다면 지워도 됨 ---
    public int playerAP { get => PlayerAP; set => PlayerAP = value; }
    public int playerFaith { get => PlayerFaith; set => PlayerFaith = value; }
}
