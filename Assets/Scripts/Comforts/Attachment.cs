using UnityEngine;

public class Attachment : MonoBehaviour
{
    public float max = 1.1f;
    public float growSpeed = 0.14f;
    public float fadeSpeed = 0.16f;
    public float a;
    public float b;

    public void Tick(int side, bool home, bool leaving, float dt)
    {
        if (home && !leaving)
        {
            if (side < 0) a += (max - a) * growSpeed * dt;
            if (side > 0) b += (max - b) * growSpeed * dt;
        }
        if (side >= 0) a -= a * fadeSpeed * dt;
        if (side <= 0) b -= b * fadeSpeed * dt;
    }

    public float Of(int side)
    {
        if (side < 0) return a;
        if (side > 0) return b;
        return 0f;
    }

    public float Ratio(int side)
    {
        return Mathf.Clamp01(Of(side) / max);
    }
}