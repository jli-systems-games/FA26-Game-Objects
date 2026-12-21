using UnityEngine;

public class ShowWithAttachment : MonoBehaviour
{
    public Attachment attachment;
    public int side = -1;
    public float start = 0.2f;

    SpriteRenderer sr;
    Color baseColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
    }

    void Update()
    {
        float r = attachment.Ratio(side);
        float show = Mathf.Clamp01((r - start) / 0.2f);
        Color c = baseColor;
        c.a = baseColor.a * show;
        sr.color = c;
    }
}