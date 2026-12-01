using UnityEngine;
using UnityEngine.InputSystem;

public class GuardSkill : MonoBehaviour
{
    public GameObject shieldModel;
    public GameObject shockwave;

    private float timer;

    void Start()
    {
        shieldModel.SetActive(false);
        shockwave.SetActive(false);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            CharacterHealth.invincibleTime += 1f;
            PistolAttack.allowAttack = false;
            shieldModel.SetActive(true);
        }

        if (CharacterHealth.invincibleTime <= 0f && shieldModel.activeSelf)
        {
            PistolAttack.allowAttack = true;
            shieldModel.SetActive(false);
        }

        if (shockwave.activeSelf)
        {
            timer += Time.deltaTime;

            if (timer >= 0.2f)
                shockwave.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("EnemyAttack")) return;
        if (CharacterHealth.invincibleTime <= 0f) return;
        if (shockwave.activeSelf) return;

        timer = 0f;
        shockwave.SetActive(true);
    }
}