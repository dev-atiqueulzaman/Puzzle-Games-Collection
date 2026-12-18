using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// The sprites and fonts the store uses, taken from the hub's Settings popup and Arrow shop so the
/// store matches the rest of the app. Lives in Resources so code-built UI can load it.
/// </summary>
public class StoreSkin : ScriptableObject
{
    public Sprite panel;
    public Sprite card;
    public Sprite button;
    public Sprite close;
    public Sprite coin;
    public Sprite crown;
    public TMP_FontAsset titleFont;
    public TMP_FontAsset buttonFont;
    public TMP_FontAsset bodyFont;

    // Hub palette, sampled from the Settings popup
    public static readonly Color Blue = new Color32(0x4F, 0x6F, 0xE8, 255);
    public static readonly Color Orange = new Color32(0xFF, 0x92, 0x50, 255);
    public static readonly Color Green = new Color32(0x5B, 0xD1, 0x6A, 255);
    public static readonly Color Grey = new Color32(0x93, 0x9F, 0xAB, 255);
    public static readonly Color Lavender = new Color32(0xE4, 0xE0, 0xFB, 255);
    public static readonly Color Peach = new Color32(0xFF, 0xE9, 0xD6, 255);

    private static StoreSkin instance;
    private static readonly Dictionary<string, Sprite> sliced = new Dictionary<string, Sprite>();

    public static StoreSkin Get()
    {
        if (instance == null) instance = Resources.Load<StoreSkin>("StoreSkin");
        return instance;
    }

    /// <summary>
    /// The same artwork with 9-slice borders so it can stretch to any size without bending its corners.
    /// Pair it with Image.pixelsPerUnitMultiplier to make the corners smaller or larger.
    /// </summary>
    public static Sprite Sliced(Sprite source, float border)
    {
        if (source == null) return null;
        string key = source.GetInstanceID() + ":" + border;
        if (sliced.TryGetValue(key, out var cached) && cached != null) return cached;

        var made = Sprite.Create(source.texture, source.textureRect, new Vector2(0.5f, 0.5f),
            source.pixelsPerUnit, 0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
        sliced[key] = made;
        return made;
    }
}
