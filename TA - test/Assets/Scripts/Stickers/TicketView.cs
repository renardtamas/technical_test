using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Goes on the Ticket prefab root. Shows one sticker: its name and its crowns. Reports taps.</summary>
public class TicketView : MonoBehaviour, IPointerClickHandler
{
    /// <summary>Called when the ticket is tapped (not when the scroll is dragged).</summary>
    public Action<TicketView> Clicked;

    [SerializeField] TMP_Text _nameText;
    [Tooltip("SP_Crown_1, SP_Crown_2... in order.")]
    [SerializeField] GameObject[] _crowns;
    [Tooltip("SP_Ticket: its size and position are used when the ticket flies into Popup_Confirmation.")]
    [SerializeField] RectTransform _body;

    public StickerData Data { get; private set; }
    public RectTransform Body => _body != null ? _body : (RectTransform)transform;

    public void Setup(StickerData data)
    {
        Data = data;

        // "ZEN BUDDHIST" -> "ZEN\nBUDDHIST": one word per line, like the reference.
        _nameText.text = data.Name.Replace(' ', '\n');

        for (int i = 0; i < _crowns.Length; i++)
            _crowns[i].SetActive(i < data.Crowns);
    }

    // The EventSystem doesn't send a click after a drag, so scrolling never opens the popup.
    public void OnPointerClick(PointerEventData eventData)
    {
        if (Clicked != null)
            Clicked(this);
        else if (transform.parent != null)
            // Nobody listens (e.g. the ticket shown in Popup_Confirmation): pass the tap to the parents.
            ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, eventData, ExecuteEvents.pointerClickHandler);
    }
}
