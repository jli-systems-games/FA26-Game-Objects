using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
public class PongBall : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Rigidbody _rigidbody;
    public UnityEvent ReachedP1Goal;
    public UnityEvent ReachedP2Goal;
    private Vector3 startingPosition;

    private int[] _verticalSpeeds = new int[] { -15, -10, -5, 0, 5, 10, 15};


    public void ResetBall()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        bool isleft = UnityEngine.Random.Range(0, 2) > 5;
        float horizontalspeed = 10;
        if (isleft)
        {
            horizontalspeed = -horizontalspeed;
        }
        int randomVerticalIndex = Random.Range(0, _verticalSpeeds.Length);
        float verticalSpeed = _verticalSpeeds[randomVerticalIndex];
        _rigidbody.linearVelocity = new Vector3(horizontalspeed, verticalSpeed, 0);
        _rigidbody.position = startingPosition;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("P1"))
            {
            ReachedP1Goal.Invoke();
            ResetBall();
            }

        if (other.gameObject.CompareTag("P2"))
            {
            ReachedP2Goal.Invoke();
            ResetBall();
        }

        if (other.gameObject.CompareTag("Paddle"))
        {
            Vector3 currentVelocity = _rigidbody.linearVelocity;
            _rigidbody.linearVelocity = new Vector3(-currentVelocity.x, currentVelocity.y, currentVelocity.z);
            Debug.Log("HitPaddle");
        }

        else {
            Vector3 currentVelocity = _rigidbody.linearVelocity;
            _rigidbody.linearVelocity = new Vector3(currentVelocity.x, -currentVelocity.y, currentVelocity.z);
        }
    }
}
