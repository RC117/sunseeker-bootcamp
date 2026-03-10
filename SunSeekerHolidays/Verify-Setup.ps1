#Requires -Version 5.1
<#
.SYNOPSIS
    SunSeeker Holidays C# Bootcamp — Windows Machine Verification Script

.DESCRIPTION
    Run this script to verify your Windows machine is correctly set up for
    the C# Developer Bootcamp. It checks every prerequisite and tells you
    exactly what to do if anything is missing.

    HOW TO RUN:
    1. Right-click this file in File Explorer
    2. Select "Run with PowerShell"
    -- OR --
    Open PowerShell and run:
        cd C:\Dev\SunSeekerHolidays
        .\Verify-Setup.ps1

    WHY DOES THIS EXIST?
    Rather than asking each team member to check things manually (which testers
    know leads to inconsistent results!), this script performs the same checks
    the same way on every machine. It's automated verification — just like
    your test automation, but for your dev environment.

.NOTES
    Author: SunSeeker Bootcamp Team
    Requires: Windows 10/11, PowerShell 5.1+
#>

# ============================================================
# Script setup
# ============================================================
$ErrorActionPreference = "SilentlyContinue"

# Colour helpers — because readable output matters!
function Write-Header($text) {
    Write-Host ""
    Write-Host ("=" * 60) -ForegroundColor Cyan
    Write-Host "  $text" -ForegroundColor Cyan
    Write-Host ("=" * 60) -ForegroundColor Cyan
}

function Write-Pass($label, $detail = "") {
    Write-Host "  [PASS] " -ForegroundColor Green -NoNewline
    Write-Host $label -NoNewline
    if ($detail) { Write-Host " — $detail" -ForegroundColor DarkGray }
    else { Write-Host "" }
}

function Write-Fail($label, $fix = "") {
    Write-Host "  [FAIL] " -ForegroundColor Red -NoNewline
    Write-Host $label
    if ($fix) {
        Write-Host "         FIX: $fix" -ForegroundColor Yellow
    }
}

function Write-Warn($label, $detail = "") {
    Write-Host "  [WARN] " -ForegroundColor Yellow -NoNewline
    Write-Host $label -NoNewline
    if ($detail) { Write-Host " — $detail" -ForegroundColor DarkGray }
    else { Write-Host "" }
}

function Write-Info($text) {
    Write-Host "         $text" -ForegroundColor DarkGray
}

$passCount = 0
$failCount = 0
$warnCount = 0

function RecordPass { $script:passCount++ }
function RecordFail { $script:failCount++ }
function RecordWarn { $script:warnCount++ }

# ============================================================
# WELCOME
# ============================================================
Clear-Host
Write-Host ""
Write-Host "  ╔══════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "  ║       SunSeeker Holidays — C# Bootcamp              ║" -ForegroundColor Cyan
Write-Host "  ║       Windows Machine Verification Script           ║" -ForegroundColor Cyan
Write-Host "  ╚══════════════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""
Write-Host "  This script checks that your machine is ready for the" -ForegroundColor White
Write-Host "  C# Developer Bootcamp. Running checks now..." -ForegroundColor White

Start-Sleep -Milliseconds 500

# ============================================================
# CHECK 1 — Windows Version
# ============================================================
Write-Header "1 / 8 — Windows Version"

$os = Get-CimInstance Win32_OperatingSystem
$winVersion = $os.Version
$winCaption = $os.Caption

# .NET 10 requires Windows 10 (build 17763+) or Windows 11
$buildNumber = [int]($winVersion.Split(".")[2])

if ($os.Caption -match "Windows 11") {
    Write-Pass "Windows 11 detected" $winCaption
    Write-Info "Windows 11 is fully supported. Excellent choice."
    RecordPass
} elseif ($os.Caption -match "Windows 10" -and $buildNumber -ge 17763) {
    Write-Pass "Windows 10 (build $buildNumber)" $winCaption
    Write-Info ".NET 10 requires Windows 10 build 17763 or later. You're good."
    RecordPass
} elseif ($os.Caption -match "Windows 10") {
    Write-Warn "Windows 10 detected but build may be old" "Build: $buildNumber"
    Write-Info "Run Windows Update to get the latest build. Some features may not work."
    RecordWarn
} else {
    Write-Fail "Unrecognised Windows version: $winCaption"
    Write-Info ".NET 10 supports Windows 10 and Windows 11."
    RecordFail
}

# ============================================================
# CHECK 2 — .NET SDK
# ============================================================
Write-Header "2 / 8 — .NET SDK"

$dotnetCmd = Get-Command dotnet -ErrorAction SilentlyContinue

if (-not $dotnetCmd) {
    Write-Fail ".NET SDK not found in PATH"
    Write-Fail "FIX: Install the .NET 10 SDK from https://dotnet.microsoft.com/download/dotnet/10.0"
    RecordFail
} else {
    # Get all installed SDKs
    $sdkList = dotnet --list-sdks 2>$null
    $net10Sdks = $sdkList | Where-Object { $_ -match "^10\." }

    if ($net10Sdks) {
        $latestSdk = ($net10Sdks | Select-Object -Last 1).Split(" ")[0]
        Write-Pass ".NET 10 SDK found" "Version $latestSdk"
        RecordPass

        # Check for older SDKs too (informational)
        $net48 = $sdkList | Where-Object { $_ -match "^4\." }
        if ($net48) {
            Write-Pass ".NET Framework 4.x also present" "(good for the legacy track)"
            RecordPass
        }
    } else {
        $allSdks = $sdkList | Select-Object -First 3
        Write-Fail ".NET 10 SDK NOT found"
        Write-Info "Installed SDKs found: $($allSdks -join ', ')"
        Write-Info "FIX: Download .NET 10 SDK from https://dotnet.microsoft.com/download/dotnet/10.0"
        RecordFail
    }
}

# ============================================================
# CHECK 3 — .NET Runtime
# ============================================================
Write-Header "3 / 8 — .NET Runtime"

if ($dotnetCmd) {
    $runtimes = dotnet --list-runtimes 2>$null
    $net10Runtime = $runtimes | Where-Object { $_ -match "Microsoft\.AspNetCore\.App 10\." }

    if ($net10Runtime) {
        $rtVersion = ($net10Runtime | Select-Object -Last 1).Split(" ")[1]
        Write-Pass "ASP.NET Core 10 runtime" "Version $rtVersion"
        Write-Info "This is the runtime that runs web APIs — exactly what SunSeeker needs."
        RecordPass
    } else {
        Write-Warn "ASP.NET Core 10 runtime not explicitly found"
        Write-Info "It may be bundled with the SDK. Try running the app — it will tell you if it's missing."
        RecordWarn
    }
} else {
    Write-Fail "Cannot check runtime — dotnet not found (see Check 2)"
    RecordFail
}

# ============================================================
# CHECK 4 — Visual Studio 2022
# ============================================================
Write-Header "4 / 8 — Visual Studio 2022"

# Check for Visual Studio installation via registry
$vsInstances = @()

# Check common VS 2022 paths
$vsPaths = @(
    "${env:ProgramFiles}\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe",
    "${env:ProgramFiles}\Microsoft Visual Studio\2022\Professional\Common7\IDE\devenv.exe",
    "${env:ProgramFiles}\Microsoft Visual Studio\2022\Enterprise\Common7\IDE\devenv.exe",
    "${env:ProgramFiles(x86)}\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe"
)

$vsFound = $false
$vsEdition = ""
foreach ($path in $vsPaths) {
    if (Test-Path $path) {
        $vsFound = $true
        $vsEdition = (Split-Path (Split-Path $path -Parent) -Parent | Split-Path -Leaf)
        $vsVersion = (Get-ItemProperty $path -ErrorAction SilentlyContinue).VersionInfo.ProductVersion
        Write-Pass "Visual Studio 2022 $vsEdition found" "v$vsVersion"
        break
    }
}

if (-not $vsFound) {
    # Try using vswhere
    $vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
    if (Test-Path $vswhere) {
        $vsInfo = & $vswhere -format value -property displayName 2>$null
        if ($vsInfo -match "2022") {
            Write-Pass "Visual Studio 2022 found via vswhere" $vsInfo
            $vsFound = $true
            RecordPass
        }
    }
}

if (-not $vsFound) {
    Write-Fail "Visual Studio 2022 not found"
    Write-Info "FIX: Download from https://visualstudio.microsoft.com/vs/community/"
    Write-Info "     Install with workloads: 'ASP.NET and web development' + '.NET desktop development'"
    RecordFail
} else {
    RecordPass
    Write-Info "Make sure you installed these workloads:"
    Write-Info "  • ASP.NET and web development (for .NET 10 / web APIs)"
    Write-Info "  • .NET desktop development (for .NET Framework 4.8)"
}

# ============================================================
# CHECK 5 — Git
# ============================================================
Write-Header "5 / 8 — Git Version Control"

$gitCmd = Get-Command git -ErrorAction SilentlyContinue

if (-not $gitCmd) {
    Write-Fail "Git not found"
    Write-Info "FIX: Download from https://git-scm.com/download/win"
    Write-Info "     OR open Visual Studio Installer → Modify → Individual Components → tick 'Git for Windows'"
    RecordFail
} else {
    $gitVersion = (git --version 2>$null).Replace("git version ", "")
    Write-Pass "Git found" "v$gitVersion"
    RecordPass

    # Check git user config
    $gitName = git config --global user.name 2>$null
    $gitEmail = git config --global user.email 2>$null

    if ($gitName -and $gitEmail) {
        Write-Pass "Git user configured" "$gitName <$gitEmail>"
        RecordPass
    } else {
        Write-Warn "Git user not fully configured"
        Write-Info "FIX: Run these in Command Prompt:"
        Write-Info "     git config --global user.name `"Your Name`""
        Write-Info "     git config --global user.email `"your@email.com`""
        RecordWarn
    }
}

# ============================================================
# CHECK 6 — SunSeeker Project Files
# ============================================================
Write-Header "6 / 8 — SunSeeker Project Structure"

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$slnPath = Join-Path $scriptDir "SunSeekerHolidays.sln"
$apiPath = Join-Path $scriptDir "src\SunSeeker.Api\SunSeeker.Api.csproj"
$domainPath = Join-Path $scriptDir "src\SunSeeker.Domain\SunSeeker.Domain.csproj"
$testPath = Join-Path $scriptDir "tests\SunSeeker.Tests\SunSeeker.Tests.csproj"
$frontendPath = Join-Path $scriptDir "src\SunSeeker.Api\wwwroot\index.html"

$allPresent = $true

foreach ($item in @(
    @{Path=$slnPath; Name="Solution file (SunSeekerHolidays.sln)"},
    @{Path=$apiPath; Name="API project"},
    @{Path=$domainPath; Name="Domain project"},
    @{Path=$testPath; Name="Tests project"},
    @{Path=$frontendPath; Name="HTML frontend"}
)) {
    if (Test-Path $item.Path) {
        Write-Pass $item.Name
    } else {
        Write-Fail "$($item.Name) — NOT FOUND at expected path"
        Write-Info "Expected: $($item.Path)"
        $allPresent = $false
    }
}

if ($allPresent) {
    RecordPass
    Write-Info "All project files present and accounted for."
} else {
    RecordFail
    Write-Info "FIX: Make sure the full SunSeekerHolidays folder is in the same location as this script."
}

# ============================================================
# CHECK 7 — Try Building the Solution
# ============================================================
Write-Header "7 / 8 — Build the SunSeeker Solution"

if ($dotnetCmd -and $allPresent) {
    Write-Host "  Building solution (this may take a moment on first run)..." -ForegroundColor DarkGray

    $buildResult = dotnet build $slnPath --nologo --verbosity quiet 2>&1
    $buildExit = $LASTEXITCODE

    if ($buildExit -eq 0) {
        Write-Pass "Solution builds successfully"
        Write-Info "All 4 projects compiled without errors."
        RecordPass
    } else {
        Write-Fail "Build failed"
        Write-Info "Build output:"
        $buildResult | Where-Object { $_ -match "error" } | Select-Object -First 5 | ForEach-Object {
            Write-Info "  $_"
        }
        Write-Info "FIX: Check that NuGet packages can be restored (internet connection required)."
        Write-Info "     Try: dotnet restore $slnPath"
        RecordFail
    }
} else {
    Write-Warn "Skipping build check — dotnet not found or project files missing"
    RecordWarn
}

# ============================================================
# CHECK 8 — Run Tests
# ============================================================
Write-Header "8 / 8 — Run the Unit Tests"

if ($dotnetCmd -and $allPresent) {
    Write-Host "  Running tests (unit tests only — no database required)..." -ForegroundColor DarkGray

    $testResult = dotnet test $slnPath --nologo --verbosity quiet 2>&1
    $testExit = $LASTEXITCODE

    if ($testExit -eq 0) {
        # Extract the summary line
        $summary = $testResult | Where-Object { $_ -match "Passed!" -or $_ -match "passed" } | Select-Object -Last 1
        Write-Pass "All tests pass" $summary.Trim()
        Write-Info "Your machine can write, compile, and run C# code successfully!"
        RecordPass
    } else {
        Write-Fail "One or more tests failed"
        $failures = $testResult | Where-Object { $_ -match "Failed" -or $_ -match "Error" } | Select-Object -First 5
        $failures | ForEach-Object { Write-Info "  $_" }
        RecordFail
    }
} else {
    Write-Warn "Skipping test run — prerequisites not met"
    RecordWarn
}

# ============================================================
# SUMMARY
# ============================================================
Write-Host ""
Write-Host ("=" * 60) -ForegroundColor Cyan
Write-Host "  VERIFICATION SUMMARY" -ForegroundColor Cyan
Write-Host ("=" * 60) -ForegroundColor Cyan
Write-Host ""

$total = $passCount + $failCount + $warnCount

Write-Host ("  PASSED:   {0,3}" -f $passCount) -ForegroundColor Green
Write-Host ("  WARNINGS: {0,3}" -f $warnCount) -ForegroundColor Yellow
Write-Host ("  FAILED:   {0,3}" -f $failCount) -ForegroundColor Red
Write-Host ""

if ($failCount -eq 0 -and $warnCount -eq 0) {
    Write-Host "  ✓ READY TO GO!" -ForegroundColor Green
    Write-Host "  Your machine is perfectly set up for the bootcamp." -ForegroundColor Green
    Write-Host "  Open the bootcamp curriculum (csharp-bootcamp.html)" -ForegroundColor DarkGray
    Write-Host "  and start with Module 1!" -ForegroundColor DarkGray
} elseif ($failCount -eq 0) {
    Write-Host "  ◆ MOSTLY READY" -ForegroundColor Yellow
    Write-Host "  No critical failures, but review the warnings above." -ForegroundColor Yellow
    Write-Host "  You can start the bootcamp, but fix warnings when you can." -ForegroundColor DarkGray
} elseif ($failCount -le 2) {
    Write-Host "  ✗ ALMOST THERE" -ForegroundColor Red
    Write-Host "  Fix the failed items above, then re-run this script." -ForegroundColor Red
    Write-Host "  Refer to setup-windows.html for step-by-step instructions." -ForegroundColor DarkGray
} else {
    Write-Host "  ✗ SETUP INCOMPLETE" -ForegroundColor Red
    Write-Host "  Several items need attention before you can start coding." -ForegroundColor Red
    Write-Host "  Open setup-windows.html and follow the guide from the beginning." -ForegroundColor DarkGray
}

Write-Host ""
Write-Host "  Re-run this script any time to check your setup: .\Verify-Setup.ps1" -ForegroundColor DarkGray
Write-Host ""

# Keep window open if run by double-clicking
if ($Host.Name -eq "ConsoleHost") {
    Write-Host "  Press any key to close..." -ForegroundColor DarkGray
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
}
