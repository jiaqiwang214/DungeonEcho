package com.jiaqiwang.dungeonechosdk

import android.app.ActivityManager
import android.content.Context
import android.os.Build
import android.util.Log
import org.json.JSONObject

object DeviceInfo {

    private const val TAG = "DungeonEchoSDK"

    @JvmStatic
    fun getBrand(): String {
        return Build.BRAND
    }

    @JvmStatic
    fun getManufacturer(): String {
        return Build.MANUFACTURER
    }

    @JvmStatic
    fun getModel(): String {
        return Build.MODEL
    }

    @JvmStatic
    fun getAndroidVersion(): String {
        return Build.VERSION.RELEASE
    }

    @JvmStatic
    fun getApiLevel(): Int {
        return Build.VERSION.SDK_INT
    }

    @JvmStatic
    fun getCpuArchitecture(): String {
        return Build.SUPPORTED_ABIS
            .joinToString(", ")
    }

    @JvmStatic
    fun getCpuCores(): Int {
        return Runtime.getRuntime()
            .availableProcessors()
    }

    @JvmStatic
    fun getTotalRamMB(): Long {

        val context =
            DungeonEchoSDK.getApplicationContext()
                ?: return -1L

        val activityManager =
            context.getSystemService(
                Context.ACTIVITY_SERVICE
            ) as? ActivityManager ?: return -1L

        val memoryInfo =
            ActivityManager.MemoryInfo()

        activityManager.getMemoryInfo(memoryInfo)

        return memoryInfo.totalMem /
                (1024L * 1024L)
    }

    @JvmStatic
    fun getAvailableRamMB(): Long {

        val context =
            DungeonEchoSDK.getApplicationContext()
                ?: return -1L

        val activityManager =
            context.getSystemService(
                Context.ACTIVITY_SERVICE
            ) as? ActivityManager ?: return -1L

        val memoryInfo =
            ActivityManager.MemoryInfo()

        activityManager.getMemoryInfo(memoryInfo)

        return memoryInfo.availMem /
                (1024L * 1024L)
    }

    @JvmStatic
    fun getScreenWidth(): Int {

        val context =
            DungeonEchoSDK.getApplicationContext()
                ?: return -1

        return context.resources
            .displayMetrics.widthPixels
    }

    @JvmStatic
    fun getScreenHeight(): Int {

        val context =
            DungeonEchoSDK.getApplicationContext()
                ?: return -1

        return context.resources
            .displayMetrics.heightPixels
    }

    @JvmStatic
    fun getScreenDensity(): Float {

        val context =
            DungeonEchoSDK.getApplicationContext()
                ?: return -1f

        return context.resources
            .displayMetrics.density
    }

    @JvmStatic
    fun getDensityDpi(): Int {

        val context =
            DungeonEchoSDK.getApplicationContext()
                ?: return -1

        return context.resources
            .displayMetrics.densityDpi
    }

    @JvmStatic
    fun getDeviceInfoJson(): String {

        if (!DungeonEchoSDK.isInitialized()) {

            return JSONObject()
                .put("error", "SDK not initialized")
                .toString()
        }

        return JSONObject()
            .put("brand", getBrand())
            .put("manufacturer", getManufacturer())
            .put("model", getModel())
            .put("androidVersion", getAndroidVersion())
            .put("apiLevel", getApiLevel())
            .put("cpuArchitecture", getCpuArchitecture())
            .put("cpuCores", getCpuCores())
            .put("totalRamMB", getTotalRamMB())
            .put("availableRamMB", getAvailableRamMB())
            .put("screenWidth", getScreenWidth())
            .put("screenHeight", getScreenHeight())
            .put("screenDensity", getScreenDensity())
            .put("densityDpi", getDensityDpi())
            .put(
                "packageName",
                DungeonEchoSDK.getPackageName()
            )
            .put(
                "sdkVersion",
                DungeonEchoSDK.getSDKVersion()
            )
            .toString()
    }

    @JvmStatic
    fun printDeviceInfo() {

        Log.i(
            TAG,
            "Device Info: ${getDeviceInfoJson()}"
        )
    }
}
