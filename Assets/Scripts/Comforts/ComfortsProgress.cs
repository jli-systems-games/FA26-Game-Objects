using UnityEngine;

// Effort-based progress. A pull counts only when the player really reaches the other zone,
// and it is worth more the more attached the player was when they left.
public class ComfortsProgress : MonoBehaviour
{
    [Header("Ending")]
    public float endingThreshold = 1.5f;
    public float backupTime = 75f;
    [Range(0f, 0.9f)] public float minimumAttachment = 0.3f;

    [System.NonSerialized] public float effort, pending, lastGain, arrivalTime = -99f;
    [System.NonSerialized] public int weakInARow;

    // Read every frame by the thread and the hints.
    [System.NonSerialized] public float ratio, extra, done, potential;
    [System.NonSerialized] public bool across;

    ComfortsPhysics physics;

    public void Init(ComfortsChapter c)
    {
        physics = c.physics;
    }

    public float CrossingValue(float r)
    {
        float available = Mathf.Clamp01((r - minimumAttachment) / (1f - minimumAttachment));
        return available * available;
    }

    public void SetPending(float leavingRatio)
    {
        pending = CrossingValue(leavingRatio);
    }

    public void Arrive(bool counted)
    {
        arrivalTime = physics.playTime;
        if (!counted) return;
        lastGain = pending;
        effort += pending;
        pending = 0f;
        weakInARow = lastGain < 0.05f ? weakInARow + 1 : 0;
    }

    public bool ReachedEnd()
    {
        return effort >= endingThreshold;
    }

    public void Read()
    {
        across = physics.zone != 0 && physics.side != physics.zone;
        float held = physics.zone < 0 ? physics.attachA : physics.attachB;
        ratio = physics.zone != 0 ? held / physics.maxAttachment : 0f;
        extra = across ? pending : CrossingValue(ratio);
        done = Mathf.Clamp01(effort / endingThreshold);
        potential = Mathf.Clamp01((effort + extra) / endingThreshold);
    }
}
