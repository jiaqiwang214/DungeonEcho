using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]

    [SerializeField]
    private int maxHealth = 100;

    [SerializeField]
    private float invincibleTime = 0.5f;

    private int currentHealth;

    private float nextDamageTime;

    private bool isDead;

    public int CurrentHealth => currentHealth;

    public int MaxHealth => maxHealth;

    public bool IsDead => isDead;

    private void Awake()
    {
        currentHealth = maxHealth;

        isDead = false;
    }

    private void Update()
    {
        if (!isDead)
            return;

        if (Keyboard.current == null)
            return;

        if (
            Keyboard.current.rKey
                .wasPressedThisFrame
        )
        {
            MenuManager menuManager =
                FindAnyObjectByType<MenuManager>();

            if (menuManager != null)
            {
                menuManager.RestartGame();
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        if (Time.time < nextDamageTime)
            return;

        nextDamageTime =
            Time.time + invincibleTime;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        Debug.Log(
            "Player Health: " +
            currentHealth +
            "/" +
            maxHealth
        );

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            AudioManager.Instance?.PlayPlayerHit();
        }
    }

    public void Heal(int amount)
    {
        if (isDead || amount <= 0)
            return;

        currentHealth = Mathf.Min(
            maxHealth,
            currentHealth + amount
        );
    }

    public void UpgradeMaxHealth()
    {
        if (isDead)
            return;

        maxHealth += 20;

        currentHealth += 20;
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        // Finish current run statistics.

        RunStatsManager.Instance?.EndRun();

        SaveManager.Instance?.RecordDeath();

        // Send real game results to Android SDK.

        RunStatsManager stats =
            RunStatsManager.Instance;

        if (stats != null)
        {
            SDKManager.Instance?.TrackGameOver(
                stats.CurrentWave,
                stats.Kills,
                stats.Coins,
                stats.SurvivalTime
            );
        }
        else
        {
            SDKManager.Instance?.TrackGameOver(
                1,
                0,
                0,
                0f
            );
        }

        AudioManager.Instance?.StopBGM();

        AudioManager.Instance?.PlayGameOver();

        Debug.Log("Player died");

        Time.timeScale = 0f;
    }
}
