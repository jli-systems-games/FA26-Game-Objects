using UnityEngine;

public class BossHealth : MonoBehaviour
{
    public static int bossHealth = 15;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("PlayerAttack")) return;

        bossHealth -= 1;

        if (bossHealth <= 0)
            Destroy(gameObject);
    }
}
