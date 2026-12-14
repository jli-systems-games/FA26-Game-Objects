using UnityEngine;
using UnityEngine.InputSystem;

public class EdgesBlade : MonoBehaviour
{
    public const int Free = 0, Contact = 1, In = 2;
    public static float Length = 250f, Half = 38f;

    public float contactResistance = 0.28f;
    public float breakPressure = 55f;
    public float popDistance = 60f;
    public float maxAngle = 1.15f;

    public int Mode { get; private set; }
    public Vector2 Tip => tip;
    public float Angle => ang;
    public float AngleFromEntry => Mode == In ? ang - entryAng : 0f;
    public float Depth01 => Mode == In ? Mathf.Clamp01(DepthNow() / 170f) : 0f;
    public float Pressure01 => Mode == Contact ? Mathf.Clamp01(pressure / breakPressure) : 0f;
    public bool Dragging => drag;
    public bool HasLeft => left;
    [System.NonSerialized] public float frameMove;

    EdgesChapter chapter;
    EdgesBody body;
    Vector2 tip, m, off, hOff, entry;
    float ang, entryAng, handleDist = 150f, pressure, pop, prevAng;
    int cool;
    bool drag, left;

    public void Init(EdgesChapter c, EdgesBody b)
    {
        chapter = c;
        body = b;
    }

    public void ResetBlade(Vector2 start)
    {
        tip = start;
        ang = 0f;
        Mode = Free;
        pressure = 0f;
        pop = 0f;
        cool = 0;
        prevAng = 0f;
        left = false;
    }

    float DepthNow()
    {
        return (tip.x - entry.x) * Mathf.Cos(entryAng) + (tip.y - entry.y) * Mathf.Sin(entryAng);
    }

    void SetHandle()
    {
        hOff = new Vector2(tip.x - Mathf.Cos(ang) * handleDist - m.x, tip.y - Mathf.Sin(ang) * handleDist - m.y);
    }

    public void HandleInput()
    {
        if (Mouse.current == null) return;
        bool down = Mouse.current.leftButton.isPressed;
        Vector2 mp = EdgesSpace.MousePx();
        if (down && !drag)
        {
            drag = true;
            m = mp;
            off = tip - m;
            if (Mode == In) SetHandle();
            chapter.story.OnPress();
        }
        else if (down)
        {
            Vector2 d = mp - m;
            if (d.sqrMagnitude > 0.0001f)
            {
                m = mp;
                frameMove += d.magnitude;
                chapter.story.OnMove();
                Move(d.x, d.y);
            }
        }
        else drag = false;
    }

    public void StepBlade()
    {
        if (cool > 0 && !body.Inside(tip.x, tip.y)) cool--;
        if (pop > 0f)
        {
            float a = Mathf.Max(0.6f, pop * 0.2f);
            tip.x += Mathf.Cos(ang) * a;
            tip.y += Mathf.Sin(ang) * a;
            pop -= a;
        }
        if (Mode == Free) ang *= 0.95f;
    }

    void Move(float dx, float dy)
    {
        if (Mode == Free) MoveFree();
        else if (Mode == Contact) MoveContact(dx, dy);
        else MoveIn(dx, dy);
    }

    void MoveFree()
    {
        float nx = Mathf.Clamp(m.x + off.x, 80f, EdgesSpace.W - 16f), ny = Mathf.Clamp(m.y + off.y, 16f, EdgesSpace.H - 16f);
        ang *= 0.85f;
        if (cool <= 0 && body.Inside(nx, ny))
        {
            if (!body.Inside(tip.x, tip.y))
            {
                float ax = tip.x, ay = tip.y, bx = nx, by = ny;
                for (int k = 0; k < 10; k++)
                {
                    float mx = (ax + bx) * 0.5f, my = (ay + by) * 0.5f;
                    if (body.Inside(mx, my)) { bx = mx; by = my; } else { ax = mx; ay = my; }
                }
                nx = bx;
                ny = by;
            }
            Mode = Contact;
            pressure = 0f;
        }
        tip = new Vector2(nx, ny);
    }

    void MoveContact(float dx, float dy)
    {
        float fwd = dx * Mathf.Cos(ang) + dy * Mathf.Sin(ang);
        tip.x += dx * contactResistance;
        tip.y += dy * contactResistance;
        if (fwd > 0f) pressure += fwd;
        chapter.act = Mathf.Min(1f, chapter.act + Mathf.Sqrt(dx * dx + dy * dy) * 0.01f);
        if (!body.Inside(tip.x, tip.y))
        {
            Mode = Free;
            off = tip - m;
        }
        else if (pressure > breakPressure) Breakthrough();
    }

    void MoveIn(float dx, float dy)
    {
        float hx = m.x + hOff.x, hy = m.y + hOff.y, vx = tip.x - hx, vy = tip.y - hy, dist = Mathf.Sqrt(vx * vx + vy * vy);
        if (dist > 40f) ang = Mathf.Clamp(Mathf.Atan2(vy, vx), entryAng - maxAngle, entryAng + maxAngle);
        float c = Mathf.Cos(ang), s = Mathf.Sin(ang), err = dist - handleDist, d0 = DepthNow();
        float ax = err > 0f ? -err * 0.22f : -err * 0.3f;
        if (ax > 0f && d0 > 190f) ax = 0f;
        tip.x += c * ax;
        tip.y += s * ax;
        float pin = EdgesSpace.Smooth(Mathf.Clamp01(d0 / 40f)), lat = -dx * s + dy * c;
        tip.x += -s * lat * (1f - pin) * 0.35f;
        tip.y += c * lat * (1f - pin) * 0.35f;
        handleDist = Vector2.Distance(tip, new Vector2(hx, hy));
        if (DepthNow() < -1f)
        {
            Withdraw();
            return;
        }
        float dA = ang - prevAng;
        prevAng = ang;
        chapter.AddStir(dA);
        body.Stir(tip, ang, dA);
    }

    void Breakthrough()
    {
        Mode = In;
        entry = tip;
        entryAng = ang;
        prevAng = ang;
        pop = popDistance;
        handleDist = Mathf.Max(150f, Vector2.Distance(tip, m));
        SetHandle();
        body.Slit(tip, ang);
        chapter.deform = Mathf.Max(chapter.deform, 0.04f);
        chapter.act = 1f;
        chapter.sound.Pop();
    }

    void Withdraw()
    {
        Mode = Free;
        cool = 40;
        left = true;
        off = tip - m;
        chapter.sound.Tail();
    }
}
