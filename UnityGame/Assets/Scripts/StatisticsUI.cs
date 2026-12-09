using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class StatisticsUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField]
    private GameObject statisticsPanel;

    [SerializeField]
    private GameObject mainMenuPanel;

    [Header("Statistics Text")]
    [SerializeField]
    private TMP_Text highWaveValue;

    [SerializeField]
    private TMP_Text totalKillsValue;

    [SerializeField]
    private TMP_Text totalCoinsValue;

    [SerializeField]
    private TMP_Text totalGamesValue;

    [SerializeField]
    private TMP_Text totalDeathsValue;

    [SerializeField]
    private TMP_Text bossKillsValue;

    private void Start()
    {
        statisticsPanel.SetActive(false);
    }

    private void Update()
    {
        if (!statisticsPanel.activeSelf)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseStatistics();
        }
    }

    public void OpenStatistics()
    {
        AudioManager.Instance?.PlayButtonClick();

        mainMenuPanel.SetActive(false);

        statisticsPanel.SetActive(true);

        Time.timeScale = 0f;

        RefreshStatistics();
    }

    public void CloseStatistics()
    {
        AudioManager.Instance?.PlayButtonClick();

        statisticsPanel.SetActive(false);

        mainMenuPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RefreshStatistics()
    {
        SaveManager save = SaveManager.Instance;

        if (save == null)
        {
            Debug.LogWarning(
                "SaveManager not found!"
            );

            return;
        }

        highWaveValue.text =
            save.HighWave.ToString();

        totalKillsValue.text =
            save.TotalKills.ToString();

        totalCoinsValue.text =
            save.TotalCoins.ToString();

        totalGamesValue.text =
            save.TotalGames.ToString();

        totalDeathsValue.text =
            save.TotalDeaths.ToString();

        bossKillsValue.text =
            save.BossKills.ToString();
    }
}
