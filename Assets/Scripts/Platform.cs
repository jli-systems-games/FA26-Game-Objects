using UnityEngine;

public class Platform : MonoBehaviour
{
    public GameObject targetObject; // Drag your object here in the Inspector
    public float rotateSpeed = 150f;

    private bool isRotatingLeft = false;
    private bool isRotatingRight = false;

    void Update()
    {
        if (isRotatingLeft)
        {
            // Rotates on Z-axis (2D). For 3D Y-axis, use: (0, -rotateSpeed * Time.deltaTime, 0)
            targetObject.transform.Rotate(0,rotateSpeed * Time.deltaTime, 0);
        }

        if (isRotatingRight)
        {
            // Rotates on Z-axis (2D). For 3D Y-axis, use: (0, rotateSpeed * Time.deltaTime, 0)
            targetObject.transform.Rotate(0, -rotateSpeed * Time.deltaTime, 0);
        }
    }

    // Call these from Event Trigger
    public void StartRotateLeft() { isRotatingLeft = true; }
    public void StopRotateLeft() { isRotatingLeft = false; }

    public void StartRotateRight() { isRotatingRight = true; }
    public void StopRotateRight() { isRotatingRight = false; }
}


