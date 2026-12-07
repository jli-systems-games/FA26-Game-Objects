using UnityEngine;

public class CannoLaserAttack : MonoBehaviour
{
    public Transform enemy;
    public Transform player;
    public GameObject laserBeam;      // 子弹
    // public ChasingLogic chasingLogic;
    public GameObject Hint;

    public float attackRange = 7f;
    public float aimSpeed = 180f;

    public float prepareTime = 0.5f;  // 前摇
    public float fireTime = 0.3f;     // 攻击时长
    public float recoveryTime = 1f;   // 后摇

    private bool isAttacking = false;
    private bool playerInAttackRange = false;
    private float timer = 0f;

    void OnEnable()
    {
        laserBeam.SetActive(false);
        playerInAttackRange = false;
        isAttacking = false;
        timer = 0f;
    }

    // void OnDisable()
    // {
    //     if (isAttacking)
    //         chasingLogic.allowChase = true;
    // }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInAttackRange = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInAttackRange = false;
    }

    void Update()
    {
        if (isAttacking)
        {
            LaserAttackAction();  // 攻击期间，每一帧都继续计时
            return;
        }

        if (playerInAttackRange)
        {
            timer = 0f;
            isAttacking = true;
            // chasingLogic.allowChase = false;
            Hint.SetActive(true);
            return;
        }

        Vector3 relativePosition = player.position - enemy.position;
        relativePosition.y = 0f;

        if (relativePosition.magnitude > attackRange) return;

        enemy.rotation = Quaternion.RotateTowards
        (enemy.rotation, Quaternion.LookRotation(relativePosition), aimSpeed * Time.deltaTime);
    }

    void LaserAttackAction()
    {
        timer += Time.deltaTime;

        if (timer < prepareTime) return;

        else if (timer < prepareTime + fireTime)
        {
            laserBeam.SetActive(true);
            return;
        }

        laserBeam.SetActive(false);

        if (timer >= prepareTime + fireTime + recoveryTime)
        {
            isAttacking = false;
            // chasingLogic.allowChase = true;
        }
    }
}