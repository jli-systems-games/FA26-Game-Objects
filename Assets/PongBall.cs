using System.Runtime.CompilerServices;
using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.Events;

public class PongBall : MonoBehaviour
{
    public void ResetBall()
    {
        [SerializeField] private Rigidbody _rigidbody;

    public UnityEvent ReachedP1Goal;
    public UnityEvent ReachedP2Goal;

    public void ResetBall();

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("P1"))
        {
            ReachedP1Goal.Invoke();
            ResetBall();
        }
        Vector3 currentVelocity = _rigidbody.linearVelocity;
        if (other.gameObject.CompareTag("Paddle"))
        {
            int randomVerticalIndex = Random.Range(0, _verticalSpeeds.Length);
            float verticalSpeed = _verticalSpeeds[randomVerticalIndex];
            _rigidbody.linearVelocity = new Vector3(
            -currentVelocity.x,
            -currentVelocity.y,
            cerrentVelocity.z);
        }
    }
        _rigidbody.linearVelocity = Vector3.zero;
        bool isLeft = UnityEngine.Random.Range(0, 2) > .5;
        float horizontalSpeed = 10;
        if (isLeft)
        {
            horizontalSpeed = -horizontalSpeed;
        }

        _rigidbody.linearVelocity = new Vector3(horizontalSpeed, 0, 0);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
