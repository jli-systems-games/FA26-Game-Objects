using UnityEngine;

public class SaberAttack : MonoBehaviour
{
    public Transform enemy;
    public Transform player;
    public GameObject saberModel;

    public float attackRange = 2f;
    public float attackTime = 0.5f;

    private bool isAttacking = false;
    private float timer = 0f;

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
            timer = 0f;
        }
    }

    void SaberAttackAction()
    {

        saberModel.transform.Rotate(0f, 360f / attackTime * Time.deltaTime, 0f);
        timer += Time.deltaTime;

        if (timer >= attackTime)
            isAttacking = false;
    }
}