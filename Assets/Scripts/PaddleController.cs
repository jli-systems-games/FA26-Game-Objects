using UnityEngine;

public class PaddleController : MonoBehaviour
{

    //Rigidbody settings non-kinematic, interpolate, continuous
    [SerializeField] private Rigidbody _paddleRigidbody;
    [SerializeField] private float _movementSpeed = 10;
    [SerializeField] private KeyCode _upKey;
    [SerializeField] private KeyCode _downKey;
    
    
    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 movementDirection = Vector3.zero;
        if (Input.GetKey(_downKey))
        {
            movementDirection += Vector3.down;
        }

        if (Input.GetKey(_upKey))
        {
            movementDirection += Vector3.up;
        }

        _paddleRigidbody.linearVelocity = movementDirection * _movementSpeed;
    }
}
