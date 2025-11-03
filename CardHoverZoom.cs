using UnityEngine;
using UnityEngine.EventSystems;

public class CardHoverZoom : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] float scale = 1.4f;
    [SerializeField] float speed = 12f;
    Vector3 _origScale;
    bool _hover;

    void Awake() => _origScale = transform.localScale;

    void Update()
    {
        var target = _hover ? _origScale * scale : _origScale;
        transform.localScale = Vector3.Lerp(transform.localScale, target, Time.unscaledDeltaTime * speed);
    }

    public void OnPointerEnter(PointerEventData e) => _hover = true;
    public void OnPointerExit(PointerEventData e) => _hover = false;
}
