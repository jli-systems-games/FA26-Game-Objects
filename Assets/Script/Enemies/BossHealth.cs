using UnityEngine;

public class BossHealth : MonoBehaviour
{
    public int bossHealthMax = 20;
    private int bossHealth;

    public GameObject lifeBar;

    private float lifeBarScale;

    void OnEnable(){
        bossHealth = bossHealthMax;
    }

    void Update(){
        lifeBarScale = bossHealth/ bossHealthMax; 
    }


    //lose health
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("PlayerAttack")) return;

        bossHealth -= 1;

        if (bossHealth <= 0)
            Destroy(gameObject);
    }
}
