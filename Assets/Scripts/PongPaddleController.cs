using UnityEngine;

public class PongPaddleController : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private float _paddleSpeed;
    [SerializeField] private KeyCode _downInput;
    [SerializeField] private KeyCode _upInput;
    
    private void FixedUpdate()
    {
        // Use a composite instead of directly setting it.
        Vector3 currentVelocity = Vector3.zero;
        if (Input.GetKey(_downInput))
        {
            currentVelocity += _paddleSpeed * Vector3.down;
        }
        if (Input.GetKey(_upInput))
        {
            currentVelocity += _paddleSpeed * Vector3.up;
        }

        _rigidbody.linearVelocity = currentVelocity;
    }
}
