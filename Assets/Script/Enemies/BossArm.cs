using UnityEngine;

public class BossArm : MonoBehaviour
{
    public Transform player;

    public GameObject armShadow;
    public GameObject normalShadow;
    public GameObject redShadow;

    public float chaseSpeed = 8f;
    public float groundY = 1f;       // 落地时，手臂中心的世界 Y 坐标
    public float prepareTime = 0.5f; // 前摇时长
    public float fallTime = 0.2f;    // 下落时长
    public float riseTime = 1f;      // 抬起时长


    private float startY;
    private float timer;
    private bool isAttacking;

    void Start()
    {
        startY = transform.position.y;



        normalShadow.SetActive(true);
        redShadow.SetActive(false);
    }

    void Update()
    {
        if (isAttacking)
        {
            ArmAttack();
            return;
        }


        Vector3 pos = transform.position;
        pos.z = Mathf.MoveTowards(pos.z, player.position.z, chaseSpeed * Time.deltaTime);
        transform.position = pos;

        //shadow follow arm
        Vector3 shadowPos = armShadow.transform.localPosition;
        shadowPos.z = transform.localPosition.z;
        armShadow.transform.localPosition = shadowPos;


        if (pos.z > player.position.z - 0.1f && pos.z < player.position.z + 0.1f)
        {
            isAttacking = true;
            timer = 0f;

            normalShadow.SetActive(false);
            redShadow.SetActive(true);
        }
    }

    void ArmAttack()
    {
        float fallEnd = prepareTime + fallTime;
        float riseEnd = fallEnd + riseTime;

        Vector3 pos = transform.position;
        //前摇
        if (timer < prepareTime)
        {
            timer += Time.deltaTime;
        }

        else if (timer < fallEnd)
        {

            timer += Time.deltaTime;


            float fallTimer = timer - prepareTime;
            pos.y = Mathf.Lerp(startY, groundY, fallTimer / fallTime);
            
            if (timer >= fallEnd) GetComponent<AudioSource>().Play();
            
        }

        else if (timer < riseEnd)
        {
   
            timer += Time.deltaTime;

            redShadow.SetActive(false);
            normalShadow.SetActive(true);

            float riseTimer = timer - fallEnd;
            pos.y = Mathf.Lerp(groundY, startY, riseTimer / riseTime);
        }
        else
        {
            pos.y = startY;

            redShadow.SetActive(false);
            normalShadow.SetActive(true);
            isAttacking = false;
        }

        transform.position = pos;
    }
}