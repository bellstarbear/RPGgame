using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float rotateSpeed = 14f;
    public float gravity = -20f;

    [Header("Dash (Left Shift)")]
    public KeyCode dashKey = KeyCode.LeftShift;
    public float dashSpeed = 16f;
    public float dashDuration = 0.18f;
    public float dashCooldown = 0.8f;

    [Header("Jump (Spacebar)")]
    public KeyCode jumpKey = KeyCode.Space;
    public float jumpForce = 7.5f;

    [Header("Camera")]
    public Transform cameraTransform;
    public Transform cameraFollow;

    [Header("Animation")]
    public Animator animator;
    public string speedParam = "Speed";
    public string dashTrigger = "Dash";
    public string jumpTrigger = "Jump";

    private CharacterController controller;
    private Rigidbody rb;
    private PlayerStatsAndCombat stats;

    private float verticalVelocity;
    private float dashTimer;
    private float dashCooldownTimer;
    private Vector3 dashDirection;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        rb = GetComponent<Rigidbody>();
        stats = GetComponent<PlayerStatsAndCombat>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        if (stats != null && stats.IsDead)
        {
            SetSpeedParam(0f);
            return;
        }

        if (dashCooldownTimer > 0f)
            dashCooldownTimer -= Time.deltaTime;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = new Vector3(h, 0f, v).normalized;

        Vector3 moveDir = Vector3.zero;
        if (inputDir.sqrMagnitude > 0.001f)
        {
            Transform refCam = cameraTransform != null ? cameraTransform : cameraFollow;
            if (refCam != null)
            {
                Vector3 camForward = Vector3.ProjectOnPlane(refCam.forward, Vector3.up).normalized;
                Vector3 camRight = Vector3.ProjectOnPlane(refCam.right, Vector3.up).normalized;
                moveDir = (camForward * v + camRight * h).normalized;
            }
            else
            {
                moveDir = inputDir;
            }

            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
        }

        bool isGrounded = controller != null ? controller.isGrounded : true;

        if (Input.GetKeyDown(dashKey) && dashCooldownTimer <= 0f && dashTimer <= 0f)
        {
            dashDirection = moveDir.sqrMagnitude > 0.001f ? moveDir : transform.forward;
            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;
            TriggerParam(dashTrigger);
        }

        if (isGrounded)
        {
            if (verticalVelocity < 0f)
                verticalVelocity = -2f;

            if (Input.GetKeyDown(jumpKey) && dashTimer <= 0f)
            {
                verticalVelocity = jumpForce;
                TriggerParam(jumpTrigger);
            }
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        Vector3 horizontalVel;
        if (dashTimer > 0f)
        {
            dashTimer -= Time.deltaTime;
            horizontalVel = dashDirection * dashSpeed;
        }
        else
        {
            horizontalVel = moveDir * moveSpeed;
        }

        if (controller != null)
        {
            Vector3 velocity = horizontalVel + Vector3.up * verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
            SetSpeedParam(controller.velocity.magnitude);
        }
        else if (rb != null)
        {
            Vector3 nextPos = rb.position + horizontalVel * Time.deltaTime;
            rb.MovePosition(nextPos);
            SetSpeedParam(horizontalVel.magnitude);
        }
        else
        {
            transform.position += horizontalVel * Time.deltaTime;
            SetSpeedParam(horizontalVel.magnitude);
        }
    }

    private void SetSpeedParam(float speed)
    {
        if (animator == null || string.IsNullOrEmpty(speedParam))
            return;

        float flatSpeed = speed < 0.05f ? 0f : speed;
        animator.SetFloat(speedParam, flatSpeed);
    }

    private void TriggerParam(string triggerName)
    {
        if (animator == null || string.IsNullOrEmpty(triggerName))
            return;

        animator.ResetTrigger(triggerName);
        animator.SetTrigger(triggerName);
    }
}