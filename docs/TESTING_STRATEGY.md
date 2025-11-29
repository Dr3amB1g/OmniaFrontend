# OMNIA Testing Strategy

## Comprehensive Testing Plan for OMNIA WPF Desktop Application

This document outlines a complete testing strategy for the OMNIA gaming management application, covering unit tests, integration tests, UI automation, performance testing, security testing, and release procedures.

---

## Table of Contents

1. [Testing Framework Selection](#1-testing-framework-selection)
2. [Project Structure](#2-project-structure)
3. [Unit Testing Strategy](#3-unit-testing-strategy)
4. [Integration Testing](#4-integration-testing)
5. [UI Testing](#5-ui-testing)
6. [Performance Testing](#6-performance-testing)
7. [Security Testing](#7-security-testing)
8. [Release Testing](#8-release-testing)
9. [CI/CD Integration](#9-cicd-integration)
10. [Coverage Requirements](#10-coverage-requirements)

---

## 1. Testing Framework Selection

### Recommended: xUnit

**Why xUnit for OMNIA:**

| Criteria | xUnit | NUnit | MSTest |
|----------|-------|-------|--------|
| .NET 8 Support | Excellent | Good | Good |
| Parallel Execution | Built-in | Manual | Limited |
| Async Support | Native | Good | Good |
| Community/Ecosystem | Largest | Large | Microsoft |
| WPF Testing | StaFact extension | Apartment | Apartment |
| Performance | Fastest | Fast | Moderate |

**Selected Stack:**
```
- xUnit 2.6.3 - Test framework
- Moq 4.20.70 - Mocking
- FluentAssertions 6.12.0 - Assertions
- Bogus 35.2.0 - Test data generation
- coverlet.collector 6.0.0 - Code coverage
- BenchmarkDotNet 0.13.11 - Performance benchmarks
- RichardSzalay.MockHttp 7.0.0 - HTTP mocking
- Xunit.StaFact 1.1.11 - WPF STA thread support
```

---

## 2. Project Structure

```
OMNIA/
├── OMNIA/                          # Main application
│   ├── Models/
│   ├── ViewModels/
│   ├── Views/
│   ├── Services/
│   └── Utils/
│
├── OMNIA.Tests/                    # Test project
│   ├── Unit/                       # Unit tests (70%)
│   │   ├── Models/
│   │   │   └── GameInfoTests.cs
│   │   ├── ViewModels/
│   │   │   ├── GameLibraryViewModelTests.cs
│   │   │   ├── DashboardViewModelTests.cs
│   │   │   └── HardwareViewModelTests.cs
│   │   └── Services/
│   │       ├── SteamLibraryServiceTests.cs
│   │       ├── EpicGamesServiceTests.cs
│   │       ├── SupabaseServiceTests.cs
│   │       └── HardwareMonitorServiceTests.cs
│   │
│   ├── Integration/                # Integration tests (20%)
│   │   ├── SupabaseIntegrationTests.cs
│   │   ├── GameLibraryIntegrationTests.cs
│   │   └── HardwareIntegrationTests.cs
│   │
│   ├── UI/                         # UI automation tests (5%)
│   │   ├── MainWindowTests.cs
│   │   ├── GameLibraryViewTests.cs
│   │   └── NavigationTests.cs
│   │
│   ├── Performance/                # Performance tests (5%)
│   │   ├── BenchmarkTests.cs
│   │   ├── MemoryTests.cs
│   │   └── StartupTests.cs
│   │
│   ├── Factories/                  # Test data factories
│   │   ├── GameInfoFactory.cs
│   │   └── UserProfileFactory.cs
│   │
│   ├── Fixtures/                   # Shared test fixtures
│   │   └── TestData.json
│   │
│   └── OMNIA.Tests.csproj
│
└── OMNIA.sln
```

---

## 3. Unit Testing Strategy

### What to Unit Test

| Component | Priority | Coverage Target |
|-----------|----------|-----------------|
| ViewModels | Critical | 90% |
| Services | Critical | 90% |
| Models | High | 85% |
| Utils | High | 95% |
| Converters | Medium | 80% |

### ViewModel Testing Pattern

```csharp
public class GameLibraryViewModelTests
{
    [Fact]
    public void FilterCommand_WithLauncher_FiltersGames()
    {
        // ARRANGE
        var viewModel = new GameLibraryViewModel();

        // ACT
        viewModel.FilterCommand.Execute("Steam");

        // ASSERT
        viewModel.SelectedLauncher.Should().Be(GameLauncher.Steam);
        viewModel.Games.Should().AllSatisfy(g => g.Launcher == GameLauncher.Steam);
    }
}
```

### Service Testing with Mocks

```csharp
public class GameLibraryServiceTests
{
    private readonly Mock<ISteamLibraryService> _mockSteam;
    private readonly Mock<IEpicGamesService> _mockEpic;

    public GameLibraryServiceTests()
    {
        _mockSteam = new Mock<ISteamLibraryService>();
        _mockEpic = new Mock<IEpicGamesService>();
    }

    [Fact]
    public void GetAllGames_AggregatesFromAllPlatforms()
    {
        // Arrange
        _mockSteam.Setup(s => s.GetInstalledGames())
            .Returns(GameInfoFactory.CreateMany(5));
        _mockEpic.Setup(s => s.GetInstalledGames())
            .Returns(GameInfoFactory.CreateMany(3));

        var service = new GameLibraryService(_mockSteam.Object, _mockEpic.Object);

        // Act
        var games = service.GetAllGames();

        // Assert
        games.Should().HaveCount(8);
    }
}
```

### Mocking Strategy

**Dependencies to Mock:**
- `HttpClient` - For Supabase API calls
- `Registry` - For platform detection
- `FileSystem` - For game manifest parsing
- `WMI/Hardware APIs` - For hardware monitoring

**Recommended Approach:**
1. Create interfaces for all services
2. Use constructor injection
3. Use Moq for simple mocks
4. Use NSubstitute for complex behavior

```csharp
// Interface extraction example
public interface ISteamLibraryService
{
    bool IsSteamInstalled();
    string? GetSteamPath();
    List<GameInfo> GetInstalledGames();
}
```

---

## 4. Integration Testing

### 4.1 Supabase Integration Tests

```csharp
[Trait("Category", "Integration")]
public class SupabaseIntegrationTests
{
    [Fact]
    public async Task SignIn_WithValidCredentials_ReturnsSession()
    {
        // Arrange
        var service = new SupabaseService();

        // Act
        var result = await service.SignInAsync("test@example.com", "password");

        // Assert
        result.Success.Should().BeTrue();
        result.Session.Should().NotBeNull();
    }

    [Fact]
    public async Task GetProducts_ReturnsActiveProducts()
    {
        // Arrange
        var service = new SupabaseService();

        // Act
        var products = await service.GetProductsAsync();

        // Assert
        products.Should().NotBeEmpty();
        products.Should().AllSatisfy(p => p.IsActive == true);
    }
}
```

### 4.2 Hardware Monitoring Integration Tests

```csharp
[Trait("Category", "Integration")]
public class HardwareIntegrationTests
{
    [Fact]
    public void GetCpuInfo_ReturnsValidData()
    {
        // Arrange
        using var service = new HardwareMonitorService();
        service.Initialize();

        // Act
        var cpuInfo = service.GetCpuInfo();

        // Assert
        cpuInfo.Name.Should().NotBeNullOrEmpty();
        cpuInfo.CoreCount.Should().BeGreaterThan(0);
        cpuInfo.Temperature.Should().BeInRange(0, 120);
    }
}
```

### 4.3 Game Library Detection Tests

```csharp
[Trait("Category", "Integration")]
public class GameLibraryIntegrationTests
{
    [Fact]
    public void Steam_DetectsInstalledGames()
    {
        // Arrange
        var service = new SteamLibraryService();

        // Skip if Steam not installed
        if (!service.IsSteamInstalled())
        {
            return; // Or use Skip.If()
        }

        // Act
        var games = service.GetInstalledGames();

        // Assert
        games.Should().AllSatisfy(game =>
        {
            game.Name.Should().NotBeNullOrEmpty();
            game.AppId.Should().NotBeNullOrEmpty();
            game.Launcher.Should().Be(GameLauncher.Steam);
        });
    }
}
```

---

## 5. UI Testing

### 5.1 WPF UI Automation Options

| Option | Pros | Cons | Recommended For |
|--------|------|------|-----------------|
| **WPF UI Automation** | Built-in, stable | Complex, verbose | Critical paths |
| **FlaUI** | Modern, fluent API | External dependency | Complex scenarios |
| **Appium/WinAppDriver** | Cross-platform | Setup complexity | E2E tests |
| **White Framework** | Simple | Deprecated | Legacy support |

**Recommended: FlaUI + xUnit**

### 5.2 Critical User Flows to Test

```
1. APPLICATION STARTUP
   □ App launches without errors
   □ Main window appears within 3 seconds
   □ Navigation menu is visible
   □ Default view (Dashboard) loads

2. GAME LIBRARY
   □ Games list loads and displays
   □ Filter by platform works
   □ Search/filter games
   □ Launch game button works
   □ Favorite toggle works
   □ View mode switching (Grid/List/Grouped)

3. HARDWARE MONITORING
   □ CPU/GPU/RAM stats display
   □ Real-time updates occur
   □ Charts render correctly

4. AUTHENTICATION
   □ Sign in form validation
   □ Successful login redirects
   □ Sign out clears session
   □ OAuth flow completes

5. SETTINGS
   □ Settings save and persist
   □ Theme changes apply
   □ Window settings persist
```

### 5.3 UI Test Example with FlaUI

```csharp
[StaFact]
public void MainWindow_DisplaysNavigationMenu()
{
    using var app = Application.Launch("OMNIA.exe");
    using var automation = new UIA3Automation();

    var window = app.GetMainWindow(automation);

    // Find navigation elements
    var dashboardButton = window.FindFirstDescendant(cf => cf.ByName("Dashboard"));
    var gamesButton = window.FindFirstDescendant(cf => cf.ByName("Games"));
    var hardwareButton = window.FindFirstDescendant(cf => cf.ByName("Hardware"));

    // Assert
    dashboardButton.Should().NotBeNull();
    gamesButton.Should().NotBeNull();
    hardwareButton.Should().NotBeNull();
}

[StaFact]
public void GameLibrary_FilterByPlatform_ShowsOnlySteamGames()
{
    using var app = Application.Launch("OMNIA.exe");
    using var automation = new UIA3Automation();

    var window = app.GetMainWindow(automation);

    // Navigate to Games
    var gamesButton = window.FindFirstDescendant(cf => cf.ByName("Games"));
    gamesButton.Click();

    // Click Steam filter
    var steamFilter = window.FindFirstDescendant(cf => cf.ByName("Steam"));
    steamFilter.Click();

    // Verify filter applied
    var gamesList = window.FindFirstDescendant(cf => cf.ByClassName("ListView"));
    // Assert games are filtered
}
```

### 5.4 Accessibility Testing

```csharp
[StaFact]
public void AllButtons_HaveAccessibleNames()
{
    using var app = Application.Launch("OMNIA.exe");
    using var automation = new UIA3Automation();

    var window = app.GetMainWindow(automation);
    var buttons = window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button));

    buttons.Should().AllSatisfy(button =>
    {
        button.Name.Should().NotBeNullOrEmpty(
            $"Button at ({button.BoundingRectangle}) lacks accessible name");
    });
}

[StaFact]
public void TabNavigation_WorksThroughoutApp()
{
    // Test keyboard navigation
    using var app = Application.Launch("OMNIA.exe");
    using var automation = new UIA3Automation();

    var window = app.GetMainWindow(automation);

    // Press Tab multiple times and verify focus moves
    for (int i = 0; i < 10; i++)
    {
        Keyboard.Press(VirtualKeyShort.TAB);
        Thread.Sleep(100);

        var focused = automation.FocusedElement();
        focused.Should().NotBeNull("Focus should be on an element after Tab press");
    }
}
```

---

## 6. Performance Testing

### 6.1 Memory Leak Detection

```csharp
[Fact]
public void Application_NoMemoryLeaksOnNavigation()
{
    // Arrange
    GC.Collect();
    GC.WaitForPendingFinalizers();
    var initialMemory = GC.GetTotalMemory(true);

    // Act - Navigate between views multiple times
    var viewModel = new MainViewModel();
    for (int i = 0; i < 50; i++)
    {
        viewModel.NavigateToCommand.Execute("Dashboard");
        viewModel.NavigateToCommand.Execute("Games");
        viewModel.NavigateToCommand.Execute("Hardware");
    }

    GC.Collect();
    GC.WaitForPendingFinalizers();
    var finalMemory = GC.GetTotalMemory(true);

    // Assert - Memory should not grow significantly
    var memoryGrowth = finalMemory - initialMemory;
    memoryGrowth.Should().BeLessThan(50 * 1024 * 1024); // 50 MB
}
```

### 6.2 CPU Usage Monitoring

```csharp
[Fact]
public void HardwareMonitoring_UsesLessThan10PercentCpu()
{
    using var service = new HardwareMonitorService();
    service.Initialize();

    var process = Process.GetCurrentProcess();
    var startCpu = process.TotalProcessorTime;
    var startTime = DateTime.UtcNow;

    // Run for 10 seconds
    for (int i = 0; i < 100; i++)
    {
        service.GetCpuInfo();
        service.GetGpuInfo();
        service.GetMemoryInfo();
        Thread.Sleep(100);
    }

    var cpuUsed = (process.TotalProcessorTime - startCpu).TotalMilliseconds;
    var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
    var cpuPercent = (cpuUsed / elapsed) * 100 / Environment.ProcessorCount;

    cpuPercent.Should().BeLessThan(10);
}
```

### 6.3 Startup Time Benchmarks

```csharp
[Fact]
public void Application_StartsWithinThreeSeconds()
{
    var stopwatch = Stopwatch.StartNew();

    using var app = Application.Launch("OMNIA.exe");
    var window = app.GetMainWindow(new UIA3Automation(), TimeSpan.FromSeconds(10));

    stopwatch.Stop();

    stopwatch.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(3));
}
```

### 6.4 Large Data Handling

```csharp
[Theory]
[InlineData(100)]
[InlineData(500)]
[InlineData(1000)]
[InlineData(2000)]
public void GameLibrary_HandlesLargeGameCounts(int gameCount)
{
    // Arrange
    var games = GameInfoFactory.CreateMany(gameCount);
    var stopwatch = Stopwatch.StartNew();

    // Act - Simulate operations
    var sorted = games.OrderBy(g => g.Name).ToList();
    var filtered = games.Where(g => g.IsFavorite).ToList();
    var grouped = games.GroupBy(g => g.Launcher).ToList();

    stopwatch.Stop();

    // Assert - Should complete quickly
    stopwatch.Elapsed.Should().BeLessThan(TimeSpan.FromMilliseconds(500));
}
```

---

## 7. Security Testing

### 7.1 Penetration Testing Checklist

```
AUTHENTICATION
□ Test for weak password acceptance
□ Verify password hashing (not stored in plaintext)
□ Test session token expiration
□ Verify OAuth callback URL validation
□ Test for session fixation
□ Verify CSRF protection

INPUT VALIDATION
□ SQL injection in search/filter
□ XSS in username/display name
□ Path traversal in file operations
□ Command injection in game launch
□ URL validation for OAuth redirects

DATA PROTECTION
□ Verify DPAPI encryption for session storage
□ Check for sensitive data in logs
□ Verify secure HTTP headers
□ Test for information disclosure in errors

API SECURITY
□ Verify API key protection
□ Test rate limiting
□ Check for unauthorized access to other user data
□ Verify HTTPS enforcement
```

### 7.2 Authentication Testing

```csharp
public class AuthenticationSecurityTests
{
    [Theory]
    [InlineData("short", false)]
    [InlineData("nouppercaseornumber", false)]
    [InlineData("NOLOWERCASEORNUMBER", false)]
    [InlineData("NoNumber!", false)]
    [InlineData("SecureP@ss123", true)]
    public void Password_MeetsStrengthRequirements(string password, bool shouldPass)
    {
        var validator = new PasswordValidator();
        var result = validator.Validate(password);

        result.IsValid.Should().Be(shouldPass);
    }

    [Fact]
    public void Session_ExpiresAfterTimeout()
    {
        // Arrange
        var session = new AuthSession
        {
            AccessToken = "test-token",
            ExpiresIn = -1 // Already expired
        };

        // Assert
        session.IsExpired.Should().BeTrue();
    }

    [Theory]
    [InlineData("'; DROP TABLE users; --")]
    [InlineData("<script>alert('xss')</script>")]
    [InlineData("../../../etc/passwd")]
    public void Input_SanitizedAgainstInjection(string maliciousInput)
    {
        var sanitizer = new InputSanitizer();
        var result = sanitizer.Sanitize(maliciousInput);

        result.Should().NotContain("DROP TABLE");
        result.Should().NotContain("<script>");
        result.Should().NotContain("..");
    }
}
```

### 7.3 Data Validation Testing

```csharp
public class DataValidationTests
{
    [Theory]
    [InlineData("test@example.com", true)]
    [InlineData("invalid-email", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    [InlineData("test@.com", false)]
    public void Email_Validation(string email, bool isValid)
    {
        var result = EmailValidator.IsValid(email);
        result.Should().Be(isValid);
    }

    [Fact]
    public void GameLaunchCommand_PreventsCommandInjection()
    {
        // Arrange
        var maliciousPath = @"C:\Games\Test & del /f /q *";

        // Act & Assert
        Action act = () => ProcessLauncher.ValidatePath(maliciousPath);
        act.Should().Throw<SecurityException>();
    }
}
```

---

## 8. Release Testing

### 8.1 Smoke Test Checklist

```markdown
## OMNIA Release Smoke Test Checklist

### Installation
- [ ] Installer runs without errors
- [ ] Application installs to correct location
- [ ] Desktop shortcut created (if selected)
- [ ] Start menu entry created
- [ ] Application launches after installation

### Core Functionality
- [ ] Application starts within 3 seconds
- [ ] Dashboard loads and displays data
- [ ] Navigation between views works
- [ ] Game library loads games
- [ ] Hardware monitoring shows data
- [ ] Settings can be modified
- [ ] Application closes cleanly

### Authentication
- [ ] Sign in with email/password works
- [ ] Sign in with Google OAuth works
- [ ] Sign out works
- [ ] Session persists after restart

### Platform Detection
- [ ] Steam games detected (if installed)
- [ ] Epic Games detected (if installed)
- [ ] GOG games detected (if installed)
- [ ] Xbox/Game Pass detected (if installed)

### Performance
- [ ] Memory usage below 500 MB
- [ ] CPU usage below 5% when idle
- [ ] No visible lag during navigation
```

### 8.2 Regression Test Suite

```csharp
[Collection("Regression")]
public class RegressionTests
{
    // Test previously fixed bugs

    [Fact]
    public void Bug123_GameLibrary_DoesNotDuplicateGames()
    {
        var service = new GameLibraryService();
        var games = service.GetAllGames();

        var duplicates = games
            .GroupBy(g => new { g.Name, g.Launcher })
            .Where(g => g.Count() > 1);

        duplicates.Should().BeEmpty();
    }

    [Fact]
    public void Bug456_FavoritesPersist_AfterRestart()
    {
        // Arrange
        var prefs = new GamePreferencesService();
        prefs.ToggleFavorite("TestGame", true);

        // Act - Simulate restart by creating new instance
        var newPrefs = new GamePreferencesService();
        var favorites = newPrefs.LoadFavorites();

        // Assert
        favorites.Should().Contain("TestGame");
    }
}
```

### 8.3 Beta Testing Strategy

```markdown
## Beta Testing Program

### Phase 1: Internal Testing (1 week)
- Development team tests on various hardware
- Focus on functionality and stability
- Fix critical and high-priority bugs

### Phase 2: Closed Beta (2 weeks)
- 50-100 selected users
- Collect feedback via in-app reporting
- Monitor crash reports and analytics
- Weekly beta builds with fixes

### Phase 3: Open Beta (2 weeks)
- Public beta release
- Broader hardware compatibility testing
- Performance monitoring at scale
- Final polish before release

### Feedback Collection
- In-app feedback button
- Discord community channel
- GitHub issues for bugs
- Telemetry for crash reports

### Beta Exit Criteria
- No critical bugs open
- <0.1% crash rate
- 90% feature complete
- Performance targets met
```

---

## 9. CI/CD Integration

### GitHub Actions Workflow

```yaml
name: OMNIA CI/CD

on:
  push:
    branches: [main, develop]
  pull_request:
    branches: [main]

jobs:
  build:
    runs-on: windows-latest

    steps:
    - uses: actions/checkout@v4

    - name: Setup .NET 8
      uses: actions/setup-dotnet@v4
      with:
        dotnet-version: '8.0.x'

    - name: Restore dependencies
      run: dotnet restore

    - name: Build
      run: dotnet build --configuration Release --no-restore

    - name: Run Unit Tests
      run: |
        dotnet test OMNIA.Tests/OMNIA.Tests.csproj `
          --configuration Release `
          --no-build `
          --filter "Category!=Integration&Category!=Performance" `
          --logger "trx;LogFileName=test-results.trx" `
          --collect:"XPlat Code Coverage" `
          -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=cobertura

    - name: Upload Test Results
      uses: actions/upload-artifact@v4
      if: always()
      with:
        name: test-results
        path: "**/test-results.trx"

    - name: Upload Coverage
      uses: codecov/codecov-action@v3
      with:
        files: "**/coverage.cobertura.xml"
        fail_ci_if_error: false

  integration-tests:
    runs-on: windows-latest
    needs: build
    if: github.ref == 'refs/heads/main'

    steps:
    - uses: actions/checkout@v4

    - name: Setup .NET 8
      uses: actions/setup-dotnet@v4
      with:
        dotnet-version: '8.0.x'

    - name: Run Integration Tests
      run: |
        dotnet test OMNIA.Tests/OMNIA.Tests.csproj `
          --configuration Release `
          --filter "Category=Integration"
      env:
        SUPABASE_URL: ${{ secrets.SUPABASE_URL }}
        SUPABASE_KEY: ${{ secrets.SUPABASE_KEY }}

  performance-tests:
    runs-on: windows-latest
    needs: build
    if: github.ref == 'refs/heads/main'

    steps:
    - uses: actions/checkout@v4

    - name: Setup .NET 8
      uses: actions/setup-dotnet@v4
      with:
        dotnet-version: '8.0.x'

    - name: Run Performance Tests
      run: |
        dotnet test OMNIA.Tests/OMNIA.Tests.csproj `
          --configuration Release `
          --filter "Category=Performance"

    - name: Run Benchmarks
      run: dotnet run -c Release --project OMNIA.Tests -- --filter *Benchmark*

  release:
    runs-on: windows-latest
    needs: [build, integration-tests]
    if: startsWith(github.ref, 'refs/tags/v')

    steps:
    - uses: actions/checkout@v4

    - name: Build Release
      run: |
        dotnet publish OMNIA/OMNIA.csproj `
          -c Release `
          -r win-x64 `
          --self-contained true `
          -p:PublishSingleFile=true `
          -o ./publish

    - name: Create Release
      uses: softprops/action-gh-release@v1
      with:
        files: ./publish/*
      env:
        GITHUB_TOKEN: ${{ secrets.GITHUB_TOKEN }}
```

### Local Test Runner Script

```powershell
# run-tests.ps1 - Local test runner script

param(
    [switch]$Unit,
    [switch]$Integration,
    [switch]$Performance,
    [switch]$All,
    [switch]$Coverage
)

$TestProject = "OMNIA.Tests/OMNIA.Tests.csproj"

if ($All) {
    $Unit = $true
    $Integration = $true
    $Performance = $true
}

if ($Unit -or (-not $Integration -and -not $Performance)) {
    Write-Host "Running Unit Tests..." -ForegroundColor Cyan
    $filter = "Category!=Integration&Category!=Performance"

    if ($Coverage) {
        dotnet test $TestProject --filter $filter --collect:"XPlat Code Coverage"
    } else {
        dotnet test $TestProject --filter $filter
    }
}

if ($Integration) {
    Write-Host "Running Integration Tests..." -ForegroundColor Yellow
    dotnet test $TestProject --filter "Category=Integration"
}

if ($Performance) {
    Write-Host "Running Performance Tests..." -ForegroundColor Magenta
    dotnet test $TestProject --filter "Category=Performance"
}

if ($Coverage) {
    Write-Host "Generating Coverage Report..." -ForegroundColor Green
    reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html
    Start-Process "coverage-report/index.html"
}
```

---

## 10. Coverage Requirements

### Minimum Coverage Targets

| Component | Minimum | Target |
|-----------|---------|--------|
| **Overall** | 70% | 80% |
| **ViewModels** | 85% | 90% |
| **Services** | 85% | 90% |
| **Models** | 75% | 85% |
| **Utils** | 90% | 95% |
| **Critical Paths** | 95% | 100% |

### Critical Paths (Must Have 95%+ Coverage)

1. Authentication flow (sign in, sign out, session management)
2. Game library loading and filtering
3. Hardware data collection
4. Data persistence (favorites, settings)
5. Error handling in all services

### What NOT to Test

- Auto-generated code
- Third-party library internals
- Simple property getters/setters (unless with logic)
- UI layouts (covered by UI tests)
- Platform-specific code that requires real hardware

### Coverage Enforcement

```xml
<!-- In OMNIA.Tests.csproj -->
<PropertyGroup>
  <CollectCoverage>true</CollectCoverage>
  <CoverletOutputFormat>cobertura</CoverletOutputFormat>
  <Threshold>70</Threshold>
  <ThresholdType>line</ThresholdType>
  <ThresholdStat>total</ThresholdStat>
</PropertyGroup>
```

---

## Quick Reference Commands

```powershell
# Run all unit tests
dotnet test --filter "Category!=Integration&Category!=Performance"

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test class
dotnet test --filter "FullyQualifiedName~GameLibraryViewModelTests"

# Run integration tests
dotnet test --filter "Category=Integration"

# Run benchmarks
dotnet run -c Release --project OMNIA.Tests -- --filter *Benchmark*

# Generate coverage report
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage-report"
```

---

## Appendix: Test Naming Convention

```
MethodName_StateUnderTest_ExpectedBehavior

Examples:
- FilterGames_WhenSteamSelected_ShowsOnlySteamGames
- SignIn_WithInvalidCredentials_ReturnsError
- GetCpuInfo_AfterInitialize_ReturnsValidData
- LaunchGame_WhenGameNotInstalled_ThrowsException
```
