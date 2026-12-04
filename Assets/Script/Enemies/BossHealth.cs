using UnityEngine;

public class BossHealth : MonoBehaviour
{
    public float bossHealthMax = 20;
    
    private float bossHealth;

    public GameObject lifeBar;

    private float lifeBarScale;

    void OnEnable(){
        bossHealth = bossHealthMax;
        lifeBarScale = bossHealth / bossHealthMax;
    }

    void Update()
    {

    }


    //lose health
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("PlayerAttack")) return;

        bossHealth -= 1;

        lifeBarScale = bossHealth / bossHealthMax;
        
        Vector3 scale = lifeBar.transform.localScale;
        
        scale.x = lifeBarScale;

        lifeBar.transform.localScale = scale;
        

        if (bossHealth <= 0)
            Destroy(gameObject);
    }
}
