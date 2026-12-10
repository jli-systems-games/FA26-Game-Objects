using UnityEngine;

public class SpearAttack : MonoBehaviour
{
    public Transform enemy;
    public Transform player;
    public GameObject spearModel;
    public ChasingLogic chasingLogic;
    public GameObject Hint;
    public Collider damageCollider;

    public float attackRange = 3f;      //攻击判定举例  attackRange
    public float aimSpeed = 180f;       //瞄准速度  aimSpeed
    public float thrustDistance = 1.5f; // 攻击距离 thrustDistance
    public float prepareTime = 0.3f;    // 前摇
    public float attackTime = 0.2f;     // 刺出时间 attackTime
    public float endTime = 0.35f;       // 后摇  endTime

    private bool isAttacking = false;  //防重复执行 isAttacking
    private float timer = 0f;         //执行到第几秒 timer
    private bool playerInAttackRange = false;

    private Vector3 startPosition;  // 长枪复原位置 startPosition

    void OnEnable()
    {
        startPosition = spearModel.transform.localPosition;
        damageCollider.enabled = false;

        playerInAttackRange = false;
        isAttacking = false;
        timer = 0f;
    }

    void OnDisable()
    {
        damageCollider.enabled = false;

        if (isAttacking)
            chasingLogic.allowChase = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))playerInAttackRange = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))playerInAttackRange = false;
    }

    void Update()
    {
        if (isAttacking)
        {
            SpearAttackAction();
            
            Debug.Log("attack");
            return;
        }

        Vector3 relativePosition = player.position - enemy.position;
        //不抬头
        relativePosition.y = 0f;

        //不在瞄准范围
        if (relativePosition.magnitude > attackRange) return;

        //在攻击范围且在瞄准范围
        if (playerInAttackRange)
        {
            isAttacking = true;   //下一帧执行攻击
            chasingLogic.allowChase = false;
            timer = 0f;
            Hint.SetActive(true);
        }
        //在攻击范围但不在瞄准范围
        else if (!playerInAttackRange)
        {
            enemy.rotation = Quaternion.RotateTowards
            (enemy.rotation, Quaternion.LookRotation(relativePosition), aimSpeed * Time.deltaTime);
        }
    }

    void SpearAttackAction()
    {
        timer += Time.deltaTime;

        if (timer < prepareTime) return;

        if (!damageCollider.enabled && timer < prepareTime + attackTime) //Only play once
            GetComponent<AudioSource>().Play();

        float thrustTime = timer - prepareTime;
        damageCollider.enabled = thrustTime < attackTime;

        Vector3 endPosition = startPosition;
        endPosition.z += thrustDistance;

        if (thrustTime < attackTime)
        {
            spearModel.transform.localPosition = Vector3.Lerp(startPosition, endPosition, thrustTime / attackTime);
        }
        else if (thrustTime < attackTime + endTime)
        {
            float returnTime = thrustTime - attackTime;
            spearModel.transform.localPosition = Vector3.Lerp(endPosition, startPosition, returnTime / endTime);
        }
        else
        {
            spearModel.transform.localPosition = startPosition;
            isAttacking = false;
            chasingLogic.allowChase = true;
        }
    }
}