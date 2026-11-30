using UnityEngine;
using UnityEngine.Events;

public class PongBall : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;

    public UnityEvent ReachedP1Goal;
    public UnityEvent ReachedP2Goal;

    private Vector3 _startingPosition;

    private int[] _verticalSpeeds = new[] { -30, -20, -10, 0, 10, 20, 30 };

    // Sets what the default starting position _startingPosition
    public void SetBallStartingPosition(Vector3 startingPosition)
    {
        _startingPosition = startingPosition;
    }
    
    // Resets the ball's position to the starting position and picks a random left/right
    public void ResetBall()
    {
        // Resets the actual velocity
        _rigidbody.linearVelocity = Vector3.zero;
        // This generates a 0 or 1
        // Depending on it being 0 or 1 i determine if it is left or not.
        bool isLeft = UnityEngine.Random.Range(0, 2) > .5;
        float horizontalSpeed = 10; // positive is to the right, negative is left
        if (isLeft)
        {
            // if we are above .5 and therefore "left" we flip the speed to 
            // go left
            horizontalSpeed = -horizontalSpeed;
        }
        // Set a random vertical velocity
        int randomVerticalIndex = Random.Range(0,_verticalSpeeds.Length);
        float verticalSpeed = _verticalSpeeds[randomVerticalIndex];
        
        // Set the linear velocity to go left
        _rigidbody.linearVelocity = new Vector3(horizontalSpeed, verticalSpeed, 0);
        
        _rigidbody.position = _startingPosition;

    }

    private void OnTriggerEnter(Collider other)
    {
        // Scoring conditions first
        if (other.gameObject.CompareTag("P1"))
        {
            // This is the ball entering the left side
            // so P2 is scoring
            ReachedP1Goal.Invoke(); // Alert that p2 scored
            ResetBall();
        }
        // on scoring zone, trigger the events from above
        if (other.gameObject.CompareTag("P2")) 
        {
            ReachedP2Goal.Invoke(); // Alert that p1 scored
            ResetBall();
        }
        
        // Now basic paddle collision
        Vector3 currentVelocity = _rigidbody.linearVelocity;
        // this pattern should end in
        // _rigidbody.linearVelocity = (modified)currentVelocity;
        // This should flip the ball's velocity horizontally
        // potentially vertically
        if (other.gameObject.CompareTag("Paddle"))
        {
            // Set a random vertical velocity
            int randomVerticalIndex = Random.Range(0,_verticalSpeeds.Length);
            float verticalSpeed = _verticalSpeeds[randomVerticalIndex];
            _rigidbody.linearVelocity = new Vector3(
                -currentVelocity.x, // flip x
                verticalSpeed, // flip y
                currentVelocity.z);
        }
        // This is to flip the bounce on the bottom and top surface,
        // this lower one only flips the vertical velocity
        else
        {
            _rigidbody.linearVelocity = new Vector3(
                currentVelocity.x,
                -currentVelocity.y, // flip y
                currentVelocity.z);
        }
        
    }
}
