using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerMove : MonoBehaviour
{
    public MazeGrid grid;
    public MedoBox MBox;

    public float moveSpeed = 5f;
    public float moveInterval = 1f;

    private Rigidbody2D rb;
    private Animator anim;
    private AudioSource shout;

    private Vector2Int currentCell;
    private bool moving;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        shout = GetComponent<AudioSource>();

        currentCell = grid.PrepareBody(rb);
        MBox.Register(rb, currentCell);

        anim.SetFloat("Horiz", 0);
        anim.SetFloat("Vert", 0);
        anim.SetFloat("LastH", 0);
        anim.SetFloat("LastV", -1);
    }

    void Update()
    {
        if (moving)
            return;

        int x = (int)Input.GetAxisRaw("Horizontal");
        int y = (int)Input.GetAxisRaw("Vertical");

        if (x != 0)
            y = 0;

        Vector2Int direction = new Vector2Int(x, y);

        if (direction == Vector2Int.zero)
            return;

        Vector2Int next = currentCell + direction;

        if (MBox.TryStep(rb, currentCell, next, true, out bool pushing))
            StartCoroutine(Move(next, direction, pushing));
    }

    IEnumerator Move(Vector2Int next, Vector2Int direction, bool pushing)
    {
        moving = true;

        anim.SetFloat("Horiz", direction.x);
        anim.SetFloat("Vert", direction.y);
        anim.SetFloat("LastH", direction.x);
        anim.SetFloat("LastV", direction.y);

        yield return MBox.MoveStep(rb, next, moveSpeed, pushing);

        currentCell = next;

        anim.SetFloat("Horiz", 0);
        anim.SetFloat("Vert", 0);

        yield return new WaitForSeconds(moveInterval);

        moving = false;
    }

    public void PlayShout()
    {
        if (shout != null)
            shout.Play();
    }
}