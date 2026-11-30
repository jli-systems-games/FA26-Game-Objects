using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;

public class PongPaddleController : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private float _paddleSpeed;
    [SerializeField] KeyCode _downInput;
    [SerializeField] KeyCode _upInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void FixedUpdate()
    {
        Vector3 currentVelocity = Vector3.zero;
        if (Input.GetKey(_downInput))
        {
            currentVelocity = _paddleSpeed * Vector3.down;
        }
        if (Input.GetKey(_upInput))
        {
            currentVelocity = _paddleSpeed * Vector3.up;
        }
        _rigidbody.linearVelocity = currentVelocity;
    }

    // Update is called once per frame
}
