using UnityEngine;

public class EdgesSound : MonoBehaviour
{
    public AudioClip toneClip;
    public AudioClip sawDarkClip;
    public AudioClip sawBrightClip;
    public AudioClip detuneClip;
    public AudioClip noiseClip;
    public AudioClip popClip;
    public AudioClip tickClip;
    public AudioClip tailClip;
    [Range(0f, 1f)] public float masterVolume = 1f;

    AudioSource tone, sawDark, sawBright, detune, noise, oneShot;
    float lastTick;

    public void Init()
    {
        tone = MakeSource(toneClip, true);
        sawDark = MakeSource(sawDarkClip, true);
        sawBright = MakeSource(sawBrightClip, true);
        detune = MakeSource(detuneClip, true);
        noise = MakeSource(noiseClip, true);
        oneShot = MakeSource(null, false);
    }

    AudioSource MakeSource(AudioClip clip, bool loop)
    {
        AudioSource s = gameObject.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.loop = loop;
        s.clip = clip;
        s.volume = 0f;
        if (loop && clip != null) s.Play();
        return s;
    }

    public void Pop()
    {
        if (popClip != null) oneShot.PlayOneShot(popClip, 0.8f * masterVolume);
    }

    public void Tick(int broke)
    {
        if (tickClip == null || Time.time - lastTick < 0.045f) return;
        lastTick = Time.time;
        oneShot.PlayOneShot(tickClip, Mathf.Min(1f, 0.3f + broke * 0.1f) * masterVolume);
    }

    public void Tail()
    {
        tone.volume *= 0.2f;
        sawDark.volume = 0f;
        sawBright.volume = 0f;
        noise.volume = 0f;
        if (tailClip != null) oneShot.PlayOneShot(tailClip, 0.6f * masterVolume);
    }

    void Fade(AudioSource s, float v, float seconds)
    {
        s.volume = Mathf.Lerp(s.volume, v * masterVolume, 1f - Mathf.Exp(-Time.deltaTime / seconds));
    }

    public void UpdateLoops(int mode, float depth, float angleFromEntry, float stir, float deform, float speed)
    {
        float pitch = Mathf.Pow(2f, angleFromEntry * 0.35f);
        if (mode == EdgesBlade.In)
        {
            float bright = Mathf.Clamp01(depth * 0.6f + stir * 6f), level = 0.25f + depth * 0.3f;
            tone.pitch = pitch;
            sawDark.pitch = pitch;
            sawBright.pitch = pitch;
            detune.pitch = pitch * (1f + stir * 0.6f);
            Fade(tone, 0.35f, 0.06f);
            Fade(sawDark, level * (1f - bright), 0.06f);
            Fade(sawBright, level * bright, 0.06f);
            Fade(detune, deform * 0.5f, 0.1f);
            Fade(noise, Mathf.Min(0.3f, stir * 4f), 0.06f);
        }
        else if (mode == EdgesBlade.Contact)
        {
            Fade(tone, 0.5f, 0.06f);
            Fade(noise, Mathf.Min(0.6f, speed * 0.1f), 0.06f);
            Fade(sawDark, 0f, 0.1f);
            Fade(sawBright, 0f, 0.1f);
            Fade(detune, 0f, 0.1f);
        }
        else
        {
            tone.pitch = 1f;
            Fade(tone, Mathf.Min(0.55f, speed * 0.07f), 0.06f);
            Fade(sawDark, 0f, 0.2f);
            Fade(sawBright, 0f, 0.2f);
            Fade(detune, 0f, 0.4f);
            Fade(noise, 0f, 0.1f);
        }
    }
}
