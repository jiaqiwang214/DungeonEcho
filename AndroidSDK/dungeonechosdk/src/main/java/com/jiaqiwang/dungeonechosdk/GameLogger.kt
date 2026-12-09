package com.jiaqiwang.dungeonechosdk

import android.util.Log
import java.io.File
import java.text.SimpleDateFormat
import java.util.Date
import java.util.Locale

object GameLogger {

    private const val TAG = "DungeonEchoSDK"

    private const val LOG_FOLDER = "sdk_logs"

    private const val LOG_FILE = "game_log.txt"

    private const val BACKUP_LOG_FILE =
        "game_log_backup.txt"

    private const val MAX_LOG_SIZE =
        1024L * 1024L

    private val logLock = Any()

    @Volatile
    private var loggingEnabled = true

    @JvmStatic
    fun setLoggingEnabled(enabled: Boolean) {

        loggingEnabled = enabled
    }

    @JvmStatic
    fun isLoggingEnabled(): Boolean {

        return loggingEnabled
    }

    @JvmStatic
    fun debug(message: String) {

        writeLog("DEBUG", message)
    }

    @JvmStatic
    fun info(message: String) {

        writeLog("INFO", message)
    }

    @JvmStatic
    fun warn(message: String) {

        writeLog("WARN", message)
    }

    @JvmStatic
    fun error(message: String) {

        writeLog("ERROR", message)
    }

    private fun writeLog(
        level: String,
        message: String
    ) {

        if (!loggingEnabled) {
            return
        }

        val safeMessage = message
            .replace("\r", "\\r")
            .replace("\n", "\\n")
            .take(4000)

        when (level) {

            "DEBUG" -> Log.d(TAG, safeMessage)

            "INFO" -> Log.i(TAG, safeMessage)

            "WARN" -> Log.w(TAG, safeMessage)

            "ERROR" -> Log.e(TAG, safeMessage)
        }

        synchronized(logLock) {

            try {

                val logFile = getLogFile()
                    ?: return

                val timestamp = SimpleDateFormat(
                    "yyyy-MM-dd HH:mm:ss.SSS",
                    Locale.US
                ).format(Date())

                val logEntry =
                    "[$timestamp] [$level] " +
                            "$safeMessage\n"

                val entryBytes = logEntry
                    .toByteArray(Charsets.UTF_8)

                if (
                    logFile.exists() &&
                    logFile.length() +
                    entryBytes.size > MAX_LOG_SIZE
                ) {

                    rotateLogFile(logFile)
                }

                logFile.appendBytes(entryBytes)

            } catch (e: Exception) {

                Log.e(
                    TAG,
                    "Failed to write local log",
                    e
                )
            }
        }
    }

    private fun getLogFile(): File? {

        val context =
            DungeonEchoSDK.getApplicationContext()
                ?: return null

        val logDirectory = File(
            context.filesDir,
            LOG_FOLDER
        )

        if (!logDirectory.exists()) {

            if (
                !logDirectory.mkdirs() &&
                !logDirectory.isDirectory
            ) {

                throw IllegalStateException(
                    "Cannot create log directory"
                )
            }
        }

        return File(
            logDirectory,
            LOG_FILE
        )
    }

    private fun rotateLogFile(
        logFile: File
    ) {

        val backupFile = File(
            logFile.parentFile,
            BACKUP_LOG_FILE
        )

        if (backupFile.exists()) {

            if (!backupFile.delete()) {

                throw IllegalStateException(
                    "Cannot delete old log backup"
                )
            }
        }

        if (!logFile.renameTo(backupFile)) {

            throw IllegalStateException(
                "Cannot rotate log file"
            )
        }
    }

    @JvmStatic
    fun getLogFilePath(): String {

        return synchronized(logLock) {

            try {

                getLogFile()?.absolutePath ?: ""

            } catch (e: Exception) {

                Log.e(
                    TAG,
                    "Cannot get log file path",
                    e
                )

                ""
            }
        }
    }

    @JvmStatic
    fun getLogFileSize(): Long {

        return synchronized(logLock) {

            try {

                getLogFile()?.length() ?: 0L

            } catch (e: Exception) {

                0L
            }
        }
    }

    @JvmStatic
    fun readLogs(): String {

        return synchronized(logLock) {

            try {

                val logFile = getLogFile()

                if (
                    logFile != null &&
                    logFile.exists()
                ) {

                    logFile.readText()

                } else {

                    ""
                }

            } catch (e: Exception) {

                Log.e(
                    TAG,
                    "Failed to read logs",
                    e
                )

                ""
            }
        }
    }

    @JvmStatic
    fun clearLogs(): Boolean {

        return synchronized(logLock) {

            try {

                val logFile = getLogFile()
                    ?: return@synchronized false

                val backupFile = File(
                    logFile.parentFile,
                    BACKUP_LOG_FILE
                )

                val currentDeleted =
                    !logFile.exists() ||
                            logFile.delete()

                val backupDeleted =
                    !backupFile.exists() ||
                            backupFile.delete()

                currentDeleted && backupDeleted

            } catch (e: Exception) {

                Log.e(
                    TAG,
                    "Failed to clear logs",
                    e
                )

                false
            }
        }
    }

    @JvmStatic
    fun testLogger() {

        debug("DEBUG test message")

        info("INFO test message")

        warn("WARN test message")

        error("ERROR test message")
    }
}
