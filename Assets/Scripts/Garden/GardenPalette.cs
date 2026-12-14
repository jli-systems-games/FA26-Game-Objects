using UnityEngine;

public class GardenPalette : MonoBehaviour
{
    public Color mint = new Color32(0xB8, 0xE7, 0xD9, 255);
    public Color cobalt = new Color32(0x34, 0x45, 0xA4, 255);
    public Color lavender = new Color32(0xBD, 0x92, 0xCF, 255);
    public Color periwinkle = new Color32(0x78, 0x75, 0xB8, 255);
    public Color pink = new Color32(0xF3, 0x4B, 0x91, 255);
    public Color vermilion = new Color32(0xDF, 0x55, 0x45, 255);
    public Color acid = new Color32(0xE3, 0xE8, 0x5F, 255);
    public Color golden = new Color32(0xF0, 0xBD, 0x42, 255);
    public Color turquoise = new Color32(0x29, 0xC9, 0xAA, 255);
    public Color paper = new Color32(0xEC, 0xE2, 0xC8, 255);
    public Color plum = new Color32(0x49, 0x30, 0x4C, 255);

    public const int Mint = 0, Cobalt = 1, Lavender = 2, Periwinkle = 3, Pink = 4, Vermilion = 5, Acid = 6, Golden = 7, Turquoise = 8, Paper = 9, Plum = 10;
    public const int Bg = 0, Blobs = 1, Line = 2, Groove = 3, Grow = 4;

    static readonly int[][][] stages =
    {
        new[] { new[] { Mint }, new[] { Lavender, Periwinkle, Turquoise }, new[] { Cobalt }, new[] { Periwinkle }, new[] { Cobalt, Periwinkle, Lavender, Turquoise, Plum } },
        new[] { new[] { Lavender }, new[] { Pink, Periwinkle, Plum }, new[] { Plum }, new[] { Plum }, new[] { Pink, Plum, Cobalt, Vermilion, Mint } },
        new[] { new[] { Cobalt }, new[] { Plum, Pink, Acid }, new[] { Acid }, new[] { Plum }, new[] { Acid, Pink, Golden, Turquoise, Vermilion } }
    };

    public Color Get(int key)
    {
        switch (key)
        {
            case Mint: return mint;
            case Cobalt: return cobalt;
            case Lavender: return lavender;
            case Periwinkle: return periwinkle;
            case Pink: return pink;
            case Vermilion: return vermilion;
            case Acid: return acid;
            case Golden: return golden;
            case Turquoise: return turquoise;
            case Paper: return paper;
            default: return plum;
        }
    }

    public Color32 Stage(int role, int i, float p, float alpha = 1f)
    {
        float s = Mathf.Clamp01(p) * 2f;
        int k = s >= 1f ? 1 : 0;
        int[] a = stages[k][role], b = stages[k + 1][role];
        Color c = Color.Lerp(Get(a[i % a.Length]), Get(b[i % b.Length]), s - k);
        c.a = alpha;
        return c;
    }

    public static Color32 Mix(Color a, Color b, float t, float alpha = 1f)
    {
        Color c = Color.Lerp(a, b, t);
        c.a = alpha;
        return c;
    }
}
