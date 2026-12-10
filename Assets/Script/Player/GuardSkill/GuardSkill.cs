using UnityEngine;
using UnityEngine.InputSystem;

public class GuardSkill : MonoBehaviour
{
    public GameObject shieldModel;
    public GameObject shockwave;

    private float timer;

    public float CD = 15f;
    private float cdTimer = 0f;

    public GameObject cdCover;
    public float duration = 3f;

    void OnEnable()
    {
        cdTimer = 0f;
    }

    void Start()
    {
        shieldModel.SetActive(false);
        shockwave.SetActive(false);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (cdTimer > 0f)
            cdTimer -= Time.deltaTime;

        if (cdTimer <= 0f && !shieldModel.activeSelf && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            CharacterHealth.invincibleTime += duration;
            PistolAttack.allowAttack = false;
            shieldModel.SetActive(true);
        }

        if (CharacterHealth.invincibleTime <= 0f && shieldModel.activeSelf)
        {
            PistolAttack.allowAttack = true;
            shieldModel.SetActive(false);
            cdTimer = CD;
        }

        if (shockwave.activeSelf)
        {
            timer += Time.deltaTime;

            if (timer >= 0.2f)
                shockwave.SetActive(false);
        }
    }

    void LateUpdate()
    {
        float scale = Mathf.Max(0f, cdTimer / CD);
        cdCover.transform.localScale = new Vector3(scale, scale, 1f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Portal") )
        {
            cdTimer = 0f;
        }

        if (!other.CompareTag("EnemyAttack")) return;
        if (CharacterHealth.invincibleTime <= 0f) return;
        if (shockwave.activeSelf) return;

        timer = 0f;
        shockwave.SetActive(true);
    }

}