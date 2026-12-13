using UnityEngine;

public class FoodMovement : MonoBehaviour
{
    public float fallSpeed = 5f;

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
                manager.AddScore();
            }

            Destroy(gameObject);
        }
    }
}