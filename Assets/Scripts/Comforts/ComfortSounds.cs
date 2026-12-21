using UnityEngine;

public class ComfortSounds : MonoBehaviour
{
    public PullMotion motion;
    public AudioSource soundA;
    public AudioSource soundB;
    public float volume = 0.5f;

    void Update()
    {
        float t = Mathf.Clamp01((motion.x + 1f) / 2f);
        soundA.volume = (1f - t) * volume;
        soundB.volume = t * volume;
    }
}