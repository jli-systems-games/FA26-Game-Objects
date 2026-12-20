using UnityEngine;

// All HEX colors of the chapter. Change a color here and it changes everywhere.
public static class ComfortsPalette
{
    // Comfort A
    public static readonly Color ABackground = Hex("193B45");
    public static readonly Color APrimary = Hex("3445A4");
    public static readonly Color ASecondary = Hex("BD92CF");
    public static readonly Color ALine = Hex("B8E7D9");
    public static readonly Color AHighlight = Hex("ECE2C8");
    public static readonly Color AAccent = Hex("29C9AA");

    // Comfort B
    public static readonly Color BBackground = Hex("392630");
    public static readonly Color BPrimary = Hex("DF5545");
    public static readonly Color BSecondary = Hex("F0BD42");
    public static readonly Color BLine = Hex("F4DB9D");
    public static readonly Color BAccent = Hex("D95778");
    public static readonly Color BContrast = Hex("3445A4");

    // In between, text and UI
    public static readonly Color Ink = Hex("24252C");
    public static readonly Color Paper = Hex("ECE2C8");
    public static readonly Color Acid = Hex("E3E85F");
    public static readonly Color Overlap = Hex("844481");
    public static readonly Color Night = Hex("0B0C12");

    public static Color Hex(string hex)
    {
        Color c;
        ColorUtility.TryParseHtmlString("#" + hex, out c);
        return c;
    }

    public static Color Mix(Color a, Color b, float t)
    {
        return Color.Lerp(a, b, Mathf.Clamp01(t));
    }

    // Alpha from 0 to 255, like the values written in the notes.
    public static Color WithAlpha(Color c, float alpha255)
    {
        c.a = alpha255 / 255f;
        return c;
    }
}
