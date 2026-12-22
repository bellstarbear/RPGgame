using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float rotateSpeed = 18f;

    [Header("Dash (Left Shift)")]
    public float dashSpeed = 16f;
    public float dashDuration = 0.18f;
    public float dashCooldown = 0.8f;

    [Header("Jump (Spacebar)")]
    public float jumpForce = 7.5f;
    public float gravity = -20f;

    [Header("Camera")]
    public Transform cameraTransform;
    public CameraFollow cameraFollow;

    private CharacterController controller;
    private Vector3 velocity;
    private float dashTimer;
    private float dashCooldownTimer;
    private Vector3 lastMoveDir = Vector3.forward;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
        if (cameraFollow == null && cameraTransform != null)
            cameraFollow = cameraTransform.GetComponent<CameraFollow>();
    }

    private void Update()
    {
        if (dashCooldownTimer > 0f)
            dashCooldownTimer -= Time.deltaTime;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;

        if (cameraTransform != null)
        {
            forward = cameraTransform.forward;
            right = cameraTransform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();
        }

        Vector3 inputDir = forward * v + right * h;
        if (inputDir.sqrMagnitude > 1f)
            inputDir.Normalize();

        if (cameraFollow != null)
        {
            Quaternion faceYaw = Quaternion.Euler(0f, cameraFollow.yaw, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, faceYaw, rotateSpeed * Time.deltaTime);
        }
        else if (inputDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(inputDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
        }

        if (inputDir.sqrMagnitude > 0.01f)
            lastMoveDir = inputDir;
        else if (cameraFollow != null)
            lastMoveDir = Quaternion.Euler(0f, cameraFollow.yaw, 0f) * Vector3.forward;

        if (Input.GetKeyDown(KeyCode.LeftShift) && dashCooldownTimer <= 0f)
        {
            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;
        }

        if (controller.isGrounded)
        {
            if (velocity.y < 0f)
                velocity.y = -2f;

            if (Input.GetKeyDown(KeyCode.Space))
                velocity.y = jumpForce;
        }

        Vector3 move = dashTimer > 0f
            ? lastMoveDir * dashSpeed
            : inputDir * moveSpeed;

        dashTimer = Mathf.Max(0f, dashTimer - Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controller.Move((move + velocity) * Time.deltaTime);
    }
}