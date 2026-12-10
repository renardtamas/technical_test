using System;
using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>Goes on the Ticket_Set prefab root. Shows the set's progress and prize, and fills its row with tickets.</summary>
public class TicketSetView : MonoBehaviour
{
    [SerializeField] TMP_Text _numberText;
    [Tooltip("TMP_Front and TMP_Back: both get the same value.")]
    [SerializeField] TMP_Text[] _prizeTexts;
    [Tooltip("Scroll View/Viewport/Content of this set.")]
    [SerializeField] RectTransform _ticketContent;

    public void Setup(StickerSetData data, TicketView ticketPrefab, Action<StickerData> onTicketClicked)
    {
        _numberText.text = $"{data.Collected}/{data.Total}";

        string prize = data.Prize.ToString("N0", CultureInfo.InvariantCulture); // 15000 -> "15,000"
        foreach (TMP_Text text in _prizeTexts)
            text.text = prize;

        foreach (StickerData sticker in data.MissingStickers)
        {
            TicketView ticket = Instantiate(ticketPrefab, _ticketContent);
            ticket.Setup(sticker);
            ticket.Clicked = onTicketClicked;
        }
    }
}
