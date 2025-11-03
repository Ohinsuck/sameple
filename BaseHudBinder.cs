using UnityEngine;
using TMPro;

public class BaseHudBinder : MonoBehaviour
{
    public BoardManager board;
    public int redTileIndex = 6;

    public RectTransform baseHUD;  // “용현 N% / 감은사 X/Y” 묶음
    public TMP_Text gaugeText;
    public TMP_Text hpText;

    public BaseHealth baseHealth;
    public WaveTurnManager wave;

    void LateUpdate()
    {
        if (!board || !board.boardRoot || !baseHUD) return;
        var tile = board.boardRoot.Find($"Tile_{redTileIndex}") as RectTransform;
        if (!tile) return;

        // 타일 위에 띄우기
        baseHUD.anchoredPosition = tile.anchoredPosition + new Vector2(0, 120);

        if (gaugeText && wave)
            gaugeText.text = $"용현 {Mathf.RoundToInt(wave.dragonGauge)}%";

        if (hpText && baseHealth)
            hpText.text = $"감은사 {baseHealth.currentHP}/{baseHealth.maxHP}";
    }
}
