using UnityEngine;

public class Breathe : MonoBehaviour
{
    public float amount = 0.05f;
    public float speed = 1f;

    Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale;
    }

    void Update()
    {
        float s = 1f + amount * Mathf.Sin(Time.time * speed);
        transform.localScale = startScale * s;
    }
}