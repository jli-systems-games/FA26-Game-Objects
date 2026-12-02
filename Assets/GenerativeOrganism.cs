using UnityEngine;

public class GenerativeOrganism : MonoBehaviour
{
    public int rings = 24;
    public int resolution = 120;
    public float radius = 2f;
    public float distortion = 0.35f;
    public float speed = 0.8f;

    private LineRenderer[] lines;
    private Material lineMaterial;

    void Start()
    {
        lines = new LineRenderer[rings];

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");

        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        lineMaterial = new Material(shader);

        for (int i = 0; i < rings; i++)
        {
            GameObject ring = new GameObject("Ring_" + i);
            ring.transform.SetParent(transform, false);

            LineRenderer lr = ring.AddComponent<LineRenderer>();
            lr.useWorldSpace = false;
            lr.loop = true;
            lr.positionCount = resolution;
            lr.widthMultiplier = 0.018f;
            lr.material = new Material(lineMaterial);

            lines[i] = lr;
        }

        Camera cam = Camera.main;

        if (cam != null)
        {
            cam.transform.position = new Vector3(0, 1, -8);
            cam.transform.LookAt(transform.position);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.025f, 0.02f, 0.04f);
        }
    }

    void Update()
    {
        float t = Time.time * speed;
        float awakening = Mathf.SmoothStep(
            0.08f, 1f, Mathf.Clamp01(Time.timeSinceLevelLoad / 5f)
        );

        for (int i = 0; i < rings; i++)
        {
            float v = (i + 1f) / (rings + 1f);
            float phi = v * Mathf.PI;

            for (int j = 0; j < resolution; j++)
            {
                float theta = j * Mathf.PI * 2f / resolution;

                float wave = Mathf.Sin(theta * 5f + phi * 8f + t)
                           * Mathf.Sin(phi * 4f - t);

                float r = radius + wave * distortion;
                r *= 1f + 0.08f * Mathf.Sin(t * 2f);
                r *= awakening;

                float x = r * Mathf.Sin(phi) * Mathf.Cos(theta);
                float y = r * Mathf.Cos(phi);
                float z = r * Mathf.Sin(phi) * Mathf.Sin(theta);

                lines[i].SetPosition(j, new Vector3(x, y, z));
            }

            Color organicColor = Color.HSVToRGB(
                Mathf.Repeat(v * 0.45f + t * 0.025f + 0.65f, 1f),
                0.75f, 1f
            );

            lines[i].material.color = Color.Lerp(
                Color.white, organicColor,
                Mathf.Clamp01((Time.timeSinceLevelLoad - 4f) / 8f)
            );
        }

        transform.Rotate(8f * Time.deltaTime,
                         15f * Time.deltaTime, 0);
    }
}
