using UnityEngine;

public class CharacterHealth : MonoBehaviour
{
    public int health = 5;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("EnemyAttack")) return;
        if (health <= 0) return;

        health -= 1;

        if (health <= 0)
            Lose();
    }

    void Lose()
    {
        Debug.Log("lose");
    }
}