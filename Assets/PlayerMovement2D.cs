using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerMovement2D : MonoBehaviour
{
    public float moveSpeed = 4f;

    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private Vector2 input;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        if (playerCollider == null)
        {
            BoxCollider2D box = gameObject.AddComponent<BoxCollider2D>();
            RectTransform rect = GetComponent<RectTransform>();
            Vector2 size = rect != null ? rect.rect.size : Vector2.one;
            box.size = size.x > 0f && size.y > 0f ? size : Vector2.one;
            playerCollider = box;
        }

        // MovePosition only respects maze walls when the player is a simulated dynamic body
        // with its own non-trigger 2D collider.
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.simulated = true;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        playerCollider.enabled = true;
        playerCollider.isTrigger = false;
    }

    private void Update()
    {
        input = new Vector2(
            Input.GetAxisRaw("Horizontal"), // A/D 或方向键
            Input.GetAxisRaw("Vertical")    // W/S 或方向键
        ).normalized;
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + input * moveSpeed * Time.fixedDeltaTime);
    }
}
