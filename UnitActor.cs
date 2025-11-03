using UnityEngine;
using CardGameTutorial;

public class UnitActor : MonoBehaviour
{
    public bool isEnemy;
    public int lane, col;
    public int hp, atk, range = 1, speed = 1;

    BoardManager board;

    public void InitFromCard(Card c, bool enemy, BoardManager b)
    {
        isEnemy = enemy; board = b;
        hp = c.health; atk = c.damage;
        range = 1; speed = 1;
    }

    public bool ShouldHold()
    {
        var opp = isEnemy ? board.allies : board.enemies;
        if (opp[lane, col].Count > 0) return true;

        int dir = isEnemy ? +1 : -1; // (당신 설정에 맞게) 적은 0→6, 아군은 6→0
        for (int d = 1; d <= range; d++)
        {
            int nc = col + dir * d;
            if (nc < 0 || nc >= board.columns) break;
            if (opp[lane, nc].Count > 0) return true;
        }
        return false;
    }
}
