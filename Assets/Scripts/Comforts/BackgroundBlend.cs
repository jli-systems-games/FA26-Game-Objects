using UnityEngine;

public class BackgroundBlend : MonoBehaviour
{
    public PullMotion motion;
    public Color colorA = new Color32(0x19, 0x3B, 0x45, 255);
    public Color colorB = new Color32(0x39, 0x26, 0x30, 255);

    Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        float t = Mathf.Clamp01((motion.x + 1f) / 2f);
        cam.backgroundColor = Color.Lerp(colorA, colorB, t);
    }
}