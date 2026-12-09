using System;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class SDKManager : MonoBehaviour
{
    public static SDKManager Instance
    {
        get;
        private set;
    }

    private const string BridgeClassName =
        "com.jiaqiwang.dungeonechosdk.UnityBridge";

    [Header("SDK Configuration")]
    [SerializeField] private bool enableSDK = true;
    [SerializeField] private bool runSelfTestOnStart = false;
    [SerializeField] private bool printDeviceInfo = true;

    [Header("Performance Monitoring")]
    [SerializeField] private float sampleInterval = 5f;

    private bool initialized;
    private bool runActive;
    private bool applicationPaused;

    private float sampleTimer;
    private float frameTimeTotal;
    private int frameCount;

    public bool IsInitialized => initialized;

#if UNITY_ANDROID && !UNITY_EDITOR
    private AndroidJavaClass sdkBridge;
#endif

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        InitializeSDK();
    }

    private void Start()
    {
        if (!initialized)
            return;

        Debug.Log("[SDK] Version: " + GetSDKVersion());

        Debug.Log("[SDK] Status: " + GetSDKStatus());

        if (printDeviceInfo)
        {
            Debug.Log(
                "[SDK] Device Info: " + GetDeviceInfo()
            );
        }

        if (runSelfTestOnStart)
        {
            RunSelfTest();
        }
    }

    public void InitializeSDK()
    {
        if (!enableSDK || initialized)
            return;

#if UNITY_ANDROID && !UNITY_EDITOR

        try
        {
            using (
                AndroidJavaClass unityPlayer =
                    new AndroidJavaClass(
                        "com.unity3d.player.UnityPlayer"
                    )
            )
            using (
                AndroidJavaObject activity =
                    unityPlayer.GetStatic<AndroidJavaObject>(
                        "currentActivity"
                    )
            )
            {
                if (activity == null)
                {
                    Debug.LogWarning(
                        "[SDK] Android Activity not available"
                    );

                    return;
                }

                sdkBridge = new AndroidJavaClass(
                    BridgeClassName
                );

                initialized = sdkBridge.CallStatic<bool>(
                    "initialize",
                    activity
                );
            }

            if (initialized)
            {
                Debug.Log(
                    "[SDK] Initialization successful"
                );
            }
            else
            {
                Debug.LogWarning(
                    "[SDK] Initialization failed"
                );

                sdkBridge?.Dispose();
                sdkBridge = null;
            }
        }
        catch (Exception e)
        {
            initialized = false;

            sdkBridge?.Dispose();
            sdkBridge = null;

            Debug.LogError(
                "[SDK] Initialization exception: " + e
            );
        }

#else

        Debug.Log(
            "[SDK] Android SDK is disabled " +
            "in Unity Editor or non-Android platforms"
        );

#endif
    }

    // ==========================================
    // JNI VOID METHOD
    // ==========================================

    private bool CallSDKVoid(
        string method,
        params object[] args
    )
    {
#if UNITY_ANDROID && !UNITY_EDITOR

        if (!initialized || sdkBridge == null)
            return false;

        try
        {
            sdkBridge.CallStatic(method, args);

            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning(
                "[SDK] " + method +
                " failed: " + e.Message
            );
        }

#endif

        return false;
    }

    // ==========================================
    // JNI METHOD WITH RETURN VALUE
    // ==========================================

    private T CallSDKResult<T>(
        string method,
        T fallback,
        params object[] args
    )
    {
#if UNITY_ANDROID && !UNITY_EDITOR

        if (!initialized || sdkBridge == null)
            return fallback;

        try
        {
            return sdkBridge.CallStatic<T>(
                method,
                args
            );
        }
        catch (Exception e)
        {
            Debug.LogWarning(
                "[SDK] " + method +
                " failed: " + e.Message
            );
        }

#endif

        return fallback;
    }

    // ==========================================
    // SDK INFORMATION
    // ==========================================

    public string GetSDKVersion()
    {
        return CallSDKResult<string>(
            "getSDKVersion",
            "Unavailable"
        );
    }

    public string GetSDKStatus()
    {
        return CallSDKResult<string>(
            "getSDKStatus",
            "{}"
        );
    }

    public string GetDeviceInfo()
    {
        return CallSDKResult<string>(
            "getDeviceInfo",
            "{}"
        );
    }

    // ==========================================
    // NATIVE LOGGER
    // ==========================================

    public void LogDebug(string message)
    {
        CallSDKVoid("logDebug", message);
    }

    public void LogInfo(string message)
    {
        CallSDKVoid("logInfo", message);
    }

    public void LogWarning(string message)
    {
        CallSDKVoid("logWarning", message);
    }

    public void LogError(string message)
    {
        CallSDKVoid("logError", message);
    }

    public string GetLogs()
    {
        return CallSDKResult<string>(
            "getLogs",
            ""
        );
    }

    // ==========================================
    // GAME ANALYTICS
    // ==========================================

    public void TrackGameStart()
    {
        if (!initialized)
            return;

        if (runActive)
        {
            TrackGameAbandoned("new_game");
        }

        runActive = CallSDKVoid("gameStarted");

        ResetFrameMetrics();
    }

    public void TrackGameOver(
        int wave,
        int kills,
        int coins,
        float survivalTime
    )
    {
        if (!runActive)
            return;

        CallSDKVoid(
            "gameOver",
            wave,
            kills,
            coins,
            survivalTime
        );

        runActive = false;

        ResetFrameMetrics();
    }

    public void TrackGameAbandoned(string reason)
    {
        if (!runActive)
            return;

        CallSDKVoid("gameAbandoned", reason);

        runActive = false;

        ResetFrameMetrics();
    }

    public void TrackEnemyKilled(bool isBoss)
    {
        if (!runActive)
            return;

        CallSDKVoid("enemyKilled", isBoss);
    }

    public void TrackCoinCollected(int amount)
    {
        if (!runActive || amount <= 0)
            return;

        CallSDKVoid("coinCollected", amount);
    }

    public void TrackLevelUp(int level)
    {
        if (!runActive)
            return;

        CallSDKVoid("levelUp", level);
    }

    public void TrackWaveStarted(int wave)
    {
        if (!runActive || wave <= 1)
            return;

        CallSDKVoid("waveStarted", wave);
    }

    public void TrackUpgradeSelected(
        string upgradeType
    )
    {
        if (!runActive)
            return;

        CallSDKVoid(
            "upgradeSelected",
            upgradeType
        );
    }

    public void TrackGamePaused()
    {
        if (!runActive)
            return;

        CallSDKVoid("gamePaused");

        ResetFrameMetrics();
    }

    public void TrackGameResumed()
    {
        if (!runActive)
            return;

        CallSDKVoid("gameResumed");

        ResetFrameMetrics();
    }

    public string GetEvents()
    {
        return CallSDKResult<string>(
            "getEvents",
            ""
        );
    }

    // ==========================================
    // PERFORMANCE MONITORING
    // ==========================================

    private void Update()
    {
        if (!initialized || !runActive)
            return;

        if (applicationPaused ||
            Time.timeScale == 0f)
        {
            ResetFrameMetrics();
            return;
        }

        float delta = Time.unscaledDeltaTime;

        if (delta <= 0f)
            return;

        sampleTimer += delta;
        frameTimeTotal += delta;
        frameCount++;

        if (
            sampleTimer <
            Mathf.Max(5f, sampleInterval)
        )
        {
            return;
        }

        if (frameCount > 0 &&
            frameTimeTotal > 0f)
        {
            float fps =
                frameCount / frameTimeTotal;

            float frameTimeMs =
                frameTimeTotal /
                frameCount * 1000f;

            bool updated = CallSDKVoid(
                "updateFrameMetrics",
                fps,
                frameTimeMs
            );

            if (updated)
            {
                CallSDKResult<bool>(
                    "logPerformance",
                    false
                );
            }
        }

        ResetFrameMetrics();
    }

    private void ResetFrameMetrics()
    {
        sampleTimer = 0f;
        frameTimeTotal = 0f;
        frameCount = 0;
    }

    public string GetPerformanceInfo()
    {
        return CallSDKResult<string>(
            "getPerformanceInfo",
            "{}"
        );
    }

    public string GetPerformanceSummary()
    {
        return CallSDKResult<string>(
            "getPerformanceSummary",
            "{}"
        );
    }

    // ==========================================
    // CRASH REPORTING
    // ==========================================

    public bool ReportException(string message)
    {
        return CallSDKResult<bool>(
            "reportException",
            false,
            message
        );
    }

    public bool TestNonFatalException()
    {
        return CallSDKResult<bool>(
            "testNonFatalException",
            false
        );
    }

    public string GetLatestCrashReport()
    {
        return CallSDKResult<string>(
            "getLatestCrashReport",
            ""
        );
    }

    // ==========================================
    // SDK SELF TEST
    // ==========================================

    public void RunSelfTest()
    {
        if (!initialized)
        {
            Debug.LogWarning(
                "[SDK] Self-test unavailable"
            );

            return;
        }

        string result = CallSDKResult<string>(
            "runSelfTest",
            "{\"success\":false}"
        );

        Debug.Log(
            "[SDK] Self Test Result: " + result
        );
    }

    // ==========================================
    // APPLICATION LIFECYCLE
    // ==========================================

    private void OnApplicationPause(bool paused)
    {
        applicationPaused = paused;

        ResetFrameMetrics();
    }

    private void OnApplicationQuit()
    {
        ShutdownSDK();
    }

    public void ShutdownSDK()
    {
        if (!initialized)
            return;

        if (runActive)
        {
            TrackGameAbandoned(
                "application_quit"
            );
        }

        CallSDKVoid("shutdown");

        initialized = false;

#if UNITY_ANDROID && !UNITY_EDITOR

        sdkBridge?.Dispose();
        sdkBridge = null;

#endif
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        ShutdownSDK();

        Instance = null;
    }
}
