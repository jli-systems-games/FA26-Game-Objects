using System.Collections;
using UnityEngine;

public class EndingSequence : MonoBehaviour
{
    [SerializeField] GameObject bee;
    [SerializeField] GameObject hivePrompt;
    [SerializeField] CameraFollow cameraFollow;
    [SerializeField] Vector3 endCameraPosition = new Vector3(0f, 0f, -10f);
    [SerializeField] float endSize = 13.6f;

    [SerializeField] CanvasGroup line1;
    [SerializeField] CanvasGroup paperFade;
    [SerializeField] CanvasGroup line2;

    bool played = false;

    void Start()
    {
        line1.alpha = 0f;
        paperFade.alpha = 0f;
        line2.alpha = 0f;
    }

    public void Play()
    {
        if (played) return;
        played = true;
        StartCoroutine(Sequence());
    }

    IEnumerator Sequence()
    {
        bee.SetActive(false);
        hivePrompt.SetActive(false);
        cameraFollow.enabled = false;

        Camera cam = Camera.main;
        float startSize = cam.orthographicSize;
        Vector3 startPos = cam.transform.position;
        float t = 0f;
        while (t < 4f)
        {
            t = t + Time.deltaTime;
            cam.orthographicSize = Mathf.Lerp(startSize, endSize, t / 4f);
            cam.transform.position = Vector3.Lerp(startPos, endCameraPosition, t / 4f);
            yield return null;
        }

        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(FadeIn(line1, 1.5f));
        yield return new WaitForSeconds(3f);
        yield return StartCoroutine(FadeIn(paperFade, 2f));
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(FadeIn(line2, 2f));
    }

    IEnumerator FadeIn(CanvasGroup g, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t = t + Time.deltaTime;
            g.alpha = t / duration;
            yield return null;
        }
        g.alpha = 1f;
    }
}