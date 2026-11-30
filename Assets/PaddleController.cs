using UnityEngine;

public class PaddleController : MonoBehaviour
{
    [SerializeField] private Rigidbody rigidbody;
    [SerializeField] private

    private void FixedUpdate()
    {
        Vector3 currentVelocity = Vector3.zero;
        if (Input.GetKey(KeyCode.S))
        {
            currentVelocity = 10 * Vector3.down;
        }

        _rigidbody.linearVelocity = currentVelocity;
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
