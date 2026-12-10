using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Goes on the Popup prefab root. Generates random sticker sets and fills the vertical scroll with them.</summary>
public class StickerPopup : MonoBehaviour
{
    const int MinSets = 3;
    const int MaxSets = 4;
    const int StickersPerSet = 6;
    const int MaxCrowns = 5;
    const int PrizeStep = 5000;
    const int MaxPrizeSteps = 10; // prizes from 5,000 to 50,000

    [SerializeField] TicketSetView _ticketSetPrefab;
    [SerializeField] TicketView _ticketPrefab;
    [Tooltip("Scroll View/Viewport/Content of the Popup.")]
    [SerializeField] RectTransform _setContent;
    [SerializeField] ScrollRect _scrollRect;
    [Tooltip("Popup_Confirmation from the scene: opens when a ticket is tapped.")]
    [SerializeField] PopupConfirmation _confirmation;

    void Start()
    {
        foreach (StickerSetData set in GenerateSets())
            Instantiate(_ticketSetPrefab, _setContent).Setup(set, _ticketPrefab, _confirmation.Open);

        LayoutRebuilder.ForceRebuildLayoutImmediate(_setContent);
        _scrollRect.verticalNormalizedPosition = 1f; // start at the top
    }

    static List<StickerSetData> GenerateSets()
    {
        int setCount = Random.Range(MinSets, MaxSets + 1);

        // Shuffled once and used in order, so no name and no prize appears twice.
        Queue<string> names = new Queue<string>(StickerNamePool.Names.OrderBy(_ => Random.value));
        Queue<int> prizes = new Queue<int>(Enumerable.Range(1, MaxPrizeSteps).OrderBy(_ => Random.value).Select(step => step * PrizeStep));

        List<StickerSetData> sets = new List<StickerSetData>();
        for (int s = 0; s < setCount; s++)
        {
            // At least one sticker is missing, otherwise the set is complete and there's nothing to pick.
            int missing = Random.Range(1, StickersPerSet + 1);

            StickerSetData set = new StickerSetData
            {
                Total = StickersPerSet,
                Collected = StickersPerSet - missing,
                Prize = prizes.Dequeue(),
            };

            for (int i = 0; i < missing; i++)
                set.MissingStickers.Add(new StickerData { Name = names.Dequeue(), Crowns = Random.Range(1, MaxCrowns + 1) });

            sets.Add(set);
        }
        return sets;
    }
}
