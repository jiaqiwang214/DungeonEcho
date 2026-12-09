using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]

    [SerializeField]
    private int maxHealth = 100;

    [SerializeField]
    private bool isBoss = false;

    [Header("Loot Settings")]

    [SerializeField]
    private GameObject coinPrefab;

    [SerializeField]
    [Range(0f, 1f)]
    private float dropChance = 0.7f;

    [Header("Experience Settings")]

    [SerializeField]
    private int xpReward = 10;

    private int currentHealth;

    private bool isDead;

    public int CurrentHealth => currentHealth;

    public int MaxHealth => maxHealth;

    private void Awake()
    {
        currentHealth = maxHealth;

        isDead = false;
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            AudioManager.Instance?.PlayEnemyHit();
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        // Record current run statistics.

        RunStatsManager.Instance?.RecordKill();

        // Save lifetime statistics.

        SaveManager.Instance?.RecordKill(isBoss);

        // Android SDK Analytics.

        SDKManager.Instance?.TrackEnemyKilled(
            isBoss
        );

        // Play enemy death sound.

        AudioManager.Instance?.PlayEnemyDeath();

        // Give experience and drop loot.

        GiveXP();

        DropLoot();

        Debug.Log(
            isBoss
                ? "Boss defeated"
                : "Enemy defeated"
        );

        Destroy(gameObject);
    }

    private void GiveXP()
    {
        PlayerExperience playerExperience =
            FindAnyObjectByType<PlayerExperience>();

        if (playerExperience != null)
        {
            playerExperience.AddXP(xpReward);
        }
    }

    private void DropLoot()
    {
        if (coinPrefab == null)
            return;

        if (Random.value < dropChance)
        {
            Instantiate(
                coinPrefab,
                transform.position,
                Quaternion.identity
            );
        }
    }

    public void SetMaxHealth(int health)
    {
        maxHealth = Mathf.Max(1, health);

        currentHealth = maxHealth;
    }
}
