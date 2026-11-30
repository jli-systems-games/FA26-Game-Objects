using UnityEngine;

public class PongPaddleController : MonoBehaviour
{
    [SerializeField] private float paddleSpeed;
    [SerializeField] private KeyCode downInput;
    [SerializeField] private KeyCode upInput;

    private Rigidbody paddleRb;
    void Start()
    {
        paddleRb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        Vector3 currentVelocity = Vector3.zero;
        if (Input.GetKey(downInput))
        {
            currentVelocity += paddleSpeed * Vector3.down;
        }
        if (Input.GetKey(upInput))
        {
            currentVelocity += paddleSpeed * Vector3.up;
        }
        paddleRb.linearVelocity = currentVelocity;
    }
}
