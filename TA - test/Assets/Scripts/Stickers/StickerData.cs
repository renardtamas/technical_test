using System.Collections.Generic;

/// <summary>One sticker the player can pick.</summary>
public class StickerData
{
    public string Name;
    public int Crowns;
}

/// <summary>A set of stickers. Only the ones the player doesn't have yet are shown.</summary>
public class StickerSetData
{
    public List<StickerData> MissingStickers = new List<StickerData>();
    public int Collected;
    public int Total;
    public int Prize;
}
