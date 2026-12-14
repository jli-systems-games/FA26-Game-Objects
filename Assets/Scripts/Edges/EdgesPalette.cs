using UnityEngine;

public static class EdgesPalette
{
    public const int Background = 0, Body = 1, Blade = 2;

    static readonly Color32[,] colors = new Color32[,]
    {
        { new Color32(0xED, 0xC4, 0x3D, 255), new Color32(0x34, 0x45, 0xA4, 255), new Color32(0xA6, 0x2C, 0x4B, 255) },
        { new Color32(0xD9, 0x57, 0x78, 255), new Color32(0x71, 0x35, 0xA2, 255), new Color32(0xF4, 0xD3, 0x44, 255) },
        { new Color32(0xE3, 0xE8, 0x5F, 255), new Color32(0x84, 0x44, 0x81, 255), new Color32(0x30, 0x26, 0x34, 255) }
    };

    public static Color32 Get(int channel, float t)
    {
        t = Mathf.Clamp(t, 0f, 2f);
        int k = t >= 1f ? 1 : 0;
        return Color32.Lerp(colors[k, channel], colors[k + 1, channel], t - k);
    }
}
