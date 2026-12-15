using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float fallHeight = -30f;
    public Vector3 respawnPosition = new Vector3(0, 20, 0);
    private CharacterController cc;
    public float moveSpeed;
    public float jumpSpeed;
    private float horizontalMove, verticalMove;
    private Vector3 dir;
    public float gravity;
    private Vector3 velocity;
    public Transform groundCheck;
    public float checkRadius;
    public LayerMask groundLayer;
    public bool isGround;
    public float pushPower = 10f;

    private void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (transform.position.y < fallHeight)
        {
            cc.enabled = false; 
            transform.position = respawnPosition; 
            velocity = Vector3.zero; 
            cc.enabled = true;
            return;
        }
        
        isGround = Physics.CheckSphere(
            groundCheck.position,
            checkRadius,
            groundLayer
        );

        if (isGround && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        horizontalMove = Input.GetAxis("Horizontal") * moveSpeed;
        verticalMove = Input.GetAxis("Vertical") * moveSpeed;

        dir = transform.forward * verticalMove
            + transform.right * horizontalMove;

        cc.Move(dir * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGround)
        {
            velocity.y = jumpSpeed;
        }

        velocity.y -= gravity * Time.deltaTime;
        cc.Move(velocity * Time.deltaTime);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.collider.attachedRigidbody;

        if (rb == null || rb.isKinematic)
        {
            return;
        }

        if (hit.moveDirection.y < -0.3f)
        {
            return;
        }

        Vector3 pushDir = new Vector3(
            hit.moveDirection.x,
            0,
            hit.moveDirection.z
        );

        if (pushDir.sqrMagnitude < 0.001f)
        {
            return;
        }

        pushDir = pushDir.normalized * pushPower;

        rb.linearVelocity = new Vector3(
            pushDir.x,
            rb.linearVelocity.y,
            pushDir.z
        );
    }
}