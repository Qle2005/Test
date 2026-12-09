using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimationPlayer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Smoothing")]
    [Tooltip("Thời gian làm mượt khi chuyển giữa Idle (0) và Walk (1)")]
    [SerializeField] private float blendDampTime = 0.12f;

    [Tooltip("Thời gian crossfade khi về lại Idle-Walk sau khi nhảy")]
    [SerializeField] private float returnToLocomotionDuration = 0.15f;

    private static readonly int BlendHash = Animator.StringToHash("Blend");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int DeathHash = Animator.StringToHash("Death");
    private static readonly int IdleWalkStateHash = Animator.StringToHash("Idle-Walk");

    private MovePlayer player;
    private CharacterController characterController;

    private float targetBlend;
    private bool isJumping;
    private bool isDead;

    private void Awake()
    {
        player = GetComponentInParent<MovePlayer>();
        if (player != null)
        {
            characterController = player.GetComponent<CharacterController>();
        }

        if (animator == null)
        {
            animator = GetComponent<Animator>();
            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }
        }
    }

    private void OnEnable()
    {
        if (player != null)
        {
            player.OnChangePlayerState += HandleSwitchState;
        }
    }

    private void OnDestroy()
    {
        if (player != null)
        {
            player.OnChangePlayerState -= HandleSwitchState;
        }
    }

    private void Update()
    {
        if (animator == null || isDead) return;

        // Làm mượt giá trị Blend liên tục theo frame để không bị giật khi bắt đầu/dừng di chuyển
        animator.SetFloat(BlendHash, targetBlend, blendDampTime, Time.deltaTime);

        // Khi đang nhảy và nhân vật đã chạm đất trở lại -> chuyển mượt về Idle-Walk
        if (isJumping && characterController != null && characterController.isGrounded)
        {
            isJumping = false;
            animator.CrossFadeInFixedTime(IdleWalkStateHash, returnToLocomotionDuration);
        }
    }

    private void HandleSwitchState(PlayerState newState)
    {
        if (animator == null || isDead) return;

        switch (newState)
        {
            case PlayerState.Idle:
                targetBlend = 0f;
                break;

            case PlayerState.Walking:
                targetBlend = 1f;
                break;

            case PlayerState.Jump:
                isJumping = true;
                animator.ResetTrigger(JumpHash);
                animator.SetTrigger(JumpHash);
                break;

            case PlayerState.Death:
                isDead = true;
                targetBlend = 0f;
                animator.SetFloat(BlendHash, 0f);
                animator.ResetTrigger(DeathHash);
                animator.SetTrigger(DeathHash);
                break;
        }
    }
}