using UnityEngine;
using TMPro;

public class WaveUI : MonoBehaviour
{
    [SerializeField]
    private EnemySpawner spawner;

    [SerializeField]
    private TMP_Text waveText;

    [SerializeField]
    private TMP_Text waveInfoText;

    private void Update()
    {
        if (spawner == null)
            return;

        if (waveText != null)
        {
            waveText.text = spawner.IsBossWave
    ? "BOSS WAVE " + spawner.CurrentWave
    : "WAVE " + spawner.CurrentWave;
        }

        if (waveInfoText == null)
            return;

        if (spawner.IsBetweenWaves)
        {
            waveInfoText.text =
                "Next wave in: " +
                Mathf.CeilToInt(
                    spawner.BreakTimer
                );
        }
        else
        {
            waveInfoText.text =
                "Enemies remaining: " +
                spawner.RemainingEnemies;
        }
    }
}
