using UnityEngine;

public class PongPaddleController : MonoBehaviour
{

        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private KeyCode _upInput; //variable was orignally typed as float ???????????
        [SerializeField] private KeyCode _downInput;


        [SerializeField] private  float _paddleSpeed;
      


        private void FixedUpdate()
        {
            Vector3 currentVelocity = Vector3.zero;
          
                if (Input.GetKey(KeyCode.S))
                {
                     currentVelocity += _paddleSpeed * Vector3.down;
                   // currentVelocity.y = 10 * Vector3.down;
                }

                if (Input.GetKey(_upInput))
                {
                    currentVelocity += _paddleSpeed * Vector3.up;
                    //currentVelocity.y = 10 * Vector3.up;
                    
                }

            _rigidbody.linearVelocity = currentVelocity;
        }


    // // Start is called once before the first execution of Update after the MonoBehaviour is created
    // void Start()
    // {
        
    // }

    // // Update is called once per frame
    // void Update()
    // {
        
    // }
}
