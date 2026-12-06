using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class MedoBox : MonoBehaviour
{
    public MazeGrid grid;
    public Collider2D winZone;

    public Vector2Int Current { get; private set; }
    public Vector2Int Initial { get; private set; }
    public bool Pushing { get; private set; }

    public bool AtStart => Current == Initial && !Pushing;

    private Rigidbody2D rb;
    private Vector2Int boxTarget;
    private bool resetting;

    private Dictionary<Rigidbody2D, (Vector2Int from, Vector2Int to)> actors
        = new Dictionary<Rigidbody2D, (Vector2Int from, Vector2Int to)>();

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Current = grid.PrepareBody(rb);
        Initial = Current;
    }

    public void Register(Rigidbody2D actor, Vector2Int cell)
    {
        actors[actor] = (cell, cell);
    }

    bool IsWinCell(Vector2Int cell)
    {
        return winZone != null
            && winZone.OverlapPoint(grid.CellToWorld(cell));
    }

    bool Occupies(Vector2Int cell)
    {
        return cell == Current || (Pushing && cell == boxTarget);
    }

    public bool CanWalk(Vector2Int from, Vector2Int to)
    {
        return grid.CanMove(from, to)
            && !IsWinCell(to)
            && !Occupies(to);
    }

    bool OccupiedByActor(Rigidbody2D actor, Vector2Int cell)
    {
        foreach (var entry in actors)
        {
            if (entry.Key == actor)
                continue;

            if (entry.Value.from == cell || entry.Value.to == cell)
                return true;
        }

        return false;
    }

    bool CanPushTo(Vector2Int target)
    {
        if (grid.InBounds(target))
            return grid.CanMove(Current, target);

        if (winZone == null)
            return false;

        Vector2 start = grid.CellToWorld(Current);
        Vector2 end = grid.CellToWorld(target);
        Vector2 direction = end - start;

        if (grid.HasWall(start, end))
            return false;

        Bounds bounds = winZone.bounds;
        bounds.Expand(new Vector3(0, 0, 1));

        Ray ray = new Ray(
            new Vector3(start.x, start.y, bounds.center.z),
            direction.normalized
        );

        return bounds.IntersectRay(ray, out float distance)
            && distance <= direction.magnitude;
    }

    public bool TryStep(Rigidbody2D actor, Vector2Int from,
        Vector2Int next, bool allowPush, out bool pushing)
    {
        pushing = false;

        if (!grid.CanMove(from, next) || IsWinCell(next))
            return false;

        if (Occupies(next))
        {
            if (Pushing || !allowPush)
                return false;

            Vector2Int target = Current + next - from;

            if (!CanPushTo(target)
                || OccupiedByActor(actor, target))
                return false;

            boxTarget = target;
            Pushing = true;
            pushing = true;
        }

        actors[actor] = (from, next);

        return true;
    }

    public IEnumerator MoveStep(Rigidbody2D actor, Vector2Int next,
        float speed, bool pushing)
    {
        speed = Mathf.Max(speed, 0.01f);

        Vector2 actorTarget = grid.CellToWorld(next);
        Vector2 target = grid.CellToWorld(boxTarget);

        while (Vector2.Distance(actor.position, actorTarget) > 0.001f
            || (pushing && Vector2.Distance(rb.position, target) > 0.001f))
        {
            float step = speed * Time.fixedDeltaTime;

            actor.MovePosition(Vector2.MoveTowards(
                actor.position, actorTarget, step));

            if (pushing)
            {
                rb.MovePosition(Vector2.MoveTowards(
                    rb.position, target, step));
            }

            yield return new WaitForFixedUpdate();
        }

        actor.position = actorTarget;
        actor.linearVelocity = Vector2.zero;

        if (pushing)
        {
            rb.position = target;
            rb.linearVelocity = Vector2.zero;

            Current = boxTarget;
            Pushing = false;
        }

        actors[actor] = (next, next);
    }

    public List<Vector2Int> FindRoute(Vector2Int start,
        Vector2Int goal, bool returnBox)
    {
        if (Pushing)
            return null;

        var neighbors = new Dictionary<Vector2Int, List<Vector2Int>>();

        for (int x = 0; x < grid.columns; x++)
        {
            for (int y = 0; y < grid.rows; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);

                neighbors[cell] = new List<Vector2Int>();

                foreach (Vector2Int direction in MazeGrid.directions)
                {
                    Vector2Int next = cell + direction;

                    if (grid.CanMove(cell, next))
                        neighbors[cell].Add(next);
                }
            }
        }

        var first = (actor: start, box: Current);

        var queue = new Queue<(Vector2Int actor, Vector2Int box)>();

        var previous = new Dictionary<
            (Vector2Int actor, Vector2Int box),
            (Vector2Int actor, Vector2Int box)>();

        queue.Enqueue(first);
        previous[first] = first;

        while (queue.Count > 0)
        {
            var state = queue.Dequeue();

            if ((returnBox ? state.box : state.actor) == goal)
            {
                List<Vector2Int> path = new List<Vector2Int>();

                while (state != first)
                {
                    path.Add(state.actor);
                    state = previous[state];
                }

                path.Reverse();

                return path;
            }

            foreach (Vector2Int next in neighbors[state.actor])
            {
                if (IsWinCell(next))
                    continue;

                Vector2Int newBox = state.box;

                if (next == state.box)
                {
                    if (!returnBox)
                        continue;

                    newBox = state.box + next - state.actor;

                    if (!neighbors[state.box].Contains(newBox))
                        continue;
                }

                var newState = (actor: next, box: newBox);

                if (previous.ContainsKey(newState))
                    continue;

                previous[newState] = state;
                queue.Enqueue(newState);
            }
        }

        return null;
    }

    public void ResetLevel()
    {
        if (resetting)
            return;

        resetting = true;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}