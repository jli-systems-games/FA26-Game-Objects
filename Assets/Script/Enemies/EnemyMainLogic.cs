using UnityEngine;

public class EnemyMainLogic : MonoBehaviour
{
    public int weaponID = -1;  //-1 means random weapon
    public GameObject[] weapons;
    public GameObject healthPotionPrefab;
    public GameObject deathSoundPrefab;

    public int health = 3;

    void OnEnable()
    {
        if (weapons.Length == 0) return;

        int id = weaponID;
        if (id == -1)
            id = Random.Range(0, weapons.Length);

        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].SetActive(i == id);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("PlayerAttack") || health <= 0) return;

        health -= 1;
        if (health > 0) return;

        if (healthPotionPrefab != null && Random.Range(0, 100) < 20)
        {
            Instantiate(healthPotionPrefab, transform.position, healthPotionPrefab.transform.rotation);
        }
        if (deathSoundPrefab != null)
        {
            Instantiate(deathSoundPrefab, transform.position, deathSoundPrefab.transform.rotation);
        }
        

        Destroy(gameObject);
    }
}