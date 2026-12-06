using UnityEngine;

public class MazeGrid : MonoBehaviour
{
    public Transform bottomLeft;
    public Transform topRight;
    public Transform walls;

    public int columns = 11;
    public int rows = 10;

    private BoxCollider2D[] wallColliders;

    public static readonly Vector2Int[] directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    void Awake()
    {
        wallColliders = walls.GetComponentsInChildren<BoxCollider2D>();
    }

    Vector2 CellSize()
    {
        Vector2 size = topRight.position - bottomLeft.position;

        return new Vector2(
            size.x / (columns - 1),
            size.y / (rows - 1)
        );
    }

    public Vector2 CellToWorld(Vector2Int cell)
    {
        Vector2 size = CellSize();

        return (Vector2)bottomLeft.position
            + new Vector2(cell.x * size.x, cell.y * size.y);
    }

    public Vector2Int WorldToCell(Vector2 position)
    {
        Vector2 size = CellSize();
        Vector2 offset = position - (Vector2)bottomLeft.position;

        return new Vector2Int(
            Mathf.Clamp(
                Mathf.RoundToInt(offset.x / size.x), 0, columns - 1),
            Mathf.Clamp(
                Mathf.RoundToInt(offset.y / size.y), 0, rows - 1)
        );
    }

    public bool InBounds(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < columns
            && cell.y >= 0 && cell.y < rows;
    }

    public bool HasWall(Vector2 start, Vector2 end)
    {
        Vector2 direction = end - start;

        foreach (BoxCollider2D wall in wallColliders)
        {
            if (!wall.enabled || !wall.gameObject.activeInHierarchy
                || wall.isTrigger)
                continue;

            Bounds bounds = wall.bounds;
            bounds.Expand(new Vector3(0, 0, 1));

            Vector3 origin = new Vector3(
                start.x, start.y, bounds.center.z);

            if (bounds.Contains(origin))
                return true;

            if (direction == Vector2.zero)
                continue;

            Ray ray = new Ray(origin, direction.normalized);

            if (bounds.IntersectRay(ray, out float distance)
                && distance <= direction.magnitude)
                return true;
        }

        return false;
    }

    public bool CanMove(Vector2Int from, Vector2Int to)
    {
        if (!InBounds(from) || !InBounds(to))
            return false;

        Vector2Int difference = to - from;

        if (Mathf.Abs(difference.x) + Mathf.Abs(difference.y) != 1)
            return false;

        return !HasWall(CellToWorld(from), CellToWorld(to));
    }

    public Vector2Int PrepareBody(Rigidbody2D rb)
    {
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        rb.rotation = 0;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0;

        Vector2Int cell = WorldToCell(rb.position);
        rb.position = CellToWorld(cell);

        return cell;
    }
}