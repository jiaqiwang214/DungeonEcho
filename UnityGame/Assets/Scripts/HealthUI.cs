using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField]
    private PlayerHealth playerHealth;

    [SerializeField]
    private Slider healthSlider;

    [SerializeField]
    private Image fillImage;

    private void Start()
    {
        if (playerHealth == null ||
            healthSlider == null)
            return;

        healthSlider.minValue = 0;
        healthSlider.maxValue =
            playerHealth.MaxHealth;

        UpdateHealthBar();
    }

    private void Update()
    {
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (playerHealth == null ||
            healthSlider == null)
            return;

        healthSlider.value =
            playerHealth.CurrentHealth;

        float healthPercent =
            (float)playerHealth.CurrentHealth /
            playerHealth.MaxHealth;

        if (fillImage == null)
            return;

        if (healthPercent > 0.5f)
        {
            fillImage.color =
                new Color32(74, 199, 121, 255);
        }
        else if (healthPercent > 0.2f)
        {
            fillImage.color =
                new Color32(230, 180, 80, 255);
        }
        else
        {
            fillImage.color =
                new Color32(224, 82, 82, 255);
        }
    }
}
