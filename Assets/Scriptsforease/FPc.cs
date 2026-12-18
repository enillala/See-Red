using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FPc : MonoBehaviour
{
   public Transform cameraHolder;
    [SerializeField] float rotSpeed;
    public float mouseSensitivity = 300f;
   private float xRot,yRot;
    public float moveSpeed = 5f;
    private CharacterController controller;
    public float gravity = -9.81f;
    private float verticalVelocity;
    public float jumpForce = 1.5f;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        yRot = mouseX * mouseSensitivity * Time.deltaTime;
        transform.Rotate(0f, yRot, 0f);
        xRot -= mouseY* mouseSensitivity * Time.deltaTime;
        xRot = Mathf.Clamp(xRot, -90f, 90f);
  
    if(Input.GetKeyDown(KeyCode.Escape))
            {

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;


        }
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        Vector3 moveDir = moveX * transform.right + moveY * transform.forward;
        moveDir = moveDir.normalized;

        //controller.Move(moveDir * moveSpeed * Time.deltaTime);

        // apply jump force calculation to reach a specified jump height
        if (controller.isGrounded && Input.GetButtonDown("Jump"))
        {
            verticalVelocity = Mathf.Sqrt(jumpForce* gravity);
        }

        // keep the character grounded without exponentially increasing downwards velocity
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        // apply gravity
        verticalVelocity += gravity * Time.deltaTime;

        // apply vertical velocity to end velocity
        Vector3 velocity = moveDir * moveSpeed;
        velocity.y = verticalVelocity;
        // move character
        controller.Move(velocity * Time.deltaTime);
    }





}

