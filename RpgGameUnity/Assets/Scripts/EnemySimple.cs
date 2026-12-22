using System;
using UnityEngine;

public class EnemySimple : MonoBehaviour
{
    [Header("Stats")]
    public int maxHp = 100;
    public int currentHp;
    public int expReward = 35;

    [Header("AI & Movement")]
    public float detectRange = 10f;
    public float attackRange = 1.8f;
    public float moveSpeed = 3.2f;
    public float rotateSpeed = 10f;
    public float gravity = -20f;

    [Header("Attack")]
    public int attackDamage = 12;
    public float attackCooldown = 1.4f;
    public float attackHitDelay = 0.35f;

    [Header("Death")]
    public float destroyDelay = 2.2f;
    public bool disableCollidersOnDeath = true;
    public int healOnKill = 20;

    [Header("Animation")]
    public Animator animator;
    public string speedParam = "Speed";
    public string attackTrigger = "Attack";
    public string dieTrigger = "Die";

    [Header("Debug")]
    public bool logDamage = true;

    private Transform playerTransform;
    private PlayerStatsAndCombat playerCombat;
    private CharacterController controller;
    private Rigidbody rb;

    private float verticalVelocity;
    private float attackTimer;
    private float pendingHitTimer = -1f;
    private bool isDead;

    public bool IsDead => isDead;

    private void Awake()
    {
        currentHp = Mathf.Max(1, maxHp);
        isDead = false;

        controller = GetComponent<CharacterController>();
        rb = GetComponent<Rigidbody>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        FindPlayer();
    }

    private void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerCombat = playerObj.GetComponent<PlayerStatsAndCombat>();
            return;
        }

        PlayerStatsAndCombat found = FindAnyObjectByType<PlayerStatsAndCombat>();
        if (found != null)
        {
            playerTransform = found.transform;
            playerCombat = found;
        }
    }

    private void Update()
    {
        if (isDead)
        {
            SetSpeed(0f);
            return;
        }

        if (playerTransform == null)
            FindPlayer();

        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;

        if (pendingHitTimer > 0f)
        {
            pendingHitTimer -= Time.deltaTime;
            if (pendingHitTimer <= 0f)
            {
                pendingHitTimer = -1f;
                DealAttackDamage();
            }
        }

        Vector3 horizontalVel = Vector3.zero;

        if (playerTransform != null && (playerCombat == null || !playerCombat.IsDead))
        {
            Vector3 toPlayer = playerTransform.position - transform.position;
            Vector3 flatDir = new Vector3(toPlayer.x, 0f, toPlayer.z);
            float dist = flatDir.magnitude;

            if (dist <= detectRange)
            {
                if (flatDir.sqrMagnitude > 0.001f)
                {
                    Quaternion lookRot = Quaternion.LookRotation(flatDir.normalized);
                    transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, rotateSpeed * Time.deltaTime);
                }

                if (dist > attackRange)
                {
                    horizontalVel = flatDir.normalized * moveSpeed;
                }
                else if (attackTimer <= 0f)
                {
                    attackTimer = attackCooldown;
                    pendingHitTimer = attackHitDelay;
                    TriggerAnim(attackTrigger);
                }
            }
        }

        ApplyMovement(horizontalVel);
    }

    private void ApplyMovement(Vector3 horizontalVel)
    {
        if (controller != null)
        {
            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            else
                verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = horizontalVel + Vector3.up * verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
            SetSpeed(new Vector3(controller.velocity.x, 0f, controller.velocity.z).magnitude);
        }
        else if (rb != null)
        {
            Vector3 nextPos = rb.position + horizontalVel * Time.deltaTime;
            rb.MovePosition(nextPos);
            SetSpeed(horizontalVel.magnitude);
        }
        else
        {
            transform.position += horizontalVel * Time.deltaTime;
            SetSpeed(horizontalVel.magnitude);
        }
    }

    private void DealAttackDamage()
    {
        if (isDead || playerTransform == null) return;

        float dist = Vector3.Distance(transform.position, playerTransform.position);
        if (dist > attackRange + 0.6f) return;

        if (playerCombat == null)
            playerCombat = playerTransform.GetComponent<PlayerStatsAndCombat>();

        if (playerCombat != null && !playerCombat.IsDead)
            playerCombat.TakeDamage(attackDamage);
    }

    public void TakeDamage(int amount)
    {
        if (isDead || amount <= 0) return;

        currentHp = Mathf.Max(0, currentHp - amount);

        if (logDamage)
            Debug.Log($"[EnemySimple] Enemy took {amount} dmg | frame={Time.frameCount}");

        if (currentHp <= 0)
            Die();
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;
        pendingHitTimer = -1f;
        SetSpeed(0f);
        TriggerAnim(dieTrigger);

        if (playerCombat == null)
            FindPlayer();

        if (playerCombat != null)
        {
            if (expReward > 0)
                playerCombat.AddExp(expReward);

            if (healOnKill > 0)
                playerCombat.Heal(healOnKill);
        }

        if (disableCollidersOnDeath)
        {
            foreach (Collider col in GetComponentsInChildren<Collider>())
                col.enabled = false;
        }

        if (controller != null)
            controller.enabled = false;

        if (destroyDelay > 0f)
            Destroy(gameObject, destroyDelay);
    }

    private void SetSpeed(float value)
    {
        if (animator == null || string.IsNullOrEmpty(speedParam))
            return;

        animator.SetFloat(speedParam, value < 0.05f ? 0f : value);
    }

    private void TriggerAnim(string triggerName)
    {
        if (animator == null || string.IsNullOrEmpty(triggerName))
            return;

        animator.ResetTrigger(triggerName);
        animator.SetTrigger(triggerName);
    }
}