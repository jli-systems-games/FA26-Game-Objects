using UnityEngine;

public class PullMotion : MonoBehaviour
{
    public PullInput input;
    public Attachment attachment;
    public EffortCounter effort;

    public float attraction = 2f;
    public float playerForce = 4.2f;
    public float damping = 1.7f;
    public float sharpness = 0.2f;

    public float x;
    public float v;
    public float strain;
    public int side;
    public bool leaving;

    void Update()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        int dir = input.Direction();

        leaving = side != 0 && dir == -side;
        if (leaving) strain += dt * (0.55f + 0.3f * strain);
        else strain -= dt * (1f + 2f * strain);
        strain = Mathf.Clamp(strain, 0f, 90f);

        bool home = side != 0 && Mathf.Abs(x - side) < 0.5f;
        attachment.Tick(side, home, leaving, dt);

        float force = dir * playerForce + WellForce() - damping * v;
        v += force * dt;
        x += v * dt;
        if (x > 1.7f)
        {
            x = 1.7f;
            v = -0.3f * v;
        }
        if (x < -1.7f)
        {
            x = -1.7f;
            v = -0.3f * v;
        }

        if (side == 0)
        {
            if (Mathf.Abs(x) > 0.06f) ChangeSide(x > 0f ? 1 : -1);
        }
        else if ((x - Threshold()) * side < 0f)
        {
            ChangeSide(-side);
        }

        effort.Check(x);
    }

    float Threshold()
    {
        if (side == 0) return 0f;
        float held = attachment.Ratio(side);
        return -side * sharpness * (0.5f + 0.5f * held);
    }

    float WellForce()
    {
        float c = Threshold();
        float n;
        if (x < c) n = (x - c) / (1f + c);
        else n = (x - c) / (1f - c);
        n = Mathf.Clamp(n, -1.7f, 1.7f);

        float strength = attraction;
        int here = n < 0f ? -1 : 1;
        if (here == side) strength = strength * (1f + attachment.Of(side)) / (1f + 0.5f * strain);
        return 4f * strength * n * (1f - n * n);
    }

    void ChangeSide(int newSide)
    {
        if (side != 0) effort.Left(side, attachment.Ratio(side));
        side = newSide;
        strain = 0f;
    }
}