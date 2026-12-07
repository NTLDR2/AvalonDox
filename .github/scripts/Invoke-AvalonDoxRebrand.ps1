<#
.SYNOPSIS
	Deterministic 4-case token transformation and residual-audit engine for rebranding
	NTLDR2/AvalonDock -> NTLDR2/AvalonDox.

.DESCRIPTION
	Applies a 3-step deterministic pipeline across stage-scoped repository text files:
	  1. Pre-masks approved external upstream URLs, historical package names, and Ms-PL headers
	     (MASK_01 .. MASK_13 in RebrandingIPs/00_MASTER-INDEX-AND-DETERMINISTIC-RULES.md).
	  2. Applies exact case-sensitive replacements:
	       - <PackageId>Dirkster.AvalonDock  -> <PackageId>AvalonDox
	       - <Product>Dirkster.AvalonDock    -> <Product>AvalonDox
	       - AvalonDock                      -> AvalonDox
	       - avalonDock                      -> avalonDox
	       - avalondock                      -> avalondox
	       - AVALONDOCK                      -> AVALONDOX
	  3. Restores all protected masks (upgrading Ms-PL source headers to
	     "AvalonDox (fork of Dirkster99/AvalonDock)" while retaining Xceed's copyright verbatim)
	     and writes UTF-8 without BOM + Windows CRLF (\r\n), preserving exact EOF newline presence
	     so StyleCop SA1518 remains green.

	In -Stage AuditResiduals mode, scans all non-binary files and filenames across the repository
	and verifies that 0 unapproved occurrences of [Aa]valon[Dd]ock remain.

.PARAMETER Stage
	Target stage: 'Components', 'SamplesAndTests', 'DocsAndWorkspace', 'All', or 'AuditResiduals'.

.PARAMETER WhatIf
	Preview file modifications and replacement counts without writing changes to disk.
#>
[CmdletBinding()]
param(
	[Parameter(Mandatory = $true)]
	[ValidateSet('Components', 'SamplesAndTests', 'DocsAndWorkspace', 'All', 'AuditResiduals')]
	[string]$Stage,

	[switch]$WhatIf
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'

$RepoRoot = (Resolve-Path -LiteralPath (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))).Path
$Utf8NoBom = New-Object System.Text.UTF8Encoding($false)

$IgnoredDirs = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::OrdinalIgnoreCase)
foreach ($d in @('.git', '.vs', 'bin', 'obj', 'TestResults', 'nupkg', 'artifacts', '_site', 'packages', 'AgentBridge', 'RebrandingIPs')) {
	[void]$IgnoredDirs.Add($d)
}

$BinaryExts = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::OrdinalIgnoreCase)
foreach ($ext in @('.png', '.jpg', '.jpeg', '.gif', '.ico', '.bmp', '.cur', '.design', '.snk', '.pfx', '.nupkg', '.snupkg', '.gz', '.zip', '.dll', '.exe', '.pdb')) {
	[void]$BinaryExts.Add($ext)
}

function Get-RepoRelativePath {
	param([string]$FullPath)
	return $FullPath.Substring($RepoRoot.Length).TrimStart('\', '/').Replace('\', '/')
}

function Get-AllCandidateFiles {
	$results = New-Object 'System.Collections.Generic.List[string]'
	$stack = New-Object 'System.Collections.Generic.Stack[string]'
	$stack.Push($RepoRoot)

	while ($stack.Count -gt 0) {
		$dir = $stack.Pop()
		foreach ($sub in [System.IO.Directory]::EnumerateDirectories($dir)) {
			$name = [System.IO.Path]::GetFileName($sub)
			if (-not $IgnoredDirs.Contains($name)) {
				$stack.Push($sub)
			}
		}
		foreach ($file in [System.IO.Directory]::EnumerateFiles($dir)) {
			$ext = [System.IO.Path]::GetExtension($file)
			if (-not $BinaryExts.Contains($ext)) {
				[void]$results.Add($file)
			}
		}
	}
	return @($results | Sort-Object)
}

function Test-FileInStage {
	param([string]$RelPath, [string]$TargetStage)

	# Never auto-rewrite LICENSE, ATTRIBUTION.md, deliberate negative-identity test fixtures, or .github/scripts/*
	if ($RelPath -in @(
		'LICENSE',
		'ATTRIBUTION.md',
		'source/AutomationTest/AvalonDoxTest/AssemblyIdentityAndNgenReadinessTests.cs',
		'source/AutomationTest/AvalonDoxTest/ThemeXmlnsAndPackResourceTests.cs',
		'.github/scripts/Test-Docs.ps1',
		'.github/scripts/Invoke-AvalonDoxRebrand.ps1',
		'.github/scripts/Test-NgenReadiness.ps1'
	)) {
		return $false
	}

	$isMarkdown = $RelPath.EndsWith('.md', [System.StringComparison]::OrdinalIgnoreCase)

	$inComponents = (
		($RelPath.StartsWith('source/Components/', [System.StringComparison]::OrdinalIgnoreCase) -and -not $isMarkdown) -or
		$RelPath -in @(
			'source/AvalonDock.sln',
			'source/AvalonDox.sln',
			'source/AvalonDock.Components.slnf',
			'source/AvalonDox.Components.slnf',
			'source/Directory.Build.props',
			'source/Directory.Build.targets',
			'source/.editorconfig',
			'NuGet.Config'
		)
	)

	$inSamplesAndTests = (
		(-not $isMarkdown -and (
			$RelPath.StartsWith('source/AvalonDockCodeApp/', [System.StringComparison]::OrdinalIgnoreCase) -or
			$RelPath.StartsWith('source/AvalonDoxCodeApp/', [System.StringComparison]::OrdinalIgnoreCase) -or
			$RelPath.StartsWith('source/ExperimentalTestApp/', [System.StringComparison]::OrdinalIgnoreCase) -or
			$RelPath.StartsWith('source/CaliburnDockTestApp/', [System.StringComparison]::OrdinalIgnoreCase) -or
			$RelPath.StartsWith('source/FrameWorklessMVVMTestApp/', [System.StringComparison]::OrdinalIgnoreCase) -or
			$RelPath.StartsWith('source/TestApp/', [System.StringComparison]::OrdinalIgnoreCase) -or
			$RelPath.StartsWith('source/AutomationTest/', [System.StringComparison]::OrdinalIgnoreCase)
		)) -or
		$RelPath -in @(
			'Run-AllTests-Admin.ps1',
			'source/CleanAll.bat',
			'.github/dependabot.yml',
			'.github/workflows/ci.yml',
			'.github/workflows/release.yml',
			'.github/workflows/docs.yml'
		)
	)

	$inDocsAndWorkspace = (
		$RelPath.StartsWith('documentation/', [System.StringComparison]::OrdinalIgnoreCase) -or
		$RelPath.StartsWith('.agents/skills/', [System.StringComparison]::OrdinalIgnoreCase) -or
		$RelPath.StartsWith('Docs_Audit_and_Improvement/', [System.StringComparison]::OrdinalIgnoreCase) -or
		$RelPath.StartsWith('AvalonDox_Docs_Audit_and_Improvement/', [System.StringComparison]::OrdinalIgnoreCase) -or
		($RelPath.StartsWith('source/', [System.StringComparison]::OrdinalIgnoreCase) -and $isMarkdown) -or
		($RelPath -notmatch '/' -and ($isMarkdown -or $RelPath -in @('.editorconfig', '.gitattributes', '.gitignore', 'AvalonDock-V5-NEW.code-workspace', 'AvalonDox.code-workspace')))
	)

	switch ($TargetStage) {
		'Components'       { return $inComponents }
		'SamplesAndTests'  { return $inSamplesAndTests }
		'DocsAndWorkspace' { return $inDocsAndWorkspace }
		'All'              { return ($inComponents -or $inSamplesAndTests -or $inDocsAndWorkspace) }
		default            { return $false }
	}
}

function Convert-DeterministicContent {
	param([string]$Text)

	$work = $Text

	# Protect <!-- docs-lint:allow ... --> ... <!-- docs-lint:end --> regions during transformation
	# so intentional legacy v4 / upstream "Before" code snippets are never corrupted into fake AvalonDox APIs.
	$allowBlocks = New-Object 'System.Collections.Generic.List[string]'
	$work = [regex]::Replace(
		$work,
		'<!--\s*docs-lint:allow\b[^>]*-->[\s\S]*?<!--\s*docs-lint:end\s*-->',
		{
			param($m)
			$idx = $allowBlocks.Count
			[void]$allowBlocks.Add($m.Value)
			return "__AVDOX_ALLOW_BLOCK_${idx}__"
		})

	# Step 0: Transform <PackageId>Dirkster.AvalonDock* -> <PackageId>AvalonDox* and <Product>Dirkster.AvalonDock -> <Product>AvalonDox
	#         BEFORE masking prose occurrences of Dirkster.AvalonDock!
	$work = [regex]::Replace($work, '<PackageId>Dirkster\.AvalonDock', '<PackageId>AvalonDox')
	$work = [regex]::Replace($work, '<Product>Dirkster\.AvalonDock</Product>', '<Product>AvalonDox</Product>')

	# Step 1: Pre-mask protected upstream URLs, historical package IDs, read-only external paths & Ms-PL headers
	# MASK_12a/b: C# and XAML Ms-PL banners above Xceed copyright
	$work = [regex]::Replace(
		$work,
		'(\*\s+)AvalonDock(\r?\n\s*\*\r?\n\s*\*\s*Copyright \(C\) 2007-2013 Xceed Software Inc\.)',
		'${1}__AVDOX_MASK_12_BANNER__${2}')
	$work = [regex]::Replace(
		$work,
		'(<!--\s*\r?\n\s*\*+\r?\n\s*)AvalonDock(\s*\r?\n\s*\r?\n\s*Copyright \(C\) 2007-2013 Xceed Software Inc\.)',
		'${1}__AVDOX_MASK_12_BANNER__${2}')
	# Idempotency guard if already upgraded once
	$work = $work.Replace('AvalonDox (fork of Dirkster99/AvalonDock)', '__AVDOX_MASK_12_BANNER__')

	$literalMasks = @(
		@{ Token = '__AVDOX_MASK_01__'; Val = 'https://github.com/Dirkster99/AvalonDock' },
		@{ Token = '__AVDOX_MASK_02__'; Val = 'http://github.com/Dirkster99/AvalonDock' },
		@{ Token = '__AVDOX_MASK_03__'; Val = 'https://raw.githubusercontent.com/Dirkster99/Docu/master/AvalonDock/' },
		@{ Token = '__AVDOX_MASK_04__'; Val = 'http://avalondock.codeplex.com/' },
		@{ Token = '__AVDOX_MASK_05__'; Val = 'https://avalondock.codeplex.com/' },
		@{ Token = '__AVDOX_MASK_06__'; Val = 'nuget.org/packages/Dirkster.AvalonDock' },
		@{ Token = '__AVDOX_MASK_07__'; Val = '%22dirkster.avalondock%22' },
		@{ Token = '__AVDOX_MASK_08__'; Val = 'Dirkster\.AvalonDock' },
		@{ Token = '__AVDOX_MASK_09A__'; Val = 'Dirkster.AvalonDock*' },
		@{ Token = '__AVDOX_MASK_09B__'; Val = 'Dirkster.AvalonDock 4.' },
		@{ Token = '__AVDOX_MASK_09C__'; Val = 'Dirkster.AvalonDock.Serializer.Json' },
		@{ Token = '__AVDOX_MASK_09D__'; Val = 'Dirkster.AvalonDock.Mvvm.CommunityToolkit' },
		@{ Token = '__AVDOX_MASK_09E__'; Val = 'Dirkster.AvalonDock.Themes.VS2013' },
		@{ Token = '__AVDOX_MASK_09F__'; Val = 'Dirkster.AvalonDock.Themes.VS2010' },
		@{ Token = '__AVDOX_MASK_09G__'; Val = 'Dirkster.AvalonDock.Themes.VS' },
		@{ Token = '__AVDOX_MASK_09H__'; Val = 'Dirkster.AvalonDock.Themes.Arc' },
		@{ Token = '__AVDOX_MASK_09I__'; Val = 'Dirkster.AvalonDock.Themes.Aero' },
		@{ Token = '__AVDOX_MASK_09J__'; Val = 'Dirkster.AvalonDock.Themes.Expression' },
		@{ Token = '__AVDOX_MASK_09K__'; Val = 'Dirkster.AvalonDock.Themes.Metro' },
		@{ Token = '__AVDOX_MASK_09L__'; Val = 'Dirkster.AvalonDock.Themes.{VS2010' },
		@{ Token = '__AVDOX_MASK_09M__'; Val = 'dotnet add package Dirkster.AvalonDock' },
		@{ Token = '__AVDOX_MASK_09N__'; Val = 'Install-Package Dirkster.AvalonDock' },
		@{ Token = '__AVDOX_MASK_09O__'; Val = 'dirkster.avalondock*' },
		@{ Token = '__AVDOX_MASK_10__'; Val = 'Dirkster99/AvalonDock' },
		@{ Token = '__AVDOX_MASK_11A__'; Val = 'Xceed.Products.Wpf.Toolkit.AvalonDock' },
		@{ Token = '__AVDOX_MASK_11B__'; Val = 'Xceed.Wpf.AvalonDock' },
		@{ Token = '__AVDOX_MASK_11C__'; Val = 'DotNetProjects.AvalonDock' },
		@{ Token = '__AVDOX_MASK_11D__'; Val = 'MosaicUIWpf.AvalonDock' },
		@{ Token = '__AVDOX_MASK_13__'; Val = 'VendoredPackage\AvalonDockV5' },
		@{ Token = '__AVDOX_MASK_14__'; Val = 'AvalonDock Contributors' },
		@{ Token = '__AVDOX_MASK_15A__'; Val = 'AvalonDock v1' },
		@{ Token = '__AVDOX_MASK_15B__'; Val = 'AvalonDock v2' },
		@{ Token = '__AVDOX_MASK_15C__'; Val = 'AvalonDock v3' },
		@{ Token = '__AVDOX_MASK_15D__'; Val = 'AvalonDock v4' },
		@{ Token = '__AVDOX_MASK_15E__'; Val = 'AvalonDock v5' },
		@{ Token = '__AVDOX_MASK_15F__'; Val = '`AvalonDock` v4' },
		@{ Token = '__AVDOX_MASK_15G__'; Val = '`AvalonDock` v5' },
		@{ Token = '__AVDOX_MASK_16A__'; Val = 'https://github.com/NTLDR2/AvalonDock' },
		@{ Token = '__AVDOX_MASK_16B__'; Val = 'NTLDR2/AvalonDock' },
		@{ Token = '__AVDOX_MASK_17A__'; Val = ("``AvalonDock`` $([char]0x2192) ``AvalonDox``") },
		@{ Token = '__AVDOX_MASK_17B__'; Val = ("``**AvalonDock`` $([char]0x2192) ``AvalonDox**") },
		@{ Token = '__AVDOX_MASK_17B2__'; Val = ("**``AvalonDock`` $([char]0x2192) ``AvalonDox``**") },
		@{ Token = '__AVDOX_MASK_17B3__'; Val = '`AvalonDock` to `AvalonDox`' },
		@{ Token = '__AVDOX_MASK_17B4__'; Val = '**`AvalonDock` to `AvalonDox`**' },
		@{ Token = '__AVDOX_MASK_17C__'; Val = '`AvalonDock` /' },
		@{ Token = '__AVDOX_MASK_17D__'; Val = 'Legacy `AvalonDock`' },
		@{ Token = '__AVDOX_MASK_17E__'; Val = 'Before (`AvalonDock`' },
		@{ Token = '__AVDOX_MASK_17F__'; Val = 'unapproved `AvalonDock`' },
		@{ Token = '__AVDOX_MASK_18A__'; Val = 'AvalonDock.Themes.VS2013.dll' },
		@{ Token = '__AVDOX_MASK_18B__'; Val = 'AvalonDock.Themes.VS.dll' },
		@{ Token = '__AVDOX_MASK_18C__'; Val = 'AvalonDock*.dll' },
		@{ Token = '__AVDOX_MASK_18D__'; Val = 'AvalonDock.dll' },
		@{ Token = '__AVDOX_MASK_18E__'; Val = '`AvalonDock.sln`' },
		@{ Token = '__AVDOX_MASK_19A__'; Val = 'AvalonDock.Layout.Serialization' },
		@{ Token = '__AVDOX_MASK_19B__'; Val = '`using AvalonDock*`' },
		@{ Token = '__AVDOX_MASK_19C__'; Val = '`AvalonDock.*`' },
		@{ Token = '__AVDOX_MASK_19D__'; Val = '`AvalonDock*`' },
		@{ Token = '__AVDOX_MASK_19E__'; Val = '`AvalonDock`, `AvalonDock.Layout`, `AvalonDock.Controls`, `AvalonDock.Themes.*`' },
		@{ Token = '__AVDOX_MASK_20A__'; Val = '`AddAvalonDock<T>`, `AddAvalonDockSerializer<T>`, `AddAvalonDockState<T>`, `AddAvalonDockThemeManager<T>`' },
		@{ Token = '__AVDOX_MASK_20B__'; Val = '`AddAvalonDock*`' },
		@{ Token = '__AVDOX_MASK_21A__'; Val = '`/AvalonDock...;component' },
		@{ Token = '__AVDOX_MASK_21B__'; Val = '`/AvalonDock*;component/' },
		@{ Token = '__AVDOX_MASK_21C__'; Val = '`/AvalonDock.Themes.VS2010;component/' },
		@{ Token = '__AVDOX_MASK_21D__'; Val = '`AvalonDock_ThemeVS2010_*`' },
		@{ Token = '__AVDOX_MASK_21E__'; Val = '`AvalonDock_*`' },
		@{ Token = '__AVDOX_MASK_21F__'; Val = '`AvalonDockTheme*`' }
	)

	foreach ($m in $literalMasks) {
		$work = $work.Replace($m.Val, $m.Token)
	}

	# Convert remaining fork package IDs (Dirkster.AvalonDock, Dirkster.AvalonDock.Core, Themes.Type*, etc.) -> AvalonDox*
	$work = $work -creplace 'Dirkster\.AvalonDock', 'AvalonDox'

	# Step 2: Apply exact 4-case replacements
	$work = $work -creplace 'AvalonDock', 'AvalonDox'
	$work = $work -creplace 'avalonDock', 'avalonDox'
	$work = $work -creplace 'avalondock', 'avalondox'
	$work = $work -creplace 'AVALONDOCK', 'AVALONDOX'

	# Step 3: Unmask protected literals & upgraded Ms-PL banner
	for ($idx = $literalMasks.Count - 1; $idx -ge 0; $idx--) {
		$m = $literalMasks[$idx]
		$work = $work.Replace($m.Token, $m.Val)
	}
	$work = $work.Replace('__AVDOX_MASK_12_BANNER__', 'AvalonDox (fork of Dirkster99/AvalonDock)')

	for ($aIdx = $allowBlocks.Count - 1; $aIdx -ge 0; $aIdx--) {
		$work = $work.Replace("__AVDOX_ALLOW_BLOCK_${aIdx}__", $allowBlocks[$aIdx])
	}

	return $work
}

$allFiles = Get-AllCandidateFiles

if ($Stage -eq 'AuditResiduals') {
	Write-Host ''
	Write-Host '==============================================================================' -ForegroundColor Cyan
	Write-Host '  AvalonDox Repository-Wide Residual "AvalonDock" Audit' -ForegroundColor Cyan
	Write-Host '==============================================================================' -ForegroundColor Cyan

	$unapproved = New-Object 'System.Collections.Generic.List[string]'

	# 1. Check all file and directory names in the repo (excluding ignored directories and historical diff report name if desired)
	$stackNames = New-Object 'System.Collections.Generic.Stack[string]'
	$stackNames.Push($RepoRoot)
	while ($stackNames.Count -gt 0) {
		$cur = $stackNames.Pop()
		foreach ($sub in [System.IO.Directory]::EnumerateDirectories($cur)) {
			$dn = [System.IO.Path]::GetFileName($sub)
			if (-not $IgnoredDirs.Contains($dn)) {
				if ($dn -match '(?i)avalondock') {
					[void]$unapproved.Add("PATH (Directory): $(Get-RepoRelativePath $sub)")
				}
				$stackNames.Push($sub)
			}
		}
		foreach ($f in [System.IO.Directory]::EnumerateFiles($cur)) {
			$fn = [System.IO.Path]::GetFileName($f)
			if ($fn -match '(?i)avalondock') {
				[void]$unapproved.Add("PATH (File): $(Get-RepoRelativePath $f)")
			}
		}
	}

	# 2. Check file contents outside approved masks, ATTRIBUTION.md, Test-Docs.ps1, and docs-lint:allow blocks
	foreach ($file in $allFiles) {
		$rel = Get-RepoRelativePath $file
		if ($rel -in @(
			'ATTRIBUTION.md',
			'source/AutomationTest/AvalonDoxTest/AssemblyIdentityAndNgenReadinessTests.cs',
			'source/AutomationTest/AvalonDoxTest/ThemeXmlnsAndPackResourceTests.cs',
			'.github/scripts/Test-Docs.ps1',
			'.github/scripts/Invoke-AvalonDoxRebrand.ps1',
			'.github/scripts/Test-NgenReadiness.ps1'
		)) {
			continue
		}

		$raw = [System.IO.File]::ReadAllText($file)
		# Blank out docs-lint:allow blocks (deliberate migration 'Before' examples) while preserving line numbers
		$masked = [regex]::Replace(
			$raw,
			'<!--\s*docs-lint:allow\b[^>]*-->[\s\S]*?<!--\s*docs-lint:end\s*-->',
			{ param($m) [regex]::Replace($m.Value, '[^\r\n]', ' ') })

		foreach ($pat in @(
			'https://github.com/Dirkster99/AvalonDock',
			'http://github.com/Dirkster99/AvalonDock',
			'https://raw.githubusercontent.com/Dirkster99/Docu/master/AvalonDock/',
			'http://avalondock.codeplex.com/',
			'https://avalondock.codeplex.com/',
			'nuget.org/packages/Dirkster.AvalonDock',
			'%22dirkster.avalondock%22',
			'Dirkster\.AvalonDock',
			'Dirkster.AvalonDock',
			'dirkster.avalondock*',
			'Dirkster99/AvalonDock',
			'https://github.com/NTLDR2/AvalonDock',
			'NTLDR2/AvalonDock',
			'Xceed.Products.Wpf.Toolkit.AvalonDock',
			'Xceed.Wpf.AvalonDock',
			'DotNetProjects.AvalonDock',
			'MosaicUIWpf.AvalonDock',
			'VendoredPackage\AvalonDockV5',
			'AvalonDock Contributors',
			'AvalonDock v5',
			'AvalonDock v4',
			'AvalonDock v1',
			'AvalonDock v2',
			'AvalonDock v3',
			'`AvalonDock` v4',
			'`AvalonDock` v5',
			("``AvalonDock`` $([char]0x2192) ``AvalonDox``"),
			'**`AvalonDock` to `AvalonDox`**',
			'`AvalonDock` to `AvalonDox`',
			'`AvalonDock` /',
			'Legacy `AvalonDock`',
			'Before (`AvalonDock`',
			'unapproved `AvalonDock`',
			'AvalonDock.Themes.VS2013.dll',
			'AvalonDock.Themes.VS.dll',
			'AvalonDock*.dll',
			'AvalonDock.dll',
			'`AvalonDock.sln`',
			'AvalonDock.Layout.Serialization',
			'`using AvalonDock*`',
			'`AvalonDock.*`',
			'`AvalonDock*`',
			'`AvalonDock`, `AvalonDock.Layout`, `AvalonDock.Controls`, `AvalonDock.Themes.*`',
			'`AddAvalonDock<T>`, `AddAvalonDockSerializer<T>`, `AddAvalonDockState<T>`, `AddAvalonDockThemeManager<T>`',
			'`AddAvalonDock*`',
			'`/AvalonDock...;component',
			'`/AvalonDock*;component/',
			'`/AvalonDock.Themes.VS2010;component/',
			'`AvalonDock_ThemeVS2010_*`',
			'`AvalonDock_*`',
			'`AvalonDockTheme*`'
		)) {
			$masked = $masked.Replace($pat, ('_' * $pat.Length))
		}

		$lines = $masked -split '\r?\n'
		for ($i = 0; $i -lt $lines.Length; $i++) {
			if ($lines[$i] -match '(?i)avalondock') {
				[void]$unapproved.Add(("{0}:{1}: {2}" -f $rel, ($i + 1), $lines[$i].Trim()))
			}
		}
	}

	if ($unapproved.Count -gt 0) {
		Write-Host "[FAIL] Found $($unapproved.Count) unapproved residual AvalonDock reference(s):" -ForegroundColor Red
		$unapproved | Select-Object -First 50 | ForEach-Object { Write-Host "  $_" -ForegroundColor Yellow }
		if ($unapproved.Count -gt 50) {
			Write-Host "  ... and $($unapproved.Count - 50) more." -ForegroundColor Yellow
		}
		exit 1
	}

	Write-Host '[PASS] 0 unapproved residual AvalonDock tokens or paths found across the repository!' -ForegroundColor Green
	exit 0
}

# Standard transformation mode ('Components', 'SamplesAndTests', 'DocsAndWorkspace', or 'All')
$targetFiles = @($allFiles | Where-Object { Test-FileInStage -RelPath (Get-RepoRelativePath $_) -TargetStage $Stage })
$changedFiles = 0
$totalDeltaMatches = 0

$modeLabel = if ($WhatIf) { 'DRY-RUN (-WhatIf)' } else { 'APPLY' }
Write-Host ''
Write-Host ("=== Invoke-AvalonDoxRebrand.ps1 | Stage: {0} | Mode: {1} | Files in Scope: {2} ===" -f `
	$Stage, $modeLabel, $targetFiles.Count) -ForegroundColor Cyan

foreach ($file in $targetFiles) {
	$raw = [System.IO.File]::ReadAllText($file)
	$hadTrailingNewline = $raw.EndsWith("`n")

	$transformed = Convert-DeterministicContent -Text $raw

	# Normalize to Windows CRLF while strictly preserving EOF trailing-newline state (StyleCop SA1518)
	$crlf = ($transformed -replace "`r`n", "`n" -replace "`r", "`n").TrimEnd("`n")
	if ($hadTrailingNewline -and $crlf.Length -gt 0) {
		$crlf = $crlf + "`r`n"
	}
	$crlf = $crlf -replace "(?<!`r)`n", "`r`n"

	if ($crlf -cne $raw) {
		$changedFiles++
		$beforeHits = ([regex]::Matches($raw, '(?i)avalondock')).Count
		$afterHits  = ([regex]::Matches($crlf, '(?i)avalondock')).Count
		$delta = [Math]::Max(0, ($beforeHits - $afterHits))
		$totalDeltaMatches += $delta

		$rel = Get-RepoRelativePath $file
		if ($WhatIf) {
			Write-Host ("  [WHATIF] {0}  (-{1} AvalonDock token(s), {2} protected remaining)" -f $rel, $delta, $afterHits) -ForegroundColor Gray
		}
		else {
			[System.IO.File]::WriteAllText($file, $crlf, $Utf8NoBom)
			Write-Host ("  [UPDATED] {0}  (-{1} AvalonDock token(s), {2} protected remaining)" -f $rel, $delta, $afterHits) -ForegroundColor Green
		}
	}
}

Write-Host ''
Write-Host ("Summary ({0} / {1}): {2} of {3} file(s) {4}; {5} AvalonDock token(s) converted to AvalonDox." -f `
	$Stage, $modeLabel, $changedFiles, $targetFiles.Count, $(if ($WhatIf) { 'would change' } else { 'updated' }), $totalDeltaMatches) -ForegroundColor Cyan
exit 0
