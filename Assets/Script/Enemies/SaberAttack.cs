using UnityEngine;

public class SaberAttack : MonoBehaviour
{
    public Transform enemy;
    public Transform player;
    public GameObject saberModel;
    public ChasingLogic chasingLogic;
    public GameObject Hint;
    public Collider damageCollider;

    public float attackRange = 2f;
    public float prepareTime = 0.3f;  // 前摇
    public float attackTime = 0.5f;

    private bool isAttacking = false;
    private float timer = 0f;

    void OnEnable()
    {
        damageCollider.enabled = false;

        if (isAttacking)
            chasingLogic.allowChase = false;
    }


    void Update()
    {
        if (isAttacking)
        {
            SaberAttackAction();
            
            return;
        }

        if ( Vector3.Distance(enemy.position, player.position) <= attackRange)
        {
            isAttacking = true;
            chasingLogic.allowChase = false;
            timer = 0f;
            Hint.SetActive(true);
        }
    }

    void SaberAttackAction()
    {
        timer += Time.deltaTime;

        if (timer < prepareTime) return;

        if (!damageCollider.enabled && timer < prepareTime + attackTime) //Only play once
        GetComponent<AudioSource>().Play();

        damageCollider.enabled = timer < prepareTime + attackTime;
        saberModel.transform.Rotate(0f, 360f / attackTime * Time.deltaTime, 0f);

        if (timer >= prepareTime + attackTime)
        {
            isAttacking = false;
            chasingLogic.allowChase = true;
        }
    }
}