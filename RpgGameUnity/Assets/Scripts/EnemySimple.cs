using UnityEngine;

public class EnemySimple : MonoBehaviour
{
    public int maxHp = 60;
    public float moveSpeed = 3.2f;
    public float detectRange = 18f;
    public float attackRange = 1.7f;
    public int attackDamage = 12;
    public float attackCooldown = 1.2f;
    public int expReward = 30;
    public GameObject dropPrefab;

    private int currentHp;
    private float attackTimer;
    private Transform player;
    private GameManager gameManager;
    private bool isRegistered;

    private void Awake()
    {
        currentHp = maxHp;
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        gameManager = FindFirstObjectByType<GameManager>();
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
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= detectRange)
        {
            Vector3 dir = player.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
            }

            if (dist > attackRange)
            {
                transform.position += dir.normalized * moveSpeed * Time.deltaTime;
            }
            else
            {
                attackTimer -= Time.deltaTime;
                if (attackTimer <= 0f)
                {
                    PlayerStatsAndCombat stats = player.GetComponent<PlayerStatsAndCombat>();
                    if (stats != null)
                        stats.TakeDamage(attackDamage);

                    attackTimer = attackCooldown;
                }
            }
        }
    }

    public void TakeDamage(int amount)
    {
        currentHp -= amount;
        if (currentHp <= 0)
        {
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

            Destroy(gameObject);
        }
    }
}