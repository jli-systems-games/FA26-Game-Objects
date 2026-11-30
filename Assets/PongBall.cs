using UnityEngine;
using UnityEngine.Events;

public class PongBall : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;

    public UnityEvent ReachedP1Goal;
    public UnityEvent ReachedP2Goal;

    private Vector3 _startingPosition;

    private int[] _verticalSpeeds = new[] { -30, -20, -10, 0, 10, 20, 30 };

    private void Start()
    {
        ResetBall();
    }

    public void SetBallStartingPosition(Vector3 startingPosition)
    {
        _startingPosition = startingPosition;
    }

    public void ResetBall()
    {
        _rigidbody.linearVelocity = Vector3.zero;

        bool isLeft = UnityEngine.Random.Range(0, 2) > .5;
        float horizontalSpeed = 15;

        if (isLeft)
        {
            horizontalSpeed = -horizontalSpeed;
        }

        int randomVerticalIndex = Random.Range(0, _verticalSpeeds.Length);
        float verticalSpeed = _verticalSpeeds[randomVerticalIndex];

        _rigidbody.position = _startingPosition;
        _rigidbody.linearVelocity =
            new Vector3(horizontalSpeed, verticalSpeed, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("P1"))
        {
            ReachedP1Goal.Invoke();
            ResetBall();
            return;
        }

        if (other.gameObject.CompareTag("P2"))
        {
            ReachedP2Goal.Invoke();
            ResetBall();
            return;
        }

        Vector3 currentVelocity = _rigidbody.linearVelocity;

        if (other.gameObject.CompareTag("Paddle"))
        {
            int randomVerticalIndex = Random.Range(0, _verticalSpeeds.Length);
            float verticalSpeed = _verticalSpeeds[randomVerticalIndex];

            _rigidbody.linearVelocity = new Vector3(
                -currentVelocity.x,
                verticalSpeed,
                currentVelocity.z);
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