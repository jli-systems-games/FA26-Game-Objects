using UnityEngine;
using UnityEngine.Events;

public class PongBall : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    public UnityEvent ReachedP1Goal = new UnityEvent();
    public UnityEvent ReachedP2Goal = new UnityEvent();
    private Vector3 startingPosition;
    private int[] verticalSpeeds = new[] { -30, -20, -10, 0, 10, 20, 30 };

    public void SetBallStartingPosition(Vector3 position)
    {
        startingPosition = position;
    }

    public void ResetBall()
    {
        rb.linearVelocity = Vector3.zero;
        bool isLeft = Random.Range(0, 2) > .5;
        float horizontalSpeed = 10;

        if (isLeft)
        {
            horizontalSpeed = -horizontalSpeed;
        }

        int randomVerticalIndex = Random.Range(0, verticalSpeeds.Length);
        float verticalSpeed = verticalSpeeds[randomVerticalIndex];

        rb.linearVelocity = new Vector3(horizontalSpeed, verticalSpeed, 0);
        rb.position = startingPosition;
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

        Vector3 currentVelocity = rb.linearVelocity;

        if (other.gameObject.CompareTag("Paddle"))
        {
            int randomVerticalIndex = Random.Range(0, verticalSpeeds.Length);
            float verticalSpeed = verticalSpeeds[randomVerticalIndex];

            rb.linearVelocity = new Vector3(-currentVelocity.x, verticalSpeed, currentVelocity.z);
        }
        else
        {
            rb.linearVelocity = new Vector3( currentVelocity.x, -currentVelocity.y, currentVelocity.z);
        }
    }
}