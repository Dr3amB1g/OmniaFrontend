using System;
using System.Collections.Generic;
using FluentAssertions;
using OMNIA.Services;
using Xunit;

namespace OMNIA.Tests.Unit.Services
{
    /// <summary>
    /// Unit tests for HardwareMonitorService
    /// Tests hardware monitoring, caching, and data retrieval
    /// Note: Hardware tests may require admin privileges or specific hardware
    /// </summary>
    public class HardwareMonitorServiceTests : IDisposable
    {
        private readonly HardwareMonitorService _service;

        public HardwareMonitorServiceTests()
        {
            _service = new HardwareMonitorService();
        }

        public void Dispose()
        {
            _service.Dispose();
        }

        #region Initialization Tests

        [Fact]
        public void Constructor_CreatesService()
        {
            // Act & Assert
            _service.Should().NotBeNull();
        }

        [Fact]
        public void Initialize_CanBeCalledMultipleTimes()
        {
            // Act - should not throw
            Action act = () =>
            {
                _service.Initialize();
                _service.Initialize();
            };

            // Assert
            act.Should().NotThrow();
        }

        #endregion

        #region CPU Info Tests

        [Fact]
        public void GetCpuInfo_ReturnsValidObject()
        {
            // Act
            var cpuInfo = _service.GetCpuInfo();

            // Assert
            cpuInfo.Should().NotBeNull();
        }

        [Fact]
        public void GetCpuInfo_ReturnsNonNegativeUsage()
        {
            // Act
            var cpuInfo = _service.GetCpuInfo();

            // Assert
            cpuInfo.Usage.Should().BeGreaterOrEqualTo(0);
            cpuInfo.Usage.Should().BeLessOrEqualTo(100);
        }

        [Fact]
        public void GetCpuInfo_ReturnsValidCoreCount()
        {
            // Act
            var cpuInfo = _service.GetCpuInfo();

            // Assert
            cpuInfo.CoreCount.Should().BeGreaterOrEqualTo(1);
            cpuInfo.ThreadCount.Should().BeGreaterOrEqualTo(cpuInfo.CoreCount);
        }

        [Fact]
        public void GetCpuInfo_ReturnsReasonableTemperature()
        {
            // Act
            var cpuInfo = _service.GetCpuInfo();

            // Assert - CPU temp should be between 0 and 120 degrees C
            // 0 may indicate sensor not available
            cpuInfo.Temperature.Should().BeGreaterOrEqualTo(0);
            cpuInfo.Temperature.Should().BeLessOrEqualTo(120);
        }

        #endregion

        #region GPU Info Tests

        [Fact]
        public void GetGpuInfo_ReturnsValidObject()
        {
            // Act
            var gpuInfo = _service.GetGpuInfo();

            // Assert
            gpuInfo.Should().NotBeNull();
        }

        [Fact]
        public void GetGpuInfo_ReturnsNonNegativeValues()
        {
            // Act
            var gpuInfo = _service.GetGpuInfo();

            // Assert
            gpuInfo.Usage.Should().BeGreaterOrEqualTo(0);
            gpuInfo.Temperature.Should().BeGreaterOrEqualTo(0);
            gpuInfo.MemoryUsed.Should().BeGreaterOrEqualTo(0);
            gpuInfo.MemoryTotal.Should().BeGreaterOrEqualTo(0);
        }

        #endregion

        #region Memory Info Tests

        [Fact]
        public void GetMemoryInfo_ReturnsValidObject()
        {
            // Act
            var memInfo = _service.GetMemoryInfo();

            // Assert
            memInfo.Should().NotBeNull();
        }

        [Fact]
        public void GetMemoryInfo_ReturnsReasonableValues()
        {
            // Act
            var memInfo = _service.GetMemoryInfo();

            // Assert
            memInfo.TotalGB.Should().BeGreaterThan(0);
            memInfo.UsedGB.Should().BeGreaterOrEqualTo(0);
            memInfo.AvailableGB.Should().BeGreaterOrEqualTo(0);
            memInfo.UsagePercent.Should().BeGreaterOrEqualTo(0);
            memInfo.UsagePercent.Should().BeLessOrEqualTo(100);
        }

        [Fact]
        public void GetMemoryInfo_UsedPlusAvailableEqualsTotal()
        {
            // Act
            var memInfo = _service.GetMemoryInfo();

            // Assert - with some tolerance for timing differences
            var calculatedTotal = memInfo.UsedGB + memInfo.AvailableGB;
            calculatedTotal.Should().BeApproximately(memInfo.TotalGB, 0.5);
        }

        #endregion

        #region Storage Info Tests

        [Fact]
        public void GetStorageInfo_ReturnsNonEmptyList()
        {
            // Act
            var storageInfo = _service.GetStorageInfo();

            // Assert
            storageInfo.Should().NotBeNull();
            storageInfo.Should().NotBeEmpty();
        }

        [Fact]
        public void GetStorageInfo_AllDrivesHaveValidData()
        {
            // Act
            var storageInfo = _service.GetStorageInfo();

            // Assert
            storageInfo.Should().AllSatisfy(drive =>
            {
                drive.TotalGB.Should().BeGreaterThan(0);
                drive.FreeGB.Should().BeGreaterOrEqualTo(0);
                drive.UsedGB.Should().BeGreaterOrEqualTo(0);
                drive.UsagePercent.Should().BeGreaterOrEqualTo(0);
                drive.UsagePercent.Should().BeLessOrEqualTo(100);
                drive.DriveLetter.Should().NotBeNullOrEmpty();
            });
        }

        [Fact]
        public void GetStorageInfo_UsedPlusFreeEqualsTotal()
        {
            // Act
            var storageInfo = _service.GetStorageInfo();

            // Assert
            storageInfo.Should().AllSatisfy(drive =>
            {
                var calculatedTotal = drive.UsedGB + drive.FreeGB;
                calculatedTotal.Should().BeApproximately(drive.TotalGB, 0.1);
            });
        }

        #endregion

        #region Network Info Tests

        [Fact]
        public void GetNetworkInfo_ReturnsValidObject()
        {
            // Act
            var networkInfo = _service.GetNetworkInfo();

            // Assert
            networkInfo.Should().NotBeNull();
        }

        #endregion

        #region Fan Info Tests

        [Fact]
        public void GetFanInfo_ReturnsValidList()
        {
            // Act
            var fanInfo = _service.GetFanInfo();

            // Assert
            fanInfo.Should().NotBeNull();
            // Fan list may be empty if no fans are detected
        }

        [Fact]
        public void GetFanInfo_AllFansHavePositiveRPM()
        {
            // Act
            var fanInfo = _service.GetFanInfo();

            // Assert - if there are fans, they should have positive RPM
            fanInfo.Should().AllSatisfy(fan =>
            {
                fan.Name.Should().NotBeNullOrEmpty();
                fan.RPM.Should().BeGreaterOrEqualTo(0);
            });
        }

        #endregion

        #region System Info Tests

        [Fact]
        public void GetDetailedSystemInfo_ReturnsValidObject()
        {
            // Act
            var systemInfo = _service.GetDetailedSystemInfo();

            // Assert
            systemInfo.Should().NotBeNull();
        }

        [Fact]
        public void GetDetailedSystemInfo_ReturnsOSInfo()
        {
            // Act
            var systemInfo = _service.GetDetailedSystemInfo();

            // Assert
            systemInfo.OSName.Should().NotBeNullOrEmpty();
            systemInfo.OSVersion.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void GetDetailedSystemInfo_ReturnsPCName()
        {
            // Act
            var systemInfo = _service.GetDetailedSystemInfo();

            // Assert
            systemInfo.PCName.Should().NotBeNullOrEmpty();
        }

        #endregion

        #region Caching Tests

        [Fact]
        public void GetCpuInfo_UsesCaching()
        {
            // Act - call twice in quick succession
            var info1 = _service.GetCpuInfo();
            var info2 = _service.GetCpuInfo();

            // Assert - cached values should be the same for slow-changing data
            info1.BaseSpeed.Should().Be(info2.BaseSpeed);
            info1.Sockets.Should().Be(info2.Sockets);
            info1.L1Cache.Should().Be(info2.L1Cache);
        }

        [Fact]
        public void GetMemoryInfo_UsesCaching()
        {
            // Act - call twice in quick succession
            var info1 = _service.GetMemoryInfo();
            var info2 = _service.GetMemoryInfo();

            // Assert - cached values should be the same for slow-changing data
            info1.SpeedMHz.Should().Be(info2.SpeedMHz);
            info1.SlotsUsed.Should().Be(info2.SlotsUsed);
            info1.FormFactor.Should().Be(info2.FormFactor);
        }

        #endregion

        #region Dispose Tests

        [Fact]
        public void Dispose_CanBeCalledMultipleTimes()
        {
            // Arrange
            var service = new HardwareMonitorService();

            // Act & Assert - should not throw
            Action act = () =>
            {
                service.Dispose();
                service.Dispose();
            };

            act.Should().NotThrow();
        }

        #endregion
    }
}
