using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DefaultExecutionOrder(200)]
public class TrainAudio : MonoBehaviour
{
    [Header("Scene reference")]
    [SerializeField] private TrainController train;

    [Header("Drag audio files here")]
    [SerializeField] private AudioClip ambienceClip;
    [SerializeField] private AudioClip movementClip;
    [SerializeField] private AudioClip brakingClip;

    [Header("Volumes")]
    [SerializeField, Range(0f, 1f)] private float ambienceVolume = 0.15f;
    [SerializeField, Range(0f, 1f)] private float movementVolume = 0.4f;
    [SerializeField, Range(0f, 1f)] private float brakingVolume = 0.25f;

    [Header("Playback")]
    [Tooltip("Rolling audio starts at this speed. Independent of braking audio.")]
    [SerializeField, Min(0f)] private float minimumMovingSpeed = 0.8f;
    [Tooltip("Braking audio remains active down to this speed while braking.")]
    [SerializeField, Min(0f)] private float minimumBrakingSpeed = 0.03f;
    [Tooltip("Time for the brake squeal to fade away after braking ends.")]
    [SerializeField, Min(0.01f)] private float brakingFadeOutSeconds = 1.5f;
    [SerializeField, Min(0.01f)] private float fadeSpeed = 2f;

    private AudioSource ambienceSource;
    private AudioSource movementSource;
    private AudioSource brakingSource;
    private bool wasBraking;
    private float brakingFadeOutRate;

    private void Start()
    {
        if (train == null)
        {
            Debug.LogError("Assign the Trains parent containing TrainController to TrainAudio.", this);
            enabled = false;
            return;
        }

        if (ambienceClip == null || movementClip == null || brakingClip == null)
            Debug.LogWarning("Assign all three audio clips on TrainAudio. Unassigned clips will be silent.", this);

        ambienceSource = CreateLoop("Ambience Loop", ambienceClip);
        movementSource = CreateLoop("Movement Loop", movementClip);
        brakingSource = CreateLoop("Braking Loop", brakingClip);
    }

    private void LateUpdate()
    {
        UpdateLoop(ambienceSource, ambienceVolume);

        if (train == null)
        {
            UpdateLoop(movementSource, 0f);
            UpdateLoop(brakingSource, 0f);
            return;
        }

        ReadControls(out bool forward, out bool reverse);
        float speed = train.CurrentSpeed;
        float absoluteSpeed = Mathf.Abs(speed);
        bool running = train.isActiveAndEnabled && Time.timeScale > 0f;
        bool rolling = running && absoluteSpeed > 0f && absoluteSpeed >= minimumMovingSpeed;
        bool braking = running && absoluteSpeed > minimumBrakingSpeed &&
                       ((speed > 0f && reverse) || (speed < 0f && forward));

        UpdateLoop(movementSource, rolling ? movementVolume : 0f);

        if (wasBraking && !braking)
        {
            brakingFadeOutRate = brakingSource != null
                ? brakingSource.volume / Mathf.Max(0.01f, brakingFadeOutSeconds)
                : fadeSpeed;
        }

        wasBraking = braking;
        UpdateLoop(brakingSource, braking ? brakingVolume : 0f,
                   braking ? fadeSpeed : brakingFadeOutRate);
    }

    private AudioSource CreateLoop(string objectName, AudioClip clip)
    {
        var child = new GameObject(objectName);
        child.transform.SetParent(transform, false);
        AudioSource source = child.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.dopplerLevel = 0f;
        source.volume = 0f;
        source.clip = clip;
        return source;
    }

    private void UpdateLoop(AudioSource source, float targetVolume, float customFadeRate = -1f)
    {
        if (source == null || source.clip == null)
            return;

        targetVolume = Mathf.Clamp01(targetVolume);
        if (targetVolume > 0f && !source.isPlaying)
            source.Play();

        float rate = customFadeRate >= 0f ? customFadeRate : fadeSpeed;
        source.volume = Mathf.MoveTowards(source.volume, targetVolume,
                                         rate * Time.unscaledDeltaTime);

        if (targetVolume == 0f && source.volume == 0f && source.isPlaying)
            source.Stop();
    }

    private void OnDisable()
    {
        StopLoop(ambienceSource);
        StopLoop(movementSource);
        StopLoop(brakingSource);
        wasBraking = false;
        brakingFadeOutRate = 0f;
    }

    private static void StopLoop(AudioSource source)
    {
        if (source == null)
            return;

        source.Stop();
        source.volume = 0f;
    }

    private static void ReadControls(out bool forward, out bool reverse)
    {
        forward = false;
        reverse = false;

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        forward = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;
        reverse = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
#elif ENABLE_LEGACY_INPUT_MANAGER
        forward = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
        reverse = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
#endif
    }
}
