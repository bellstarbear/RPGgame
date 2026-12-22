using UnityEngine;
using UnityEngine.SceneManagement;

public class BossRoomGoal : MonoBehaviour
{
    [Header("Enemy Requirement")]
    public bool requireAllEnemiesDefeated = true;
    public float checkInterval = 0.25f;
    public string lockedPromptFormat = "Defeat all enemies first ({0} left)";

    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;
    public float interactRange = 3.2f;
    public bool allowTriggerAutoFinish = false;

    [Header("Victory UI")]
    public string victoryTitle = "VICTORY!";
    public string promptText = "Press [E] to Finish Game";
    public string restartSceneName = "";
    public bool pauseTimeOnFinish = true;

    [Header("Auto Lock On Finish")]
    public bool disablePlayerMovement = true;
    public bool disablePlayerCombat = true;
    public Behaviour[] extraDisableBehaviours;

    private Transform playerTransform;
    private bool playerInRange;
    private bool isFinished;
    private int remainingEnemies;
    private float checkTimer;

    private void Awake()
    {
        FindPlayer();
        RefreshEnemyCount();
    }

    private void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            return;
        }

        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null)
            playerTransform = pm.transform;
    }

    private void RefreshEnemyCount()
    {
        if (!requireAllEnemiesDefeated)
        {
            remainingEnemies = 0;
            return;
        }

        EnemySimple[] enemies = FindObjectsByType<EnemySimple>();
        int aliveCount = 0;

        foreach (EnemySimple enemy in enemies)
        {
            if (enemy != null && enemy.gameObject.activeInHierarchy && !enemy.IsDead)
                aliveCount++;
        }

        remainingEnemies = aliveCount;
    }

    private bool CanFinishGame()
    {
        return !requireAllEnemiesDefeated || remainingEnemies <= 0;
    }

    private void Update()
    {
        if (isFinished)
            return;

        checkTimer -= Time.deltaTime;
        if (checkTimer <= 0f)
        {
            checkTimer = checkInterval;
            RefreshEnemyCount();
        }

        if (playerTransform == null)
        {
            FindPlayer();
            return;
        }

        float dist = Vector3.Distance(transform.position, playerTransform.position);
        playerInRange = dist <= interactRange;

        if (playerInRange && CanFinishGame() && Input.GetKeyDown(interactKey))
            FinishGame();
    }

    private void LateUpdate()
    {
        if (isFinished)
            UnlockCursor();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isFinished || !allowTriggerAutoFinish || !CanFinishGame())
            return;

        if (other.CompareTag("Player") || other.GetComponentInParent<PlayerMovement>() != null)
            FinishGame();
    }

    public void FinishGame()
    {
        if (isFinished)
            return;

        RefreshEnemyCount();
        if (!CanFinishGame())
            return;

        isFinished = true;
        UnlockCursor();
        LockPlayerControls();

        if (pauseTimeOnFinish)
            Time.timeScale = 0f;
    }

    private void LockPlayerControls()
    {
        if (disablePlayerMovement)
        {
            PlayerMovement movement = FindAnyObjectByType<PlayerMovement>();
            if (movement != null)
                movement.enabled = false;
        }

        if (disablePlayerCombat)
        {
            PlayerStatsAndCombat combat = FindAnyObjectByType<PlayerStatsAndCombat>();
            if (combat != null)
                combat.enabled = false;
        }

        if (extraDisableBehaviours != null)
        {
            foreach (Behaviour comp in extraDisableBehaviours)
            {
                if (comp != null)
                    comp.enabled = false;
            }
        }
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnlockCursor();

        if (!string.IsNullOrEmpty(restartSceneName))
            SceneManager.LoadScene(restartSceneName);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        UnlockCursor();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void OnGUI()
    {
        if (!isFinished)
        {
            if (!playerInRange)
                return;

            string message = CanFinishGame()
                ? promptText
                : string.Format(lockedPromptFormat, remainingEnemies);

            GUI.Box(new Rect(Screen.width * 0.5f - 190f, Screen.height - 110f, 380f, 40f), message);
            return;
        }

        UnlockCursor();

        float w = 360f;
        float h = 200f;
        float x = (Screen.width - w) * 0.5f;
        float y = (Screen.height - h) * 0.5f;

        GUI.Box(new Rect(x, y, w, h), victoryTitle);

        if (GUI.Button(new Rect(x + 60f, y + 65f, w - 120f, 42f), "Play Again"))
            RestartGame();

        if (GUI.Button(new Rect(x + 60f, y + 120f, w - 120f, 42f), "Quit Game"))
            QuitGame();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}