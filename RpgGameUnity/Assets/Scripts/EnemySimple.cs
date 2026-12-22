using UnityEngine;

public class EnemySimple : MonoBehaviour
{
    public int maxHp = 60;
    public float moveSpeed = 3.2f;
    public float detectRange = 6f;
    public float attackRange = 1.7f;
    public int attackDamage = 12;
    public float attackCooldown = 1.2f;
    public int expReward = 30;
    public GameObject dropPrefab;
    public float deathDestroyDelay = 0.05f;

    [Header("Aggro / Line of Sight")]
    public bool requireLineOfSight = true;
    public float eyeHeight = 0.9f;
    public bool keepAggroAfterSpotted = true;

    [Header("Model Facing & UI")]
    public float modelYawOffset = 0f;
    public EnemyHealthBarWorld healthBar;

    private int currentHp;
    private float attackTimer;
    private Transform player;
    private GameManager gameManager;
    private bool isRegistered;
    private bool isDead;
    private bool hasAggro;
    private int obstacleMask;

    private void Awake()
    {
        currentHp = maxHp;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        gameManager = FindAnyObjectByType<GameManager>();

        int enemyLayer = LayerMask.GetMask("Enemy");
        int playerLayer = LayerMask.GetMask("Player");
        obstacleMask = ~(enemyLayer | playerLayer);

        if (healthBar != null)
            healthBar.SetHealth(currentHp, maxHp);
    }

    private void Start()
    {
        if (gameManager != null && !isRegistered)
        {
            gameManager.RegisterEnemy();
            isRegistered = true;
        }
    }

    private void Update()
    {
        if (isDead || player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (!hasAggro)
        {
            if (dist <= detectRange && HasLineOfSight())
                hasAggro = true;
            else
                return;
        }
        else if (!keepAggroAfterSpotted && dist > detectRange * 1.5f)
        {
            hasAggro = false;
            return;
        }

        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir) * Quaternion.Euler(0f, modelYawOffset, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 10f * Time.deltaTime);
        }

        if (dist > attackRange)
        {
            MoveTowardsPlayer(dir);
        }
        else
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                PlayerStatsAndCombat stats = player.GetComponent<PlayerStatsAndCombat>();
                if (stats != null && !stats.IsDead)
                    stats.TakeDamage(attackDamage);

                attackTimer = attackCooldown;
            }
        }
    }

    private bool HasLineOfSight()
    {
        if (!requireLineOfSight) return true;

        Vector3 origin = transform.position + Vector3.up * eyeHeight;
        Vector3 target = player.position + Vector3.up * eyeHeight;
        Vector3 toTarget = target - origin;
        float distance = toTarget.magnitude;

        if (Physics.Raycast(origin, toTarget.normalized, out RaycastHit hit, distance, obstacleMask, QueryTriggerInteraction.Ignore))
            return hit.transform == player || hit.transform.IsChildOf(player);

        return true;
    }

    private void MoveTowardsPlayer(Vector3 dir)
    {
        float step = moveSpeed * Time.deltaTime;
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        int wallMask = ~LayerMask.GetMask("Enemy");

        if (!Physics.SphereCast(origin, 0.35f, dir.normalized, out _, step + 0.1f, wallMask, QueryTriggerInteraction.Ignore))
            transform.position += dir.normalized * step;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        hasAggro = true;
        currentHp = Mathf.Max(0, currentHp - amount);

        if (healthBar != null)
            healthBar.SetHealth(currentHp, maxHp);

        if (currentHp <= 0)
            Die();
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        Collider[] colliders = GetComponentsInChildren<Collider>(true);
        foreach (Collider col in colliders)
        {
            col.enabled = false;
            Destroy(col);
        }

        int ignoreLayer = LayerMask.NameToLayer("Ignore Raycast");
        if (ignoreLayer >= 0)
        {
            gameObject.layer = ignoreLayer;
            foreach (Transform child in GetComponentsInChildren<Transform>(true))
                child.gameObject.layer = ignoreLayer;
        }

        foreach (Rigidbody rb in GetComponentsInChildren<Rigidbody>(true))
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        Transform goblin = transform.Find("Goblin");
        if (goblin != null)
        {
            goblin.SetParent(null);
            Destroy(goblin.gameObject, 1.5f);
        }

        PlayerStatsAndCombat stats = player != null ? player.GetComponent<PlayerStatsAndCombat>() : null;
        if (stats != null)
            stats.AddExp(expReward);

        if (dropPrefab != null)
            Instantiate(dropPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);

        if (gameManager != null && isRegistered)
        {
            gameManager.EnemyDefeated();
            isRegistered = false;
        }

        Destroy(gameObject, deathDestroyDelay);
    }
}