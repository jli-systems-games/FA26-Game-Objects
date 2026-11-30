using System.Runtime.CompilerServices;
using UnityEngine;

public class PongPaddleController : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private float _paddleSpeed;
    [SerializeField] private KeyCode _downInput;
    [SerializeField] private KeyCode _upInput;
   
    private void FixedUpdate ()
    {
        Vector3 currentVelocity = Vector3.zero;
        if (Input.GetKey(_downInput)) ;
        {
            currentVelocity = 10 * Vector3.down;
        }

        if (Input.GetKey(_upInput)) ;
        {
            currentVelocity = 10 * Vector3.down;
        }

        _rigidbody.linearVelocity = currentVelocity;
    }
}