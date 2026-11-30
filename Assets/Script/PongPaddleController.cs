using UnityEngine;

public class PongPaddleController : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float paddleSpeed;
    [SerializeField] private KeyCode downInput;
    [SerializeField] private KeyCode upInput;
    
    private void FixedUpdate()
    {
        // Use a composite instead of directly setting it.
        Vector3 currentVelocity = Vector3.zero;
        if (Input.GetKey(downInput))
        {
            currentVelocity += paddleSpeed * Vector3.down;
        }
        if (Input.GetKey(upInput))
        {
            currentVelocity += paddleSpeed * Vector3.up;
        }

        rb.linearVelocity = currentVelocity;
    }
}