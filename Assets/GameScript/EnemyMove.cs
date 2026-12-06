using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class EnemyMove : MonoBehaviour
{
    public MazeGrid grid;
    public Transform player;
    public MedoBox MBox;

    public Animator hearAnim;
    public Animator pearAnim;

    public float moveSpeed = 2f;
    public float moveInterval = 1f;
    public int patrolSteps = 3;
    public float listenTime = 1f;
    public float searchTime = 1f;

    public string frontState = "X F";
    public string backState = "X B";
    public string leftState = "X L";
    public string rightState = "X R";

    public Vector2Int facingDirection = Vector2Int.down;

    private Rigidbody2D rb;
    private Animator anim;
    private EnemyVision vision;

    private Vector2Int currentCell;
    private Vector2Int noiseCell;

    private bool noisePending;
    private bool investigating;
    private bool foundMedo;
    private bool ignoreMedo;

    private bool hearShowing;
    private bool pearShowing;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        vision = GetComponent<EnemyVision>();

        currentCell = grid.PrepareBody(rb);
        MBox.Register(rb, currentCell);

        ChangeDirection(Vector2Int.down);

        hearAnim.Play("Idle");
        pearAnim.Play("Idle");

        StartCoroutine(Behaviour());
    }

    void Update()
    {
        if (noisePending || investigating)
            return;

        if (!Input.GetKeyDown(KeyCode.Space))
            return;

        Vector2Int cell = grid.WorldToCell(player.position);

        foreach (Vector2Int direction in MazeGrid.directions)
        {
            if (grid.HasWall(
                grid.CellToWorld(cell),
                grid.CellToWorld(cell + direction)))
            {
                noiseCell = cell;
                noisePending = true;

                if (foundMedo)
                    ignoreMedo = true;

                foundMedo = false;

                break;
            }
        }
    }

    void LateUpdate()
    {
        if (!vision.canSeeMBox || MBox.AtStart)
            ignoreMedo = false;

        if (MBox.AtStart)
            foundMedo = false;

        bool showPear = foundMedo;
        bool showHear = (noisePending || investigating)
            && !showPear;

        if (showHear != hearShowing)
        {
            hearShowing = showHear;
            hearAnim.Play(showHear ? "Hear" : "Idle", 0, 0f);
        }

        if (showPear != pearShowing)
        {
            pearShowing = showPear;
            pearAnim.Play(showPear ? "Pear" : "Idle", 0, 0f);
        }
    }

    bool CanNoticeMedo()
    {
        return vision.canSeeMBox
            && !MBox.AtStart
            && !ignoreMedo;
    }

    IEnumerator Behaviour()
    {
        yield return null;

        while (true)
        {
            if (noisePending)
            {
                investigating = true;

                yield return Investigate();

                investigating = false;
                foundMedo = false;
            }

            else if (CanNoticeMedo())
                yield return ReturnMBox();

            else
                yield return Patrol();

            yield return null;
        }
    }

    IEnumerator Patrol()
    {
        List<Vector2Int> options = new List<Vector2Int>();

        foreach (Vector2Int direction in MazeGrid.directions)
        {
            if (MBox.CanWalk(currentCell, currentCell + direction))
                options.Add(direction);
        }

        if (options.Count == 0)
            yield break;

        if (options.Count > 1)
            options.Remove(-facingDirection);

        Vector2Int chosen = options[Random.Range(0, options.Count)];

        for (int i = 0; i < patrolSteps; i++)
        {
            if (noisePending || CanNoticeMedo())
                yield break;

            Vector2Int next = currentCell + chosen;

            if (!MBox.TryStep(rb, currentCell, next, false, out bool pushing))
                yield break;

            yield return Move(next, pushing);
        }
    }

    IEnumerator Investigate()
    {
        Vector2Int target = noiseCell;
        noisePending = false;

        yield return new WaitForSeconds(listenTime);

        float timer = 0;

        while (true)
        {
            if (CanNoticeMedo())
            {
                yield return ReturnMBox();

                timer = 0;
                continue;
            }

            if (currentCell != target)
            {
                if (MBox.Pushing)
                {
                    yield return null;
                    continue;
                }

                List<Vector2Int> path =
                    MBox.FindRoute(currentCell, target, false);

                if (path == null || path.Count == 0)
                    yield break;

                Vector2Int next = path[0];

                if (!MBox.TryStep(rb, currentCell, next, false, out bool pushing))
                    yield break;

                yield return Move(next, pushing);
            }

            else
            {
                timer += Time.deltaTime;

                if (timer >= searchTime)
                    yield break;

                yield return null;
            }
        }
    }

    IEnumerator ReturnMBox()
    {
        foundMedo = true;

        while (!MBox.AtStart && !noisePending)
        {
            if (MBox.Pushing)
            {
                yield return null;
                continue;
            }

            List<Vector2Int> path =
                MBox.FindRoute(currentCell, MBox.Initial, true);

            if (path == null || path.Count == 0)
                break;

            Vector2Int next = path[0];

            if (!MBox.TryStep(rb, currentCell, next, true, out bool pushing))
                break;

            yield return Move(next, pushing);
        }

        if (!MBox.AtStart && !noisePending)
            ignoreMedo = vision.canSeeMBox;

        foundMedo = false;
    }

    IEnumerator Move(Vector2Int next, bool pushing)
    {
        Vector2Int direction = next - currentCell;

        if (direction != facingDirection)
            ChangeDirection(direction);

        yield return MBox.MoveStep(rb, next, moveSpeed, pushing);

        currentCell = next;

        yield return new WaitForSeconds(moveInterval);
    }

    void ChangeDirection(Vector2Int direction)
    {
        facingDirection = direction;

        if (direction == Vector2Int.down)
            anim.Play(frontState);

        else if (direction == Vector2Int.up)
            anim.Play(backState);

        else if (direction == Vector2Int.left)
            anim.Play(leftState);

        else if (direction == Vector2Int.right)
            anim.Play(rightState);
    }
}