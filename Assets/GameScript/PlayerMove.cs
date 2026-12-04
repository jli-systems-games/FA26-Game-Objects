using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed;
    private Animator animator;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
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

        Vector3 move = new Vector3(horizontal, vertical, 0);

        transform.position += move.normalized * speed * Time.deltaTime;

        if (vertical > 0)
        {
            animator.SetInteger("Direction", 1);
        }
        else if (vertical < 0)
        {
            animator.SetInteger("Direction", 4);
        }
        else if (horizontal < 0)
        {
            animator.SetInteger("Direction", 2);
        }
        else if (horizontal > 0)
        {
            animator.SetInteger("Direction", 3);
        }
        else
        {
            animator.SetInteger("Direction", 0);
        }
    }
}