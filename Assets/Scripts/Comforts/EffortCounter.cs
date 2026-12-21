using UnityEngine;

public class EffortCounter : MonoBehaviour
{
    public float zoneEdge = 0.7f;
    public float minimumAttachment = 0.3f;
    public float needed = 1.5f;
    public float backupTime = 75f;

    public int zone;
    public float pending;
    public float effort;
    public float lastGain;
    public float arriveTime = -99f;
    public float time;
    public bool ended;

    void Update()
    {
        if (ended) return;
        time += Time.deltaTime;
        if (time >= backupTime) ended = true;
    }

    public float Value(float ratio)
    {
        float r = Mathf.Clamp01((ratio - minimumAttachment) / (1f - minimumAttachment));
        return r * r;
    }

    public void Left(int oldSide, float ratio)
    {
        if (oldSide != zone) return;
        pending = Value(ratio);
    }

    public void Check(float x)
    {
        if (ended) return;
        int z = 0;
        if (x <= -zoneEdge) z = -1;
        if (x >= zoneEdge) z = 1;
        if (z == 0 || z == zone) return;
        if (zone != 0)
        {
            lastGain = pending;
            effort += pending;
            pending = 0f;
            arriveTime = time;
        }
        zone = z;
        if (effort >= needed) ended = true;
    }
}