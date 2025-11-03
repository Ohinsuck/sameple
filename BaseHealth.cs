using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    [Header("감은사 체력")]
    public int maxHP = 15;
    public int currentHP = 15;

    void Awake()
    {
        if (currentHP > maxHP || currentHP <= 0) currentHP = maxHP;
    }

    /// <summary>피해 적용</summary>
    public void Damage(int amount)
    {
        if (amount <= 0) return;
        currentHP = Mathf.Clamp(currentHP - amount, 0, maxHP);
        // TODO: 패배 처리(0 이하 시) 등 필요하면 여기서 호출
        // e.g., if (currentHP <= 0) GameOver();
    }

    /// <summary>회복</summary>
    public void Heal(int amount)
    {
        if (amount <= 0) return;
        currentHP = Mathf.Clamp(currentHP + amount, 0, maxHP);
    }

    /// <summary>절대값 세팅(디버그/스킵용)</summary>
    public void SetHP(int value)
    {
        currentHP = Mathf.Clamp(value, 0, maxHP);
    }
}
