using UnityEngine;

public class CharacterHealth : MonoBehaviour
{
    public int health = 5;
    public static float invincibleTime = 0f;
    public GameObject[] Hearts;

    public GameObject loseUI;
    private int maxHealth;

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

    void OnEnable()
    {
        RefreshHearts();
        maxHealth = health;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("potion")&& health < maxHealth)
        {
            health += 1;
            RefreshHearts();
            Destroy(other.gameObject);
            return;
        }

        if (!other.CompareTag("EnemyAttack")) return;
        if (health <= 0) return;
        if (invincibleTime > 0f) return;

        health -= 1;
        RefreshHearts();

        if (health <= 0)
            Lose();
    }

    void RefreshHearts()
    {
        for (int i = 0; i < Hearts.Length; i++)
        {
            if (health > i) Hearts[i].SetActive(true);
            else Hearts[i].SetActive(false);
        }
    }

    void Lose()
    {
        Debug.Log("lose");
        loseUI.SetActive(true);
        Time.timeScale = 0f;
    }
}