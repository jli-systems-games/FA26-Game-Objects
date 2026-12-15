using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    public GameObject foodPrefab;
    public GameObject badFoodPrefab;
    public float spawnInterval = 0.1f;

    public float level1Speed = 2f;
    public float level2Speed = 5f;
    public float level3Speed = 8f;

    public float badFoodChance = 0.3f;

    GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();

        InvokeRepeating("SpawnFood", 1f, spawnInterval);
    }

    void SpawnFood()
    {
        // Stop spawning when game is over
        if (gameManager == null || !gameManager.isPlaying)
        {
            return;
        }

        GameObject selectedFood = foodPrefab;
        float currentSpeed = level1Speed;

        // Choose food based on level
        if (gameManager.currentLevel == 1)
        {
            currentSpeed = level1Speed;
        }
        else if (gameManager.currentLevel == 2)
        {
            currentSpeed = level2Speed;
        }
        else if (gameManager.currentLevel == 3)
        {
            currentSpeed = level3Speed;

            int randomFood = Random.Range(0f, 1f) < badFoodChance ? 1 : 0;

            if (randomFood == 0)
            {
                selectedFood = foodPrefab;
            }
            else
            {
                selectedFood = badFoodPrefab;
            }
        }



        Camera cam = Camera.main;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float foodHalfWidth = selectedFood.GetComponent<SpriteRenderer>().bounds.size.x / 2;
        float foodHalfHeight = selectedFood.GetComponent<SpriteRenderer>().bounds.size.y / 2;

        float randomX = Random.Range(
            cam.transform.position.x - halfWidth + foodHalfWidth,
            cam.transform.position.x + halfWidth - foodHalfWidth
        );

        float startY = cam.transform.position.y + halfHeight + foodHalfHeight;

        Vector3 spawnPosition = new Vector3(randomX, startY, 0);

        GameObject newFood = Instantiate(selectedFood, spawnPosition, Quaternion.identity);

        FoodMovement movement = newFood.GetComponent<FoodMovement>();

        if (movement != null)
        {
            movement.fallSpeed = currentSpeed;
        }
    }
}
