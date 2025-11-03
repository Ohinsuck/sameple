using TMPro;
using UnityEngine;
using CardGameTutorial;

public class CardDisplay : MonoBehaviour
{
    public Card cardData;

    public TMP_Text nameText;
    public TMP_Text healthText;
    public TMP_Text damageText;

    public TMP_Text apText;
    public TMP_Text faithText;
    public TMP_Text effectText;
    public TMP_Text dragonGaugeText;

    void Start() => UpdateCardDisplay();

    public void UpdateCardDisplay()
    {
        if (!cardData) return;

        if (nameText) nameText.text = cardData.cardName;
        if (healthText) healthText.text = cardData.health.ToString();
        if (damageText) damageText.text = cardData.damage.ToString();

        if (apText) apText.text = cardData.AP.ToString();
        if (faithText) faithText.text = cardData.Faith.ToString();

        if (effectText)
        {
            var e = string.IsNullOrWhiteSpace(cardData.effect)
                ? EffectFallback(cardData.cardName)   // ★ 한글 이름으로 Fallback
                : cardData.effect;
            effectText.text = e;
        }

        if (dragonGaugeText)
            dragonGaugeText.text = $"{Mathf.RoundToInt(cardData.dragonGauge)}%";
    }

    string EffectFallback(string krName) => krName switch
    {
        "파도의 일격" => "단일 12 피해",
        "감포의 돌풍" => "서로 다른 대상 2기 각 7 피해",
        "두 갈래 화살" => "서로 다른 대상 2기 각 7 피해",
        "용문 일도" => "단일 12 피해",
        "제의 시작" => "Faith +2",
        "제의 준비" => "Faith +2",
        "제의 봉헌" => "Faith +2",
        "신속 정비" => "AP +2",
        "전열 정비" => "드로우 +2",
        "신속 배치" => "이번 턴 병사 배치(궁시수,보병,낭도) 1회",
        "서당 보병 소집" => "서당 보병 1기 배치",
        "궁시수 소집" => "궁시수 1기 배치",
        "낭도 지원" => "낭도 1기 배치",
        "기마서당 파견" => "기마서당 1기 배치",
        "화랑 장 파견" => "화랑 장 1기 배치",
        "공양 행렬 소집" => "공양 행렬 1기 배치",
        _ => ""
    };
}
