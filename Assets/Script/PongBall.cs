using System;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.Events;

public class PongBall : MonoBehaviour
{

    [SerializeField] private Rigidbody rb;

    private UnityEvent ReachedP1Goal;
    private UnityEvent ReachedP2Goal;

    public void ResetBall()
    {
        rb.linearVelocity = Vector3.zero;
        bool isLeft = UnityEngine.Random.Range(0,2) > .5;
        float horizontalSpeed = 10;
        if (isLeft)
        {
            horizontalSpeed = -horizontalSpeed;
        }
    }
    rb.linearVelocity = new Vector3(horizontalSpeed, 0, 0);

    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("P1Goal"))
        {
            ReachedP1Goal?.Invoke();
        }
        else if(other.gameObject.CompareTag("P2Goal"))
        {
            ReachedP2Goal?.Invoke();
        }
    }

    }


