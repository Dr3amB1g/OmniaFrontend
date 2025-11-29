using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using FluentAssertions;
using OMNIA.Models;
using OMNIA.Services;
using Xunit;

namespace OMNIA.Tests.Performance
{
    /// <summary>
    /// Performance and benchmark tests for OMNIA
    /// Uses BenchmarkDotNet for accurate measurements
    /// </summary>
    [Trait("Category", "Performance")]
    public class PerformanceTests
    {
        #region Startup Time Tests

        [Fact]
        public void GameLibraryService_StartsWithinThreeSeconds()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var service = new GameLibraryService();
            var games = service.GetAllGames();
            stopwatch.Stop();

            // Assert
            stopwatch.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(3),
                "game library should initialize quickly");
        }

        [Fact]
        public void HardwareMonitorService_InitializesWithinTwoSeconds()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            using var service = new HardwareMonitorService();
            service.Initialize();
            stopwatch.Stop();

            // Assert
            stopwatch.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(2),
                "hardware monitor should initialize quickly");
        }

        #endregion

        #region Memory Usage Tests

        [Fact]
        public void GameLibraryService_DoesNotLeakMemory()
        {
            // Arrange
            GC.Collect();
            GC.WaitForPendingFinalizers();
            var initialMemory = GC.GetTotalMemory(true);

            // Act - create and dispose multiple instances
            for (int i = 0; i < 10; i++)
            {
                var service = new GameLibraryService();
                var games = service.GetAllGames();
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            var finalMemory = GC.GetTotalMemory(true);

            // Assert - memory should not grow significantly
            var memoryGrowth = finalMemory - initialMemory;
            memoryGrowth.Should().BeLessThan(50 * 1024 * 1024, // 50 MB tolerance
                "memory should not leak between service instances");
        }

        [Fact]
        public void HardwareMonitorService_DisposesResourcesProperly()
        {
            // Arrange
            GC.Collect();
            var initialMemory = GC.GetTotalMemory(true);

            // Act
            for (int i = 0; i < 5; i++)
            {
                using var service = new HardwareMonitorService();
                service.Initialize();
                var cpu = service.GetCpuInfo();
                var gpu = service.GetGpuInfo();
                var mem = service.GetMemoryInfo();
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            var finalMemory = GC.GetTotalMemory(true);

            // Assert
            var memoryGrowth = finalMemory - initialMemory;
            memoryGrowth.Should().BeLessThan(20 * 1024 * 1024, // 20 MB tolerance
                "hardware monitor should properly dispose resources");
        }

        #endregion

        #region Large Data Handling Tests

        [Fact]
        public void GameLibrary_HandlesLargeGameList()
        {
            // Arrange - simulate 1000+ games
            var games = new List<GameInfo>();
            for (int i = 0; i < 1000; i++)
            {
                games.Add(new GameInfo
                {
                    Name = $"Test Game {i:D4}",
                    AppId = i.ToString(),
                    Launcher = (GameLauncher)(i % 7),
                    SizeBytes = Random.Shared.NextInt64(1000000, 100000000000),
                    PlaytimeMinutes = Random.Shared.Next(0, 10000)
                });
            }

            var stopwatch = Stopwatch.StartNew();

            // Act - perform common operations
            var sorted = games.OrderBy(g => g.Name).ToList();
            var grouped = games.GroupBy(g => g.Launcher).ToDictionary(g => g.Key, g => g.Count());
            var filtered = games.Where(g => g.PlaytimeMinutes > 60).ToList();

            stopwatch.Stop();

            // Assert
            stopwatch.Elapsed.Should().BeLessThan(TimeSpan.FromMilliseconds(100),
                "operations on 1000 games should be fast");
            sorted.Should().HaveCount(1000);
            filtered.Should().NotBeNull();
        }

        [Fact]
        public void GameLibrary_GroupingPerformance()
        {
            // Arrange
            var games = Enumerable.Range(0, 1000)
                .Select(i => new GameInfo
                {
                    Name = $"Game {i}",
                    Launcher = (GameLauncher)(i % 7)
                })
                .ToList();

            var stopwatch = Stopwatch.StartNew();

            // Act
            var groups = games
                .GroupBy(g => char.ToUpper(g.Name.FirstOrDefault()))
                .OrderBy(g => g.Key)
                .Select(g => new { Letter = g.Key, Games = g.ToList() })
                .ToList();

            stopwatch.Stop();

            // Assert
            stopwatch.Elapsed.Should().BeLessThan(TimeSpan.FromMilliseconds(50),
                "grouping should be fast");
        }

        #endregion

        #region CPU Usage Tests

        [Fact]
        public void HardwareMonitorService_UpdatesWithLowCpuUsage()
        {
            // Arrange
            using var service = new HardwareMonitorService();
            service.Initialize();

            var process = Process.GetCurrentProcess();
            var startCpuTime = process.TotalProcessorTime;
            var startTime = DateTime.UtcNow;

            // Act - simulate 10 update cycles
            for (int i = 0; i < 10; i++)
            {
                service.GetCpuInfo();
                service.GetGpuInfo();
                service.GetMemoryInfo();
                Thread.Sleep(100);
            }

            var endCpuTime = process.TotalProcessorTime;
            var endTime = DateTime.UtcNow;

            // Calculate CPU usage percentage
            var cpuUsed = (endCpuTime - startCpuTime).TotalMilliseconds;
            var totalTime = (endTime - startTime).TotalMilliseconds;
            var cpuPercentage = (cpuUsed / totalTime) * 100 / Environment.ProcessorCount;

            // Assert - should use less than 10% CPU on average
            cpuPercentage.Should().BeLessThan(10,
                "hardware monitoring should not consume excessive CPU");
        }

        #endregion

        #region Caching Performance Tests

        [Fact]
        public void HardwareMonitorService_CachingImprovesPerformance()
        {
            // Arrange
            using var service = new HardwareMonitorService();
            service.Initialize();

            // First call (cold)
            var coldStopwatch = Stopwatch.StartNew();
            var coldCpu = service.GetCpuInfo();
            coldStopwatch.Stop();

            // Second call (cached)
            var hotStopwatch = Stopwatch.StartNew();
            var hotCpu = service.GetCpuInfo();
            hotStopwatch.Stop();

            // Assert - cached call should be faster
            // Note: First call includes WMI queries, second uses cache
            hotStopwatch.Elapsed.Should().BeLessOrEqualTo(coldStopwatch.Elapsed,
                "cached calls should be faster or equal");
        }

        #endregion
    }

    /// <summary>
    /// BenchmarkDotNet benchmarks for detailed performance analysis
    /// Run with: dotnet run -c Release -- --filter *
    /// </summary>
    [MemoryDiagnoser]
    [SimpleJob(warmupCount: 3, iterationCount: 5)]
    public class OmniaBenchmarks
    {
        private HardwareMonitorService? _hardwareService;
        private List<GameInfo>? _testGames;

        [GlobalSetup]
        public void Setup()
        {
            _hardwareService = new HardwareMonitorService();
            _hardwareService.Initialize();

            _testGames = Enumerable.Range(0, 500)
                .Select(i => new GameInfo
                {
                    Name = $"Test Game {i}",
                    AppId = i.ToString(),
                    Launcher = (GameLauncher)(i % 7),
                    PlaytimeMinutes = i * 10
                })
                .ToList();
        }

        [GlobalCleanup]
        public void Cleanup()
        {
            _hardwareService?.Dispose();
        }

        [Benchmark]
        public void GetCpuInfo()
        {
            _hardwareService!.GetCpuInfo();
        }

        [Benchmark]
        public void GetGpuInfo()
        {
            _hardwareService!.GetGpuInfo();
        }

        [Benchmark]
        public void GetMemoryInfo()
        {
            _hardwareService!.GetMemoryInfo();
        }

        [Benchmark]
        public void GetStorageInfo()
        {
            _hardwareService!.GetStorageInfo();
        }

        [Benchmark]
        public List<GameInfo> FilterGamesByLauncher()
        {
            return _testGames!.Where(g => g.Launcher == GameLauncher.Steam).ToList();
        }

        [Benchmark]
        public List<GameInfo> SortGamesByName()
        {
            return _testGames!.OrderBy(g => g.Name).ToList();
        }

        [Benchmark]
        public Dictionary<GameLauncher, int> GroupGamesByLauncher()
        {
            return _testGames!.GroupBy(g => g.Launcher)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}
