using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using System;


[RequireComponent(typeof(CharacterController))]
public class MovePlayer : MonoBehaviour
{
    [Header("Movement & Jump")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float playerRotateDampening = 0.12f;

    [Header("Cinemachine Orbital Follow")]
    [SerializeField] private Transform playerCamera; // Main Camera (có CinemachineBrain)
    [SerializeField] private CinemachineOrbitalFollow orbitalFollow;
    [SerializeField] private float horizontalSensitivity = 0.25f;
    [SerializeField] private float verticalSensitivity = 0.15f;
    [SerializeField] private bool invertY = false;
    [SerializeField] private bool syncCharacterYawOnDrag = false; // Bật nếu muốn nhân vật xoay theo góc camera khi kéo chuột trái
    public event Action<PlayerState> OnChangePlayerState;

    private PlayerController controls;
    private CharacterController playerController;

    private Vector2 moveInput;
    private bool isDraggingLeftMouse;
    private float turnSmoothingVelocity;
    private float verticalVelocity;
    private bool isDead = false;

    private void Awake()
    {
        controls = new PlayerController();
        playerController = GetComponent<CharacterController>();
        if (playerCamera == null) playerCamera = Camera.main.transform;
        if (orbitalFollow == null) orbitalFollow = FindFirstObjectByType<CinemachineOrbitalFollow>();
    }

    private void OnEnable()
    {
        controls.player.Enable();

        controls.player.Move.performed += OnMove;
        controls.player.Move.canceled += OnMove;

        controls.player.Jump.performed += OnJump;

        controls.player.RotateCamera.started += OnRotateCameraStarted;
        controls.player.RotateCamera.canceled += OnRotateCameraCanceled;
    }

    private void OnDisable()
    {
        controls.player.Move.performed -= OnMove;
        controls.player.Move.canceled -= OnMove;

        controls.player.Jump.performed -= OnJump;

        controls.player.RotateCamera.started -= OnRotateCameraStarted;
        controls.player.RotateCamera.canceled -= OnRotateCameraCanceled;

        controls.player.Disable();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        if (moveInput.magnitude > 0f) OnChangePlayerState?.Invoke(PlayerState.Walking);
        else OnChangePlayerState?.Invoke(PlayerState.Idle);
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (playerController.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            OnChangePlayerState?.Invoke(PlayerState.Jump);
        }
    }

    private void OnRotateCameraStarted(InputAction.CallbackContext context)
    {
        isDraggingLeftMouse = true;
    }

    private void OnRotateCameraCanceled(InputAction.CallbackContext context)
    {
        isDraggingLeftMouse = false;
    }

    private void Update()
    {
        if (isDead)
        {
            ApplyGravity();
            playerController.Move(new Vector3(0f, verticalVelocity, 0f) * Time.deltaTime);
            return;
        }
        HandleOrbitDrag();
        ApplyGravity();
        PlayerMoveAndRotate();
    }

    private void HandleOrbitDrag()
    {
        if (!isDraggingLeftMouse || orbitalFollow == null) return;

        Vector2 lookDelta = controls.player.Look.ReadValue<Vector2>();
        float ySign = invertY ? 1f : -1f;

        orbitalFollow.HorizontalAxis.Value += lookDelta.x * horizontalSensitivity;
        orbitalFollow.VerticalAxis.Value += lookDelta.y * verticalSensitivity * ySign;

        if (syncCharacterYawOnDrag && playerCamera != null)
        {
            float cameraYaw = playerCamera.eulerAngles.y;
            transform.rotation = Quaternion.Euler(0f, cameraYaw, 0f);
        }
    }

    private void ApplyGravity()
    {
        if (playerController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;
    }

    private void PlayerMoveAndRotate()
    {
        Vector3 inputDir = new Vector3(moveInput.x, 0f, moveInput.y).normalized;
        Vector3 verticalMove = new Vector3(0f, verticalVelocity, 0f);

        if (inputDir.magnitude >= 0.1f && playerCamera != null)
        {
            float cameraYaw = playerCamera.eulerAngles.y;
            float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg + cameraYaw;

            if (!syncCharacterYawOnDrag)
            {
                float smoothAngle = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y,
                    targetAngle,
                    ref turnSmoothingVelocity,
                    playerRotateDampening
                );
                transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);
            }
            else
            {
                transform.rotation = Quaternion.Euler(0f, cameraYaw, 0f);
            }

            Vector3 moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            playerController.Move((moveDirection.normalized * moveSpeed + verticalMove) * Time.deltaTime);
        }
        else
        {
            playerController.Move(verticalMove * Time.deltaTime);
        }
    }

    public void TriggerDeathState()
    {
        if (isDead) return;
        isDead = true;

        moveInput = Vector2.zero;
        isDraggingLeftMouse = false;
        controls.player.Disable();

        OnChangePlayerState?.Invoke(PlayerState.Death);
    }
}