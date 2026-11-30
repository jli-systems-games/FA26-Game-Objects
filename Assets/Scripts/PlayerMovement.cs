using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public GameManager gameManageScript;
    public bool canMove = false;
    private float vertVelocity = 0f;
    //public Rigidbody rb;
    public float forcepower; //jump strength
    public float moveSpeed;
    public float moveX;
    public float moveY;

    public float mouseSensitivity = 3f;
    private CharacterController character;
    private Camera playerCamera;
    private float camRotate = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       gameManageScript = GameObject.Find("Game Manager").GetComponent<GameManager>();
       character = GetComponent<CharacterController>();

       playerCamera = GetComponentInChildren<Camera>();

       //Cursor.lockState = CursorLockMode.Locked;

    }

    // Update is called once per frame
    public void Update()
    {

        if (canMove == true)//This bool will control whether the player is able to move or rotate the camera. Player movement should be restricted when the user is in the Start Menu.
        {
            moveX = Input.GetAxis("Horizontal");
        moveY = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveY;
        character.Move(move * moveSpeed * Time.deltaTime);

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity; 

        transform.Rotate(Vector3.up * mouseX);

        camRotate -= mouseY;
        camRotate = Mathf.Clamp(camRotate, -90f, 90f);
        playerCamera.transform.localRotation = Quaternion.Euler(camRotate, 0f, 0f);

        //Gravity 
        if(character.isGrounded && vertVelocity < 0)
            vertVelocity = -2f;

            vertVelocity += -9.81f * Time.deltaTime;
            character.Move(Vector3.up * vertVelocity * Time.deltaTime);
        }
    
    }
}
