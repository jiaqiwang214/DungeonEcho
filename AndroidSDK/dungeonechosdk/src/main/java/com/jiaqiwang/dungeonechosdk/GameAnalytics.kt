package com.jiaqiwang.dungeonechosdk

import android.os.SystemClock
import android.util.Log
import org.json.JSONObject
import java.io.File
import java.util.UUID

object GameAnalytics {

    private const val TAG = "DungeonEchoSDK"

    private const val EVENT_FOLDER = "sdk_analytics"

    private const val EVENT_FILE = "events.jsonl"

    private const val MAX_FILE_SIZE =
        2L * 1024L * 1024L

    private val eventLock = Any()

    @Volatile
    private var analyticsEnabled = true

    private var sessionId = ""

    private var sessionStartTime = 0L

    private var eventCount = 0

    @JvmStatic
    fun setAnalyticsEnabled(enabled: Boolean) {

        synchronized(eventLock) {
            analyticsEnabled = enabled
        }
    }

    @JvmStatic
    fun isAnalyticsEnabled(): Boolean {

        return analyticsEnabled
    }

    @JvmStatic
    fun startSession(): String {

        return synchronized(eventLock) {

            if (
                !analyticsEnabled ||
                !DungeonEchoSDK.isInitialized()
            ) {
                return@synchronized ""
            }

            if (sessionId.isNotEmpty()) {

                return@synchronized sessionId
            }

            sessionId = UUID.randomUUID().toString()

            sessionStartTime =
                SystemClock.elapsedRealtime()

            eventCount = 0

            trackEvent("session_start", "{}")

            GameLogger.info(
                "Analytics session started: $sessionId"
            )

            sessionId
        }
    }

    @JvmStatic
    fun endSession() {

        synchronized(eventLock) {

            if (sessionId.isEmpty()) {
                return
            }

            val duration =
                SystemClock.elapsedRealtime() -
                        sessionStartTime

            val parameters = JSONObject()
                .put("durationMs", duration)
                .put("eventCount", eventCount)

            trackEvent(
                "session_end",
                parameters.toString()
            )

            GameLogger.info(
                "Analytics session ended"
            )

            sessionId = ""

            sessionStartTime = 0L

            eventCount = 0
        }
    }

    @JvmStatic
    fun getSessionId(): String {

        return synchronized(eventLock) {
            sessionId
        }
    }

    @JvmStatic
    fun getEventCount(): Int {

        return synchronized(eventLock) {
            eventCount
        }
    }

    @JvmStatic
    fun trackEvent(
        eventName: String,
        parametersJson: String
    ): Boolean {

        if (
            !analyticsEnabled ||
            !DungeonEchoSDK.isInitialized()
        ) {
            return false
        }

        if (eventName.isBlank()) {
            return false
        }

        if (parametersJson.length > 16000) {
            return false
        }

        return synchronized(eventLock) {

            try {

                val parameters =
                    JSONObject(parametersJson)

                val event = JSONObject()
                    .put(
                        "eventName",
                        eventName.take(100)
                    )
                    .put(
                        "timestamp",
                        System.currentTimeMillis()
                    )
                    .put("sessionId", sessionId)
                    .put(
                        "sdkVersion",
                        DungeonEchoSDK.getSDKVersion()
                    )
                    .put("parameters", parameters)

                val eventFile = getEventFile()
                    ?: return@synchronized false

                val eventBytes =
                    (event.toString() + "\n")
                        .toByteArray(Charsets.UTF_8)

                if (
                    eventFile.exists() &&
                    eventFile.length() +
                    eventBytes.size > MAX_FILE_SIZE
                ) {

                    rotateEventFile(eventFile)
                }

                eventFile.appendBytes(eventBytes)

                eventCount++

                Log.i(
                    TAG,
                    "Analytics event: ${event.toString()}"
                )

                true

            } catch (e: Exception) {

                GameLogger.error(
                    "Analytics event failed: ${e.message}"
                )

                false
            }
        }
    }

    @JvmStatic
    fun trackGameStart() {

        startSession()

        trackEvent("game_start", "{}")
    }

    @JvmStatic
    fun trackGameOver(
        wave: Int,
        kills: Int,
        coins: Int,
        survivalTime: Float
    ) {

        val parameters = JSONObject()
            .put("wave", wave)
            .put("kills", kills)
            .put("coins", coins)
            .put("survivalTime", survivalTime.toDouble())

        trackEvent(
            "game_over",
            parameters.toString()
        )

        endSession()
    }

    @JvmStatic
    fun trackEnemyKilled(
        isBoss: Boolean
    ) {

        val parameters = JSONObject()
            .put("isBoss", isBoss)

        val eventName =
            if (isBoss) {
                "boss_killed"
            } else {
                "enemy_killed"
            }

        trackEvent(
            eventName,
            parameters.toString()
        )
    }

    @JvmStatic
    fun trackCoinCollected(amount: Int) {

        val parameters = JSONObject()
            .put("amount", amount)

        trackEvent(
            "coin_collected",
            parameters.toString()
        )
    }

    @JvmStatic
    fun trackLevelUp(level: Int) {

        val parameters = JSONObject()
            .put("level", level)

        trackEvent(
            "level_up",
            parameters.toString()
        )
    }

    @JvmStatic
    fun trackWaveStarted(wave: Int) {

        val parameters = JSONObject()
            .put("wave", wave)

        trackEvent(
            "wave_started",
            parameters.toString()
        )
    }

    @JvmStatic
    fun trackUpgradeSelected(
        upgradeType: String
    ) {

        val parameters = JSONObject()
            .put("upgradeType", upgradeType)

        trackEvent(
            "upgrade_selected",
            parameters.toString()
        )
    }

    @JvmStatic
    fun trackGamePaused() {

        trackEvent("game_paused", "{}")
    }

    @JvmStatic
    fun trackGameResumed() {

        trackEvent("game_resumed", "{}")
    }

    private fun getEventFile(): File? {

        val context =
            DungeonEchoSDK.getApplicationContext()
                ?: return null

        val directory = File(
            context.filesDir,
            EVENT_FOLDER
        )

        if (
            !directory.exists() &&
            !directory.mkdirs() &&
            !directory.isDirectory
        ) {

            throw IllegalStateException(
                "Cannot create analytics directory"
            )
        }

        return File(directory, EVENT_FILE)
    }

    private fun rotateEventFile(file: File) {

        val backupFile = File(
            file.parentFile,
            "events_backup.jsonl"
        )

        if (
            backupFile.exists() &&
            !backupFile.delete()
        ) {

            throw IllegalStateException(
                "Cannot delete analytics backup"
            )
        }

        if (!file.renameTo(backupFile)) {

            throw IllegalStateException(
                "Cannot rotate analytics file"
            )
        }
    }

    @JvmStatic
    fun getEventFilePath(): String {

        return synchronized(eventLock) {

            try {

                getEventFile()?.absolutePath ?: ""

            } catch (e: Exception) {

                GameLogger.error(
                    "Cannot get event path: ${e.message}"
                )

                ""
            }
        }
    }

    @JvmStatic
    fun readEvents(): String {

        return synchronized(eventLock) {

            try {

                val file = getEventFile()

                if (
                    file != null &&
                    file.exists()
                ) {

                    file.readText()

                } else {

                    ""
                }

            } catch (e: Exception) {

                GameLogger.error(
                    "Cannot read events: ${e.message}"
                )

                ""
            }
        }
    }

    @JvmStatic
    fun clearEvents(): Boolean {

        return synchronized(eventLock) {

            try {

                val file = getEventFile()
                    ?: return@synchronized false

                val backup = File(
                    file.parentFile,
                    "events_backup.jsonl"
                )

                val currentDeleted =
                    !file.exists() || file.delete()

                val backupDeleted =
                    !backup.exists() || backup.delete()

                val success =
                    currentDeleted && backupDeleted

                if (success) {
                    eventCount = 0
                }

                success

            } catch (e: Exception) {

                GameLogger.error(
                    "Cannot clear events: ${e.message}"
                )

                false
            }
        }
    }
}
