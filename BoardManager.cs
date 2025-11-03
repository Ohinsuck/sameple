using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public int lanes = 1;                   // 1×7
    public int columns = 7;
    public Vector2 cellSize = new(140, 0);  // 셀 가로 간격(px)
    public Vector2 stackOffset = new(0, -12); // 겹칠 때 아래로 -12씩
    public RectTransform boardRoot;         // Canvas 하위에 빈 오브젝트

    public List<UnitActor>[,] allies;       // [lane, col]
    public List<UnitActor>[,] enemies;      // [lane, col]
    private Transform[,,] roots;            // [2(0:ally,1:enemy), lane, col]

    void Awake()
    {
        allies = new List<UnitActor>[lanes, columns];
        enemies = new List<UnitActor>[lanes, columns];
        roots = new Transform[2, lanes, columns];

        for (int l = 0; l < lanes; l++)
            for (int c = 0; c < columns; c++)
            {
                allies[l, c] = new List<UnitActor>(5);
                enemies[l, c] = new List<UnitActor>(5);
                roots[0, l, c] = CreateCellRoot(false, l, c);
                roots[1, l, c] = CreateCellRoot(true, l, c);
            }
    }

    public bool CanEnter(bool enemy, int lane, int col)
    {
        if (lane < 0 || lane >= lanes || col < 0 || col >= columns) return false;
        var cell = enemy ? enemies[lane, col] : allies[lane, col];
        return cell.Count < 5; // 칸당 5장(진영별)
    }

    public void Place(UnitActor u, int lane, int col)
    {
        u.lane = lane; u.col = col;
        var list = (u.isEnemy ? enemies[lane, col] : allies[lane, col]);
        list.Add(u);

        var root = GetRoot(u.isEnemy, lane, col);
        u.transform.SetParent(root, false);
        u.transform.localPosition = Vector3.zero;
        UpdateStackVisuals(u.isEnemy, lane, col);
    }

    public void Move(UnitActor u, int targetCol)
    {
        var grid = (u.isEnemy ? enemies : allies);
        var from = grid[u.lane, u.col];
        var to = grid[u.lane, targetCol];
        from.Remove(u);
        to.Add(u);
        u.col = targetCol;

        var root = GetRoot(u.isEnemy, u.lane, u.col);
        u.transform.SetParent(root, false);
        UpdateStackVisuals(u.isEnemy, u.lane, u.col);
    }

    Transform CreateCellRoot(bool enemy, int lane, int col)
    {
        var go = new GameObject($"{(enemy ? "Enemy" : "Ally")}_L{lane}_C{col}", typeof(RectTransform));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(boardRoot, false);
        rt.anchoredPosition = new Vector2(col * cellSize.x, -lane * cellSize.y);
        return rt;
    }

    Transform GetRoot(bool enemy, int lane, int col) => roots[enemy ? 1 : 0, lane, col];

    void UpdateStackVisuals(bool enemy, int lane, int col)
    {
        var list = enemy ? enemies[lane, col] : allies[lane, col];
        for (int i = 0; i < list.Count; i++)
        {
            var u = list[i];
            u.transform.localPosition = new Vector3(stackOffset.x * i, stackOffset.y * i, 0f);
            u.transform.SetSiblingIndex(i); // 카드가 살짝 계단식으로 겹쳐 보임
        }
    }
}
