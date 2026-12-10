using UnityEngine;
using UnityEngine.InputSystem;

public class PistolAttack : MonoBehaviour
{
    public GameObject gunPivot;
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

    public int maxBullet = 3;
    public float secondPerRecoverBullet = 3f;

    public int currentBullet;
    private float BulletRecoverTimer;

    public GameObject[] Bullets;
    public GameObject[] EmptyBullets;

    public GameObject noBulletHint;


    void OnEnable()
    {
        // controller = GetComponentInParent<CharacterController>();
        bulletTrail.SetActive(false);
        isAttacking = false;
        timer = 0f;

        currentBullet = maxBullet;
        BulletRecoverTimer = 0f;

        RefreshBulletUI();

        if (EmptyBullets == null) return;
        if(Time.timeScale == 0f) return;
        for (int i = 0; i < EmptyBullets.Length; i++)
        {
            if (EmptyBullets[i] != null)
                EmptyBullets[i].SetActive(maxBullet > i);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;// Pause

        if (currentBullet < maxBullet)
        {
            BulletRecoverTimer += Time.deltaTime;

            if (BulletRecoverTimer >= secondPerRecoverBullet)
            {
                currentBullet++;
                BulletRecoverTimer = 0f;
                RefreshBulletUI();
            }
        }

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
        if (currentBullet <= 0 && noBulletHint != null) {
            noBulletHint.SetActive(true);
            return;
        }

        currentBullet--;
        RefreshBulletUI();

        gunPivot.GetComponent<CharacterFacing>().enabled = false;
        gunPivot.transform.rotation = Quaternion.LookRotation(direction);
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
        {
            isAttacking = false;
            gunPivot.GetComponent<CharacterFacing>().enabled = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Portal") ) return;
        currentBullet = maxBullet;
        RefreshBulletUI();

    }


    void ShowBulletTrail()
    {
        if (!bulletTrail.activeSelf)
        {
            bulletTrail.SetActive(true);
            GetComponent<AudioSource>().Play();
        }
    }

    void RefreshBulletUI()
    {
        if (Bullets == null) return;

        if(Time.timeScale == 0f) return;

        for (int i = 0; i < Bullets.Length; i++)
        {
            if (Bullets[i] != null)
            {
                if (currentBullet > i) Bullets[i].SetActive(true);
                else Bullets[i].SetActive(false);
            }
        }
    }

    public void RefillBullets()
    {
    currentBullet = maxBullet;
    BulletRecoverTimer = 0f;
    RefreshBulletUI();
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