using UnityEngine;
using UnityEngine.Events;

public class PongBall : MonoBehaviour
{
    public UnityEvent ReachedP1Goal;
    public UnityEvent ReachedP2Goal;
    private Vector3 _startingPosition;
    private int[] _verticalSpeeds = new[]
    {
        -30, -20, -10, 0, 10, 20, 30
    };
    [SerializeField]private Rigidbody _rigidbody;
    public void SetBallPosition(Vector3 startingPosition)
    {_startingPosition = startingPosition;
        
    }
    public void ResetBall()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        bool isLeft = UnityEngine.Random.Range(0,2) > .5;
        float horizontalSpeed = 7;
        if (isLeft)
        {
            horizontalSpeed = -horizontalSpeed;
        }
        _rigidbody.linearVelocity = new Vector3(horizontalSpeed, 0, 0);
        int randomVerticalIndex =  Random.Range(0, _verticalSpeeds.Length);
        float verticalSpeeds = _verticalSpeeds[randomVerticalIndex];
        _rigidbody.position = _startingPosition;
    }

    

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("p1"))
        {
            ReachedP1Goal.Invoke();
            ResetBall();
        }
        if (other.gameObject.CompareTag("p2"))
        {
            ReachedP2Goal.Invoke();
            ResetBall();
        }

        Vector3 currentVelocity = _rigidbody.linearVelocity;
        if(other.gameObject.CompareTag("Paddle"))
        {
             int randomVerticalIndex =  Random.Range(0, _verticalSpeeds.Length);
            float verticalSpeed = _verticalSpeeds[randomVerticalIndex];
            _rigidbody.linearVelocity = new Vector3(
                -currentVelocity.x,
                verticalSpeed,
                currentVelocity.z
            );
        }
        else
        {
             _rigidbody.linearVelocity = new Vector3(
                currentVelocity.x,
                -currentVelocity.y,
                currentVelocity.z);
        }
    }
}
