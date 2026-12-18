using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public PlayerStatsAndCombat player;
    public Text statsText;
    public GameObject endPanel;
    public Text endTitleText;

    private int aliveEnemies;
    private bool gameEnded;

    private void Start()
    {
        if (endPanel != null)
            endPanel.SetActive(false);

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
                player = p.GetComponent<PlayerStatsAndCombat>();
        }
    }

    private void Update()
    {
        UpdateStatsUI();

        if (gameEnded && Input.GetKeyDown(KeyCode.R))
        {
            Scene active = SceneManager.GetActiveScene();
            SceneManager.LoadScene(active.buildIndex);
        }
    }

    public void RegisterEnemy()
    {
        aliveEnemies++;
    }

    public void EnemyDefeated()
    {
        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
        if (!gameEnded && aliveEnemies == 0 && player != null && !player.isDead)
        {
            ShowEnd(true);
        }
    }

    public void ShowEnd(bool isWin)
    {
        if (gameEnded) return;
        gameEnded = true;

        if (endPanel != null)
            endPanel.SetActive(true);

        if (endTitleText != null)
            endTitleText.text = isWin ? "YOU WIN\nPress R to Restart" : "GAME OVER\nPress R to Restart";
    }

    private void UpdateStatsUI()
    {
        if (statsText == null || player == null) return;
        statsText.text = $"HP: {player.currentHp}/{player.maxHp}  |  LV: {player.level}  |  EXP: {player.exp}  |  Enemies: {aliveEnemies}";
    }
}