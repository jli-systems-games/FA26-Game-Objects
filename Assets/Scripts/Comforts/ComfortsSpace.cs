using UnityEngine;

// Converts prototype pixels (960 x 540, y pointing down) to Unity world units,
// and holds the small math helpers used by every Comforts script.
public static class ComfortsSpace
{
    public const float W = 960f, H = 540f;
    public static readonly Vector2 CenterA = new Vector2(228f, 292f);
    public static readonly Vector2 CenterB = new Vector2(728f, 246f);

    static Vector3 origin;
    public static float Unit { get; private set; }

    public static void Init(Camera cam)
    {
        origin = cam.transform.position;
        Unit = cam.orthographicSize * 2f / H;
    }

    public static Vector3 ToWorld(float x, float y)
    {
        return new Vector3(origin.x + (x - W * 0.5f) * Unit, origin.y + (H * 0.5f - y) * Unit, 0f);
    }

    public static Vector3 ToWorld(Vector2 p)
    {
        return ToWorld(p.x, p.y);
    }

    // A prototype offset (x right, y down) as a world offset.
    public static Vector3 Offset(float dx, float dy)
    {
        return new Vector3(dx * Unit, -dy * Unit, 0f);
    }

    // A prototype angle in radians (clockwise, because y points down) as a Unity Z rotation in degrees.
    public static Quaternion Angle(float radians)
    {
        return Quaternion.Euler(0f, 0f, -radians * Mathf.Rad2Deg);
    }

    public static float Smooth(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    public static float Follow(float value, float target, float speed, float dt)
    {
        return value + (target - value) * (1f - Mathf.Exp(-speed * dt));
    }

    public static float EaseOut(float t)
    {
        t = 1f - Mathf.Clamp01(t);
        return 1f - t * t * t;
    }

    public static float EaseInOut(float t)
    {
        t = Mathf.Clamp01(t);
        return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
    }

    public static float Overshoot(float t)
    {
        t = Mathf.Clamp01(t);
        float c = 1.5f;
        return 1f + (c + 1f) * Mathf.Pow(t - 1f, 3f) + c * Mathf.Pow(t - 1f, 2f);
    }

    public static float TriangleWave(float p)
    {
        return 2f / Mathf.PI * Mathf.Asin(Mathf.Sin(p));
    }
}
