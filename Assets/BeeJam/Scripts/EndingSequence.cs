using System.Collections;
using UnityEngine;

public class EndingSequence : MonoBehaviour
{
    [SerializeField] GameObject bee;
    [SerializeField] Transform hive;
    [SerializeField] CameraFollow cameraFollow;

    [SerializeField] Vector2 mapCenter = Vector2.zero;
    [SerializeField] float endSize = 6.5f;
    [SerializeField] float zoomTime = 4f;

    [SerializeField] CanvasGroup line1;
    [SerializeField] CanvasGroup paperFade;
    [SerializeField] CanvasGroup line2;

    bool played;

    void Awake()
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
        // 1. 停止所有操作
        bee.GetComponent<BeeMovement>().enabled = false;
        bee.GetComponent<BeeBuzz>().enabled = false;
        bee.GetComponent<BeeVision>().enabled = false;
        bee.GetComponent<BeeInteractor>().enabled = false;
        cameraFollow.enabled = false;

        var hiveInteract = hive.GetComponent<Interactable>();
        if (hiveInteract) hiveInteract.ShowPrompt(false);

        var rb = bee.GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;

        yield return StartCoroutine(BeeIntoHive(1.2f));
        yield return StartCoroutine(Zoom());

        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(Fade(line1, 1f, 1.5f));
        yield return new WaitForSeconds(3f);

        yield return StartCoroutine(Fade(paperFade, 1f, 2f));
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(Fade(line2, 1f, 2f));
    }

    IEnumerator BeeIntoHive(float duration)
    {
        Transform t = bee.transform;
        var sr = bee.GetComponent<SpriteRenderer>();
        Vector3 start = t.position;
        Color c = sr.color;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, time / duration);
            t.position = Vector3.Lerp(start, hive.position, k);
            c.a = 1f - k;
            sr.color = c;
            yield return null;
        }
    }

    IEnumerator Zoom()
    {
        Camera cam = Camera.main;
        float startSize = cam.orthographicSize;
        Vector3 startPos = cam.transform.position;
        Vector3 endPos = new Vector3(mapCenter.x, mapCenter.y, startPos.z);
        float time = 0f;

        while (time < zoomTime)
        {
            time += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, time / zoomTime);
            cam.orthographicSize = Mathf.Lerp(startSize, endSize, k);
            cam.transform.position = Vector3.Lerp(startPos, endPos, k);
            yield return null;
        }
    }

    IEnumerator Fade(CanvasGroup g, float to, float duration)
    {
        float from = g.alpha;
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            g.alpha = Mathf.Lerp(from, to, time / duration);
            yield return null;
        }
        g.alpha = to;
    }
}