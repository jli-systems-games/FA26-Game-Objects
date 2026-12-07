using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PianoKey : MonoBehaviour
{
    public float pressDepth = 0.15f;
    public float pressDuration = 0.15f;

    public AudioClip pianoSound;
    public int semitone = 0;

    private AudioSource audioSource;
    private Vector3 originalPosition;
    private bool isPressed;

    void Start()
    {
        originalPosition = transform.localPosition;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.pitch = Mathf.Pow(2f, (semitone - 7) / 12f);
    }

    void Update()
    {
        if (GameManager.Instance == null) return;
        if (!GameManager.Instance.isPlaying) return;
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(
                Mouse.current.position.ReadValue()
            );

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject == gameObject && !isPressed)
                {
                    StartCoroutine(PressKey());
                }
            }
        }
    }

    IEnumerator PressKey()
    {
        isPressed = true;

        GameManager.Instance.RegisterNote();

        if (pianoSound != null)
            audioSource.PlayOneShot(pianoSound);

        transform.localPosition =
            originalPosition - Vector3.up * pressDepth;

        yield return new WaitForSeconds(pressDuration);

        transform.localPosition = originalPosition;

        isPressed = false;
    }
}