package com.jiaqiwang.dungeonechosdk

import android.content.Context
import android.util.Log
import org.json.JSONObject

object UnityBridge {

    private const val TAG = "DungeonEchoSDK"

    // ==============================
    // SDK Initialization
    // ==============================

    @JvmStatic
    @Synchronized
    fun initialize(context: Context): Boolean {

        return try {

            if (!DungeonEchoSDK.isInitialized()) {

                DungeonEchoSDK.initialize(
                    context.applicationContext
                )
            }

            if (!CrashHandler.isInstalled()) {

                CrashHandler.install()
            }

            GameLogger.info(
                "UnityBridge initialized successfully"
            )

            DeviceInfo.printDeviceInfo()

            true

        } catch (e: Exception) {

            Log.e(
                TAG,
                "UnityBridge initialization failed",
                e
            )

            false
        }
    }

    @JvmStatic
    fun isInitialized(): Boolean {

        return DungeonEchoSDK.isInitialized()
    }

    @JvmStatic
    fun getSDKVersion(): String {

        return DungeonEchoSDK.getSDKVersion()
    }

    @JvmStatic
    @Synchronized
    fun shutdown() {

        if (!DungeonEchoSDK.isInitialized()) {
            return
        }

        try {

            PerformanceMonitor.stopMonitoring()

            GameAnalytics.endSession()

            CrashHandler.uninstall()

            GameLogger.info(
                "UnityBridge shutting down"
            )

        } finally {

            DungeonEchoSDK.shutdown()
        }
    }

    // ==============================
    // Device Information
    // ==============================

    @JvmStatic
    fun getDeviceInfo(): String {

        return DeviceInfo.getDeviceInfoJson()
    }

    @JvmStatic
    fun getDeviceModel(): String {

        return DeviceInfo.getModel()
    }

    @JvmStatic
    fun getAndroidVersion(): String {

        return DeviceInfo.getAndroidVersion()
    }

    @JvmStatic
    fun getApiLevel(): Int {

        return DeviceInfo.getApiLevel()
    }

    // ==============================
    // Game Logger
    // ==============================

    @JvmStatic
    fun logDebug(message: String) {

        GameLogger.debug(message)
    }

    @JvmStatic
    fun logInfo(message: String) {

        GameLogger.info(message)
    }

    @JvmStatic
    fun logWarning(message: String) {

        GameLogger.warn(message)
    }

    @JvmStatic
    fun logError(message: String) {

        GameLogger.error(message)
    }

    @JvmStatic
    fun setLoggingEnabled(enabled: Boolean) {

        GameLogger.setLoggingEnabled(enabled)
    }

    @JvmStatic
    fun getLogs(): String {

        return GameLogger.readLogs()
    }

    @JvmStatic
    fun getLogFilePath(): String {

        return GameLogger.getLogFilePath()
    }

    @JvmStatic
    fun clearLogs(): Boolean {

        return GameLogger.clearLogs()
    }

    // ==============================
    // Game Analytics
    // ==============================

    @JvmStatic
    fun setAnalyticsEnabled(enabled: Boolean) {

        if (!enabled) {

            GameAnalytics.endSession()
        }

        GameAnalytics.setAnalyticsEnabled(enabled)
    }

    @JvmStatic
    fun trackEvent(
        eventName: String,
        parametersJson: String
    ): Boolean {

        return GameAnalytics.trackEvent(
            eventName,
            parametersJson
        )
    }

    @JvmStatic
    fun gameStarted() {

        if (!isInitialized()) {
            return
        }

        // End any previous unfinished game session.

        GameAnalytics.endSession()

        GameAnalytics.trackGameStart()

        GameAnalytics.trackWaveStarted(1)

        PerformanceMonitor.stopMonitoring()

        PerformanceMonitor.startMonitoring()

        GameLogger.info("Game started")
    }

    @JvmStatic
    fun gameOver(
        wave: Int,
        kills: Int,
        coins: Int,
        survivalTime: Float
    ) {

        if (!isInitialized()) {
            return
        }

        val safeTime =
            if (survivalTime.isFinite()) {
                survivalTime.coerceAtLeast(0f)
            } else {
                0f
            }

        GameAnalytics.trackGameOver(
            wave,
            kills,
            coins,
            safeTime
        )

        PerformanceMonitor.stopMonitoring()

        GameLogger.info("Game over")
    }

    @JvmStatic
    fun gameAbandoned(reason: String) {

        if (!isInitialized()) {
            return
        }

        val parameters = JSONObject()
            .put("reason", reason.take(100))

        GameAnalytics.trackEvent(
            "game_abandoned",
            parameters.toString()
        )

        GameAnalytics.endSession()

        PerformanceMonitor.stopMonitoring()
    }

    @JvmStatic
    fun enemyKilled(isBoss: Boolean) {

        GameAnalytics.trackEnemyKilled(isBoss)
    }

    @JvmStatic
    fun coinCollected(amount: Int) {

        if (amount > 0) {

            GameAnalytics.trackCoinCollected(amount)
        }
    }

    @JvmStatic
    fun levelUp(level: Int) {

        GameAnalytics.trackLevelUp(level)
    }

    @JvmStatic
    fun waveStarted(wave: Int) {

        GameAnalytics.trackWaveStarted(wave)
    }

    @JvmStatic
    fun upgradeSelected(upgradeType: String) {

        GameAnalytics.trackUpgradeSelected(
            upgradeType
        )
    }

    @JvmStatic
    fun gamePaused() {

        GameAnalytics.trackGamePaused()
    }

    @JvmStatic
    fun gameResumed() {

        GameAnalytics.trackGameResumed()
    }

    @JvmStatic
    fun getSessionId(): String {

        return GameAnalytics.getSessionId()
    }

    @JvmStatic
    fun getEventCount(): Int {

        return GameAnalytics.getEventCount()
    }

    @JvmStatic
    fun getEvents(): String {

        return GameAnalytics.readEvents()
    }

    @JvmStatic
    fun getEventFilePath(): String {

        return GameAnalytics.getEventFilePath()
    }

    @JvmStatic
    fun clearEvents(): Boolean {

        return GameAnalytics.clearEvents()
    }

    // ==============================
    // Performance Monitoring
    // ==============================

    @JvmStatic
    fun startPerformanceMonitoring(): Boolean {

        return PerformanceMonitor.startMonitoring()
    }

    @JvmStatic
    fun stopPerformanceMonitoring() {

        PerformanceMonitor.stopMonitoring()
    }

    @JvmStatic
    fun isPerformanceMonitoring(): Boolean {

        return PerformanceMonitor.isMonitoring()
    }

    @JvmStatic
    fun updateFrameMetrics(
        fps: Float,
        frameTimeMs: Float
    ) {

        PerformanceMonitor.updateFrameMetrics(
            fps,
            frameTimeMs
        )
    }

    @JvmStatic
    fun getPerformanceInfo(): String {

        return PerformanceMonitor
            .getPerformanceJson()
    }

    @JvmStatic
    fun logPerformance(): Boolean {

        return PerformanceMonitor
            .logPerformance()
    }

    @JvmStatic
    fun getPerformanceSummary(): String {

        return PerformanceMonitor
            .getPerformanceSummaryJson()
    }

    // ==============================
    // Crash Handler
    // ==============================

    @JvmStatic
    fun reportException(
        message: String
    ): Boolean {

        return CrashHandler.reportException(
            message
        )
    }

    @JvmStatic
    fun testNonFatalException(): Boolean {

        return CrashHandler.testNonFatalException()
    }

    @JvmStatic
    fun getCrashReportCount(): Int {

        return CrashHandler.getReportCount()
    }

    @JvmStatic
    fun getLatestCrashReport(): String {

        return CrashHandler.getLatestReport()
    }

    @JvmStatic
    fun getCrashFolderPath(): String {

        return CrashHandler.getCrashFolderPath()
    }

    @JvmStatic
    fun clearCrashReports(): Boolean {

        return CrashHandler.clearReports()
    }

    // ==============================
    // SDK Status
    // ==============================

    @JvmStatic
    fun getSDKStatus(): String {

        return JSONObject()
            .put(
                "initialized",
                DungeonEchoSDK.isInitialized()
            )
            .put(
                "sdkVersion",
                DungeonEchoSDK.getSDKVersion()
            )
            .put(
                "packageName",
                DungeonEchoSDK.getPackageName()
            )
            .put(
                "loggingEnabled",
                GameLogger.isLoggingEnabled()
            )
            .put(
                "analyticsEnabled",
                GameAnalytics.isAnalyticsEnabled()
            )
            .put(
                "sessionId",
                GameAnalytics.getSessionId()
            )
            .put(
                "eventCount",
                GameAnalytics.getEventCount()
            )
            .put(
                "performanceMonitoring",
                PerformanceMonitor.isMonitoring()
            )
            .put(
                "crashHandlerInstalled",
                CrashHandler.isInstalled()
            )
            .put(
                "crashReportCount",
                CrashHandler.getReportCount()
            )
            .toString()
    }

    // ==============================
    // SDK Self Test
    // ==============================

    @JvmStatic
    fun runSelfTest(): String {

        val result = JSONObject()

        if (!isInitialized()) {

            return result
                .put("success", false)
                .put("error", "SDK not initialized")
                .toString()
        }

        return try {

            val deviceInfo =
                JSONObject(getDeviceInfo())

            val deviceInfoPassed =
                !deviceInfo.has("error")

            result.put(
                "deviceInfo",
                deviceInfoPassed
            )

            GameLogger.info(
                "SDK self-test log"
            )

            val loggerPassed =
                GameLogger.readLogs()
                    .contains("SDK self-test log")

            result.put(
                "logger",
                loggerPassed
            )

            val analyticsPassed =
                GameAnalytics.trackEvent(
                    "sdk_self_test",
                    """{"source":"UnityBridge"}"""
                )

            result.put(
                "analytics",
                analyticsPassed
            )

            val wasMonitoring =
                PerformanceMonitor.isMonitoring()

            var performancePassed = false

            try {

                val started =
                    PerformanceMonitor.startMonitoring()

                if (started) {

                    val performance =
                        JSONObject(
                            PerformanceMonitor
                                .getPerformanceJson()
                        )

                    performancePassed =
                        !performance.has("error")
                }

            } finally {

                if (!wasMonitoring) {

                    PerformanceMonitor.stopMonitoring()
                }
            }

            result.put(
                "performance",
                performancePassed
            )

            val crashPassed =
                CrashHandler.testNonFatalException()

            result.put(
                "crashHandler",
                crashPassed
            )

            val allPassed =
                deviceInfoPassed &&
                        loggerPassed &&
                        analyticsPassed &&
                        performancePassed &&
                        crashPassed

            result.put("success", allPassed)

            GameLogger.info(
                "SDK self-test result: $result"
            )

            result.toString()

        } catch (e: Exception) {

            result
                .put("success", false)
                .put(
                    "error",
                    e.message ?: "Unknown error"
                )
                .toString()
        }
    }
}
