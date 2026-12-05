using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float followSpeed = 5f;
    [SerializeField] Vector2 mapMin = new Vector2(-18f, -13.5f);
    [SerializeField] Vector2 mapMax = new Vector2(18f, 13.5f);

    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        // half of of the camera's width and height
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        // the camera cannot go outside of the map
        float x = Mathf.Clamp(target.position.x, mapMin.x + halfW, mapMax.x - halfW);
        float y = Mathf.Clamp(target.position.y, mapMin.y + halfH, mapMax.y - halfH);

        Vector3 goal = new Vector3(x, y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, goal, followSpeed * Time.deltaTime);
    }
}