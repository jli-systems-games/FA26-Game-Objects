using UnityEngine;
using UnityEngine.InputSystem;

public static class EdgesSpace
{
    public const float W = 960f, H = 540f;
    static Camera cam;
    static Vector3 origin;
    public static float Unit { get; private set; }

    public static void Init(Camera c)
    {
        cam = c;
        origin = c.transform.position;
        Unit = c.orthographicSize * 2f / H;
    }

    public static Vector3 ToWorld(float x, float y)
    {
        return new Vector3(origin.x + (x - W * 0.5f) * Unit, origin.y + (H * 0.5f - y) * Unit, 0f);
    }

    public static Vector2 ToPx(Vector3 w)
    {
        return new Vector2((w.x - origin.x) / Unit + W * 0.5f, H * 0.5f - (w.y - origin.y) / Unit);
    }

    public static Vector2 MousePx()
    {
        Vector2 sp = Mouse.current.position.ReadValue();
        return ToPx(cam.ScreenToWorldPoint(new Vector3(sp.x, sp.y, -origin.z)));
    }

    public static float Smooth(float t)
    {
        return t * t * (3f - 2f * t);
    }

    public static float Rate(float k, float dt)
    {
        return 1f - Mathf.Pow(1f - k, dt * 60f);
    }
}