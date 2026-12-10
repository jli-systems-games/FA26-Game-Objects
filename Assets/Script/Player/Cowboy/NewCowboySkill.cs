using UnityEngine;
using UnityEngine.InputSystem;

public class NewCowboySkill : MonoBehaviour
{
    public PistolAttack pistolAttack;
    public GameObject fullBulletHint;

    public float CD = 10f;
    private float cdTimer = 0f;

    public GameObject cdCover;

    void OnEnable()
    {
        cdTimer = 0f;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (cdTimer > 0f)
            cdTimer -= Time.deltaTime;

        if (!PistolAttack.allowAttack) return;


        //   input
        if (Keyboard.current == null) return;
        if (!Keyboard.current.spaceKey.wasPressedThisFrame) return;

        if (pistolAttack.currentBullet >= pistolAttack.maxBullet)
        {
            if (fullBulletHint != null)
                fullBulletHint.SetActive(true);

            return;
        }

        if (cdTimer > 0f) return;

        pistolAttack.RefillBullets();
        cdTimer = CD;
    }

    void LateUpdate()
    {
        if (cdCover == null) return;

        float scale = 0f;

        if (cdTimer > 0f && CD > 0f)
            scale = cdTimer / CD;

        cdCover.transform.localScale = new Vector3(scale, scale, 1f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Portal") ) return;
        cdTimer = 0f;

    }
}