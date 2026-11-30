using UnityEngine;
using UnityEngine.Events;

public class PongBall : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private float _speed = 10f;

    public UnityEvent ReachedP1Goal;
    public UnityEvent ReachedP2Goal;

    private Vector3 _startingPosition;

    private int[] _verticalSpeeds = new[] { -30, -20, -10, 0, 10, 20, 30 };

    // Sets what the default starting position _startingPosition
    public void SetBallStartingPosition(Transform startingPosition)
    {
        _startingPosition = startingPosition.position;
    }

    // Resets the ball's position to the starting position and picks a random left or right
    public void ResetBall()
    {
        _rigidbody.position = _startingPosition;
        transform.position = _startingPosition;

        // Resets the actual velocity
        _rigidbody.linearVelocity = Vector3.zero;

        // This generates a 0 or 1
        bool isLeft = Random.Range(0, 2) > .5;
        float horizontalSpeed = _speed; // positive is to the right, negative is left
        if (isLeft)
        {
            horizontalSpeed = -horizontalSpeed;
        }

        _rigidbody.linearVelocity = new Vector3(horizontalSpeed, 0, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Scoring conditions first
        // on scoring zone, trigger the events from above
        if (other.gameObject.CompareTag("P1"))
        {
            ReachedP1Goal.Invoke(); // Alert that p2 scored
            ResetBall();
            return;
        }

        if (other.gameObject.CompareTag("P2"))
        {
            ReachedP2Goal.Invoke(); // Alert that p1 scored
            ResetBall();
            return;
        }

        // Now basic paddle collision
        Vector3 currentVelocity = _rigidbody.linearVelocity;

        // This should flip the ball's velocity horizontally and potentially vertically
        if (other.gameObject.CompareTag("Paddle"))
        {
            // Set a random vertical velocity
            int randomVerticalIndex = Random.Range(0, _verticalSpeeds.Length);
            float verticalSpeed = _verticalSpeeds[randomVerticalIndex];

            _rigidbody.linearVelocity = new Vector3(
                -currentVelocity.x,                 // flip x
                -currentVelocity.y + verticalSpeed, // flip y + random vertical
                currentVelocity.z);
        }
        // This is to flip the bounce on the bottom and top surface
        else
        {
            _rigidbody.linearVelocity = new Vector3(
                currentVelocity.x,
                -currentVelocity.y, // flip y
                currentVelocity.z);
        }
    }
}