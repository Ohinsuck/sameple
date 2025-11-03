using UnityEngine;
using TMPro;

public class WaveBannerUI : MonoBehaviour
{
    public TMP_Text bannerText;

    public void Show(string msg, float seconds = 1.2f)
    {
        StopAllCoroutines();
        StartCoroutine(CoShow(msg, seconds));
    }

    System.Collections.IEnumerator CoShow(string msg, float seconds)
    {
        if (!bannerText) yield break;
        bannerText.text = msg;
        bannerText.gameObject.SetActive(true);
        yield return new WaitForSeconds(seconds);
        bannerText.gameObject.SetActive(false);
    }
}
