package com.jiaqiwang.dungeonechosdk

import android.app.ActivityManager
import android.content.Context
import android.content.Intent
import android.content.IntentFilter
import android.os.BatteryManager
import android.os.Build
import android.os.Debug
import android.os.PowerManager
import android.os.Process
import android.os.SystemClock
import org.json.JSONObject

object PerformanceMonitor {

    private const val MIB = 1024L * 1024L

    private val monitorLock = Any()

    private var monitoring = false

    private var startTime = 0L

    private var lastCpuTime = 0L

    private var lastElapsedTime = 0L

    private var lastCpuUsage = -1.0

    private var currentFps = -1f

    private var currentFrameTime = -1f

    private var sampleCount = 0

    private var lastSampleTime = 0L

    private var peakMemoryMB = 0.0

    private var minimumFps = -1f

    @JvmStatic
    fun startMonitoring(): Boolean {

        synchronized(monitorLock) {

            if (!DungeonEchoSDK.isInitialized()) {
                return false
            }

            if (monitoring) {
                return true
            }

            monitoring = true

            startTime =
                SystemClock.elapsedRealtime()

            lastElapsedTime = startTime

            lastCpuTime =
                Process.getElapsedCpuTime()

            lastCpuUsage = -1.0

            currentFps = -1f

            currentFrameTime = -1f

            minimumFps = -1f

            sampleCount = 0

            lastSampleTime = 0L

            peakMemoryMB = 0.0

            GameLogger.info(
                "Performance monitoring started"
            )

            return true
        }
    }

    @JvmStatic
    fun stopMonitoring() {

        synchronized(monitorLock) {

            if (!monitoring) {
                return
            }

            GameLogger.info(
                "Performance summary: " +
                        getPerformanceSummaryJson()
            )

            monitoring = false

            GameLogger.info(
                "Performance monitoring stopped"
            )
        }
    }

    @JvmStatic
    fun isMonitoring(): Boolean {

        return synchronized(monitorLock) {
            monitoring
        }
    }

    @JvmStatic
    fun updateFrameMetrics(
        fps: Float,
        frameTimeMs: Float
    ) {

        synchronized(monitorLock) {

            if (!monitoring) {
                return
            }

            if (
                !fps.isFinite() ||
                !frameTimeMs.isFinite() ||
                fps < 0f ||
                frameTimeMs < 0f
            ) {
                return
            }

            currentFps = fps

            currentFrameTime = frameTimeMs

            if (
                minimumFps < 0f ||
                fps < minimumFps
            ) {

                minimumFps = fps
            }
        }
    }

    @JvmStatic
    fun getCpuUsage(): Double {

        return synchronized(monitorLock) {

            if (!monitoring) {
                return@synchronized -1.0
            }

            val now =
                SystemClock.elapsedRealtime()

            val cpuTime =
                Process.getElapsedCpuTime()

            val elapsed =
                now - lastElapsedTime

            val cpuDelta =
                cpuTime - lastCpuTime

            if (elapsed < 1000L) {

                return@synchronized lastCpuUsage
            }

            val cores = Runtime.getRuntime()
                .availableProcessors()
                .coerceAtLeast(1)

            val usage =
                cpuDelta.toDouble() /
                        elapsed.toDouble() /
                        cores.toDouble() *
                        100.0

            lastElapsedTime = now

            lastCpuTime = cpuTime

            lastCpuUsage =
                usage.coerceIn(0.0, 100.0)

            lastCpuUsage
        }
    }

    @JvmStatic
    fun getProcessMemoryMB(): Double {

        val memoryInfo = Debug.MemoryInfo()

        Debug.getMemoryInfo(memoryInfo)

        return memoryInfo.totalPss / 1024.0
    }

    @JvmStatic
    fun getJavaHeapUsedMB(): Double {

        val runtime = Runtime.getRuntime()

        val used =
            runtime.totalMemory() -
                    runtime.freeMemory()

        return used.toDouble() / MIB
    }

    @JvmStatic
    fun getJavaHeapMaxMB(): Double {

        return Runtime.getRuntime()
            .maxMemory()
            .toDouble() / MIB
    }

    @JvmStatic
    fun getAvailableSystemMemoryMB(): Long {

        val context =
            DungeonEchoSDK.getApplicationContext()
                ?: return -1L

        val manager =
            context.getSystemService(
                Context.ACTIVITY_SERVICE
            ) as? ActivityManager
                ?: return -1L

        val memoryInfo =
            ActivityManager.MemoryInfo()

        manager.getMemoryInfo(memoryInfo)

        return memoryInfo.availMem / MIB
    }

    @JvmStatic
    fun isLowMemory(): Boolean {

        val context =
            DungeonEchoSDK.getApplicationContext()
                ?: return false

        val manager =
            context.getSystemService(
                Context.ACTIVITY_SERVICE
            ) as? ActivityManager
                ?: return false

        val memoryInfo =
            ActivityManager.MemoryInfo()

        manager.getMemoryInfo(memoryInfo)

        return memoryInfo.lowMemory
    }

    private fun getBatteryIntent(): Intent? {

        val context =
            DungeonEchoSDK.getApplicationContext()
                ?: return null

        val filter = IntentFilter(
            Intent.ACTION_BATTERY_CHANGED
        )

        return context.registerReceiver(
            null,
            filter
        )
    }

    @JvmStatic
    fun getBatteryLevel(): Float {

        val batteryIntent =
            getBatteryIntent() ?: return -1f

        val level = batteryIntent.getIntExtra(
            BatteryManager.EXTRA_LEVEL,
            -1
        )

        val scale = batteryIntent.getIntExtra(
            BatteryManager.EXTRA_SCALE,
            -1
        )

        if (level < 0 || scale <= 0) {
            return -1f
        }

        return level.toFloat() /
                scale.toFloat() * 100f
    }

    @JvmStatic
    fun getBatteryTemperature(): Float {

        val batteryIntent =
            getBatteryIntent() ?: return -1f

        val temperature =
            batteryIntent.getIntExtra(
                BatteryManager.EXTRA_TEMPERATURE,
                Int.MIN_VALUE
            )

        if (temperature == Int.MIN_VALUE) {
            return -1f
        }

        return temperature / 10f
    }

    @JvmStatic
    fun getThermalStatus(): Int {

        if (
            Build.VERSION.SDK_INT <
            Build.VERSION_CODES.Q
        ) {
            return -1
        }

        val context =
            DungeonEchoSDK.getApplicationContext()
                ?: return -1

        val powerManager =
            context.getSystemService(
                Context.POWER_SERVICE
            ) as? PowerManager
                ?: return -1

        return powerManager.currentThermalStatus
    }

    @JvmStatic
    fun getUptimeSeconds(): Long {

        return synchronized(monitorLock) {

            if (!monitoring) {
                return@synchronized 0L
            }

            (
                    SystemClock.elapsedRealtime() -
                            startTime
                    ) / 1000L
        }
    }

    @JvmStatic
    fun getPerformanceJson(): String {

        return synchronized(monitorLock) {

            if (!monitoring) {

                return@synchronized JSONObject()
                    .put(
                        "error",
                        "Monitoring not started"
                    )
                    .toString()
            }

            try {

                val memoryMB =
                    getProcessMemoryMB()

                if (memoryMB > peakMemoryMB) {
                    peakMemoryMB = memoryMB
                }

                sampleCount++

                JSONObject()
                    .put(
                        "timestamp",
                        System.currentTimeMillis()
                    )
                    .put(
                        "uptimeSeconds",
                        getUptimeSeconds()
                    )
                    .put("fps", currentFps.toDouble())
                    .put(
                        "frameTimeMs",
                        currentFrameTime.toDouble()
                    )
                    .put("cpuUsage", getCpuUsage())
                    .put("processMemoryMB", memoryMB)
                    .put(
                        "javaHeapUsedMB",
                        getJavaHeapUsedMB()
                    )
                    .put(
                        "javaHeapMaxMB",
                        getJavaHeapMaxMB()
                    )
                    .put(
                        "availableSystemMemoryMB",
                        getAvailableSystemMemoryMB()
                    )
                    .put("lowMemory", isLowMemory())
                    .put(
                        "batteryLevel",
                        getBatteryLevel().toDouble()
                    )
                    .put(
                        "batteryTemperature",
                        getBatteryTemperature()
                            .toDouble()
                    )
                    .put(
                        "thermalStatus",
                        getThermalStatus()
                    )
                    .put("sampleCount", sampleCount)
                    .toString()

            } catch (e: Exception) {

                GameLogger.error(
                    "Performance collection failed: " +
                            e.message
                )

                JSONObject()
                    .put(
                        "error",
                        e.message ?: "Unknown error"
                    )
                    .toString()
            }
        }
    }

    @JvmStatic
    fun logPerformance(): Boolean {

        synchronized(monitorLock) {

            if (!monitoring) {
                return false
            }

            val now =
                SystemClock.elapsedRealtime()

            if (
                lastSampleTime != 0L &&
                now - lastSampleTime < 5000L
            ) {
                return false
            }

            lastSampleTime = now

            val data = getPerformanceJson()

            GameLogger.info(
                "Performance: $data"
            )

            return !JSONObject(data).has("error")
        }
    }

    @JvmStatic
    fun getPerformanceSummaryJson(): String {

        return synchronized(monitorLock) {

            JSONObject()
                .put("sampleCount", sampleCount)
                .put(
                    "minimumFps",
                    minimumFps.toDouble()
                )
                .put(
                    "peakMemoryMB",
                    peakMemoryMB
                )
                .put(
                    "durationSeconds",
                    if (startTime == 0L) {
                        0L
                    } else {
                        (
                                SystemClock
                                    .elapsedRealtime() -
                                        startTime
                                ) / 1000L
                    }
                )
                .toString()
        }
    }
}
