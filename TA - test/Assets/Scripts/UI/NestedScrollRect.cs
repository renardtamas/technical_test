using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ScrollRect that can live inside another ScrollRect.
/// At the start of a drag it compares the horizontal and vertical movement:
/// if it matches this ScrollRect's axis it scrolls itself, otherwise the whole
/// drag is passed to the parent ScrollRect.
/// Mouse-wheel input on the other axis is passed to the parent too.
/// </summary>
public class NestedScrollRect : ScrollRect
{
    ScrollRect _parentScroll;
    bool _routeToParent;

    protected override void Awake()
    {
        base.Awake();
        FindParentScroll();
    }

    protected override void OnTransformParentChanged()
    {
        base.OnTransformParentChanged();
        FindParentScroll();
    }

    void FindParentScroll()
    {
        _parentScroll = null;
        if (transform.parent == null) return;
        _parentScroll = transform.parent.GetComponentInParent<ScrollRect>();
    }

    public override void OnInitializePotentialDrag(PointerEventData eventData)
    {
        // Both get it, so a drag on the parent can stop its inertia here too.
        if (_parentScroll != null) _parentScroll.OnInitializePotentialDrag(eventData);
        base.OnInitializePotentialDrag(eventData);
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        // Total movement since the press, not just this frame's delta:
        // much more reliable for picking the direction.
        Vector2 move = eventData.position - eventData.pressPosition;
        bool isHorizontalDrag = Mathf.Abs(move.x) > Mathf.Abs(move.y);

        _routeToParent = _parentScroll != null &&
                         ((isHorizontalDrag && !horizontal) || (!isHorizontalDrag && !vertical));

        if (_routeToParent)
            _parentScroll.OnBeginDrag(eventData);
        else
            base.OnBeginDrag(eventData);
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if (_routeToParent)
            _parentScroll.OnDrag(eventData);
        else
            base.OnDrag(eventData);
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        if (_routeToParent)
            _parentScroll.OnEndDrag(eventData);
        else
            base.OnEndDrag(eventData);

        _routeToParent = false;
    }

    public override void OnScroll(PointerEventData data)
    {
        // A horizontal-only ScrollRect would turn the vertical wheel into horizontal scroll;
        // send it to the parent instead.
        bool isVerticalWheel = Mathf.Abs(data.scrollDelta.y) > Mathf.Abs(data.scrollDelta.x);

        if (_parentScroll != null && ((isVerticalWheel && !vertical) || (!isVerticalWheel && !horizontal)))
            _parentScroll.OnScroll(data);
        else
            base.OnScroll(data);
    }
}
