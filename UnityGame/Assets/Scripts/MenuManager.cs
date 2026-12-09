using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class MenuManager : MonoBehaviour
{
    [Header("Menu Panels")]

    [SerializeField]
    private GameObject mainMenuPanel;

    [SerializeField]
    private GameObject pausePanel;

    [SerializeField]
    private GameObject upgradePanel;

    [SerializeField]
    private GameObject settingsPanel;

    [Header("Player Reference")]

    [SerializeField]
    private PlayerHealth playerHealth;

    private static bool skipMainMenu;

    private bool gameStarted;

    private bool isPaused;

    private void Awake()
    {
        pausePanel.SetActive(false);

        if (skipMainMenu)
        {
            skipMainMenu = false;

            StartGame();
        }
        else
        {
            mainMenuPanel.SetActive(true);

            Time.timeScale = 0f;

            gameStarted = false;

            isPaused = false;
        }
    }

    private void Update()
    {
        if (!gameStarted)
            return;

        if (playerHealth == null ||
            playerHealth.IsDead)
            return;

        if (upgradePanel != null &&
            upgradePanel.activeSelf)
            return;

        if (settingsPanel != null &&
            settingsPanel.activeSelf)
            return;

        if (Keyboard.current == null)
            return;

        if (
            Keyboard.current.escapeKey
                .wasPressedThisFrame
        )
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void StartGame()
    {
        if (gameStarted)
            return;

        gameStarted = true;

        isPaused = false;

        mainMenuPanel.SetActive(false);

        pausePanel.SetActive(false);

        Time.timeScale = 1f;

        RunStatsManager.Instance?.StartRun();

        SaveManager.Instance?.RecordGameStart();

        SaveManager.Instance?.RecordWave(1);

        // Android SDK Analytics

        SDKManager.Instance?.TrackGameStart();
    }

    public void PauseGame()
    {
        if (!gameStarted || isPaused)
            return;

        if (playerHealth == null ||
            playerHealth.IsDead)
            return;

        if (upgradePanel != null &&
            upgradePanel.activeSelf)
            return;

        if (settingsPanel != null &&
            settingsPanel.activeSelf)
            return;

        isPaused = true;

        pausePanel.SetActive(true);

        Time.timeScale = 0f;

        // Android SDK Analytics

        SDKManager.Instance?.TrackGamePaused();
    }

    public void ResumeGame()
    {
        if (!gameStarted || !isPaused)
            return;

        if (playerHealth == null ||
            playerHealth.IsDead)
            return;

        if (upgradePanel != null &&
            upgradePanel.activeSelf)
            return;

        if (settingsPanel != null &&
            settingsPanel.activeSelf)
            return;

        isPaused = false;

        pausePanel.SetActive(false);

        Time.timeScale = 1f;

        // Android SDK Analytics

        SDKManager.Instance?.TrackGameResumed();
    }

    public void RestartGame()
    {
        // End the unfinished SDK session.

        SDKManager.Instance?.TrackGameAbandoned(
            "restart_game"
        );

        RunStatsManager.Instance?.EndRun();

        SaveManager.Instance?.SaveData();

        skipMainMenu = true;

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ReturnToMainMenu()
    {
        // End the unfinished SDK session.

        SDKManager.Instance?.TrackGameAbandoned(
            "return_to_main_menu"
        );

        RunStatsManager.Instance?.EndRun();

        SaveManager.Instance?.SaveData();

        skipMainMenu = false;

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void QuitGame()
    {
        SDKManager.Instance?.TrackGameAbandoned(
            "quit_game"
        );

        RunStatsManager.Instance?.EndRun();

        SaveManager.Instance?.SaveData();

        Debug.Log("Quit Game");

        Application.Quit();
    }
}
