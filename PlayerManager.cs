using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1.0f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpHeight = 5f;
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private float groundCheckDistance = 0.2f;

    private Animator anim;
    private Transform cameraTransform;
    private CharacterController characterController;
    private Vector3 playerVelocity;
    private bool isGrounded;
    private float currentDirection;
    private CameraManager cameraManager;
    private bool isIndoors;

    public GameManager gameManager;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        cameraTransform = Camera.main.transform;
        anim = GetComponent<Animator>();
        currentDirection = transform.rotation.eulerAngles.y; // Initialize current direction
        cameraManager = Camera.main.GetComponent<CameraManager>();
        isIndoors = false;

        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
        }
    }

    void Update()
    {
        GroundCheck();
        HandleMovement();
        HandleJump();
        ApplyGravity();
    }

    private void GroundCheck()
    {
        // Check if the player is grounded
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundMask);

        if (isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = 0f;
        }
    }

    private void HandleMovement()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        anim.SetBool("IsWalking", x != 0 || z != 0);

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = forward * z + right * x;
        moveDirection.Normalize();

        if (moveDirection != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, moveSpeed * Time.deltaTime * 300f);
            currentDirection = transform.rotation.eulerAngles.y;
        }
        else
        {
            transform.rotation = Quaternion.Euler(new Vector3(0, currentDirection, 0));
        }

        characterController.Move(moveDirection * moveSpeed * Time.deltaTime);

        //gameManager.PlayWalkingSound();
    }

    private void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            playerVelocity.y += Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    private void ApplyGravity()
    {
        playerVelocity.y += gravity * Time.deltaTime;
        characterController.Move(playerVelocity * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, Vector3.down * groundCheckDistance);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("indoor") && !isIndoors)
        {
            isIndoors = true;
            cameraManager.ToggleIndoorState(isIndoors);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("indoor") && isIndoors)
        {
            isIndoors = false;
            cameraManager.ToggleIndoorState(isIndoors);
        }
    }
}
