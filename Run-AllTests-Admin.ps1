<#
.SYNOPSIS
    Admin-only test runner for AvalonDock v5 (Unit/STA + Interactive FlaUI UIA3 Desktop Suites).

.DESCRIPTION
    Executes the full AvalonDock v5 automated test suite (713 tests total across 3 phases) in an
    elevated Administrator Windows PowerShell session:
      1. Unit, Serializer, MVVM, DI & Hosted STA Suite (Category!=FlaUI, 621 tests)
      2. Interactive FlaUI Desktop Suite - ToggleDock / AvalonDockCodeApp.exe (24 tests)
      3. Interactive FlaUI Desktop Suite - Classic DockingManager / TestApp.exe (68 tests)

    Why Administrator privileges are required:
      Windows User Interface Privilege Isolation (UIPI) blocks user32!SendInput with
      "Win32Exception: Access is denied" if a lower-integrity process attempts to inject synthetic
      mouse/keyboard events while an elevated window holds focus or from inside a restricted shell.
      Running elevated at High Integrity mirrors GitHub Actions (windows-latest) 1-for-1.

    Additionally, this script explicitly pins AVALONDOCK_TOGGLE_TESTAPP_PATH and
    AVALONDOCK_TESTAPP_PATH to bin\<Configuration>\net48\*.exe so stale bin\Debug builds never
    hijack Release test runs.

.PARAMETER Configuration
    Build configuration to compile and test ('Release' or 'Debug'). Default: 'Release'.

.PARAMETER NoBuild
    Skip 'dotnet restore' and 'dotnet build' when binaries are already up to date.

.PARAMETER UnitOnly
    Run only the non-FlaUI Unit / Serializer / MVVM / DI / Hosted STA suite (Category!=FlaUI).

.PARAMETER FlaUIOnly
    Run only the interactive desktop FlaUI UIA3 suites (ToggleDock + Classic DockingManager).

.PARAMETER ToggleDockOnly
    Run only the ToggleDockingManager FlaUI suite against AvalonDockCodeApp.exe (24 tests).

.PARAMETER ClassicFlaUIOnly
    Run only the classic DockingManager FlaUI suite against TestApp.exe (68 tests).

.PARAMETER Filter
    Run a single custom VSTest --filter expression (for example,
    -Filter "FullyQualifiedName~FloatingWindowTests").

.PARAMETER RetryFailed
    Automatically re-run any failed test once in isolation (-m:1) to distinguish transient desktop
    focus noise from reproducible defects.

.PARAMETER ReportOnly
    Parse and print the consolidated summary dashboard from existing TestResults\admin-*.trx files
    without building or executing tests (does not require Administrator privileges).

.PARAMETER AutoElevate
    If the current PowerShell session is not elevated, automatically prompt UAC (-Verb RunAs)
    to re-launch this script in a persistent Administrator Windows PowerShell window (-NoExit).

.PARAMETER SkipCountdown
    Skip the 3-second hands-off mouse/keyboard countdown before interactive FlaUI phases.

.PARAMETER NoBeep
    Suppress the short console completion chime when interactive FlaUI phases finish.

.EXAMPLE
    .\Run-AllTests-Admin.ps1
    Builds Release (--warnaserror) and runs all 713 tests (Unit/STA + ToggleDock FlaUI + Classic FlaUI).

.EXAMPLE
    .\Run-AllTests-Admin.ps1 -NoBuild -FlaUIOnly -RetryFailed
    Runs the 92 interactive FlaUI desktop tests against existing Release binaries and retries any flake.

.EXAMPLE
    .\Run-AllTests-Admin.ps1 -ReportOnly
    Instantly prints the summary dashboard from the most recent TestResults\admin-*.trx reports.

.EXAMPLE
    .\Run-AllTests-Admin.ps1 -NoBuild -Filter "FullyQualifiedName~FloatingWindow_HasReasonableSize_Issue174"
    Re-runs a single test or fixture with Release executable paths pinned.
#>
[CmdletBinding()]
param(
    [ValidateSet('Release', 'Debug')]
    [string]$Configuration = 'Release',

    [switch]$NoBuild,
    [switch]$UnitOnly,
    [switch]$FlaUIOnly,
    [switch]$ToggleDockOnly,
    [switch]$ClassicFlaUIOnly,
    [string]$Filter = '',
    [switch]$RetryFailed,
    [switch]$ReportOnly,
    [switch]$AutoElevate,
    [switch]$SkipCountdown,
    [switch]$NoBeep
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Test-IsAdministrator {
    $identity = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object Security.Principal.WindowsPrincipal($identity)
    return $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

function Write-Banner {
    param(
        [Parameter(Mandatory = $true)][string]$Title,
        [ConsoleColor]$Color = [ConsoleColor]::Cyan
    )
    $line = '=' * 78
    Write-Host ''
    Write-Host $line -ForegroundColor $Color
    Write-Host "  $Title" -ForegroundColor $Color
    Write-Host $line -ForegroundColor $Color
}

function Read-TrxSummary {
    param([Parameter(Mandatory = $true)][psobject]$PhaseResult)

    $total       = 0
    $passed      = 0
    $failed      = 0
    $skipped     = 0
    $trxDuration = $PhaseResult.WallSeconds
    $failedItems = New-Object 'System.Collections.Generic.List[psobject]'

    if (Test-Path -LiteralPath $PhaseResult.TrxPath) {
        [xml]$doc = Get-Content -LiteralPath $PhaseResult.TrxPath
        $ns = New-Object System.Xml.XmlNamespaceManager($doc.NameTable)
        $ns.AddNamespace('t', 'http://microsoft.com/schemas/VisualStudio/TeamTest/2010')

        $counters = $doc.SelectSingleNode('//t:ResultSummary/t:Counters', $ns)
        if ($null -ne $counters) {
            $total    = [int]$counters.total
            $passed   = [int]$counters.passed
            $failed   = [int]$counters.failed
            $executed = [int]$counters.executed
            $inconc   = [int]$counters.inconclusive
            $skipped  = ($total - $executed) + $inconc
        }

        if ($trxDuration -le 0) {
            $times = $doc.SelectSingleNode('//t:Times', $ns)
            if ($null -ne $times -and $times.HasAttribute('start') -and $times.HasAttribute('finish')) {
                try {
                    $startDt  = [DateTimeOffset]::Parse($times.GetAttribute('start'))
                    $finishDt = [DateTimeOffset]::Parse($times.GetAttribute('finish'))
                    $trxDuration = [Math]::Round(($finishDt - $startDt).TotalSeconds, 1)
                }
                catch {
                }
            }
        }

        $nonPassedNodes = $doc.SelectNodes("//t:UnitTestResult[@outcome='Failed']", $ns)
        if ($null -ne $nonPassedNodes) {
            foreach ($node in $nonPassedNodes) {
                $msgNode   = $node.SelectSingleNode('t:Output/t:ErrorInfo/t:Message', $ns)
                $stackNode = $node.SelectSingleNode('t:Output/t:ErrorInfo/t:StackTrace', $ns)
                $msgText   = if ($null -ne $msgNode) { ($msgNode.InnerText -replace '\r?\n', ' ').Trim() } else { '(no message)' }
                $stackLine = ''
                if ($null -ne $stackNode -and -not [string]::IsNullOrWhiteSpace($stackNode.InnerText)) {
                    $lines = $stackNode.InnerText -split '\r?\n'
                    $match = $lines | Where-Object { $_ -match 'AvalonDockTest' } | Select-Object -First 1
                    if ($null -ne $match) {
                        $stackLine = $match.Trim()
                    }
                }

                [void]$failedItems.Add([PSCustomObject]@{
                    Phase     = $PhaseResult.PhaseName
                    TestName  = $node.testName
                    Duration  = $node.duration
                    Message   = $msgText
                    StackLine = $stackLine
                })
            }
        }
    }

    $isOk = ($PhaseResult.ExitCode -eq 0 -and $failed -eq 0 -and $total -gt 0)

    return [PSCustomObject]@{
        PhaseName   = $PhaseResult.PhaseName
        Total       = $total
        Passed      = $passed
        Failed      = $failed
        Skipped     = $skipped
        WallSeconds = $trxDuration
        ExitCode    = $PhaseResult.ExitCode
        PassedAll   = $isOk
        Failures    = $failedItems.ToArray()
    }
}

function Write-ConsolidatedDashboard {
    param(
        [Parameter(Mandatory = $true)][psobject[]]$Summaries,
        [Parameter(Mandatory = $true)][double]$ElapsedSeconds,
        [psobject[]]$RetryOutcomes = @(),
        [switch]$ReleaseInputBanner,
        [switch]$PlayChime
    )

    $grandTotal   = [int]($Summaries | Measure-Object -Property Total   -Sum).Sum
    $grandPassed  = [int]($Summaries | Measure-Object -Property Passed  -Sum).Sum
    $grandFailed  = [int]($Summaries | Measure-Object -Property Failed  -Sum).Sum
    $grandSkipped = [int]($Summaries | Measure-Object -Property Skipped -Sum).Sum
    $allFailures  = @($Summaries | ForEach-Object { $_.Failures } | Where-Object { $null -ne $_ })
    $allGreen     = @($Summaries | Where-Object { -not $_.PassedAll }).Count -eq 0

    $recoveredOnRetry = 0
    if ($RetryOutcomes.Count -gt 0) {
        $recoveredOnRetry = @($RetryOutcomes | Where-Object { $_.PassedOnRetry }).Count
        if ($recoveredOnRetry -eq $allFailures.Count -and $allFailures.Count -gt 0) {
            $allGreen = $true
        }
    }

    if ($ReleaseInputBanner) {
        Write-Banner -Title 'MOUSE & KEYBOARD RELEASED - IT IS NOW SAFE TO USE YOUR DESKTOP!' -Color Green
        if ($PlayChime) {
            try {
                if ($allGreen) {
                    [Console]::Beep(880, 140)
                    [Console]::Beep(1175, 200)
                }
                else {
                    [Console]::Beep(440, 220)
                    [Console]::Beep(330, 280)
                }
            }
            catch {
            }
        }
    }

    $bannerColor = if ($allGreen) { [ConsoleColor]::Green } else { [ConsoleColor]::Red }
    $statusWord  = if ($allGreen -and $recoveredOnRetry -gt 0) {
        "ALL PASSED AFTER ISOLATED RETRY ($recoveredOnRetry flake recovered)"
    }
    elseif ($allGreen) {
        'ALL PASSED'
    }
    else {
        'FAILURES DETECTED'
    }

    Write-Banner -Title "FINAL TEST SUMMARY - $statusWord ($([Math]::Round($ElapsedSeconds, 1))s)" -Color $bannerColor

    foreach ($s in $Summaries) {
        $rowColor = if ($s.PassedAll) { [ConsoleColor]::Green } else { [ConsoleColor]::Red }
        $badge    = if ($s.PassedAll) { '[PASS]' } else { '[FAIL]' }
        Write-Host ("  {0} {1}" -f $badge, $s.PhaseName) -ForegroundColor $rowColor
        Write-Host ("         Total: {0,4} | Passed: {1,4} | Failed: {2,3} | Skipped: {3,3} | Time: {4}s" -f `
            $s.Total, $s.Passed, $s.Failed, $s.Skipped, $s.WallSeconds) -ForegroundColor Gray
    }

    Write-Host ''
    Write-Host ('  ' + ('-' * 74)) -ForegroundColor DarkGray
    Write-Host ("  GRAND TOTAL: {0} tests | Passed: {1} | Failed: {2} | Skipped: {3} | Elapsed: {4}s" -f `
        $grandTotal, $grandPassed, $grandFailed, $grandSkipped, [Math]::Round($ElapsedSeconds, 1)) `
        -ForegroundColor $bannerColor

    if ($allFailures.Count -gt 0) {
        Write-Host ''
        Write-Host "  INITIAL FAILURES ($($allFailures.Count)):" -ForegroundColor Red
        $idx = 1
        foreach ($fail in $allFailures) {
            $shortName = ($fail.TestName -split '\(')[0]
            $retryInfo = $RetryOutcomes | Where-Object { $_.ShortName -eq $shortName } | Select-Object -First 1
            $retryTag  = ''
            $itemColor = [ConsoleColor]::Red
            if ($null -ne $retryInfo) {
                if ($retryInfo.PassedOnRetry) {
                    $retryTag  = ' -> [PASSED ON ISOLATED RETRY]'
                    $itemColor = [ConsoleColor]::Yellow
                }
                else {
                    $retryTag  = ' -> [STILL FAILED ON ISOLATED RETRY]'
                }
            }

            Write-Host ''
            Write-Host ("  [{0}] {1} ({2}){3}" -f $idx, $fail.TestName, $fail.Duration, $retryTag) -ForegroundColor $itemColor
            Write-Host ("      Message : {0}" -f $fail.Message) -ForegroundColor Yellow
            if (-not [string]::IsNullOrWhiteSpace($fail.StackLine)) {
                Write-Host ("      Source  : {0}" -f $fail.StackLine) -ForegroundColor DarkGray
            }
            Write-Host ("      Re-run  : .\Run-AllTests-Admin.ps1 -NoBuild -Filter `"FullyQualifiedName~{0}`"" -f $shortName) -ForegroundColor Cyan
            $idx++
        }
    }

    Write-Host ''
    return $allGreen
}

$RepoRoot   = $PSScriptRoot
$ResultsDir = Join-Path $RepoRoot 'TestResults'

# ---------------------------------------------------------------------------
# 0. Fast -ReportOnly Mode (reads existing TRX reports; no Admin required)
# ---------------------------------------------------------------------------
if ($ReportOnly) {
    $candidates = @(
        @{ Name = 'Phase 1: Unit, Serializer, MVVM, DI & Hosted STA (Category!=FlaUI)'; File = 'admin-unit-results.trx' },
        @{ Name = 'Phase 2: FlaUI ToggleDock Suite - AvalonDockCodeApp.exe (24 tests)'; File = 'admin-flaui-toggledock.trx' },
        @{ Name = 'Phase 3: FlaUI Classic Suite - TestApp.exe (68 tests)';              File = 'admin-flaui-classic.trx' },
        @{ Name = 'Custom Filter Run';                                                  File = 'admin-custom-filter.trx' }
    )

    $foundPhases = New-Object 'System.Collections.Generic.List[psobject]'
    foreach ($c in $candidates) {
        $p = Join-Path $ResultsDir $c.File
        if (Test-Path -LiteralPath $p) {
            [xml]$peek = Get-Content -LiteralPath $p
            $nsPeek = New-Object System.Xml.XmlNamespaceManager($peek.NameTable)
            $nsPeek.AddNamespace('t', 'http://microsoft.com/schemas/VisualStudio/TeamTest/2010')
            $cnt = $peek.SelectSingleNode('//t:ResultSummary/t:Counters', $nsPeek)
            $ec  = if ($null -ne $cnt -and [int]$cnt.failed -eq 0) { 0 } else { 1 }
            [void]$foundPhases.Add([PSCustomObject]@{
                PhaseName   = $c.Name
                Filter      = '(cached TRX)'
                TrxPath     = $p
                ExitCode    = $ec
                WallSeconds = 0
            })
        }
    }

    if ($foundPhases.Count -eq 0) {
        Write-Host "[WARN] No TestResults\admin-*.trx files found in $ResultsDir." -ForegroundColor Yellow
        exit 1
    }

    $summaries = @($foundPhases | ForEach-Object { Read-TrxSummary -PhaseResult $_ })
    $totalSecs = [double]($summaries | Measure-Object -Property WallSeconds -Sum).Sum
    $ok = Write-ConsolidatedDashboard -Summaries $summaries -ElapsedSeconds $totalSecs
    if ($ok) { exit 0 } else { exit 1 }
}

# ---------------------------------------------------------------------------
# 1. Strict Administrator Gate (with optional -AutoElevate UAC relaunch)
# ---------------------------------------------------------------------------
if (-not (Test-IsAdministrator)) {
    if ($AutoElevate) {
        $argList = @(
            '-NoExit',
            '-NoProfile',
            '-ExecutionPolicy', 'Bypass',
            '-File', "`"$PSCommandPath`"",
            '-Configuration', $Configuration
        )
        if ($NoBuild)          { $argList += '-NoBuild' }
        if ($UnitOnly)         { $argList += '-UnitOnly' }
        if ($FlaUIOnly)        { $argList += '-FlaUIOnly' }
        if ($ToggleDockOnly)   { $argList += '-ToggleDockOnly' }
        if ($ClassicFlaUIOnly) { $argList += '-ClassicFlaUIOnly' }
        if ($RetryFailed)      { $argList += '-RetryFailed' }
        if ($SkipCountdown)    { $argList += '-SkipCountdown' }
        if ($NoBeep)           { $argList += '-NoBeep' }
        if (-not [string]::IsNullOrWhiteSpace($Filter)) {
            $escapedFilter = $Filter.Replace('"', '\"')
            $argList += @('-Filter', "`"$escapedFilter`"")
        }

        Write-Host '[INFO] Requesting Administrator elevation via Windows UAC...' -ForegroundColor Yellow
        try {
            Start-Process -FilePath 'powershell.exe' -Verb RunAs -ArgumentList $argList | Out-Null
            exit 0
        }
        catch {
            Write-Host "[BLOCKED] Windows blocked UAC elevation from this process ($($_.Exception.Message))." -ForegroundColor Red
            Write-Host '          Sandboxed AI agent terminals disable UAC breakouts (ERROR_NOT_SUPPORTED).' -ForegroundColor Yellow
            Write-Host '          Run .\Run-AllTests-Admin.ps1 directly in your external Administrator PowerShell window.' -ForegroundColor Cyan
            exit 2
        }
    }

    Write-Banner -Title 'ADMIN PRIVILEGES REQUIRED (Run-AllTests-Admin.ps1)' -Color Red
    Write-Host 'This test runner is strictly Admin-only so Windows UIPI permits FlaUI hardware' -ForegroundColor Yellow
    Write-Host 'mouse/keyboard input injection (user32!SendInput) across all desktop windows.' -ForegroundColor Yellow
    Write-Host ''
    Write-Host 'How to run:' -ForegroundColor White
    Write-Host '  Option 1: Open "Administrator: Windows PowerShell" and run:' -ForegroundColor Gray
    Write-Host '            .\Run-AllTests-Admin.ps1' -ForegroundColor Green
    Write-Host '  Option 2: Trigger UAC elevation automatically from an external shell:' -ForegroundColor Gray
    Write-Host '            .\Run-AllTests-Admin.ps1 -AutoElevate' -ForegroundColor Green
    Write-Host '  Option 3: View cached TRX summary without Admin privileges:' -ForegroundColor Gray
    Write-Host '            .\Run-AllTests-Admin.ps1 -ReportOnly' -ForegroundColor Green
    Write-Host ''
    exit 2
}

# Validate mutually exclusive scope flags
$modeCount = 0
if ($UnitOnly)         { $modeCount++ }
if ($FlaUIOnly)        { $modeCount++ }
if ($ToggleDockOnly)   { $modeCount++ }
if ($ClassicFlaUIOnly) { $modeCount++ }
if (-not [string]::IsNullOrWhiteSpace($Filter)) { $modeCount++ }
if ($modeCount -gt 1) {
    Write-Host '[ERROR] Specify at most one scope flag (-UnitOnly, -FlaUIOnly, -ToggleDockOnly, -ClassicFlaUIOnly, or -Filter).' -ForegroundColor Red
    exit 2
}

$runUnit       = $true
$runToggleDock = $true
$runClassic    = $true
$runCustom     = $false

if ($UnitOnly) {
    $runToggleDock = $false
    $runClassic    = $false
}
elseif ($FlaUIOnly) {
    $runUnit       = $false
}
elseif ($ToggleDockOnly) {
    $runUnit       = $false
    $runClassic    = $false
}
elseif ($ClassicFlaUIOnly) {
    $runUnit       = $false
    $runToggleDock = $false
}
elseif (-not [string]::IsNullOrWhiteSpace($Filter)) {
    $runUnit       = $false
    $runToggleDock = $false
    $runClassic    = $false
    $runCustom     = $true
}

$runsInteractiveFlaUI = ($runToggleDock -or $runClassic -or $runCustom)

$SlnPath    = Join-Path $RepoRoot 'source\AvalonDock.sln'
$TestProj   = Join-Path $RepoRoot 'source\AutomationTest\AvalonDockTest\AvalonDockTest.csproj'
$CodeAppExe = Join-Path $RepoRoot "source\AvalonDockCodeApp\bin\$Configuration\net48\AvalonDockCodeApp.exe"
$TestAppExe = Join-Path $RepoRoot "source\TestApp\bin\$Configuration\net48\TestApp.exe"
$TestDll    = Join-Path $RepoRoot "source\AutomationTest\AvalonDockTest\bin\$Configuration\net48\AvalonDockTest.dll"

$prevTestAppEnv       = $env:AVALONDOCK_TESTAPP_PATH
$prevToggleTestAppEnv = $env:AVALONDOCK_TOGGLE_TESTAPP_PATH

function Stop-OrphanTargetProcesses {
    $orphans = @(Get-Process -Name 'TestApp', 'AvalonDockCodeApp' -ErrorAction SilentlyContinue)
    if ($orphans.Count -gt 0) {
        foreach ($proc in $orphans) {
            Write-Host "[CLEANUP] Stopping lingering process $($proc.ProcessName) (PID $($proc.Id))..." -ForegroundColor DarkYellow
            Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue
        }
        Start-Sleep -Milliseconds 300
    }
}

function Invoke-TestPhase {
    param(
        [Parameter(Mandatory = $true)][string]$PhaseName,
        [Parameter(Mandatory = $true)][string]$FilterExpr,
        [Parameter(Mandatory = $true)][string]$TrxFileName,
        [switch]$Net48Explicit
    )

    Write-Banner -Title $PhaseName -Color Cyan
    Write-Host "  Filter : $FilterExpr" -ForegroundColor Gray
    Write-Host "  TRX    : TestResults\$TrxFileName" -ForegroundColor Gray
    Write-Host ''

    $trxFullPath = Join-Path $ResultsDir $TrxFileName
    if (Test-Path -LiteralPath $trxFullPath) {
        Remove-Item -LiteralPath $trxFullPath -Force
    }

    $dotnetArgs = @(
        'test', $TestProj,
        '--configuration', $Configuration,
        '--no-build',
        '--filter', $FilterExpr,
        '--logger', "trx;LogFileName=$TrxFileName",
        '--results-directory', $ResultsDir,
        '-m:1'
    )
    if ($Net48Explicit) {
        $dotnetArgs += @('--framework', 'net48')
    }

    $sw = [Diagnostics.Stopwatch]::StartNew()
    # Pipe to Out-Host so live test output streams directly to the console
    # instead of polluting PowerShell's function return pipeline.
    & dotnet @dotnetArgs | Out-Host
    $exitCode = $LASTEXITCODE
    $sw.Stop()

    return [PSCustomObject]@{
        PhaseName   = $PhaseName
        Filter      = $FilterExpr
        TrxPath     = $trxFullPath
        ExitCode    = $exitCode
        WallSeconds = [Math]::Round($sw.Elapsed.TotalSeconds, 1)
    }
}

Push-Location -LiteralPath $RepoRoot
$overallStopwatch = [Diagnostics.Stopwatch]::StartNew()
$phaseResults = New-Object 'System.Collections.Generic.List[psobject]'

try {
    Write-Banner -Title "AvalonDock v5 Admin Test Runner ($Configuration)" -Color Green
    Write-Host "  Repository Root : $RepoRoot" -ForegroundColor Gray
    Write-Host "  Integrity Level : Administrator (High Integrity)" -ForegroundColor Green

    Stop-OrphanTargetProcesses
    $superApp = @(Get-Process -Name 'ThemeSuperTestApp' -ErrorAction SilentlyContinue)
    if (-not $NoBuild -and $superApp.Count -gt 0) {
        Write-Host '[ERROR] ThemeSuperTestApp.exe is currently running and locks AvalonDock DLLs.' -ForegroundColor Red
        Write-Host '        Close ThemeSuperTestApp before building, or re-run with -NoBuild.' -ForegroundColor Yellow
        exit 1
    }

    if (-not (Test-Path -LiteralPath $ResultsDir)) {
        New-Item -ItemType Directory -Path $ResultsDir -Force | Out-Null
    }

    # -----------------------------------------------------------------------
    # 2. Restore & Build (unless -NoBuild)
    # -----------------------------------------------------------------------
    if (-not $NoBuild) {
        Write-Banner -Title "Restore & Build ($Configuration --warnaserror)" -Color Cyan
        & dotnet restore $SlnPath | Out-Host
        if ($LASTEXITCODE -ne 0) {
            Write-Host "[ERROR] dotnet restore failed with exit code $LASTEXITCODE." -ForegroundColor Red
            exit $LASTEXITCODE
        }

        & dotnet build $SlnPath --configuration $Configuration --no-restore --warnaserror | Out-Host
        if ($LASTEXITCODE -ne 0) {
            Write-Host "[ERROR] dotnet build failed with exit code $LASTEXITCODE." -ForegroundColor Red
            exit $LASTEXITCODE
        }
    }
    else {
        Write-Host '  Build Step      : Skipped (-NoBuild)' -ForegroundColor Yellow
    }

    # Verify required artifacts exist on disk
    if (-not (Test-Path -LiteralPath $TestDll)) {
        Write-Host "[ERROR] Test assembly not found: $TestDll" -ForegroundColor Red
        Write-Host '        Run without -NoBuild first to compile the solution.' -ForegroundColor Yellow
        exit 1
    }

    if ($runsInteractiveFlaUI) {
        if (($runToggleDock -or $runCustom) -and -not (Test-Path -LiteralPath $CodeAppExe)) {
            Write-Host "[ERROR] AvalonDockCodeApp binary not found: $CodeAppExe" -ForegroundColor Red
            exit 1
        }
        if (($runClassic -or $runCustom) -and -not (Test-Path -LiteralPath $TestAppExe)) {
            Write-Host "[ERROR] TestApp binary not found: $TestAppExe" -ForegroundColor Red
            exit 1
        }

        # Pin exact configuration binaries so FlaUITestBase never falls back to stale bin\Debug builds
        $env:AVALONDOCK_TOGGLE_TESTAPP_PATH = (Resolve-Path -LiteralPath $CodeAppExe).Path
        $env:AVALONDOCK_TESTAPP_PATH        = (Resolve-Path -LiteralPath $TestAppExe).Path
        Write-Host "  ToggleDock Exe  : $env:AVALONDOCK_TOGGLE_TESTAPP_PATH" -ForegroundColor Gray
        Write-Host "  Classic Exe     : $env:AVALONDOCK_TESTAPP_PATH" -ForegroundColor Gray
    }

    # -----------------------------------------------------------------------
    # 3. Phase 1: Unit, Serializer, MVVM, DI & Hosted STA Tests (621 tests)
    # -----------------------------------------------------------------------
    if ($runUnit) {
        $res = Invoke-TestPhase `
            -PhaseName 'Phase 1: Unit, Serializer, MVVM, DI & Hosted STA (Category!=FlaUI)' `
            -FilterExpr 'Category!=FlaUI' `
            -TrxFileName 'admin-unit-results.trx' `
            -Net48Explicit
        [void]$phaseResults.Add(($res | Where-Object { $_ -is [pscustomobject] } | Select-Object -Last 1))
    }

    # -----------------------------------------------------------------------
    # 4. Interactive Desktop Countdown before FlaUI UIA3 Windows Launch
    # -----------------------------------------------------------------------
    if ($runsInteractiveFlaUI -and -not $SkipCountdown) {
        Write-Banner -Title 'INTERACTIVE DESKTOP FLAUI PASS STARTING - HANDS OFF MOUSE & KEYBOARD!' -Color Yellow
        Write-Host '  Live WPF windows will open, move the cursor, click menus, and send shortcuts.' -ForegroundColor Yellow
        Write-Host '  Do not move the mouse or touch the keyboard until the final summary banner.' -ForegroundColor Yellow
        for ($sec = 3; $sec -ge 1; $sec--) {
            Write-Host "  Starting in $sec..." -ForegroundColor Yellow
            Start-Sleep -Seconds 1
        }
    }

    # -----------------------------------------------------------------------
    # 5. Phase 2 & 3 (or Custom Filter): FlaUI Desktop UIA3 Suites
    # -----------------------------------------------------------------------
    if ($runToggleDock) {
        $res = Invoke-TestPhase `
            -PhaseName 'Phase 2: FlaUI ToggleDock Suite - AvalonDockCodeApp.exe (24 tests)' `
            -FilterExpr 'Category=FlaUI&Category=ToggleDock' `
            -TrxFileName 'admin-flaui-toggledock.trx' `
            -Net48Explicit
        [void]$phaseResults.Add(($res | Where-Object { $_ -is [pscustomobject] } | Select-Object -Last 1))
        Stop-OrphanTargetProcesses
    }

    if ($runClassic) {
        $res = Invoke-TestPhase `
            -PhaseName 'Phase 3: FlaUI Classic Suite - TestApp.exe (68 tests)' `
            -FilterExpr 'Category=FlaUI&Category!=ToggleDock' `
            -TrxFileName 'admin-flaui-classic.trx' `
            -Net48Explicit
        [void]$phaseResults.Add(($res | Where-Object { $_ -is [pscustomobject] } | Select-Object -Last 1))
        Stop-OrphanTargetProcesses
    }

    if ($runCustom) {
        $res = Invoke-TestPhase `
            -PhaseName "Custom Filter Run ($Filter)" `
            -FilterExpr $Filter `
            -TrxFileName 'admin-custom-filter.trx' `
            -Net48Explicit
        [void]$phaseResults.Add(($res | Where-Object { $_ -is [pscustomobject] } | Select-Object -Last 1))
        Stop-OrphanTargetProcesses
    }

    $summaries = @($phaseResults | ForEach-Object { Read-TrxSummary -PhaseResult $_ })

    # -----------------------------------------------------------------------
    # 6. Optional -RetryFailed Isolated Flake Triage Pass
    # -----------------------------------------------------------------------
    $retryOutcomes = New-Object 'System.Collections.Generic.List[psobject]'
    $initialFails  = @($summaries | ForEach-Object { $_.Failures } | Where-Object { $null -ne $_ })
    if ($RetryFailed -and $initialFails.Count -gt 0) {
        Write-Banner -Title "ISOLATED RETRY PASS (-RetryFailed) FOR $($initialFails.Count) FAILED TEST(S)" -Color Yellow
        $rIdx = 1
        foreach ($f in $initialFails) {
            $shortName = ($f.TestName -split '\(')[0]
            $rRes = Invoke-TestPhase `
                -PhaseName "Retry [$rIdx/$($initialFails.Count)]: $shortName" `
                -FilterExpr "FullyQualifiedName~$shortName" `
                -TrxFileName "admin-retry-$rIdx.trx" `
                -Net48Explicit
            $rObj = ($rRes | Where-Object { $_ -is [pscustomobject] } | Select-Object -Last 1)
            $rSum = Read-TrxSummary -PhaseResult $rObj
            Stop-OrphanTargetProcesses

            [void]$retryOutcomes.Add([PSCustomObject]@{
                ShortName     = $shortName
                PassedOnRetry = $rSum.PassedAll
            })
            $rIdx++
        }
    }

    $overallStopwatch.Stop()

    # -----------------------------------------------------------------------
    # 7. Print Consolidated Dashboard
    # -----------------------------------------------------------------------
    $allGreen = Write-ConsolidatedDashboard `
        -Summaries $summaries `
        -ElapsedSeconds $overallStopwatch.Elapsed.TotalSeconds `
        -RetryOutcomes $retryOutcomes.ToArray() `
        -ReleaseInputBanner:$runsInteractiveFlaUI `
        -PlayChime:(-not $NoBeep)

    if ($allGreen) { exit 0 } else { exit 1 }
}
finally {
    Stop-OrphanTargetProcesses
    $env:AVALONDOCK_TESTAPP_PATH        = $prevTestAppEnv
    $env:AVALONDOCK_TOGGLE_TESTAPP_PATH = $prevToggleTestAppEnv
    Pop-Location
}
