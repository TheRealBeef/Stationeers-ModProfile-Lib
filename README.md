# Stationeers ModProfile Library
Custom Profiling Library is a simple library to allow simple profiling of methods within your Stationeers BepInEx mod

After creating such a library for Satisfactory modding, I wanted a similar tool for Stationeers modding.

This library simply outputs the method name and the execution time into your BepInEx log file. 

It includes threshold filtering so can focus on the slow executions while tracking how many were skipped that were faster. 

> [!IMPORTANT]
> Comment out the ENABLE_PROFILING define to disable all profiling output.

Example Log Output:
```
[Info   :Beef's Room Defogger] [PROFILE] Update executed in 4.286 ms | 38 prev executions below threshold (0.010ms)
[Info   :Beef's Room Defogger] [PROFILE] CheckRoomState executed in 16.231 ms
[Info   :Beef's Room Defogger] [PROFILE] IsAtmosphereGroupVentingCoroutine - Check Neighbors executed in 0.017 ms | 2 prev executions below threshold (0.010ms)
[Info   :Beef's Room Defogger] Restored normal fog: Room group is venting
[Info   :Beef's Room Defogger] [PROFILE] Update executed in 0.317 ms | 63 prev executions below threshold (0.010ms)
[Info   :Beef's Room Defogger] [PROFILE] CheckRoomState executed in 16.427 ms
[Info   :Beef's Room Defogger] [PROFILE] IsAtmosphereGroupVentingCoroutine - Check Neighbors executed in 0.019 ms | 2 prev executions below threshold (0.010ms)
[Info   :Beef's Room Defogger] [PROFILE] Update executed in 0.103 ms | 65 prev executions below threshold (0.010ms)
[Info   :Beef's Room Defogger] [PROFILE] CheckRoomState executed in 16.075 ms
[Info   :Beef's Room Defogger] [PROFILE] IsAtmosphereGroupVentingCoroutine - Check Neighbors executed in 0.015 ms | 3 prev executions below threshold (0.010ms)
[Info   :Beef's Room Defogger] [PROFILE] Update executed in 0.097 ms | 73 prev executions below threshold (0.010ms)
[Info   :Beef's Room Defogger] [PROFILE] CheckRoomState executed in 13.808 ms
```

# Configuration
Set your profiling preferences at the top of the library file:

```csharp
// Enable/disable profiling (set to false for release builds)
#define ENABLE_PROFILING

// Use BepInEx logger (comment out to use Unity Debug.Log)
#define USE_BEPINEX_LOG

// Minimum execution time for full log
public const double THRESHOLD_MS = 0.010;
```

# Setup
Add this to your main plugin class:

```csharp
using StationeersModProfileLib;

[BepInPlugin("yourmodname", "Your Mod Name", "1.0.0")]
public class YourModPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        // Set up profiler to use your mod's logger, otherwise it'll only write to Player.log
        ModProfiler.SetLogger(Logger);
        
        // Rest of your awake code...
    }
}
```

# How to use
Add profiling to any method you want to check and profile

```csharp
void WhateverMethodYouWantToProfile()
{
    using var _ = ModProfiler.Profile();
    // Rest of your method here
}
```

To profile subsections as well (e.g. to profile sub-sections of a method) just wrap your code in brackets and add profiling there. In this example below, it would profile both the outer scope of the whole function but also each sub-section. 

> [!NOTE]
> Just make sure to use different variable names! (The name itself isn't important)

```csharp
void SomeModdingClass::SomeFunctionName()
{
    using var _ = ModProfiler.Profile();
    // Some Code here
    {
        using var _s1 = ModProfiler.ProfileSubsection("SubSection 1");
        // Some sbsection code you want to separately profile here
    }
    
    {
        using var _s2 = ModProfiler.ProfileSubsection("SubSection 2");
        // Some other sbsection code you want to separately profile here
    }
}
```

If you have improvements, please leave a pull request!