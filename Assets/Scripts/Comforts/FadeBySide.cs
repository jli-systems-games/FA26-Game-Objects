using UnityEngine;

public class FadeBySide : MonoBehaviour
{
    public PullMotion motion;
    public int side = -1;
    public float minAlpha = 0f;
    public float maxAlpha = 1f;

    SpriteRenderer sr;
    Color baseColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
    }

    void Update()
    {
        float t = Mathf.Clamp01((motion.x + 1f) / 2f);
        float near = t;
        if (side < 0) near = 1f - t;
        Color c = baseColor;
        c.a = baseColor.a * Mathf.Lerp(minAlpha, maxAlpha, near);
        sr.color = c;
    }
}