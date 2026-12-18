using UnityEngine;

public class PlayerStatsAndCombat : MonoBehaviour
{
    public int maxHp = 100;
    public int currentHp = 100;
    public int attackDamage = 25;
    public float attackRange = 1.6f;
    public float attackCooldown = 0.45f;
    public Transform attackPoint;
    public LayerMask enemyLayer;

    public int exp = 0;
    public int level = 1;
    public bool isDead { get; private set; }

    private float attackTimer;
    private GameManager gameManager;

    private void Awake()
    {
        currentHp = maxHp;
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Update()
    {
        if (isDead) return;

        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;

        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J)) && attackTimer <= 0f)
        {
            Attack();
            attackTimer = attackCooldown;
        }
    }

    private void Attack()
    {
        Vector3 center = attackPoint != null ? attackPoint.position : transform.position + transform.forward * 1.2f;
        Collider[] hits = Physics.OverlapSphere(center, attackRange, enemyLayer);

        foreach (Collider hit in hits)
        {
            EnemySimple enemy = hit.GetComponentInParent<EnemySimple>();
            if (enemy != null)
            {
                enemy.TakeDamage(attackDamage);
            }
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHp = Mathf.Max(0, currentHp - amount);
        if (currentHp <= 0)
        {
            isDead = true;
            if (gameManager != null)
                gameManager.ShowEnd(false);
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;
        currentHp = Mathf.Min(maxHp, currentHp + amount);
    }

    public void AddExp(int amount)
    {
        if (isDead) return;

        exp += amount;
        int needed = level * 50;
        while (exp >= needed)
        {
            exp -= needed;
            level++;
            maxHp += 20;
            currentHp = maxHp;
            attackDamage += 10;
            needed = level * 50;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 center = attackPoint != null ? attackPoint.position : transform.position + transform.forward * 1.2f;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(center, attackRange);
    }
}