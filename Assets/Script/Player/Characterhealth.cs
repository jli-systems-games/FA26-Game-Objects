using UnityEngine;

public class CharacterHealth : MonoBehaviour
{
    public int health = 5;
    public static float invincibleTime = 0f;

    void Start()
    {
        invincibleTime = 0f;
    }

    void Update()
    {
        if (invincibleTime > 0f)
        {
            invincibleTime -= Time.deltaTime;

            if (invincibleTime < 0f)
                invincibleTime = 0f;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("EnemyAttack")) return;
        if (health <= 0) return;
        if (invincibleTime > 0f) return;

        health -= 1;

        if (health <= 0)
            Lose();
    }

    void Lose()
    {
        Debug.Log("lose");
    }
}