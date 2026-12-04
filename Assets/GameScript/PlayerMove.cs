using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed;

    private Animator animator;
    private RectTransform rect;

    private bool facingRight = true;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        rect = GetComponent<RectTransform>();
    }

    void Update()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.W))
        {
            vertical += 1f;
        }

        if (Input.GetKey(KeyCode.S))
        {
            vertical -= 1f;
        }

        if (Input.GetKey(KeyCode.A))
        {
            horizontal -= 1f;
        }

        if (Input.GetKey(KeyCode.D))
        {
            horizontal += 1f;
        }

        Vector2 move = new Vector2(horizontal, vertical);

        rect.anchoredPosition += move.normalized * speed * Time.deltaTime;

        // Remember the player's direction
        if (horizontal < 0)
        {
            facingRight = false;
        }
        else if (horizontal > 0)
        {
            facingRight = true;
        }

        // Play animation
        if (horizontal == 0 && vertical == 0)
        {
            animator.SetInteger("Direction", 0);
        }
        else if (facingRight)
        {
            animator.SetInteger("Direction", 2);
        }
        else
        {
            animator.SetInteger("Direction", 1);
        }
    }
}