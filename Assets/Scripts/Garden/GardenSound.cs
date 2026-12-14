using UnityEngine;

public class GardenSound : MonoBehaviour
{
    public AudioClip frictionLow;
    public AudioClip frictionHigh;
    public AudioClip drone;
    public AudioClip droneBright;
    public AudioClip grain;
    public AudioClip vanish;
    public AudioClip grow;
    [Range(0f, 1f)] public float masterVolume = 1f;

    AudioSource fLow, fHigh, dLow, dHigh, one;
    float lastGrow;

    public void Init()
    {
        fLow = Make(frictionLow, true);
        fHigh = Make(frictionHigh, true);
        dLow = Make(drone, true);
        dHigh = Make(droneBright, true);
        one = Make(null, false);
    }

    AudioSource Make(AudioClip clip, bool loop)
    {
        AudioSource s = gameObject.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.loop = loop;
        s.clip = clip;
        s.volume = 0f;
        if (loop && clip != null) s.Play();
        return s;
    }

    void Fade(AudioSource s, float v, float seconds)
    {
        s.volume = Mathf.Lerp(s.volume, v * masterVolume, 1f - Mathf.Exp(-Time.deltaTime / seconds));
    }

    public void UpdateLoops(bool drag, float speed, float pressure, float wear, int live, float colorP, bool ending)
    {
        float fv = drag ? Mathf.Min(0.7f, speed * 0.016f) * pressure : 0f, br = Mathf.Clamp01(speed / 40f + wear * 0.25f);
        Fade(fLow, fv * (1f - br), 0.08f);
        Fade(fHigh, fv * br, 0.08f);
        if (drag && grain != null && Random.value < speed * 0.006f) one.PlayOneShot(grain, (0.25f + Random.value * 0.3f) * masterVolume);
        float dv = Mathf.Min(0.55f, live / 150f * 0.4f + colorP * 0.15f + (ending ? 0.15f : 0f));
        Fade(dLow, dv * (1f - colorP), 0.6f);
        Fade(dHigh, dv * colorP, 0.6f);
    }

    public void Vanish()
    {
        if (vanish != null) one.PlayOneShot(vanish, 0.6f * masterVolume);
    }

    public void Grow()
    {
        if (grow == null || Time.time - lastGrow < 0.08f) return;
        lastGrow = Time.time;
        one.PlayOneShot(grow, 0.4f * masterVolume);
    }
}
