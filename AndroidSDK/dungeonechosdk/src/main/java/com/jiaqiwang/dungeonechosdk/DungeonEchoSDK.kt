package com.jiaqiwang.dungeonechosdk

import android.content.Context
import android.util.Log

object DungeonEchoSDK {

    private const val TAG = "DungeonEchoSDK"

    private const val SDK_VERSION = "1.0.0"

    @Volatile
    private var appContext: Context? = null

    @JvmStatic
    @Synchronized
    fun initialize(context: Context) {

        if (appContext != null) {

            Log.w(TAG, "SDK already initialized")

            return
        }

        appContext = context.applicationContext

        Log.i(TAG, "SDK initialized successfully")

        Log.i(TAG, "SDK Version: $SDK_VERSION")

        Log.i(
            TAG,
            "Package Name: ${context.packageName}"
        )
    }

    @JvmStatic
    fun isInitialized(): Boolean {

        return appContext != null
    }

    @JvmStatic
    fun getSDKVersion(): String {

        return SDK_VERSION
    }

    @JvmStatic
    fun getApplicationContext(): Context? {

        return appContext
    }

    @JvmStatic
    fun getPackageName(): String {

        return appContext?.packageName
            ?: "Not initialized"
    }

    @JvmStatic
    @Synchronized
    fun shutdown() {

        appContext = null

        Log.i(TAG, "SDK shutdown completed")
    }
}
