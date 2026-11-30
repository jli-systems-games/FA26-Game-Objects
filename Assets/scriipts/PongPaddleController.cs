using UnityEngine;

public class PongPaddleController : MonoBehaviour
{

        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private Rigidbody _upInput;
        [SerializeField] private  float _paddleSpeed;
        


        private Vector3 FixedUpdate()
        {
            Vector3 currentVelocity = Vector3.zero
          
                if (Input.GetKey(KeyCode.S))
                {
                   // currentVelocity.y = 10 * Vector3.down;
                }

                if (Input.GetKey(_upInput))
                {
                    //currentVelocity.y = 10 * Vector3.up;
                    
                }

        _rigidbody.linearVelocity - currentVelocity;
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
