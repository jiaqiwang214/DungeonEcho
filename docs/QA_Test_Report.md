# DungeonEcho - Software QA Test Report

## 1. Report Information

| Item | Details |
|---|---|
| Project | DungeonEcho |
| Developer and Tester | Jiaqi Wang |
| Game Version | v0.3.1 |
| Android SDK Version | v1.0.0 |
| Test Date | December 10, 2026 |
| Test Platform | Physical Android Device |
| Game Engine | Unity 6 |
| Native SDK Language | Kotlin |
| Testing Tools | ADB, Logcat, Unity Editor |
| Report Version | 1.0 |

## 2. Testing Objectives

The objectives of this testing activity were to:

- Verify core gameplay functionality.
- Validate Android mobile compatibility.
- Verify communication between Unity and Kotlin through JNI.
- Validate SDK initialization and lifecycle management.
- Verify game analytics and session management.
- Collect actual device performance metrics.
- Investigate and resolve JNI integration defects.
- Conduct regression testing after defect resolution.

## 3. Testing Environment

### Development Environment

- macOS
- Unity 6000.6.12f1
- Android Studio
- C#
- Kotlin
- Gradle
- Git and GitHub

### Testing Environment

- Physical Android smartphone
- USB debugging enabled
- Android Debug Bridge (ADB)
- Android Logcat
- DungeonEcho v0.3.1 APK

## 4. Functional Testing

| Test ID | Test Scenario | Expected Result | Status |
|---|---|---|---|
| TC-001 | Launch game | Game launches successfully | PASS |
| TC-002 | Start game | Gameplay begins correctly | PASS |
| TC-003 | Player movement | Movement responds to input | PASS |
| TC-004 | Player shooting | Weapon fires correctly | PASS |
| TC-005 | Enemy spawning | Enemies spawn correctly | PASS |
| TC-006 | Enemy combat | Enemies receive damage | PASS |
| TC-007 | Coin collection | Coin count increases | PASS |
| TC-008 | Experience system | Experience increases | PASS |
| TC-009 | Level-up system | Player level increases | PASS |
| TC-010 | Upgrade selection | Selected upgrade is applied | PASS |
| TC-011 | Wave progression | New waves begin correctly | PASS |
| TC-012 | Boss battle | Boss combat functions correctly | PASS |
| TC-013 | Pause and resume | Game pauses and resumes | PASS |
| TC-014 | Player death | Game-over interface appears | PASS |
| TC-015 | Restart game | A new game begins | PASS |
| TC-016 | Return to menu | Main menu opens correctly | PASS |
| TC-017 | Persistent statistics | Statistics remain available | PASS |
| TC-018 | APK installation | APK installs successfully | PASS |

Functional results are based on developer-reported
Unity Editor and physical-device testing.

## 5. Android SDK Self-Test

The SDK self-test was executed on a physical
Android device.

| Test ID | SDK Module | Result |
|---|---|---|
| SDK-001 | Device Information | PASS |
| SDK-002 | Native Logger | PASS |
| SDK-003 | Game Analytics | PASS |
| SDK-004 | Performance Monitor | PASS |
| SDK-005 | Non-fatal Exception Reporting | PASS |

Overall SDK self-test result: 5/5 PASS.

Observed self-test output:

    {
      "deviceInfo": true,
      "logger": true,
      "analytics": true,
      "performance": true,
      "crashHandler": true,
      "success": true
    }

## 6. JNI Integration Testing

The Unity application communicates with the native
Android SDK through a Kotlin UnityBridge interface.

The integration uses AndroidJavaClass,
AndroidJavaObject and Kotlin JvmStatic methods.

Testing covered SDK initialization, parameterized
method calls, game events and performance sampling.

The initial integration revealed a JNI method
signature mismatch.

Following the correction, the captured regression
log contained no matching NoSuchMethodError,
NoClassDefFoundError or SDK method failure messages.

## 7. Analytics and Session Testing

| Test Scenario | Result |
|---|---|
| Game session creation | Verified |
| Unique session identifiers | Verified |
| Session termination | Verified |
| Restart-game abandonment reason | Verified |
| Return-to-menu abandonment reason | Verified |
| Session event counting | Verified |
| Session duration recording | Verified |
| Boss and game-over supplementary testing | No errors reported |

### Observed Session Data

| Metric | Session 01 | Session 02 |
|---|---:|---:|
| Duration | 274.039 seconds | 137.252 seconds |
| Event Count | 39 | 5 |
| Performance Samples | 5 | 0 |
| End Reason | restart_game | return_to_main_menu |

The second session contained no performance
samples. Its minimum FPS value of -1 indicates
that no valid FPS sample was recorded.

The cause was not independently confirmed.

Session duration includes paused or inactive
periods and should not be interpreted as
active combat time.

## 8. Physical Device Performance Testing

Five actual performance samples were collected
during the regression testing session.

### 8.1 Raw Sample Summary

| Sample | FPS | Frame Time (ms) | CPU (%) | PSS Memory (MB) | Battery Temp (C) |
|---|---:|---:|---:|---:|---:|
| 1 | 30.209 | 33.102 | 5.742 | 282.423 | 29 |
| 2 | 30.210 | 33.102 | 5.885 | 296.110 | 30 |
| 3 | 30.210 | 33.102 | 5.821 | 297.556 | 30 |
| 4 | 30.056 | 33.271 | 4.445 | 298.259 | 30 |
| 5 | 30.208 | 33.104 | 5.365 | 299.595 | 30 |

### 8.2 Performance Summary

| Metric | Result |
|---|---:|
| Average Sampled FPS | 30.18 |
| Minimum Sampled FPS | 30.06 |
| Maximum Sampled FPS | 30.21 |
| Average Frame Time | 33.14 ms |
| Average Normalized CPU Usage | 5.45% |
| Initial Sampled Memory | 282.42 MB |
| Peak Sampled Memory | 299.59 MB |
| Observed Memory Increase | 17.17 MB |
| Maximum Battery Temperature | 30 C |
| Thermal Status | 0 |
| Low Memory Warnings | None in recorded samples |

### 8.3 Performance Analysis

The recorded frame rate remained close to 30 FPS
across the five observed samples.

The average frame time was approximately 33.14 ms,
consistent with the observed frame rate.

Normalized process CPU usage remained relatively
low during the recorded samples.

Process memory increased from approximately
282.42 MB to 299.59 MB.

No low-memory warning or elevated thermal status
was observed in the recorded samples.

The limited sample size does not establish
long-term stability or the absence of memory leaks.

## 9. Defect Report

### BUG-001: JNI Method Signature Mismatch

| Field | Details |
|---|---|
| Bug ID | BUG-001 |
| Severity | High |
| Priority | High |
| Affected Version | v0.3.0 |
| Fixed Version | v0.3.1 |
| Component | Unity JNI Integration |
| Status | Fixed with regression evidence |

### Description

Several parameterized Unity-to-Kotlin SDK calls
failed during physical Android gameplay.

### Steps to Reproduce

1. Install DungeonEcho v0.3.0.
2. Launch the application.
3. Start a new game.
4. Kill an enemy or collect a coin.
5. Continue gameplay until performance sampling.
6. End the game.
7. Observe Android Logcat output.

### Actual Result

Multiple SDK methods failed with
NoSuchMethodError.

Observed examples:

    [SDK] gameOver failed:
    NoSuchMethodError

    [SDK] updateFrameMetrics failed:
    NoSuchMethodError

### Expected Result

SDK methods should receive the correct parameters
and record game events and performance metrics.

### Root Cause Analysis

The C# SDK manager used overloaded JNI helper
methods for void calls and generic return-value
calls.

Generic type inference selected an unintended
method overload, treating the first argument
as a fallback return value.

For example:

| Method | Incorrect Signature | Expected Signature |
|---|---|---|
| gameOver | (IIF)I | (IIIF)V |
| updateFrameMetrics | (F)F | (FF)V |

This produced incorrect JNI method signatures.

### Resolution

The JNI helper interfaces were separated into:

- CallSDKVoid
- CallSDKResult<T>

This prevented ambiguous overload selection.

Parameterized game event methods were updated
to use the explicit void interface.

### Regression Testing

DungeonEcho v0.3.1 was rebuilt and installed
on the physical Android device.

The captured regression log contained no
matching JNI method signature errors.

Valid performance samples and session-end
events were successfully recorded.

Additional gameplay testing was reported
without further errors.

## 10. Testing Scope and Limitations

| Test Area | Status |
|---|---|
| Unity Editor functional testing | Conducted |
| Physical Android gameplay testing | Conducted |
| SDK self-test | PASS |
| JNI regression testing | Conducted |
| Performance data collection | Conducted |
| Non-fatal exception self-test | PASS |
| Extended 15-minute stress testing | NOT TESTED |
| Multi-device compatibility testing | NOT TESTED |
| Native crash testing | NOT TESTED |
| ANR testing | NOT TESTED |
| Automated regression test suite | NOT IMPLEMENTED |

The current exception handling scope focuses
on Java and Kotlin exceptions.

The project has not been certified as
production-ready.

## 11. Conclusion

DungeonEcho v0.3.1 demonstrates successful
integration between a Unity game and a custom
native Android SDK.

The project validates core gameplay,
SDK initialization, JNI communication,
analytics session management, native logging,
performance sampling and non-fatal exception
reporting.

The JNI integration defect was investigated,
corrected and subjected to physical-device
regression testing.

The current results support the use of this
version as a technical portfolio demonstration.

Extended stability testing and broader Android
device compatibility testing remain future work.

## 12. Tester

Jiaqi Wang

Android SDK Development and Software QA
Personal Technical Portfolio

