using UnityEngine;

public class VisionOverlay : MonoBehaviour
{
    [SerializeField] float fadeSpeed = 4f;

    SpriteRenderer[] renderers;
    float[] baseAlpha;
    float visibility;

    void Awake()
    {

        renderers = GetComponentsInChildren<SpriteRenderer>(true);


        baseAlpha = new float[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            baseAlpha[i] = renderers[i].color.a;

        visibility = BeeVision.IsOn ? 1f : 0f;
        Apply();
    }

    void Update()
    {
        float target = BeeVision.IsOn ? 1f : 0f;
        if (Mathf.Approximately(visibility, target)) return;

        visibility = Mathf.MoveTowards(visibility, target, fadeSpeed * Time.deltaTime);
        Apply();
    }

    void Apply()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            Color c = renderers[i].color;
            c.a = baseAlpha[i] * visibility;
            renderers[i].color = c;
        }
    }
}