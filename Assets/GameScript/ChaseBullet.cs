using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ChaseBullet : MonoBehaviour
{
    public float speed = 18f;
    public float lifeTime = 4f;

    private Chaseing chase;
    private Collider2D bulletCollider;
    private bool hit;

    private readonly RaycastHit2D[] hits = new RaycastHit2D[16];

    public void Setup(Chaseing manager)
    {
        chase = manager;
        bulletCollider = GetComponent<Collider2D>();

        GetComponent<Rigidbody2D>().linearVelocity = Vector2.right * speed;

        Destroy(gameObject, lifeTime);
    }

    void FixedUpdate()
    {
        if (hit || chase == null)
            return;

        ContactFilter2D filter = new ContactFilter2D
        {
            useTriggers = true
        };

        int count = bulletCollider.Cast(
            Vector2.right,
            filter,
            hits,
            speed * Time.fixedDeltaTime
        );

        for (int i = 0; i < count; i++)
        {
            if (TryHit(hits[i].collider))
                return;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TryHit(other);
    }

    bool TryHit(Collider2D other)
    {
        if (hit || chase == null || other == null)
            return false;

        xyzEnemy enemy = other.GetComponentInParent<xyzEnemy>();

        if (enemy == null || !chase.ShootEnemy(enemy))
            return false;

        hit = true;
        bulletCollider.enabled = false;

        Destroy(gameObject);

        return true;
    }
}