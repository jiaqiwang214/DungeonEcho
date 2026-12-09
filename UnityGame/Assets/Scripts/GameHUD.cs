using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameHUD : MonoBehaviour
{
    [SerializeField]
    private PlayerInventory inventory;

    [SerializeField]
    private PlayerExperience experience;

    [SerializeField]
    private TMP_Text coinText;

    [SerializeField]
    private TMP_Text levelText;

    [SerializeField]
    private Slider xpBar;

    private void Update()
    {
        if (inventory != null && coinText != null)
        {
            coinText.text =
                "COINS: " + inventory.Coins;
        }

        if (experience == null)
            return;

        if (levelText != null)
        {
            levelText.text =
                "LEVEL " + experience.Level;
        }

        if (xpBar != null)
        {
            xpBar.maxValue = experience.RequiredXP;
            xpBar.value = experience.CurrentXP;
        }
    }
}
