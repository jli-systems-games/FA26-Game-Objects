using UnityEngine;

// Shared picture values that many parts read: which side we lean to, how full each comfort is,
// how tight the pull is, the beat of Comfort B, and the moving seam between the two backgrounds.
public class ComfortsView : MonoBehaviour
{
    [System.NonSerialized] public float clock, k = 0.5f, bloomA = 0.2f, bloomB = 0.2f, tension, push;
    [System.NonSerialized] public float seam = 480f, beat, turn, breakTime = -9f;
    [System.NonSerialized] public int stepIndex;
    [System.NonSerialized] public Vector2 pullA, pullB;
    [System.NonSerialized] public bool settling;
    [System.NonSerialized] public string phase = "Waiting";

    ComfortsChapter c;
    float scarA = 0.2f, scarB = 0.2f, seamV, turnTarget, stepTimer;

    public void Init(ComfortsChapter chapter)
    {
        c = chapter;
    }

    public void OnBreak()
    {
        breakTime = clock;
        settling = true;
    }

    public void Tick(float dt)
    {
        ComfortsPhysics p = c.physics;
        float x = p.x, max = p.maxAttachment;
        int home = p.side;
        clock += dt;

        k = ComfortsSpace.Follow(k, ComfortsSpace.Smooth(0.5f + x * 0.8f), 8f, dt);
        float a = ComfortsSpace.Smooth(0.5f - x * 0.8f), b = ComfortsSpace.Smooth(0.5f + x * 0.8f);
        float goalA = p.started ? Mathf.Max(scarA, a * (0.42f + 0.58f * p.attachA / max)) : 0.2f;
        float goalB = p.started ? Mathf.Max(scarB, b * (0.42f + 0.58f * p.attachB / max)) : 0.2f;
        bloomA = ComfortsSpace.Follow(bloomA, goalA, goalA > bloomA ? 1.8f : 0.7f, dt);
        bloomB = ComfortsSpace.Follow(bloomB, goalB, goalB > bloomB ? 2.4f : 0.7f, dt);
        if (p.started)
        {
            scarA = Mathf.Max(scarA, bloomA * 0.4f);
            scarB = Mathf.Max(scarB, bloomB * 0.4f);
        }

        float stretch = home != 0 ? Mathf.Clamp01((home - x) * home / (1f + Mathf.Abs(p.threshold))) : 0f;
        tension = ComfortsSpace.Follow(tension, stretch * (p.leaving ? 1f : 0.55f), 9f, dt);
        push = ComfortsSpace.Follow(push, p.input, 18f, dt);

        float held = home < 0 ? p.attachA : p.attachB;
        float seamGoal = 480f - Mathf.Clamp(x * 1.15f, -1f, 1f) * (135f + 70f * held / max);
        seamV += ((seamGoal - seam) * 46f - seamV * 8.5f) * dt;
        seam += seamV * dt;

        float period = Mathf.Lerp(0.44f, 0.2f, k) / (1f + Mathf.Abs(p.v) * 0.18f);
        stepTimer += dt;
        if (stepTimer > period)
        {
            stepTimer %= period;
            stepIndex++;
            beat = 1f;
            if (stepIndex % 4 == 0) turnTarget++;
            if (c.sound != null) c.sound.Step(stepIndex);
        }
        beat *= Mathf.Exp(-7f * dt);
        turn = ComfortsSpace.Follow(turn, turnTarget, 9f, dt);

        Vector2 body = c.player.px;
        float colorC = c.colors.c;
        float amountA = home < 0 ? 0.1f * tension : 0.05f * colorC;
        float amountB = home > 0 ? 0.1f * tension : 0.05f * colorC;
        pullA = Vector2.Lerp(pullA, (body - ComfortsSpace.CenterA) * amountA, 1f - Mathf.Exp(-8f * dt));
        pullB = Vector2.Lerp(pullB, (body - ComfortsSpace.CenterB) * amountB, 1f - Mathf.Exp(-8f * dt));

        if (settling && home != 0 && Mathf.Abs(x - home) < 0.25f && Mathf.Abs(p.v) < 0.6f) settling = false;

        if (!p.started) phase = "Waiting";
        else if (c.ending) phase = "Ending";
        else if (clock - breakTime < 0.35f) phase = "Breaking";
        else if (settling) phase = "Settling";
        else if (p.leaving) phase = tension > 0.4f ? "Straining" : "Resisting";
        else phase = "Resting";
    }
}
