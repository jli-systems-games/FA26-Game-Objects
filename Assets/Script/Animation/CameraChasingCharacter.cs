using UnityEngine;


    public class CameraChasingCharacter : MonoBehaviour
    {
        public Transform target;
        public float chaseSpeed = 28f;

        void LateUpdate()
        {
            Vector3 targetPos = target.position;
            targetPos.y = transform.position.y;  // lock y
            targetPos.z -= 2.5f;

            if (Vector3.Distance(transform.position, targetPos) > 30f)
            {
                transform.position = targetPos;
            }
            else
            {
                transform.position = Vector3.MoveTowards(
                    transform.position, targetPos, chaseSpeed * Time.deltaTime);
            }
        }
    }
