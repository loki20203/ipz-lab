using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DrawingArea : MonoBehaviour, IPointerDownHandler,
    IDragHandler, IPointerUpHandler
{
    public PlayerController controller;
    private RectTransform area;
    private RectTransform stroke;
    private Vector2 last;
    private bool hasSegments;

    private void Awake() => area = (RectTransform)transform;

    private Vector2 Point(PointerEventData e)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            area, e.position, e.pressEventCamera, out Vector2 point);
        Rect r = area.rect;
        return new Vector2(Mathf.Clamp(point.x, r.xMin, r.xMax),
            Mathf.Clamp(point.y, r.yMin, r.yMax));
    }
    public void OnPointerDown(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left ||
            stroke != null) return;
        stroke = new GameObject("Stroke", typeof(RectTransform))
            .GetComponent<RectTransform>();
        stroke.SetParent(area, false);
        stroke.anchorMin = stroke.anchorMax = area.pivot;
        stroke.anchoredPosition = Vector2.zero;
        last = Point(e);
        hasSegments = false;
    }

    public void OnDrag(PointerEventData e)
    {
        if (stroke == null) return;
        Vector2 next = Point(e);
        Vector2 delta = next - last;
        if (delta.sqrMagnitude < 1f) return;
        GameObject line = new GameObject("Segment", typeof(Image));
        RectTransform rt = line.GetComponent<RectTransform>();
        rt.SetParent(stroke, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = (last + next) / 2f;
        rt.sizeDelta = new Vector2(delta.magnitude, 5f);
        rt.localRotation = Quaternion.Euler(0, 0,
            Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
        Image image = line.GetComponent<Image>();
        image.color = new Color(0.22f, 0.47f, 0.68f);
        image.raycastTarget = false;
        hasSegments = true;
        last = next;
    }
    public void OnPointerUp(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left ||
            stroke == null) return;
        if (hasSegments)
            controller.Invoker.ExecuteCommand(
                new DrawStrokeCommand(stroke.gameObject));
        else Destroy(stroke.gameObject);
        stroke = null;
    }
}
