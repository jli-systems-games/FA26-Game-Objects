using System.Collections;
using TMPro;
using UnityEngine;

public class ThoughtText : MonoBehaviour
{
    [SerializeField] TextMeshPro text;
    [SerializeField] float fadeIn = 0.4f;
    [SerializeField] float hold = 2.5f;
    [SerializeField] float fadeOut = 1f;
    [SerializeField] float drift = 0.5f;
    [SerializeField] bool playOnStart = false;

    Vector3 startPos;
    Coroutine running;

    void Awake()
    {
        startPos = transform.localPosition;
        SetAlpha(0f);
    }

    void Start()
    {
        if (playOnStart) Show();
    }

    public void Show()
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(Play());
    }

    IEnumerator Play()
    {
        float total = fadeIn + hold + fadeOut;
        float t = 0f;
        while (t < total)
        {
            t += Time.deltaTime;

            float a;
            if (t < fadeIn) a = t / fadeIn;
            else if (t < fadeIn + hold) a = 1f;
            else a = 1f - (t - fadeIn - hold) / fadeOut;

            SetAlpha(a);
            transform.localPosition = startPos + Vector3.up * drift * (t / total);
            yield return null;
        }
        SetAlpha(0f);
        transform.localPosition = startPos;
    }

    void SetAlpha(float a)
    {
        Color c = text.color;
        c.a = a;
        text.color = c;
    }
}