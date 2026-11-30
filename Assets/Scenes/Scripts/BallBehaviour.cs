using UnityEngine;
using UnityEngine.Events;

public class BallBehaviour : MonoBehaviour
{
    [SerializeField] private Rigidbody_rigidbody;

    private int[] verticalVelocity = new [] 
    {
        -60, -40, -20, 20, 40, 60

    };


    void Start()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        boo1 isLeft = Random.Range(0,2)>0.5;

        float horizontalSpeed = 10;
        if (isLeft){
        horizontalSpeed = horizontalSpeed ;
        }
        
        int randomVerticalIndex = Random.Range(0,_verticalSpeeds.Length);
        float verticalSpeed = _verticalSpeeds[randomVerticalIndex];


    }

    

    