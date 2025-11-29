# OMNIA Test Runner Script
# Usage: .\run-tests.ps1 [-Unit] [-Integration] [-Performance] [-UI] [-All] [-Coverage]

param(
    [switch]$Unit,
    [switch]$Integration,
    [switch]$Performance,
    [switch]$UI,
    [switch]$All,
    [switch]$Coverage,
    [switch]$Verbose
)

$ErrorActionPreference = "Stop"
$TestProject = "OMNIA.Tests\OMNIA.Tests.csproj"
$ResultsDir = "TestResults"

# Colors for output
function Write-Info { param($Message) Write-Host $Message -ForegroundColor Cyan }
function Write-Success { param($Message) Write-Host $Message -ForegroundColor Green }
function Write-Warning { param($Message) Write-Host $Message -ForegroundColor Yellow }
function Write-Error { param($Message) Write-Host $Message -ForegroundColor Red }

# Header
Write-Host ""
Write-Host "========================================" -ForegroundColor Magenta
Write-Host "        OMNIA Test Runner" -ForegroundColor Magenta
Write-Host "========================================" -ForegroundColor Magenta
Write-Host ""

# Ensure results directory exists
if (!(Test-Path $ResultsDir)) {
    New-Item -ItemType Directory -Path $ResultsDir | Out-Null
}

# If no specific test type selected, default to Unit
if (-not $Unit -and -not $Integration -and -not $Performance -and -not $UI -and -not $All) {
    $Unit = $true
}

# If All, enable all test types
if ($All) {
    $Unit = $true
    $Integration = $true
    $Performance = $true
    $UI = $true
}

# Build first
Write-Info "Building solution..."
dotnet build --configuration Debug --verbosity minimal
if ($LASTEXITCODE -ne 0) {
    Write-Error "Build failed!"
    exit 1
}
Write-Success "Build successful!"
Write-Host ""

# Track results
$totalTests = 0
$passedTests = 0
$failedTests = 0

# Function to run tests with specific filter
function Invoke-Tests {
    param(
        [string]$Name,
        [string]$Filter,
        [string]$Color
    )

    Write-Host "----------------------------------------" -ForegroundColor $Color
    Write-Host "  Running $Name Tests" -ForegroundColor $Color
    Write-Host "----------------------------------------" -ForegroundColor $Color

    $args = @(
        "test",
        $TestProject,
        "--configuration", "Debug",
        "--no-build",
        "--filter", $Filter,
        "--logger", "trx;LogFileName=$Name-results.trx",
        "--results-directory", $ResultsDir
    )

    if ($Coverage) {
        $args += "--collect:XPlat Code Coverage"
    }

    if ($Verbose) {
        $args += "--verbosity", "normal"
    } else {
        $args += "--verbosity", "minimal"
    }

    & dotnet $args

    if ($LASTEXITCODE -eq 0) {
        Write-Success "$Name tests PASSED"
    } else {
        Write-Error "$Name tests FAILED"
    }

    Write-Host ""
    return $LASTEXITCODE
}

# Run Unit Tests
if ($Unit) {
    $filter = "Category!=Integration&Category!=Performance&Category!=UI"
    $result = Invoke-Tests -Name "Unit" -Filter $filter -Color "Cyan"
    if ($result -ne 0) { $failedTests++ } else { $passedTests++ }
    $totalTests++
}

# Run Integration Tests
if ($Integration) {
    $filter = "Category=Integration"
    $result = Invoke-Tests -Name "Integration" -Filter $filter -Color "Yellow"
    if ($result -ne 0) { $failedTests++ } else { $passedTests++ }
    $totalTests++
}

# Run Performance Tests
if ($Performance) {
    $filter = "Category=Performance"
    $result = Invoke-Tests -Name "Performance" -Filter $filter -Color "Magenta"
    if ($result -ne 0) { $failedTests++ } else { $passedTests++ }
    $totalTests++
}

# Run UI Tests
if ($UI) {
    $filter = "Category=UI"
    $result = Invoke-Tests -Name "UI" -Filter $filter -Color "Blue"
    if ($result -ne 0) { $failedTests++ } else { $passedTests++ }
    $totalTests++
}

# Generate coverage report if requested
if ($Coverage) {
    Write-Info "Generating coverage report..."

    # Check if reportgenerator is installed
    $reportGen = Get-Command reportgenerator -ErrorAction SilentlyContinue

    if ($reportGen) {
        $coverageFiles = Get-ChildItem -Path $ResultsDir -Recurse -Filter "coverage.cobertura.xml"

        if ($coverageFiles.Count -gt 0) {
            $coverageFile = $coverageFiles[0].FullName
            reportgenerator -reports:$coverageFile -targetdir:"$ResultsDir\CoverageReport" -reporttypes:Html

            Write-Success "Coverage report generated at: $ResultsDir\CoverageReport\index.html"

            # Open the report
            Start-Process "$ResultsDir\CoverageReport\index.html"
        } else {
            Write-Warning "No coverage files found"
        }
    } else {
        Write-Warning "ReportGenerator not installed. Install with: dotnet tool install -g dotnet-reportgenerator-globaltool"
    }
}

# Summary
Write-Host ""
Write-Host "========================================" -ForegroundColor Magenta
Write-Host "              SUMMARY" -ForegroundColor Magenta
Write-Host "========================================" -ForegroundColor Magenta
Write-Host ""
Write-Host "Total test suites: $totalTests"
Write-Success "Passed: $passedTests"
if ($failedTests -gt 0) {
    Write-Error "Failed: $failedTests"
}
Write-Host ""

# Exit with appropriate code
if ($failedTests -gt 0) {
    exit 1
}
exit 0
