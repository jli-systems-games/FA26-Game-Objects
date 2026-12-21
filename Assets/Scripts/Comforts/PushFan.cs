using UnityEngine;

public class PushFan : MonoBehaviour
{
    public PullInput input;

    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        int dir = input.Direction();
        sr.enabled = dir != 0;
        sr.flipX = dir < 0;
    }
}