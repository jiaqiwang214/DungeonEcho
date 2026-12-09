using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossUI : MonoBehaviour
{
    [SerializeField]
    private EnemySpawner spawner;

    [SerializeField]
    private Slider bossHealthBar;

    [SerializeField]
    private TMP_Text bossNameText;

    private void Update()
    {
        if (spawner == null ||
            bossHealthBar == null)
            return;

        EnemyHealth boss = spawner.ActiveBoss;

        if (boss == null)
        {
            bossHealthBar.gameObject.SetActive(false);
            return;
        }

        bossHealthBar.gameObject.SetActive(true);

        bossHealthBar.maxValue = boss.MaxHealth;

        bossHealthBar.value =
            Mathf.Max(0, boss.CurrentHealth);

        if (bossNameText != null)
        {
            bossNameText.text =
                "DUNGEON GUARDIAN  |  " +
                Mathf.Max(0, boss.CurrentHealth)
                + " / " + boss.MaxHealth;
        }
    }
}
