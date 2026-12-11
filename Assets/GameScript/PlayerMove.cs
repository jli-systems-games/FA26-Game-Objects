using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    public RuntimeAnimatorController walkController;

    private Rigidbody2D body;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector2 move;

    public void BeginWalking(Vector3 startPosition)
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        animator.runtimeAnimatorController = walkController;
        animator.applyRootMotion = false;
        animator.speed = 0f;
        animator.Play("Base Layer.WalkAni", 0, 0f);
        animator.Update(0f);

        body.position = new Vector2(startPosition.x, startPosition.y);
        body.linearVelocity = Vector2.zero;

        spriteRenderer.flipX = false;
        move = Vector2.zero;

        enabled = true;
    }

    void Update()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.A)) horizontal -= 1f;
        if (Input.GetKey(KeyCode.D)) horizontal += 1f;
        if (Input.GetKey(KeyCode.W)) vertical += 1f;
        if (Input.GetKey(KeyCode.S)) vertical -= 1f;

        move = new Vector2(horizontal, vertical).normalized;

        if (horizontal < 0f)
            spriteRenderer.flipX = true;

        if (horizontal > 0f)
            spriteRenderer.flipX = false;

        animator.speed = move == Vector2.zero ? 0f : 1f;
    }

    void FixedUpdate()
    {
        body.linearVelocity = move * speed;
    }

    void OnDisable()
    {
        move = Vector2.zero;

        if (body != null)
            body.linearVelocity = Vector2.zero;

        if (animator != null)
            animator.speed = 0f;
    }
}