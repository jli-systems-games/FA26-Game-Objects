using UnityEngine;

// The one-dimensional double-well. x = -1 is Comfort A, x = 1 is Comfort B.
// Runs in small fixed steps (1/120 s) so the feel does not change with frame rate.
public class ComfortsPhysics : MonoBehaviour
{
    [Header("Feel")]
    public float attraction = 2f;
    public float playerForce = 4.2f;
    public float energyBarrier = 1f;
    public float dwellReinforcement = 0.14f;
    public float maxAttachment = 1.1f;
    public float damping = 1.7f;
    public float mass = 1f;
    public float transitionSharpness = 0.2f;
    [Tooltip("|x| a player has to reach before an arrival counts")]
    public float zoneEdge = 0.7f;

    const float Step = 1f / 120f;

    [System.NonSerialized] public float x, v, threshold, strain, attachA, attachB, dwell, playTime;
    [System.NonSerialized] public int side, zone, switches, input;
    [System.NonSerialized] public bool started, leaving, endingActive;

    ComfortsChapter chapter;
    float rest;

    public void Init(ComfortsChapter c)
    {
        chapter = c;
    }

    public float Attach()
    {
        if (side < 0) return attachA;
        if (side > 0) return attachB;
        return 0f;
    }

    public float AttachRatio()
    {
        return Mathf.Clamp01(Attach() / maxAttachment);
    }

    float ThresholdFor(int s)
    {
        if (s == 0) return 0f;
        float held = s < 0 ? attachA : attachB;
        return -s * transitionSharpness * (0.5f + 0.5f * Mathf.Clamp01(held / maxAttachment));
    }

    public float WellForce(float px)
    {
        float c = threshold;
        float n = px < c ? (px - c) / (1f + c) : (px - c) / (1f - c);
        n = Mathf.Clamp(n, -1.7f, 1.7f);
        int here = n < 0f ? -1 : 1;
        float strength = attraction * (Mathf.Abs(n) < 1f ? energyBarrier : 1f);
        if (here == side) strength *= (1f + Attach()) / (1f + 0.5f * strain);
        return 4f * strength * n * (1f - n * n);
    }

    public void Tick(float dt)
    {
        rest = Mathf.Min(0.1f, rest + dt);
        while (rest >= Step)
        {
            StepOnce(Step);
            rest -= Step;
        }
    }

    void StepOnce(float dt)
    {
        input = endingActive ? 0 : chapter.input.Direction;
        if (!started)
        {
            if (input == 0) return;
            started = true;
        }
        if (!endingActive) playTime += dt;

        threshold = ThresholdFor(side);
        leaving = side != 0 && input == -side;
        if (leaving) strain = Mathf.Min(90f, strain + dt * (0.55f + 0.3f * strain));
        else strain = Mathf.Max(0f, strain - dt * (1f + 2f * strain));

        bool home = side != 0 && Mathf.Abs(x - side) < 0.5f;
        if (home)
        {
            dwell += dt;
            if (!leaving)
            {
                if (side < 0) attachA += (maxAttachment - attachA) * dwellReinforcement * dt;
                else attachB += (maxAttachment - attachB) * dwellReinforcement * dt;
            }
        }
        if (side >= 0) attachA *= Mathf.Exp(-0.16f * dt);
        if (side <= 0) attachB *= Mathf.Exp(-0.16f * dt);

        float d = damping + (endingActive ? 1.5f : 0f);
        float force = input * playerForce + WellForce(x) - d * v;
        v += force / mass * dt;
        x += v * dt;
        if (Mathf.Abs(x) > 1.7f)
        {
            x = 1.7f * Mathf.Sign(x);
            v *= -0.3f;
        }

        if (side == 0)
        {
            if (Mathf.Abs(x) > 0.06f) Enter(x > 0f ? 1 : -1, true);
        }
        else if ((x - threshold) * side < 0f) Enter(-side, false);

        int z = x <= -zoneEdge ? -1 : (x >= zoneEdge ? 1 : 0);
        if (!endingActive && z != 0 && z != zone)
        {
            bool counted = zone != 0;
            if (counted) switches++;
            zone = z;
            chapter.Arrived(z, counted);
        }
    }

    // Crossing the dynamic threshold: the other side takes over.
    void Enter(int newSide, bool first)
    {
        if (!endingActive && !first && side == zone) chapter.progress.SetPending(AttachRatio());
        int from = side;
        side = newSide;
        dwell = 0f;
        strain = 0f;
        chapter.Broke(from, newSide, first, Mathf.Abs(v));
    }
}
