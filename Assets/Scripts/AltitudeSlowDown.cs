
using UnityEngine;

public class AltitudeSlowDown : MonoBehaviour
{
    [Header("Speed Settings")]
    public float maxSpeed = 8f;
    public float minSpeed = 2f;

    [Header("Height Thresholds")]
    public float minHeight = 0f;
    public float maxHeight = 50f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Get input
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // Convert current Y position into a 0.0 to 1.0 value
        float heightRatio = Mathf.InverseLerp(minHeight, maxHeight, transform.position.y);

        // Smoothly scale speed from maxSpeed down to minSpeed
        float currentSpeed = Mathf.Lerp(maxSpeed, minSpeed, heightRatio);

        // Apply movement on X and Y axes
        Vector3 movement = new Vector3(moveX, moveY, 0f).normalized * currentSpeed;

        // Move using Rigidbody physics
        rb.MovePosition(rb.position + movement * Time.fixedDeltaTime);
    }
}
