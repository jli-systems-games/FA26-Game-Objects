using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RunPlayer : MonoBehaviour
{
    public Chaseing chase;
    public Animator playerAnimator;
    public BoxCollider2D standingCollider;
    public BoxCollider2D downCollider;

    public float jumpHeight = 3.5f;
    public float jumpDuration = 0.8f;

    private Rigidbody2D body;
    private float groundY;
    private float jumpTime;
    private bool jumping;
    private bool crouching;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        groundY = body.position.y;

        standingCollider.enabled = true;
        downCollider.enabled = false;
    }

    void Update()
    {
        if (chase.Finished)
        {
            SetCrouch(false);

            if (jumping)
            {
                jumping = false;
                body.position = new Vector2(body.position.x, groundY);
            }

            return;
        }

        SetCrouch(!jumping && Input.GetKey(KeyCode.DownArrow));

        if (!jumping && !crouching && Input.GetKeyDown(KeyCode.UpArrow))
        {
            jumping = true;
            jumpTime = 0f;
        }
    }

    void FixedUpdate()
    {
        if (!jumping || chase.Finished)
            return;

        jumpTime += Time.fixedDeltaTime;
        float t = Mathf.Clamp01(jumpTime / jumpDuration);
        float height = 4f * jumpHeight * t * (1f - t);

        body.MovePosition(new Vector2(body.position.x, groundY + height));

        if (t >= 1f)
            jumping = false;
    }

    void SetCrouch(bool value)
    {
        if (crouching == value)
            return;

        crouching = value;
        standingCollider.enabled = !crouching;
        downCollider.enabled = crouching;

        string state = crouching ? "Base Layer.Down" : "Base Layer.Chasing";
        playerAnimator.Play(state, 0, 0f);
    }
}