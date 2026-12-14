using UnityEngine;

/// <summary>
/// Simple Getting Over It camera: keeps its own angle and distance, smoothly follows the player up and down.
/// Put it on your Main Camera and drag the character into "target".
/// </summary>
public class GOICamera : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.35f;
    public Vector2 screenOffset = new Vector2(0f, 1f); // world units: shift the view a bit above the player

    Vector3 offset, vel;

    void Start()
    {
        if (target) offset = transform.position - target.position;
    }

    void LateUpdate()
    {
        if (!target) return;
        Vector3 want = target.position + offset + new Vector3(screenOffset.x, screenOffset.y, 0f);
        transform.position = Vector3.SmoothDamp(transform.position, want, ref vel, smoothTime);
    }
}
