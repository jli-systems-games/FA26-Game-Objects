using UnityEngine;

public class lunaMovement : MonoBehaviour
{
    public Transform sphereSpawn;
    public GameObject spherePrefab;

    public float speed = 2f;
    public float distance = 5f;

    public float checkInterval = 2f;
    private float timer = 0f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Automatic left and right movement
        float newX = startPosition.x + Mathf.Sin(Time.time * speed) * distance;

        transform.position = new Vector3(
            newX,
            startPosition.y,
            startPosition.z
        );

        // Spawn prefab every 2 seconds
        timer += Time.deltaTime;

        if (timer >= checkInterval)
        {
            Instantiate(spherePrefab, sphereSpawn.position, sphereSpawn.rotation);
            timer = 0f;
        }
    }
}
