using UnityEngine;
using TMPro;

// Plays the code-synthesized WAV files. Loops change volume and pitch every frame;
// Comfort B's notes play on the beat from ComfortsView. Audio sources are added at start,
// the same way EdgesSound does it.
public class ComfortsSound : MonoBehaviour
{
    [Header("Loops")]
    public AudioClip padLow;
    public AudioClip padHigh;
    public AudioClip droneDark;
    public AudioClip droneBright;
    public AudioClip strain;
    public AudioClip friction;

    [Header("One shots")]
    public AudioClip pluckLow;
    public AudioClip pluckHigh;
    public AudioClip bass;
    public AudioClip chime;
    public AudioClip snapToA;
    public AudioClip snapToB;

    [Header("Volume")]
    [Range(0f, 1f)] public float masterVolume = 0.45f;
    [Range(0f, 1f)] public float padLowVolume = 0.55f;
    [Range(0f, 1f)] public float padHighVolume = 0.45f;
    [Range(0f, 1f)] public float droneVolume = 0.2f;
    [Range(0f, 1f)] public float strainVolume = 0.45f;
    [Range(0f, 1f)] public float frictionVolume = 0.4f;
    [Range(0f, 1f)] public float noteVolume = 0.4f;
    [Range(0f, 1f)] public float bassVolume = 0.45f;
    [Range(0f, 1f)] public float chimeVolume = 0.3f;
    [Range(0f, 1f)] public float snapVolume = 1f;

    [Header("Mute button label (optional)")]
    public TMP_Text muteLabel;

    static readonly float[] tune = { 293.66f, 440f, 369.99f, 587.33f, 493.88f, 739.99f, 440f, 659.26f, 369.99f, 587.33f, 554.37f, 880f, 493.88f, 659.26f, 587.33f, 739.99f };

    ComfortsChapter c;
    AudioSource sPadLow, sPadHigh, sDark, sBright, sStrain, sFriction, oneShot;
    AudioSource[] notes = new AudioSource[8];
    int nextNote;
    bool muted;

    public void Init(ComfortsChapter chapter)
    {
        c = chapter;
        sPadLow = MakeSource(padLow, true);
        sPadHigh = MakeSource(padHigh, true);
        sDark = MakeSource(droneDark, true);
        sBright = MakeSource(droneBright, true);
        sStrain = MakeSource(strain, true);
        sFriction = MakeSource(friction, true);
        oneShot = MakeSource(null, false);
        for (int i = 0; i < notes.Length; i++) notes[i] = MakeSource(null, false);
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

    // Hook the Mute button's On Click () to this.
    public void ToggleMute()
    {
        muted = !muted;
        if (muteLabel != null) muteLabel.text = muted ? "Unmute" : "Mute";
    }

    float Level()
    {
        if (muted) return 0f;
        float fade = c.ending ? 1f - ComfortsSpace.Smooth(c.endTime / 3f) : 1f;
        return masterVolume * fade;
    }

    public void Tick(float dt)
    {
        ComfortsPhysics p = c.physics;
        ComfortsColors col = c.colors;
        float level = Level(), on = p.started ? 1f : 0.5f;
        float speed = Mathf.Clamp01(Mathf.Abs(p.v) / 3f), tension = Mathf.Clamp01(c.view.tension);

        sPadLow.volume = level * padLowVolume * col.a * on;
        sPadHigh.volume = level * padHighVolume * col.a * Mathf.Clamp01(col.richA * 2.2f) * on;

        float bright = Mathf.Clamp01(col.richB * 0.4f + speed * 0.65f);
        float drone = level * droneVolume * col.b * (0.6f + 0.6f * col.richB) * on;
        sDark.volume = drone * (1f - bright);
        sBright.volume = drone * bright;

        bool active = p.started && !c.ending;
        float pull = active ? (tension * (p.leaving ? 0.05f : 0.02f) + col.c * 0.03f) / 0.08f : 0f;
        sStrain.pitch = Mathf.Pow(2f, tension * 0.45f + col.c * 0.2f);
        sStrain.volume = level * strainVolume * Mathf.Clamp01(pull);

        float rub = active ? ((p.leaving ? 0.045f * tension : 0f) + speed * 0.03f) / 0.075f : 0f;
        sFriction.pitch = Mathf.Clamp((260f + tension * 620f + speed * 700f) / 600f, 0.4f, 3f);
        sFriction.volume = level * frictionVolume * Mathf.Clamp01(rub);
    }

    // Called by ComfortsView on every beat. Only Comfort B plays notes.
    public void Step(int i)
    {
        ComfortsColors col = c.colors;
        if (!c.physics.started || Level() <= 0f || col.b < 0.45f) return;
        float b = col.b, rb = col.richB;
        if (i % 4 != 3 || rb > 0.5f) Note(tune[i % 16], (0.04f + (i % 4 == 0 ? 0.025f : 0f)) * b / 0.065f);
        if (rb > 0.35f && i % 3 == 0) Note(tune[(i * 5) % 16] * 1.5f, 0.018f * b / 0.065f);
        if (i % 8 == 0) Play(bass, (i % 16 == 0 ? 73.42f : 98f) / 98f, bassVolume * b);
    }

    void Note(float frequency, float amount)
    {
        if (frequency >= 587.33f) Play(pluckHigh, frequency / 587.33f, noteVolume * amount);
        else Play(pluckLow, frequency / 293.66f, noteVolume * amount);
    }

    void Play(AudioClip clip, float pitch, float volume)
    {
        if (clip == null) return;
        AudioSource s = notes[nextNote];
        nextNote = (nextNote + 1) % notes.Length;
        s.clip = clip;
        s.pitch = pitch;
        s.volume = Level() * volume;
        s.Play();
    }

    public void Snap(int to)
    {
        AudioClip clip = to > 0 ? snapToB : snapToA;
        if (clip != null) oneShot.PlayOneShot(clip, Level() * snapVolume);
    }

    public void Threshold()
    {
        if (chime != null) oneShot.PlayOneShot(chime, Level() * chimeVolume);
    }
}
