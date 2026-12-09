package com.jiaqiwang.dungeonechosdk

import android.os.Build
import android.os.Process
import android.util.Log
import org.json.JSONObject
import java.io.File
import java.io.PrintWriter
import java.io.StringWriter
import java.text.SimpleDateFormat
import java.util.Date
import java.util.Locale
import java.util.UUID
import java.util.concurrent.atomic.AtomicBoolean
import kotlin.system.exitProcess

object CrashHandler :
    Thread.UncaughtExceptionHandler {

    private const val TAG = "DungeonEchoSDK"

    private const val CRASH_FOLDER = "sdk_crashes"

    private const val MAX_REPORTS = 10

    private const val MAX_STACK_LENGTH = 64000

    private val reportLock = Any()

    private val handlingCrash =
        AtomicBoolean(false)

    @Volatile
    private var installed = false

    @Volatile
    private var previousHandler:
            Thread.UncaughtExceptionHandler? = null

    @JvmStatic
    @Synchronized
    fun install(): Boolean {

        if (!DungeonEchoSDK.isInitialized()) {
            return false
        }

        if (installed) {
            return true
        }

        previousHandler =
            Thread.getDefaultUncaughtExceptionHandler()

        Thread.setDefaultUncaughtExceptionHandler(
            this
        )

        installed = true

        GameLogger.info(
            "CrashHandler installed successfully"
        )

        return true
    }

    @JvmStatic
    fun isInstalled(): Boolean {

        return installed
    }

    @JvmStatic
    @Synchronized
    fun uninstall() {

        if (!installed) {
            return
        }

        if (
            Thread.getDefaultUncaughtExceptionHandler()
            === this
        ) {

            Thread.setDefaultUncaughtExceptionHandler(
                previousHandler
            )

            previousHandler = null
        }

        installed = false

        GameLogger.info(
            "CrashHandler uninstalled"
        )
    }

    override fun uncaughtException(
        thread: Thread,
        throwable: Throwable
    ) {

        val originalHandler = previousHandler

        try {

            if (
                installed &&
                handlingCrash.compareAndSet(false, true)
            ) {

                Log.e(
                    TAG,
                    "Uncaught exception detected",
                    throwable
                )

                saveReport(
                    thread,
                    throwable,
                    true
                )
            }

        } catch (error: Throwable) {

            Log.e(
                TAG,
                "Failed to handle crash",
                error
            )

        } finally {

            try {

                if (
                    originalHandler != null &&
                    originalHandler !== this
                ) {

                    originalHandler.uncaughtException(
                        thread,
                        throwable
                    )
                }

            } finally {

                Process.killProcess(Process.myPid())

                exitProcess(10)
            }
        }
    }

    @JvmStatic
    fun reportException(
        message: String
    ): Boolean {

        if (!DungeonEchoSDK.isInitialized()) {
            return false
        }

        val exception =
            IllegalStateException(
                message.take(4000)
            )

        return recordNonFatal(exception)
    }

    fun recordNonFatal(
        throwable: Throwable
    ): Boolean {

        if (!DungeonEchoSDK.isInitialized()) {
            return false
        }

        return try {

            GameLogger.error(
                "Non-fatal exception: " +
                        throwable.message
            )

            saveReport(
                Thread.currentThread(),
                throwable,
                false
            )

        } catch (error: Exception) {

            Log.e(
                TAG,
                "Failed to record exception",
                error
            )

            false
        }
    }

    private fun saveReport(
        thread: Thread,
        throwable: Throwable,
        isFatal: Boolean
    ): Boolean {

        return synchronized(reportLock) {

            val directory = getCrashDirectory()
                ?: return@synchronized false

            val timestamp =
                System.currentTimeMillis()

            val formattedTime =
                SimpleDateFormat(
                    "yyyyMMdd_HHmmss_SSS",
                    Locale.US
                ).format(Date(timestamp))

            val stackTrace =
                getStackTrace(throwable)

            val report = JSONObject()
                .put(
                    "reportId",
                    UUID.randomUUID().toString()
                )
                .put("timestamp", timestamp)
                .put("fatal", isFatal)
                .put("threadName", thread.name)
                .put(
                    "exceptionType",
                    throwable.javaClass.name
                )
                .put(
                    "message",
                    throwable.message
                        ?.take(4000)
                        ?: "Unknown exception"
                )
                .put("stackTrace", stackTrace)
                .put("brand", Build.BRAND)
                .put("manufacturer", Build.MANUFACTURER)
                .put("model", Build.MODEL)
                .put(
                    "androidVersion",
                    Build.VERSION.RELEASE
                )
                .put(
                    "apiLevel",
                    Build.VERSION.SDK_INT
                )
                .put(
                    "packageName",
                    DungeonEchoSDK.getPackageName()
                )
                .put(
                    "sdkVersion",
                    DungeonEchoSDK.getSDKVersion()
                )

            val prefix =
                if (isFatal) {
                    "crash"
                } else {
                    "exception"
                }

            val fileName =
                "${prefix}_${formattedTime}_" +
                        "${UUID.randomUUID()}.json"

            val reportFile = File(
                directory,
                fileName
            )

            reportFile.writeText(
                report.toString(2),
                Charsets.UTF_8
            )

            cleanOldReports(directory)

            Log.i(
                TAG,
                "Exception report saved: " +
                        reportFile.name
            )

            true
        }
    }

    private fun getStackTrace(
        throwable: Throwable
    ): String {

        val writer = StringWriter()

        PrintWriter(writer).use {

            throwable.printStackTrace(it)
        }

        return writer.toString()
            .take(MAX_STACK_LENGTH)
    }

    private fun getCrashDirectory(): File? {

        val context =
            DungeonEchoSDK.getApplicationContext()
                ?: return null

        val directory = File(
            context.filesDir,
            CRASH_FOLDER
        )

        if (
            !directory.exists() &&
            !directory.mkdirs() &&
            !directory.isDirectory
        ) {

            throw IllegalStateException(
                "Cannot create crash directory"
            )
        }

        return directory
    }

    private fun cleanOldReports(
        directory: File
    ) {

        val reports = directory.listFiles()
            ?.filter {
                it.isFile &&
                        it.extension == "json"
            }
            ?.sortedByDescending {
                it.lastModified()
            }
            ?: return

        reports.drop(MAX_REPORTS).forEach {

            if (!it.delete()) {

                Log.w(
                    TAG,
                    "Cannot delete old report"
                )
            }
        }
    }

    @JvmStatic
    fun getReportCount(): Int {

        return synchronized(reportLock) {

            try {

                getCrashDirectory()
                    ?.listFiles()
                    ?.count {
                        it.isFile &&
                                it.extension == "json"
                    }
                    ?: 0

            } catch (error: Exception) {

                0
            }
        }
    }

    @JvmStatic
    fun getLatestReport(): String {

        return synchronized(reportLock) {

            try {

                val latest =
                    getCrashDirectory()
                        ?.listFiles()
                        ?.filter {
                            it.isFile &&
                                    it.extension == "json"
                        }
                        ?.maxByOrNull {
                            it.lastModified()
                        }

                latest?.readText() ?: ""

            } catch (error: Exception) {

                Log.e(
                    TAG,
                    "Cannot read report",
                    error
                )

                ""
            }
        }
    }

    @JvmStatic
    fun getCrashFolderPath(): String {

        return try {

            getCrashDirectory()
                ?.absolutePath ?: ""

        } catch (error: Exception) {

            ""
        }
    }

    @JvmStatic
    fun clearReports(): Boolean {

        return synchronized(reportLock) {

            try {

                val directory =
                    getCrashDirectory()
                        ?: return@synchronized false

                var success = true

                directory.listFiles()
                    ?.filter {
                        it.isFile &&
                                it.extension == "json"
                    }
                    ?.forEach {

                        if (!it.delete()) {
                            success = false
                        }
                    }

                success

            } catch (error: Exception) {

                false
            }
        }
    }

    @JvmStatic
    fun testNonFatalException(): Boolean {

        return try {

            throw IllegalStateException(
                "DungeonEchoSDK controlled test exception"
            )

        } catch (exception: Exception) {

            recordNonFatal(exception)
        }
    }
}
