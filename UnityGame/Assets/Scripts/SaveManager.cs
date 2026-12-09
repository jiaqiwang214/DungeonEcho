using UnityEngine;

[DefaultExecutionOrder(-200)]
public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance
    {
        get;
        private set;
    }

    private const string HighWaveKey = "HighWave";
    private const string TotalKillsKey = "TotalKills";
    private const string TotalCoinsKey = "TotalCoins";
    private const string TotalGamesKey = "TotalGames";
    private const string TotalDeathsKey = "TotalDeaths";
    private const string BossKillsKey = "BossKills";

    public int HighWave { get; private set; }
    public int TotalKills { get; private set; }
    public int TotalCoins { get; private set; }
    public int TotalGames { get; private set; }
    public int TotalDeaths { get; private set; }
    public int BossKills { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        LoadData();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void LoadData()
    {
        HighWave = PlayerPrefs.GetInt(
            HighWaveKey, 0);

        TotalKills = PlayerPrefs.GetInt(
            TotalKillsKey, 0);

        TotalCoins = PlayerPrefs.GetInt(
            TotalCoinsKey, 0);

        TotalGames = PlayerPrefs.GetInt(
            TotalGamesKey, 0);

        TotalDeaths = PlayerPrefs.GetInt(
            TotalDeathsKey, 0);

        BossKills = PlayerPrefs.GetInt(
            BossKillsKey, 0);

        Debug.Log("Game statistics loaded.");
    }

    public void SaveData()
    {
        PlayerPrefs.SetInt(HighWaveKey, HighWave);
        PlayerPrefs.SetInt(TotalKillsKey, TotalKills);
        PlayerPrefs.SetInt(TotalCoinsKey, TotalCoins);
        PlayerPrefs.SetInt(TotalGamesKey, TotalGames);
        PlayerPrefs.SetInt(TotalDeathsKey, TotalDeaths);
        PlayerPrefs.SetInt(BossKillsKey, BossKills);

        PlayerPrefs.Save();

        Debug.Log(
    "Statistics Saved | " +
    "High Wave: " + HighWave +
    " | Kills: " + TotalKills +
    " | Coins: " + TotalCoins +
    " | Games: " + TotalGames +
    " | Deaths: " + TotalDeaths +
    " | Boss Kills: " + BossKills
);
    }

    public void RecordWave(int wave)
    {
        if (wave > HighWave)
        {
            HighWave = wave;
            SaveData();
        }
    }

    public void RecordKill(bool isBoss = false)
    {
        TotalKills++;

        if (isBoss)
            BossKills++;
    }

    public void RecordCoins(int amount)
    {
        if (amount > 0)
            TotalCoins += amount;
    }

    public void RecordGameStart()
    {
        TotalGames++;
        SaveData();
    }

    public void RecordDeath()
    {
        TotalDeaths++;
        SaveData();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            SaveData();
    }

    private void OnApplicationQuit()
    {
        SaveData();
    }

    public void ResetStatistics()
    {
        HighWave = 0;
        TotalKills = 0;
        TotalCoins = 0;
        TotalGames = 0;
        TotalDeaths = 0;
        BossKills = 0;

        SaveData();
    }
}
