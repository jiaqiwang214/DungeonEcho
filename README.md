# DungeonEcho

![Unity](https://img.shields.io/badge/Unity-6-black)
![CSharp](https://img.shields.io/badge/C%23-Game%20Development-239120)
![Kotlin](https://img.shields.io/badge/Kotlin-Android%20SDK-7F52FF)
![Android](https://img.shields.io/badge/Android-API%2026%2B-3DDC84)
![Version](https://img.shields.io/badge/Game-v0.3.1-blue)
![SDK](https://img.shields.io/badge/SDK-v1.0.0-orange)

## Project Overview

DungeonEcho is a 2D top-down roguelike survival game
developed with Unity and C#.

The project integrates a custom native Android SDK
developed in Kotlin through the Java Native Interface
(JNI).

It demonstrates game development, Android SDK
development, cross-language integration, game
analytics, performance monitoring, exception
reporting and software quality assurance.

This project was developed as a personal technical
portfolio focusing on Android SDK engineering
and game software testing.

## Game Features

- Top-down roguelike survival gameplay
- Mobile dual-joystick controls
- Player movement and shooting
- Progressive enemy waves
- Boss battles every five waves
- Experience and level-up system
- Random upgrade selection
- Coin collection
- Health and damage system
- Background music and sound effects
- Pause and resume functionality
- Persistent lifetime statistics
- Android physical-device support

## Technology Stack

| Category | Technology |
|---|---|
| Game Engine | Unity 6 |
| Game Programming | C# |
| Rendering | Universal Render Pipeline (2D) |
| Input | Unity Input System |
| Native SDK | Kotlin |
| Android Development | Android Studio |
| Build System | Gradle |
| SDK Packaging | Android Archive (AAR) |
| Cross-language Communication | JNI |
| Game Data Storage | PlayerPrefs |
| SDK Data Storage | JSON and JSONL |
| Android Testing | ADB and Logcat |
| Version Control | Git and GitHub |

## System Architecture

```mermaid
flowchart TD
    A[Unity Game - C#] --> B[SDKManager.cs]
    B --> C[JNI Communication]
    C --> D[UnityBridge.kt]

    D --> E[DungeonEchoSDK]
    D --> F[DeviceInfo]
    D --> G[GameLogger]
    D --> H[GameAnalytics]
    D --> I[PerformanceMonitor]
    D --> J[CrashHandler]

    G --> K[Local Log Files]
    H --> L[JSONL Event Storage]
    I --> G
    J --> M[JSON Exception Reports]
```

## Android SDK Modules

The native SDK contains seven Kotlin modules.

| Module | Responsibilities |
|---|---|
| DungeonEchoSDK | SDK initialization and lifecycle management |
| DeviceInfo | Android device and hardware information |
| GameLogger | Native logging and local log management |
| GameAnalytics | Game event tracking and session management |
| PerformanceMonitor | FPS, CPU, memory and thermal monitoring |
| CrashHandler | Java/Kotlin exception reporting |
| UnityBridge | JNI-compatible interface for Unity |

### SDK Features

- Android application context management
- SDK initialization and shutdown
- Structured device information
- Persistent native logging
- JSONL analytics event storage
- Unique game session identifiers
- Log file rotation
- CPU and memory monitoring
- Battery temperature and thermal status monitoring
- Non-fatal exception reporting
- Java/Kotlin uncaught exception handling
- Built-in SDK self-test

The exception handler focuses on Java/Kotlin
exceptions. Native crashes, Unity managed exceptions
and ANR detection are outside the current scope.

## JNI Integration

The Unity game communicates with the Android SDK
using AndroidJavaClass and AndroidJavaObject.

The Kotlin bridge exposes static methods through
the @JvmStatic annotation.

The integration includes:

- Android-specific conditional compilation
- Singleton SDK manager
- Persistent SDK instance across scene reloads
- JNI exception protection
- Explicit separation of void and return-value calls
- Session lifecycle management
- Performance sampling during active gameplay

Example:

```csharp
CallSDKVoid("enemyKilled", isBoss);

CallSDKVoid("coinCollected", amount);

CallSDKVoid("updateFrameMetrics", fps, frameTimeMs);
```

## Game Analytics

The SDK supports the following game events:

| Event | Description |
|---|---|
| session_start | Start a new analytics session |
| game_start | Start a new game |
| wave_started | Start a new enemy wave |
| enemy_killed | Defeat a normal enemy |
| boss_killed | Defeat a boss |
| coin_collected | Collect coins |
| level_up | Increase player level |
| upgrade_selected | Select an upgrade |
| game_paused | Pause the game |
| game_resumed | Resume the game |
| game_over | Record game-over statistics |
| game_abandoned | Exit an unfinished game |
| session_end | End the current session |

Analytics events are stored locally in JSONL format.

Each event can contain a timestamp, session ID,
SDK version and event-specific parameters.

No external analytics server is required by
the current SDK implementation.

## Performance Monitoring

The SDK collects performance information during
active gameplay, with a configured sampling
interval of five seconds.

Supported metrics include:

- Frames per second (FPS)
- Average frame time
- Normalized process CPU usage
- Process proportional set size (PSS)
- Java heap memory
- Available system memory
- Battery temperature
- Android thermal status

### Physical Device Test Results

The following results were obtained from five
recorded performance samples on a physical
Android device on December 10, 2026.

| Metric | Observed Result |
|---|---:|
| Average Sampled FPS | 30.18 FPS |
| Minimum Sampled FPS | 30.06 FPS |
| Maximum Sampled FPS | 30.21 FPS |
| Average Frame Time | 33.14 ms |
| Average Normalized CPU Usage | 5.45% |
| Initial Sampled Memory | 282.42 MB |
| Peak Sampled Memory | 299.59 MB |
| Maximum Battery Temperature | 30 C |
| Thermal Status | 0 |
| Low Memory Warning | None in recorded samples |

These results represent a limited functional
testing session rather than a comprehensive
performance benchmark.

The observed memory increase does not establish
the presence or absence of a memory leak.

Long-duration stress testing and multi-device
performance benchmarking remain future work.

## SDK Self-Test

The built-in SDK self-test was executed successfully
on a physical Android device.

| Module | Result |
|---|---|
| Device Information | PASS |
| Native Logger | PASS |
| Game Analytics | PASS |
| Performance Monitor | PASS |
| Exception Handler | PASS |
| Overall SDK Self-Test | PASS |

## Bug Investigation and Regression Testing

### BUG-001: JNI Method Signature Mismatch

**Affected version:** v0.3.0

**Observed symptoms:**

Several parameterized SDK calls failed with
NoSuchMethodError during Android gameplay.

Affected methods included:

- enemyKilled
- coinCollected
- gameOver
- updateFrameMetrics

**Root cause:**

The C# SDK manager used overloaded JNI helper
methods for both void calls and generic
return-value calls.

Generic type inference could select an unintended
overload, treating the first method argument
as a fallback return value.

This produced incorrect JNI parameter lists
and return types.

**Resolution:**

The overloaded methods were replaced with two
explicitly named interfaces:

- CallSDKVoid
- CallSDKResult&lt;T&gt;

**Fixed version:** v0.3.1

**Regression result:**

The captured regression log contained no matching
JNI method-signature errors after the fix.

Real performance samples and session-end events
were successfully recorded.

This demonstrates defect reproduction, root cause
analysis, implementation of a targeted fix,
and physical-device regression testing.

## Quality Assurance

Testing activities include:

- Unity Editor functional regression testing
- Android APK installation testing
- Android physical-device gameplay testing
- SDK module self-testing
- JNI integration testing
- Analytics event validation
- Session lifecycle validation
- Performance data collection
- Non-fatal exception self-testing
- Bug investigation and regression testing

### Testing Scope and Limitations

- Testing was conducted on a physical Android device.
- Extended 15-minute stress testing was not performed.
- Multi-device compatibility testing remains pending.
- Native crash and ANR handling are outside the
  current implementation scope.

## Project Structure

```text
DungeonEcho/
|-- UnityGame/
|   |-- Assets/
|   |-- Packages/
|   +-- ProjectSettings/
|
|-- AndroidSDK/
|   |-- dungeonechosdk/
|   |-- gradle/
|   +-- Gradle configuration files
|
|-- docs/
|-- evidence/
|-- .gitignore
+-- README.md
```

The docs and evidence directories are reserved
for technical documentation and sanitized
testing evidence.

## Installation

The Android APK will be available through
GitHub Releases.

Requirements:

- Android 8.0 or later
- Compatible Android device

ADB installation example:

```bash
adb install -r DungeonEcho_v0.3.1.apk
```

## Build Instructions

### Unity Game

1. Clone the repository.
2. Open the UnityGame directory using Unity Hub.
3. Use the Unity version specified in
   ProjectSettings/ProjectVersion.txt.
4. Install Android Build Support.
5. Open the main game scene.
6. Select Android in Build Profiles.
7. Build the APK.

### Android SDK

1. Open the AndroidSDK directory in Android Studio.
2. Configure the required Android SDK and JDK.
3. Synchronize the Gradle project.
4. Run:

```bash
./gradlew :dungeonechosdk:assembleRelease
```

5. Locate the generated AAR file:

```text
dungeonechosdk/build/outputs/aar/
dungeonechosdk-release.aar
```

6. Integrate the AAR into the Unity Android
   plugins directory.

Ensure the Kotlin runtime dependency is included
in the Unity Android Gradle configuration.

## Future Improvements

- Extended stability and stress testing
- Multi-device compatibility testing
- Automated SDK integration tests
- Improved performance data visualization
- Additional exception handling coverage
- Continuous integration and automated builds

## Developer

**Jiaqi Wang**

Personal technical portfolio project.

Areas of interest:

- Android SDK Engineering
- Native Android Development
- Unity Game Development
- Software Quality Assurance
- Game Performance Monitoring

## Project Status

- Game Version: v0.3.1
- Android SDK Version: v1.0.0
- Core Implementation: Completed
- Physical Device Functional Testing: Conducted
- Long-Duration Stress Testing: Not Tested


## QA Documentation and Testing Evidence

- [Software QA Test Report](docs/QA_Test_Report.md)
- [Physical Device Performance Samples](evidence/performance_samples.csv)
- [Android APK Releases](../../releases)

