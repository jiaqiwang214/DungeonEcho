using UnityEngine;

[DefaultExecutionOrder(-150)]
public class RunStatsManager : MonoBehaviour
{
    public static RunStatsManager Instance
    {
        get;
        private set;
    }

    public int CurrentWave { get; private set; }
    public int Kills { get; private set; }
    public int Coins { get; private set; }

    public float SurvivalTime
    {
        get;
        private set;
    }

    public bool IsRunning
    {
        get;
        private set;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        if (IsRunning)
        {
            SurvivalTime += Time.deltaTime;
        }
    }

    public void StartRun()
    {
        CurrentWave = 1;
        Kills = 0;
        Coins = 0;
        SurvivalTime = 0f;

        IsRunning = true;

        Debug.Log("New run started.");
    }

    public void RecordWave(int wave)
    {
        if (!IsRunning)
            return;

        CurrentWave = Mathf.Max(
            CurrentWave, wave
        );
    }

    public void RecordKill()
    {
        if (IsRunning)
            Kills++;
    }

    public void RecordCoins(int amount)
    {
        if (IsRunning && amount > 0)
            Coins += amount;
    }

    public void EndRun()
    {
        if (!IsRunning)
            return;

        IsRunning = false;

        Debug.Log(
            "Run Finished | Wave: " + CurrentWave +
            " | Kills: " + Kills +
            " | Coins: " + Coins +
            " | Time: " + GetFormattedTime()
        );
    }

    public string GetFormattedTime()
    {
        int totalSeconds =
            Mathf.FloorToInt(SurvivalTime);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        return minutes.ToString("00") +
               ":" +
               seconds.ToString("00");
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
