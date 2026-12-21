using UnityEngine;

public class ComfortGrow : MonoBehaviour
{
    public Attachment attachment;
    public int side = -1;
    public float grow = 0.3f;

    Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale;
    }

    void Update()
    {
        float r = attachment.Ratio(side);
        transform.localScale = startScale * (1f + grow * r);
    }
}