using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class UpgradeManager : MonoBehaviour
{
    [Header("Upgrade UI")]

    [SerializeField]
    private GameObject upgradePanel;

    [SerializeField]
    private Button[] upgradeButtons;

    [Header("Player References")]

    [SerializeField]
    private PlayerController playerController;

    [SerializeField]
    private PlayerHealth playerHealth;

    [SerializeField]
    private WeaponShoot weaponShoot;

    private enum UpgradeType
    {
        Damage,
        FireRate,
        MoveSpeed,
        Heal,
        MaxHealth
    }

    private int pendingUpgrades;

    private bool isChoosing;

    private void Start()
    {
        upgradePanel.SetActive(false);
    }

    public void ShowUpgrades()
    {
        if (playerHealth != null &&
            playerHealth.IsDead)
            return;

        pendingUpgrades++;

        if (!isChoosing)
        {
            DisplayChoices();
        }
    }

    private void DisplayChoices()
    {
        if (playerHealth != null &&
            playerHealth.IsDead)
        {
            pendingUpgrades = 0;

            isChoosing = false;

            upgradePanel.SetActive(false);

            return;
        }

        isChoosing = true;

        Time.timeScale = 0f;

        upgradePanel.SetActive(true);

        List<UpgradeType> availableUpgrades =
            new List<UpgradeType>
            {
                UpgradeType.Damage,
                UpgradeType.FireRate,
                UpgradeType.MoveSpeed,
                UpgradeType.Heal,
                UpgradeType.MaxHealth
            };

        foreach (Button button in upgradeButtons)
        {
            if (button == null)
                continue;

            button.onClick.RemoveAllListeners();

            if (availableUpgrades.Count == 0)
            {
                button.gameObject.SetActive(false);

                continue;
            }

            button.gameObject.SetActive(true);

            int randomIndex = Random.Range(
                0,
                availableUpgrades.Count
            );

            UpgradeType selectedUpgrade =
                availableUpgrades[randomIndex];

            availableUpgrades.RemoveAt(
                randomIndex
            );

            TMP_Text buttonText =
                button.GetComponentInChildren<TMP_Text>();

            if (buttonText != null)
            {
                buttonText.text =
                    GetUpgradeText(selectedUpgrade);
            }

            button.onClick.AddListener(
                () => ApplyUpgrade(selectedUpgrade)
            );
        }
    }

    private string GetUpgradeText(
        UpgradeType upgradeType
    )
    {
        switch (upgradeType)
        {
            case UpgradeType.Damage:
                return "Damage +25%";

            case UpgradeType.FireRate:
                return "Fire Rate +20%";

            case UpgradeType.MoveSpeed:
                return "Move Speed +15%";

            case UpgradeType.Heal:
                return "Restore 30 HP";

            case UpgradeType.MaxHealth:
                return "Max Health +20";

            default:
                return "Upgrade";
        }
    }

    private void ApplyUpgrade(
        UpgradeType upgradeType
    )
    {
        if (!isChoosing)
            return;

        if (playerHealth != null &&
            playerHealth.IsDead)
            return;

        switch (upgradeType)
        {
            case UpgradeType.Damage:

                weaponShoot?.UpgradeDamage();

                break;

            case UpgradeType.FireRate:

                weaponShoot?.UpgradeFireRate();

                break;

            case UpgradeType.MoveSpeed:

                playerController?.UpgradeMoveSpeed();

                break;

            case UpgradeType.Heal:

                playerHealth?.Heal(30);

                break;

            case UpgradeType.MaxHealth:

                playerHealth?.UpgradeMaxHealth();

                break;
        }

        // Android SDK Analytics.

        SDKManager.Instance?
            .TrackUpgradeSelected(
                upgradeType.ToString()
            );

        AudioManager.Instance?
            .PlayButtonClick();

        pendingUpgrades--;

        Debug.Log(
            "Upgrade selected: " +
            upgradeType
        );

        if (pendingUpgrades > 0)
        {
            DisplayChoices();
        }
        else
        {
            pendingUpgrades = 0;

            isChoosing = false;

            upgradePanel.SetActive(false);

            Time.timeScale = 1f;
        }
    }
}
