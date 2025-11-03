using UnityEngine;
using TMPro;

public class PlayerResourceHud : MonoBehaviour
{
    public WaveTurnManager wave;
    public TMP_Text apText;
    public TMP_Text faithText;

    void Reset()
    {
        wave = FindFirstObjectByType<WaveTurnManager>();
    }

    void LateUpdate()
    {
        if (!wave) return;
        if (apText) apText.text = $"AP {wave.PlayerAP}";
        if (faithText) faithText.text = $"Faith {wave.PlayerFaith}";
    }
}
