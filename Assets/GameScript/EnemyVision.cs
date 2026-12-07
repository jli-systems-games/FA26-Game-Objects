using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyVision : MonoBehaviour
{
    public float viewDistance = 3f;
    public float viewAngle = 90f;

    public bool canSeePlayer;
    public bool canSeeMBox;

    private EnemyMove enemy;

    void Start()
    {
        enemy = GetComponent<EnemyMove>();
    }

    void LateUpdate()
    {
        canSeePlayer = CanSeePlayer();
        canSeeMBox = CanSeeMBox();

        if (canSeePlayer)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    bool CanSeePlayer()
    {
        Vector2 start = transform.position;
        Vector2 target = enemy.player.position;
        Vector2 direction = target - start;

        if (direction.magnitude > viewDistance)
            return false;

        if (Vector2.Angle(enemy.facingDirection, direction) > viewAngle / 2f)
            return false;

        return !enemy.grid.HasWall(start, target);
    }

    bool CanSeeMBox()
    {
        Vector2 start = transform.position;
        Vector2 target = enemy.MBox.transform.position;

        Vector2Int difference =
            enemy.grid.WorldToCell(target)
            - enemy.grid.WorldToCell(start);

        int distance = Mathf.Abs(difference.x)
                     + Mathf.Abs(difference.y);

        if (distance > 1)
            return false;

        return !enemy.grid.HasWall(start, target);
    }
}