using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private PlayerHealth playerHealth;

    [SerializeField]
    private GameObject gameOverPanel;

    [Header("Run Statistics")]
    [SerializeField]
    private TMP_Text runWaveValue;

    [SerializeField]
    private TMP_Text runKillsValue;

    [SerializeField]
    private TMP_Text runCoinsValue;

    [SerializeField]
    private TMP_Text survivalTimeValue;

    private bool hasShown;

    private void Start()
    {
        gameOverPanel.SetActive(false);
        hasShown = false;
    }

    private void Update()
    {
        if (playerHealth == null)
            return;

        if (playerHealth.IsDead && !hasShown)
        {
            ShowGameOver();
        }
    }

    private void ShowGameOver()
    {
        hasShown = true;

        RunStatsManager stats =
            RunStatsManager.Instance;

        if (stats != null)
        {
            if (runWaveValue != null)
            {
                runWaveValue.text =
                    stats.CurrentWave.ToString();
            }

            if (runKillsValue != null)
            {
                runKillsValue.text =
                    stats.Kills.ToString();
            }

            if (runCoinsValue != null)
            {
                runCoinsValue.text =
                    stats.Coins.ToString();
            }

            if (survivalTimeValue != null)
            {
                survivalTimeValue.text =
                    stats.GetFormattedTime();
            }
        }
        else
        {
            Debug.LogWarning(
                "RunStatsManager not found!"
            );
        }

        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        MenuManager menu =
            FindAnyObjectByType<MenuManager>();

        if (menu != null)
        {
            menu.RestartGame();
        }
    }
}
