using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class RunPlayer : MonoBehaviour
{
    public Chaseing chase;
    public Animator playerAnimator;

    public float jumpHeight = 4f;

    [Min(0.01f)]
    public float jumpDuration = 1.5f;

    [Range(0.1f, 1f)]
    public float downHeightRatio = 0.5f;

    private Rigidbody2D body;
    private BoxCollider2D hitbox;
    private Vector2 standingSize;
    private Vector2 standingOffset;

    private float groundY;
    private float jumpTime;

    private bool jumping;
    private bool crouching;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<BoxCollider2D>();

        if (playerAnimator == null)
            playerAnimator = GetComponentInChildren<Animator>();

        groundY = body.position.y;
        standingSize = hitbox.size;
        standingOffset = hitbox.offset;
    }

    void Update()
    {
        if (chase.Paused)
            return;

        if (chase.Finished)
        {
            if (jumping)
                Land();

            SetCrouch(false);
            return;
        }

        if (jumping)
            return;

        SetCrouch(Input.GetKey(KeyCode.DownArrow));

        if (!crouching && Input.GetKeyDown(KeyCode.UpArrow))
        {
            jumpTime = 0f;
            jumping = true;
            playerAnimator.enabled = false;
        }
    }

    void FixedUpdate()
    {
        if (!jumping || chase.GameplayBlocked)
            return;

        jumpTime += Time.fixedDeltaTime;

        if (jumpTime >= jumpDuration)
        {
            Land();
            return;
        }

        float t = jumpTime / jumpDuration;
        float height = 4f * jumpHeight * t * (1f - t);

        body.MovePosition(
            new Vector2(body.position.x, groundY + height)
        );
    }

    void Land()
    {
        jumping = false;
        body.position = new Vector2(body.position.x, groundY);

        playerAnimator.enabled = true;
        playerAnimator.Play("Base Layer.Chasing", 0, 0f);
    }

    void SetCrouch(bool value)
    {
        if (crouching == value)
            return;

        crouching = value;

        float height = crouching
            ? standingSize.y * downHeightRatio
            : standingSize.y;

        float offsetY =
            standingOffset.y -
            (standingSize.y - height) / 2f;

        hitbox.size = new Vector2(standingSize.x, height);
        hitbox.offset = new Vector2(standingOffset.x, offsetY);

        string state = crouching
            ? "Base Layer.Down"
            : "Base Layer.Chasing";

        playerAnimator.Play(state, 0, 0f);
    }
}