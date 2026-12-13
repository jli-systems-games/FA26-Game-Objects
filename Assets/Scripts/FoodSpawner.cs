using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    public GameObject foodPrefab;
    public float spawnInterval = 1.5f;

    void Start()
    {
        InvokeRepeating("SpawnFood", 1f, spawnInterval);
    }

    void SpawnFood()
    {
        Camera cam = Camera.main;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float foodHalfWidth = foodPrefab.GetComponent<SpriteRenderer>().bounds.size.x / 2;
        float foodHalfHeight = foodPrefab.GetComponent<SpriteRenderer>().bounds.size.y / 2;

        float randomX = Random.Range(
            cam.transform.position.x - halfWidth + foodHalfWidth,
            cam.transform.position.x + halfWidth - foodHalfWidth
        );

        float startY = cam.transform.position.y + halfHeight + foodHalfHeight;

        Vector3 spawnPosition = new Vector3(randomX, startY, 0);

        Instantiate(foodPrefab, spawnPosition, Quaternion.identity);
    }
}
