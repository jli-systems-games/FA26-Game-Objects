using UnityEngine;
using UnityEngine.InputSystem;

public class CowboySkill : MonoBehaviour
{
    public GameObject bulletRing;

    private bool isUsingSkill = false;
    private float timer = 0f;

    public float CD = 10f;
    private float cdTimer = 0f;

    public GameObject cdCover;

    void OnEnable()
    {
        bulletRing.SetActive(false);
        cdTimer = 0f;
    }

    void Update()
    {
        if (cdTimer > 0f)
        {
            cdTimer -= Time.deltaTime;
            return;
        }

        if (Time.timeScale == 0f) return;

        if (!isUsingSkill)
        {
            if (!PistolAttack.allowAttack) return;
            if (Keyboard.current == null) return;
            if (!Keyboard.current.spaceKey.wasPressedThisFrame) return;

            isUsingSkill = true;
            PistolAttack.allowAttack = false;
            timer = 0f;
        }

        if (timer < 0.1f)                            // 第一次开火
        {
            FireRing();
        }
        else if (timer >= 0.1f && timer < 0.25f)
        {
            bulletRing.SetActive(false);
        }
        else if (timer >= 0.25f && timer < 0.35f)    // 第二次开火
        {
            FireRing();
        }
        else if (timer >= 0.35f && timer < 0.5f)
        {
            bulletRing.SetActive(false);
        }
        else if (timer >= 0.5f && timer < 0.6f)      // 第三次开火
        {
            FireRing();
        }
        else
        {
            bulletRing.SetActive(false);
            isUsingSkill = false;
            PistolAttack.allowAttack = true;
            timer = 0f;
            cdTimer = CD;
            return;
        }

        timer += Time.deltaTime;
    }

    void LateUpdate()
    {
        float scale = Mathf.Max(0f, cdTimer / CD);
        cdCover.transform.localScale = new Vector3(scale, scale, 1f);
    }

    void FireRing()
    {
        if (bulletRing.activeSelf) return;

        float angle = Random.Range(0f, 360f);
        bulletRing.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
        bulletRing.SetActive(true);
        GetComponent<AudioSource>().Play();  // 
    }

}