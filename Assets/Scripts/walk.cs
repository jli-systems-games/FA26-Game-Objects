using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class walk : MonoBehaviour
{
    public float speed;
    public SpriteRenderer playerSprite;
    public Animator animator;

    void Update()
    {
        float horizontal = 0;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            transform.position += new Vector3(-speed, 0, 0) * Time.deltaTime;

            playerSprite.flipX = true;

            horizontal = 1;
        }

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            transform.position += new Vector3(speed, 0, 0) * Time.deltaTime;

            playerSprite.flipX = false;

            horizontal = 1;
        }
        
        animator.SetFloat("Speed", horizontal);
    }
}
