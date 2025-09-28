//////////////////////////////////////////////////////////////////////////////////
// Profiling Toggle: Set to true to enable profiling, false to disable          //
// Remember to !!**COMMENT OUT BEFORE RELEASING MOD**!!                         //
//////////////////////////////////////////////////////////////////////////////////
#define ENABLE_PROFILING

//////////////////////////////////////////////////////////////////////////////////
// Set this to your logging preference:                                         //
// Comment out to use Unity Debug.Log instead of BepInEx Logger                 //
//////////////////////////////////////////////////////////////////////////////////
#define USE_BEPINEX_LOG

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BepInEx.Logging;

namespace StationeersModProfileLib
{
    public static class ProfilingConfig
    {
        /// Minimum execution time (in milliseconds) to log
        /// Set to 0.0 to log all
        public const double THRESHOLD_MS = 0.001;
    }

    public struct ModProfiler : IDisposable
    {
        private readonly string functionName;
        private readonly Stopwatch stopwatch;
        internal static ManualLogSource _logger;
        internal static readonly Dictionary<string, int> _belowThresholdCounts = new Dictionary<string, int>();

#if ENABLE_PROFILING
        public ModProfiler([CallerMemberName] string functionName = "")
        {
            this.functionName = functionName;
            this.stopwatch = Stopwatch.StartNew();
        }

        public void Dispose()
        {
            stopwatch.Stop();
            var elapsedMs = stopwatch.Elapsed.TotalMilliseconds;

            const double threshold = ProfilingConfig.THRESHOLD_MS;

            if (elapsedMs >= threshold)
            {
                int belowThresholdCount = 0;
                if (_belowThresholdCounts.TryGetValue(functionName, out belowThresholdCount))
                {
                    _belowThresholdCounts[functionName] = 0;
                }

                if (belowThresholdCount > 0)
                {
                    LogMessage($"{functionName} executed in {elapsedMs:F3} ms | {belowThresholdCount} prev executions below threshold ({threshold:F3}ms)");
                }
                else
                {
                    LogMessage($"{functionName} executed in {elapsedMs:F3} ms");
                }
            }
            else
            {
                if (_belowThresholdCounts.ContainsKey(functionName))
                {
                    _belowThresholdCounts[functionName]++;
                }
                else
                {
                    _belowThresholdCounts[functionName] = 1;
                }
            }
        }
#else
        public ModProfiler([CallerMemberName] string functionName = "")
        {
            this.functionName = null;
            this.stopwatch = null;
        }

        public void Dispose()
        {
            // Do nothing in release builds
        }
#endif

        public static void SetLogger(ManualLogSource logger)
        {
            _logger = logger;
        }

        public static ModProfiler Profile([CallerMemberName] string functionName = "")
        {
            return new ModProfiler(functionName);
        }

        public static ModProfilerSubsection ProfileSubsection(string subsectionName, [CallerMemberName] string functionName = "")
        {
            return new ModProfilerSubsection(subsectionName, functionName);
        }

        private static void LogMessage(string message)
        {
#if USE_BEPINEX_LOG
            if (_logger != null)
            {
                _logger.LogInfo($"[PROFILE] {message}");
            }
            else
            {
                UnityEngine.Debug.Log($"[PROFILE] {message}");
            }
#else
            UnityEngine.Debug.Log($"[PROFILE] {message}");
#endif
        }
    }

    public struct ModProfilerSubsection : IDisposable
    {
        private readonly string subsectionName;
        private readonly Stopwatch stopwatch;

#if ENABLE_PROFILING
        public ModProfilerSubsection(string subsectionName, [CallerMemberName] string functionName = "")
        {
            this.subsectionName = $"{functionName} - {subsectionName}";
            this.stopwatch = Stopwatch.StartNew();
        }

        public void Dispose()
        {
            stopwatch.Stop();
            var elapsedMs = stopwatch.Elapsed.TotalMilliseconds;

            const double threshold = ProfilingConfig.THRESHOLD_MS;

            if (elapsedMs >= threshold)
            {
                int belowThresholdCount = 0;
                if (ModProfiler._belowThresholdCounts.TryGetValue(subsectionName, out belowThresholdCount))
                {
                    ModProfiler._belowThresholdCounts[subsectionName] = 0;
                }

                if (belowThresholdCount > 0)
                {
                    LogMessage($"{subsectionName} executed in {elapsedMs:F3} ms | {belowThresholdCount} prev executions below threshold ({threshold:F3}ms)");
                }
                else
                {
                    LogMessage($"{subsectionName} executed in {elapsedMs:F3} ms");
                }
            }
            else
            {
                if (ModProfiler._belowThresholdCounts.ContainsKey(subsectionName))
                {
                    ModProfiler._belowThresholdCounts[subsectionName]++;
                }
                else
                {
                    ModProfiler._belowThresholdCounts[subsectionName] = 1;
                }
            }
        }
#else
        public ModProfilerSubsection(string subsectionName, [CallerMemberName] string functionName = "")
        {
            this.subsectionName = null;
            this.stopwatch = null;
        }

        public void Dispose()
        {
            // Do nothing
        }
#endif

        private static void LogMessage(string message)
        {
#if USE_BEPINEX_LOG
            if (ModProfiler._logger != null)
            {
                ModProfiler._logger.LogInfo($"[PROFILE] {message}");
            }
            else
            {
                UnityEngine.Debug.Log($"[PROFILE] {message}");
            }
#else
            UnityEngine.Debug.Log($"[PROFILE] {message}");
#endif
        }
    }
}