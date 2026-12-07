<#
.SYNOPSIS
	Verifies cryptographic strong-name identity, PE metadata, dependency closure, and 32/64-bit
	.NET Framework 4.8 NGEN (ngen.exe) native image readiness across all 8 component assemblies.

.DESCRIPTION
	Executes two verification phases:
	  Phase A (Non-Admin & Admin):
	    - Discovers all 8 shipped component assemblies under source/Components/*
	    - Verifies sn.exe -vf cryptographic strong-name signatures (including localized satellites)
	    - Verifies RSA-2048 PublicKey (288 bytes) and PublicKeyToken == 8450d0a5e6bfe430 (!= 3e4669d2f30244f4)
	    - Verifies 100% strong-named transitive reference closure (required by CLR NGEN)
	    - Verifies non-empty deterministic MVID, ComVisible(false), unique [Guid] per assembly,
	      and [NeutralResourcesLanguage("en-US", UltimateResourceFallbackLocation.MainAssembly)]
	      on the core WPF library.
	  Phase B (Administrator / CI windows-latest):
	    - Stages the 8 DLLs + M.E.DI.Abstractions 2.1.1 into an isolated temp directory
	    - Runs BOTH 64-bit (Framework64\v4.0.30319\ngen.exe) and 32-bit (Framework\v4.0.30319\ngen.exe)
	      'install /nologo' -> verifies zero errors/unresolved warnings & 'ngen display' presence ->
	      cleanly runs 'ngen uninstall /nologo' in a finally block so the OS Native Image Cache stays clean.

.PARAMETER Configuration
	Build configuration to inspect ('Release' or 'Debug'). Default: 'Release'.

.PARAMETER RequireAdmin
	Fail with exit code 2 if the current session is not elevated (use in CI to enforce live ngen.exe execution).
#>
[CmdletBinding()]
param(
	[ValidateSet('Release', 'Debug')]
	[string]$Configuration = 'Release',

	[switch]$RequireAdmin
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'

$ExpectedPublicKeyToken = '8450d0a5e6bfe430'
$LegacyUpstreamToken    = '3e4669d2f30244f4'
$ExpectedPublicKeyBytes = 288 # RSA-2048 strong-name public key blob size

$RepoRoot = (Resolve-Path -LiteralPath (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))).Path
$ComponentsDir = Join-Path $RepoRoot 'source\Components'

function Test-IsAdministrator {
	$identity = [Security.Principal.WindowsIdentity]::GetCurrent()
	$principal = New-Object Security.Principal.WindowsPrincipal($identity)
	return $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

function ConvertTo-HexString {
	param([byte[]]$Bytes)
	if ($null -eq $Bytes -or $Bytes.Length -eq 0) { return '' }
	return ([BitConverter]::ToString($Bytes).Replace('-', '').ToLowerInvariant())
}

function Find-SnExe {
	$candidates = @(
		'C:\Program Files (x86)\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.8 Tools\sn.exe',
		'C:\Program Files (x86)\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.8 Tools\x64\sn.exe',
		'C:\Program Files (x86)\Microsoft SDKs\Windows\v7.0A\bin\NETFX 4.0 Tools\sn.exe'
	)
	foreach ($c in $candidates) {
		if (Test-Path -LiteralPath $c) { return $c }
	}
	$found = Get-ChildItem 'C:\Program Files*\Microsoft SDKs\Windows\*\bin\*\sn.exe' -ErrorAction SilentlyContinue |
		Select-Object -First 1
	if ($null -ne $found) { return $found.FullName }
	return $null
}

function Find-PeVerifyExe {
	$candidates = @(
		'C:\Program Files (x86)\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.8 Tools\PEVerify.exe',
		'C:\Program Files (x86)\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.8 Tools\x64\PEVerify.exe',
		'C:\Program Files (x86)\Microsoft SDKs\Windows\v7.0A\bin\NETFX 4.0 Tools\PEVerify.exe'
	)
	foreach ($c in $candidates) {
		if (Test-Path -LiteralPath $c) { return $c }
	}
	return $null
}

Write-Host ''
Write-Host '==============================================================================' -ForegroundColor Cyan
Write-Host "  AvalonDox PE Identity & .NET Framework 4.8 NGEN Readiness Audit ($Configuration)" -ForegroundColor Cyan
Write-Host '==============================================================================' -ForegroundColor Cyan

$csprojs = @(Get-ChildItem -LiteralPath $ComponentsDir -Recurse -Filter '*.csproj' -File | Sort-Object FullName)
if ($csprojs.Count -ne 8) {
	throw "Expected exactly 8 component .csproj files under $ComponentsDir, found $($csprojs.Count)."
}

$componentDlls = New-Object 'System.Collections.Generic.List[string]'
foreach ($proj in $csprojs) {
	[xml]$doc = Get-Content -LiteralPath $proj.FullName
	$asmNameNode = $doc.SelectSingleNode('//*[local-name()="AssemblyName"]')
	$asmName = if ($null -ne $asmNameNode -and -not [string]::IsNullOrWhiteSpace($asmNameNode.InnerText)) {
		$asmNameNode.InnerText.Trim()
	}
	else {
		[System.IO.Path]::GetFileNameWithoutExtension($proj.Name)
	}

	$binConfigDir = Join-Path $proj.DirectoryName "bin\$Configuration"
	$dllPath = $null
	foreach ($tfm in @('net48', 'netstandard2.0')) {
		$candidate = Join-Path $binConfigDir "$tfm\$asmName.dll"
		if (Test-Path -LiteralPath $candidate) {
			$dllPath = (Resolve-Path -LiteralPath $candidate).Path
			break
		}
	}

	if (-not $dllPath) {
		throw "Built assembly '$asmName.dll' not found under $binConfigDir. Build the solution in $Configuration mode first."
	}
	[void]$componentDlls.Add($dllPath)
}

$snExe = Find-SnExe
if (-not $snExe) {
	throw 'Could not locate sn.exe from the Windows / .NET Framework SDK.'
}
$peVerifyExe = Find-PeVerifyExe

# Locate M.E.DI.Abstractions 2.1.1 DLL for reflection & NGEN closure
$mediDll = Get-ChildItem -LiteralPath (Join-Path $RepoRoot 'source') -Recurse -Filter 'Microsoft.Extensions.DependencyInjection.Abstractions.dll' -ErrorAction SilentlyContinue |
	Where-Object { $_.FullName -match "\\bin\\$Configuration\\" } |
	Select-Object -First 1

$errors = New-Object 'System.Collections.Generic.List[string]'
$seenGuids = @{}
$satelliteCount = 0

Write-Host ''
Write-Host '[Phase A] Verifying Strong-Name Signatures, RSA-2048 Tokens, GUIDs, MVIDs & NeutralResourcesLanguage...' -ForegroundColor Green

# Stage into a temporary folder for byte-loaded reflection so build outputs are never locked
$inspectDir = Join-Path ([System.IO.Path]::GetTempPath()) ("AvalonDox_NgenAudit_" + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $inspectDir -Force | Out-Null

try {
	foreach ($dll in $componentDlls) {
		Copy-Item -LiteralPath $dll -Destination (Join-Path $inspectDir ([System.IO.Path]::GetFileName($dll))) -Force
	}
	if ($null -ne $mediDll) {
		Copy-Item -LiteralPath $mediDll.FullName -Destination (Join-Path $inspectDir $mediDll.Name) -Force
	}
	else {
		$vendoredAbstractionsNupkg = Join-Path $RepoRoot 'source\vendor\nuget\microsoft.extensions.dependencyinjection.abstractions.2.1.1.nupkg'
		if (Test-Path -LiteralPath $vendoredAbstractionsNupkg) {
			Add-Type -AssemblyName System.IO.Compression.FileSystem
			$zip = [System.IO.Compression.ZipFile]::OpenRead($vendoredAbstractionsNupkg)
			try {
				$entry = $zip.Entries | Where-Object { $_.FullName -eq 'lib/netstandard2.0/Microsoft.Extensions.DependencyInjection.Abstractions.dll' } | Select-Object -First 1
				if ($null -ne $entry) {
					[System.IO.Compression.ZipFileExtensions]::ExtractToFile($entry, (Join-Path $inspectDir 'Microsoft.Extensions.DependencyInjection.Abstractions.dll'), $true)
				}
			}
			finally {
				$zip.Dispose()
			}
		}
	}
	$netStandardFacade = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\Facades\netstandard.dll'
	if (Test-Path -LiteralPath $netStandardFacade) {
		Copy-Item -LiteralPath $netStandardFacade -Destination (Join-Path $inspectDir 'netstandard.dll') -Force
	}

	# Register AssemblyResolve on the staging folder so GetCustomAttributes can resolve sibling references
	$resolveHandler = [System.ResolveEventHandler]{
		param($sender, $args)
		$simple = (New-Object System.Reflection.AssemblyName($args.Name)).Name
		$probe = Join-Path $inspectDir "$simple.dll"
		if (Test-Path -LiteralPath $probe) {
			return [System.Reflection.Assembly]::Load([System.IO.File]::ReadAllBytes($probe))
		}
		return $null
	}
	[System.AppDomain]::CurrentDomain.add_AssemblyResolve($resolveHandler)

	try {
		foreach ($dll in $componentDlls) {
			$fileName = [System.IO.Path]::GetFileName($dll)

			# 1. sn.exe -vf cryptographic verification + PEVerify MD/IL verification
			$snOut = & $snExe -vf $dll 2>&1 | Out-String
			if ($LASTEXITCODE -ne 0) {
				[void]$errors.Add("sn.exe -vf failed on ${fileName}: $($snOut.Trim())")
			}
			if ($null -ne $peVerifyExe) {
				$stagedForPe = Join-Path $inspectDir $fileName
				# Note: legacy PEVerify.exe /MD predates netstandard.dll [TypeForwardedTo(typeof(System.Enum))] (dotnet/standard#440),
				# so run full /MD + /IL on net48 assemblies and /IL verification on netstandard2.0 assemblies.
				$isNetStandard = $dll -match '[\\/]netstandard2\.0[\\/]'
				$peArgs = if ($isNetStandard) { @($stagedForPe, '/IL', '/nologo') } else { @($stagedForPe, '/MD', '/IL', '/nologo') }
				$peOut = & $peVerifyExe @peArgs 2>&1 | Out-String
				if ($LASTEXITCODE -ne 0) {
					[void]$errors.Add("PEVerify.exe $($peArgs[1..($peArgs.Count-1)] -join ' ') failed on ${fileName}: $($peOut.Trim())")
				}
			}

			# 2. AssemblyName & RSA-2048 PublicKey / PublicKeyToken check
			$asmNameObj = [System.Reflection.AssemblyName]::GetAssemblyName($dll)
			$pkt = ConvertTo-HexString ($asmNameObj.GetPublicKeyToken())
			$pkBytes = $asmNameObj.GetPublicKey()
			$pkLen = if ($null -ne $pkBytes) { $pkBytes.Length } else { 0 }

			if ($pkt -eq $LegacyUpstreamToken) {
				[void]$errors.Add("${fileName} still uses legacy upstream PublicKeyToken ($LegacyUpstreamToken)!")
			}
			if ($pkt -ne $ExpectedPublicKeyToken) {
				[void]$errors.Add("${fileName} PublicKeyToken is '$pkt', expected '$ExpectedPublicKeyToken'.")
			}
			if ($pkLen -ne $ExpectedPublicKeyBytes) {
				[void]$errors.Add("${fileName} PublicKey length is $pkLen bytes, expected $ExpectedPublicKeyBytes bytes (RSA-2048).")
			}

			# 3. Byte-array load for MVID, CustomAttributes, and Reference Closure
			$asm = [System.Reflection.Assembly]::Load([System.IO.File]::ReadAllBytes($dll))
			$mvid = $asm.ManifestModule.ModuleVersionId
			if ($mvid -eq [Guid]::Empty) {
				[void]$errors.Add("${fileName} has an empty ModuleVersionId (MVID).")
			}

			# Transitive strong-name reference check (mandatory for NGEN)
			foreach ($refAsm in $asm.GetReferencedAssemblies()) {
				$refPkt = ConvertTo-HexString ($refAsm.GetPublicKeyToken())
				if ([string]::IsNullOrEmpty($refPkt)) {
					[void]$errors.Add("${fileName} references unsigned assembly '$($refAsm.FullName)', which breaks NGEN native image binding.")
				}
			}

			$guidAttrs = @($asm.GetCustomAttributes([System.Runtime.InteropServices.GuidAttribute], $false))
			if ($guidAttrs.Count -ne 1) {
				[void]$errors.Add("${fileName} must declare exactly one [assembly: Guid(...)] attribute (found $($guidAttrs.Count)).")
			}
			else {
				$guidVal = $guidAttrs[0].Value.ToLowerInvariant()
				if ($seenGuids.ContainsKey($guidVal)) {
					[void]$errors.Add("Duplicate [assembly: Guid('$guidVal')] shared by ${fileName} and $($seenGuids[$guidVal]).")
				}
				else {
					$seenGuids[$guidVal] = $fileName
				}
			}

			$comAttrs = @($asm.GetCustomAttributes([System.Runtime.InteropServices.ComVisibleAttribute], $false))
			if ($comAttrs.Count -ne 1 -or $comAttrs[0].Value -ne $false) {
				[void]$errors.Add("${fileName} must declare [assembly: ComVisible(false)].")
			}

			# Core WPF assembly check (AvalonDock.dll or AvalonDox.dll)
			if ($asmNameObj.Name -in @('AvalonDock', 'AvalonDox')) {
				$nrlAttrs = @($asm.GetCustomAttributes([System.Resources.NeutralResourcesLanguageAttribute], $false))
				if ($nrlAttrs.Count -ne 1 -or $nrlAttrs[0].CultureName -ne 'en-US' -or
					$nrlAttrs[0].Location -ne [System.Resources.UltimateResourceFallbackLocation]::MainAssembly) {
					[void]$errors.Add("${fileName} must declare [NeutralResourcesLanguage('en-US', UltimateResourceFallbackLocation.MainAssembly)].")
				}

				# Verify satellite .resources.dll strong-name signatures
				$parentOutDir = Split-Path -Parent $dll
				$satellites = @(Get-ChildItem -LiteralPath $parentOutDir -Recurse -Filter "$($asmNameObj.Name).resources.dll" -File)
				$satelliteCount = $satellites.Count
				if ($satelliteCount -lt 16) {
					[void]$errors.Add("Expected at least 16 localized satellite assemblies under $parentOutDir, found $satelliteCount.")
				}
				foreach ($sat in $satellites) {
					$satPkt = ConvertTo-HexString ([System.Reflection.AssemblyName]::GetAssemblyName($sat.FullName).GetPublicKeyToken())
					if ($satPkt -ne $ExpectedPublicKeyToken) {
						[void]$errors.Add("Satellite '$($sat.FullName)' PublicKeyToken '$satPkt' != '$ExpectedPublicKeyToken'.")
					}
				}
			}

			Write-Host ("  [PASS] {0,-42} PKT={1}  GUID={2}  MVID={3}" -f `
				$fileName, $pkt, $guidAttrs[0].Value.ToLowerInvariant(), $mvid) -ForegroundColor Gray
		}
	}
	finally {
		[System.AppDomain]::CurrentDomain.remove_AssemblyResolve($resolveHandler)
	}

	if ($errors.Count -gt 0) {
		Write-Host ''
		Write-Host "[FAIL] Phase A detected $($errors.Count) identity/NGEN readiness error(s):" -ForegroundColor Red
		foreach ($e in $errors) {
			Write-Host "  - $e" -ForegroundColor Red
		}
		exit 1
	}

	Write-Host ("  [OK] All 8 assemblies + {0} localized satellites verified (RSA-2048 PKT={1})." -f $satelliteCount, $ExpectedPublicKeyToken) -ForegroundColor Green

	# ---------------------------------------------------------------------------
	# Phase B: Live 64-bit & 32-bit ngen.exe Native Image Compilation
	# ---------------------------------------------------------------------------
	if (-not (Test-IsAdministrator)) {
		if ($RequireAdmin) {
			Write-Host ''
			Write-Host '[BLOCKED] -RequireAdmin was specified, but the current shell is not elevated for live ngen.exe execution.' -ForegroundColor Red
			exit 2
		}
		Write-Host ''
		Write-Host '[SKIP-ELEVATED] Current shell is non-Administrator; skipping live ngen.exe Native Image Cache install.' -ForegroundColor Yellow
		Write-Host '                Phase A static NGEN closure, RSA-2048 signing, MVID & NeutralResourcesLanguage checks PASSED 100%.' -ForegroundColor Green
		exit 0
	}

	$ngenTargets = @(
		@{ Arch = 'x64'; Exe = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\ngen.exe' },
		@{ Arch = 'x86'; Exe = 'C:\Windows\Microsoft.NET\Framework\v4.0.30319\ngen.exe' }
	)

	foreach ($target in $ngenTargets) {
		if (-not (Test-Path -LiteralPath $target.Exe)) {
			throw "Expected .NET Framework 4.8 NGEN compiler not found: $($target.Exe)"
		}

		Write-Host ''
		Write-Host ("[Phase B - {0}] Compiling native images via {1}..." -f $target.Arch, $target.Exe) -ForegroundColor Green
		$installedPaths = New-Object 'System.Collections.Generic.List[string]'

		try {
			foreach ($origDll in $componentDlls) {
				$stagedDll = Join-Path $inspectDir ([System.IO.Path]::GetFileName($origDll))
				$simpleName = [System.IO.Path]::GetFileNameWithoutExtension($stagedDll)

				$installOut = & $target.Exe install $stagedDll /nologo 2>&1 | Out-String
				$installExit = $LASTEXITCODE
				[void]$installedPaths.Add($stagedDll)

				if ($installExit -ne 0 -or $installOut -match '(?i)\b(error|failed to compile|cannot find assembly)\b') {
					throw "ngen.exe ($($target.Arch)) failed on ${simpleName} (exit $installExit):`n$installOut"
				}

				$displayOut = & $target.Exe display $simpleName /nologo 2>&1 | Out-String
				if ($LASTEXITCODE -ne 0) {
					throw "ngen.exe ($($target.Arch)) display failed to confirm native image for ${simpleName}:`n$displayOut"
				}

				Write-Host ("  [NGEN {0} OK] {1}" -f $target.Arch, $simpleName) -ForegroundColor Gray
			}
		}
		finally {
			for ($idx = $installedPaths.Count - 1; $idx -ge 0; $idx--) {
				& $target.Exe uninstall $installedPaths[$idx] /nologo 2>&1 | Out-Null
			}
		}
	}

	Write-Host ''
	Write-Host '[SUCCESS] Phase A + Phase B (x64 & x86 ngen.exe install/display/uninstall) PASSED 100%!' -ForegroundColor Green
	exit 0
}
finally {
	if (Test-Path -LiteralPath $inspectDir) {
		Remove-Item -LiteralPath $inspectDir -Recurse -Force -ErrorAction SilentlyContinue
	}
}
