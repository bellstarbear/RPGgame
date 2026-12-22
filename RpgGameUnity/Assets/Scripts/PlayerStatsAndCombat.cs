using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStatsAndCombat : MonoBehaviour
{
    [Header("HP & Level")]
    public int maxHp = 100;
    public int currentHp;
    public int exp;
    public int level = 1;
    public int expToNextLevel = 100;

    [Header("Manual Attack (1 Click = 1 Hit)")]
    public KeyCode attackKey = KeyCode.Mouse0;
    public Transform attackPoint;
    public float attackRange = 1.2f;
    public int attackDamage = 20;
    public float attackCooldown = 0.55f;
    public bool allowMultiHitPerSwing = false;
    public LayerMask enemyLayer;
    public LayerMask obstacleLayer;

    public event Action<int, int> OnHpChanged;

    public bool IsDead => currentHp <= 0;
    public bool isDead => IsDead;

    private float cooldownTimer;
    private bool attackPressedThisFrame;
    private readonly HashSet<EnemySimple> hitEnemiesThisSwing = new HashSet<EnemySimple>();

    private void Awake()
    {
        currentHp = maxHp;

        if (enemyLayer == 0)
            enemyLayer = LayerMask.GetMask("Enemy");

        if (obstacleLayer == 0)
            obstacleLayer = LayerMask.GetMask("Default");
    }

    private void Start()
    {
        OnHpChanged?.Invoke(currentHp, maxHp);
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (IsDead)
        {
            attackPressedThisFrame = false;
            return;
        }

        // จับจังหวะกดปุ่มครั้งเดียวต่อ 1 เฟรม (ไม่ใช้ GetKey ค้าง)
        bool clickedNow = attackKey == KeyCode.Mouse0
            ? Input.GetMouseButtonDown(0)
            : Input.GetKeyDown(attackKey);

        if (clickedNow)
            attackPressedThisFrame = true;

        if (attackPressedThisFrame && cooldownTimer <= 0f)
        {
            attackPressedThisFrame = false;
            cooldownTimer = attackCooldown;
            PerformAttack();
        }
    }

    private void PerformAttack()
    {
        hitEnemiesThisSwing.Clear();

        Vector3 origin = attackPoint != null
            ? attackPoint.position
            : transform.position + transform.forward * 0.9f + Vector3.up * 0.8f;

        Collider[] hits = Physics.OverlapSphere(origin, attackRange, enemyLayer, QueryTriggerInteraction.Ignore);

        foreach (Collider col in hits)
        {
            if (col == null) continue;

            EnemySimple enemy = col.GetComponentInParent<EnemySimple>();
            if (enemy == null || hitEnemiesThisSwing.Contains(enemy))
                continue;

            Vector3 rayOrigin = transform.position + Vector3.up * 0.9f;
            Vector3 targetPos = col.bounds.center;
            Vector3 dir = targetPos - rayOrigin;
            float dist = dir.magnitude;

            if (dist > 0.001f && Physics.Raycast(rayOrigin, dir.normalized, dist, obstacleLayer, QueryTriggerInteraction.Ignore))
                continue;

            hitEnemiesThisSwing.Add(enemy);
            enemy.TakeDamage(attackDamage);

            if (!allowMultiHitPerSwing)
                break;
        }
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;

        currentHp = Mathf.Max(0, currentHp - amount);
        OnHpChanged?.Invoke(currentHp, maxHp);
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0) return;

        currentHp = Mathf.Min(maxHp, currentHp + amount);
        OnHpChanged?.Invoke(currentHp, maxHp);
    }

    public void AddExp(int amount)
    {
        if (amount <= 0) return;

        exp += amount;
        while (exp >= expToNextLevel)
        {
            exp -= expToNextLevel;
            level++;
            expToNextLevel = Mathf.RoundToInt(expToNextLevel * 1.25f);
            maxHp += 15;
            currentHp = maxHp;
            OnHpChanged?.Invoke(currentHp, maxHp);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = attackPoint != null
            ? attackPoint.position
            : transform.position + transform.forward * 0.9f + Vector3.up * 0.8f;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(origin, attackRange);
    }
}