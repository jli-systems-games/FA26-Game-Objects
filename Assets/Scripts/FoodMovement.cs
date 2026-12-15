using UnityEngine;

public class FoodMovement : MonoBehaviour
{
    public float fallSpeed = 5f;
    public bool isBadFood = false;
    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Player"))
        {
            ScoreManager manager = FindFirstObjectByType<ScoreManager>();
            FoodSoundManager soundManager = FindFirstObjectByType<FoodSoundManager>();

            if (isBadFood)
            {
                if (manager != null)
                {
                    manager.MinusScore();
                }
                if (soundManager != null)
                {
                    soundManager.PlayBadFoodSound();
                }

            }
            else
            {
                if (manager != null)
                {
                    manager.AddScore();
                }

                if (soundManager != null)
                {
                    soundManager.PlayGoodFoodSound();
                }
            }

            Destroy(gameObject);
        }
    }
}