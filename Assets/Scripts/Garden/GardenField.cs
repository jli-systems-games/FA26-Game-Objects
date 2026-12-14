using UnityEngine;

public class GardenField
{
    public const int GW = 49, GH = 28;
    public const float CS = 20f;

    readonly float[] fx = new float[GW * GH], fy = new float[GW * GH], qx = new float[GW * GH], qy = new float[GW * GH], wear = new float[GW * GH];
    public float FX, FY, MaxWear;

    public void Sample(float x, float y)
    {
        float gx = Mathf.Clamp(x / CS, 0f, GW - 1.001f), gy = Mathf.Clamp(y / CS, 0f, GH - 1.001f);
        int i = (int)gx, j = (int)gy, k = j * GW + i;
        float u = gx - i, v = gy - j;
        FX = Mathf.Lerp(Mathf.Lerp(fx[k], fx[k + 1], u), Mathf.Lerp(fx[k + GW], fx[k + GW + 1], u), v);
        FY = Mathf.Lerp(Mathf.Lerp(fy[k], fy[k + 1], u), Mathf.Lerp(fy[k + GW], fy[k + GW + 1], u), v);
    }

    public float WearAt(float x, float y)
    {
        int i = Mathf.Clamp(Mathf.RoundToInt(x / CS), 0, GW - 1), j = Mathf.Clamp(Mathf.RoundToInt(y / CS), 0, GH - 1);
        return wear[j * GW + i];
    }

    public void Press(float x, float y, float nx, float ny, float dep)
    {
        int ci = Mathf.RoundToInt(x / CS), cj = Mathf.RoundToInt(y / CS);
        for (int j = cj - 3; j <= cj + 3; j++)
        {
            for (int i = ci - 3; i <= ci + 3; i++)
            {
                if (i < 0 || j < 0 || i >= GW || j >= GH) continue;
                int k = j * GW + i;
                float vx = i * CS - x, vy = j * CS - y, f = Mathf.Exp(-(vx * vx + vy * vy) / 1568f);
                float side = vx * nx + vy * ny >= 0f ? 1f : -1f;
                fx[k] += nx * side * dep * f * 2.4f;
                fy[k] += ny * side * dep * f * 2.4f;
                float m = Mathf.Sqrt(fx[k] * fx[k] + fy[k] * fy[k]);
                if (m > 24f) { fx[k] *= 24f / m; fy[k] *= 24f / m; }
                wear[k] = Mathf.Min(1.6f, wear[k] + f * 0.03f * dep);
            }
        }
    }

    public void Relax(float dt, float recovery)
    {
        float r = Mathf.Clamp01(2.2f * recovery * dt);
        MaxWear = 0f;
        for (int k = 0; k < fx.Length; k++)
        {
            qx[k] = Mathf.Clamp(qx[k] + fx[k] * 0.09f * dt, -11f, 11f);
            qy[k] = Mathf.Clamp(qy[k] + fy[k] * 0.09f * dt, -11f, 11f);
            fx[k] += (qx[k] - fx[k]) * r;
            fy[k] += (qy[k] - fy[k]) * r;
            if (wear[k] > MaxWear) MaxWear = wear[k];
        }
    }
}
