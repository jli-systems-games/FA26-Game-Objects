using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class xyzEnemy : MonoBehaviour
{
    private Rigidbody2D body;
    private Chaseing chase;
    private float speed;
    private float endX;
    private bool alreadyHit;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    public void Setup(Chaseing game, float moveSpeed, float destroyX)
    {
        chase = game;
        speed = moveSpeed;
        endX = destroyX;
        alreadyHit = false;
    }

    void FixedUpdate()
    {
        if (chase == null)
            return;

        if (chase.Finished || body.position.x <= endX)
        {
            Destroy(gameObject);
            return;
        }

        body.MovePosition(body.position + Vector2.left * speed * Time.fixedDeltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (chase == null || alreadyHit || chase.Finished)
            return;

        if (other.GetComponentInParent<RunPlayer>() != null)
        {
            alreadyHit = true;
            chase.HitObstacle();
        }
    }
}