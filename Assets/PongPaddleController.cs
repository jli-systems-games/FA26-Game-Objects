using Unity.VisualScripting;
using UnityEngine;

public class PongPaddleController : MonoBehaviour
{
    [SerializeField] private Rigidbody rigidbody;
    [SerializeField] private float paddleSpeed;
    [SerializeField] private KeyCode downInput;
    [SerializeField] private KeyCode upInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void FixedUpdate()
    {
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