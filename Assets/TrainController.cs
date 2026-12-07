using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class TrainController : MonoBehaviour
{
    [Header("Speed limits (world units per second)")]
    [SerializeField, Min(0f)] private float maxForwardSpeed = 3f;
    [SerializeField, Min(0f)] private float maxReverseSpeed = 1f;

    [Header("Speed changes per second")]
    [SerializeField, Min(0f)] private float acceleration = 1f;
    [SerializeField, Min(0f)] private float braking = 2f;
    [SerializeField, Min(0f)] private float coastingDeceleration = 0.1f;

    [Header("Watch this value during Play mode")]
    [SerializeField] private float currentSpeed;

    public float CurrentSpeed => currentSpeed;

    private void Update()
    {
        ReadControls(out bool forward, out bool reverse);

        if (forward && reverse)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, braking * Time.deltaTime);
        }
        else if (forward || reverse)
        {
            float direction = forward ? 1f : -1f;
            bool opposingMovement = currentSpeed * direction < 0f;

            // An opposite input brakes to zero first. Keep holding it
            // to begin accelerating in the other direction next frame.
            float targetSpeed = opposingMovement ? 0f :
                (forward ? maxForwardSpeed : -maxReverseSpeed);
            float changeRate = opposingMovement ? braking : acceleration;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, changeRate * Time.deltaTime);
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, coastingDeceleration * Time.deltaTime);
        }

        transform.position += Vector3.right * currentSpeed * Time.deltaTime;
    }

    private static void ReadControls(out bool forward, out bool reverse)
    {
        forward = false;
        reverse = false;

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        forward = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;
        reverse = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
#elif ENABLE_LEGACY_INPUT_MANAGER
        forward = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
        reverse = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
#endif
    }
}
