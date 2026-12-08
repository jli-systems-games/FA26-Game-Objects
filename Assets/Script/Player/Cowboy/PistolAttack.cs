using UnityEngine;
using UnityEngine.InputSystem;

public class PistolAttack : MonoBehaviour
{
    public Transform gunPivot;
    public GameObject bulletTrail;

    public float prepareTime = 0f;       // 前摇
    public float fireTime = 0.06f;       // 攻击时间
    public float recoveryTime = 0.19f;   // 后摇

    private bool isAttacking = false;
    private float timer = 0f;
    // private CharacterController controller;
    // private bool movementLocked = false;

    public static bool allowAttack = true;

    public Transform rotatePivot;
    public Vector3 attackAngles;


    void OnEnable()
    {
        // controller = GetComponentInParent<CharacterController>();
        bulletTrail.SetActive(false);
        isAttacking = false;
        timer = 0f;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;// Pause

        if (isAttacking)
        {
            CowboyAttackAction();
            return;
        }

        if (!allowAttack) return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        Vector3 direction = Vector3.zero;

        if (keyboard.iKey.isPressed) direction.z += 1;  // Up
        if (keyboard.kKey.isPressed) direction.z -= 1;  // Down
        if (keyboard.jKey.isPressed) direction.x -= 1;  // Left
        if (keyboard.lKey.isPressed) direction.x += 1;  // Right

        if (direction == Vector3.zero) return;

        gunPivot.rotation = Quaternion.LookRotation(direction);
        timer = 0f;
        isAttacking = true;

        // if (controller.enabled)
        // {
        //     controller.enabled = false;
        //     movementLocked = true;
        // }

        if (prepareTime == 0f)
            ShowBulletTrail();
    }

    void CowboyAttackAction()
    {
        timer += Time.deltaTime;

        float swingRate;

        if (timer < prepareTime)
            swingRate = timer / prepareTime;
        else
            swingRate = Mathf.InverseLerp(prepareTime + fireTime + recoveryTime, prepareTime, timer);

        rotatePivot.localRotation = Quaternion.Euler(attackAngles * swingRate);

        if (timer < prepareTime) return;

        if (timer < prepareTime + fireTime)
        {
            ShowBulletTrail();
            return;
        }

        bulletTrail.SetActive(false);
        // RestoreMovement();

        if (timer >= prepareTime + fireTime + recoveryTime)
            isAttacking = false;
    }

    void ShowBulletTrail()
    {
        if (!bulletTrail.activeSelf)
        {
            bulletTrail.SetActive(true);
            GetComponent<AudioSource>().Play();
        }
    }

    // void RestoreMovement()
    // {
    //     if (movementLocked)
    //     {
    //         controller.enabled = true;
    //         movementLocked = false;
    //     }
    // }
}