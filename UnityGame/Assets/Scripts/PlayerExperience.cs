using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    [Header("Experience Settings")]

    [SerializeField]
    private int level = 1;

    [SerializeField]
    private int currentXP = 0;

    [SerializeField]
    private int requiredXP = 50;

    public int Level => level;

    public int CurrentXP => currentXP;

    public int RequiredXP => requiredXP;

    public void AddXP(int amount)
    {
        if (amount <= 0)
            return;

        currentXP += amount;

        while (currentXP >= requiredXP)
        {
            currentXP -= requiredXP;

            LevelUp();
        }
    }

    private void LevelUp()
    {
        level++;

        requiredXP = Mathf.CeilToInt(
            requiredXP * 1.25f
        );

        AudioManager.Instance?.PlayLevelUp();

        // Android SDK Analytics.

        SDKManager.Instance?.TrackLevelUp(
            level
        );

        Debug.Log(
            "Level Up! Current Level: " +
            level
        );

        UpgradeManager upgradeManager =
            FindAnyObjectByType<UpgradeManager>();

        if (upgradeManager != null)
        {
            upgradeManager.ShowUpgrades();
        }
    }
}
