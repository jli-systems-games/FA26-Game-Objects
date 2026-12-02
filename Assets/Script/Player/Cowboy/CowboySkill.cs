using UnityEngine;
using UnityEngine.InputSystem;

public class CowboySkill : MonoBehaviour
{
    public GameObject bulletRing;

    private bool isUsingSkill = false;
    private float timer = 0f;

    void OnEnable()
    {
        bulletRing.SetActive(false);
    }

    void Update()
    {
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
        else if (timer >= 0.1f && timer < 0.25f)     // 关掉
        {
            bulletRing.SetActive(false);
        }
        else if (timer >= 0.25f && timer < 0.35f)    // 第二次开火
        {
            FireRing();
        }
        else if (timer >= 0.35f && timer < 0.5f)     // 关掉
        {
            bulletRing.SetActive(false);
        }
        else if (timer >= 0.5f && timer < 0.6f)      // 第三次开火
        {
            FireRing();
        }
        else                                         // 最后关掉，恢复普攻
        {
            bulletRing.SetActive(false);
            isUsingSkill = false;
            PistolAttack.allowAttack = true;
            timer = 0f;
            return;
        }

        timer += Time.deltaTime;
    }

    void FireRing()
    {
        if (bulletRing.activeSelf) return;

        float angle = Random.Range(0f, 360f);
        bulletRing.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
        bulletRing.SetActive(true);
    }

}