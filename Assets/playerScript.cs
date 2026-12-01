using UnityEngine;

public class characterScript : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float mouseSensitivity = 2f;
    public Transform camera;

    public float sprintSpeed = 10f;
    public float jump = 6f;

    public bool gameStarted = false;

    Rigidbody rb;
    float currentAngle;
    bool jumped;
    float jumpTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.maxDepenetrationVelocity = 2f;
    }

    void Update()
    {
        // Only lock mouse while playing
        if (gameStarted)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Camera movement
        if (gameStarted)
        {
            float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
            float my = Input.GetAxis("Mouse Y") * mouseSensitivity;

            transform.Rotate(0f, mx, 0f);

            currentAngle = Mathf.Clamp(
                currentAngle - my, -80f, 80f
            );

            camera.localRotation =
                Quaternion.Euler(currentAngle, 0f, 0f);

            if (Input.GetKeyDown(KeyCode.Space))
            {
                jumped = true;
            }
        }
    }

    void FixedUpdate()
    {
        if (!gameStarted)
        {
            return;
        }

        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        Vector3 move =
            transform.right * x + transform.forward * y;

        if (move.sqrMagnitude > 1f)
        {
            move.Normalize();
        }

        float speed = Input.GetKey(KeyCode.LeftShift)
            ? sprintSpeed : moveSpeed;

        Vector3 v = move * speed;
        v.y = rb.linearVelocity.y;

        if (jumped)
        {
            v.y = jump;
        }

        jumpTimer -= Time.fixedDeltaTime;
        jumped = false;

        rb.linearVelocity = v;
    }

    public bool IsGrounded()
    {
        return Physics.SphereCast(
            transform.position,
            0.4f,
            Vector3.down,
            out _,
            0.7f
        );
    }
}