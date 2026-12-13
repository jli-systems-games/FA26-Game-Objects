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

            if (manager != null)
            {
                if(isBadFood)
                {
                    manager.MinusScore();
                }
                else
                {
                    manager.AddScore();
                }
            }

            Destroy(gameObject);
        }
    }
}