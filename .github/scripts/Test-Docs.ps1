<#
.SYNOPSIS
	Lints the AvalonDox (NTLDR2 fork of Dirkster99/AvalonDock) documentation site under documentation/.

.DESCRIPTION
	Enforces the documentation guardrails that keep humans and AI coding agents away from
	upstream nuget.org packages, System.Text.Json / out-of-band (OOB) BCL dependencies and
	removed APIs. Runs on Windows PowerShell 5.1 and PowerShell 7+ (the GitHub Actions
	ubuntu runner uses pwsh).

	Errors (fail the run):
	  - FRONTMATTER   page has no YAML front matter with a title
	  - GUARDRAILS    the "Fork guardrails" block is missing, duplicated, misplaced (after the
	                  first H2) or differs from documentation/_snippets/fork-guardrails.md
	  - FORBIDDEN     a forbidden pattern appears outside a docs-lint allow region (removed v4 APIs are
	                  checked inside code fences only)
	  - LINK          a {% link %} target, relative .md link or image does not exist
	  - LIQUID        a Liquid tag or {{ expression that would break or blank out the Jekyll build
	  - ALLOW         an unterminated, nested, or reason-less docs-lint:allow region
	  - CALLOUT       a Just-the-Docs callout sits above an unquoted list, fence, table, or multi-block body
	  - SOURCE-PATH   a **Source:** pointer cites a missing or non-component path

	Warnings (reported; promoted to errors with -Strict, which CI runs):
	  - LIQUID-LINK   cross-link or asset still uses {{ site.baseurl }} or {% link %} instead of a relative path
	  - ANCHOR        relative link anchor not found among the target page's headings
	  - XMLNS         XAML fence uses an element prefix that the fence never declares

	Allow regions (for "Before/After" migration examples and the single DO NOT warning):
	  <!-- docs-lint:allow reason="..." -->
	  ...content exempt from FORBIDDEN checks...
	  <!-- docs-lint:end -->

.PARAMETER DocsRoot
	Path to the documentation folder. Defaults to <repo>/documentation.

.PARAMETER Strict
	Treat warnings as errors.

.PARAMETER FixGuardrails
	Rewrite every existing guardrails block from the canonical snippet, and insert the block
	after the H1 heading of pages that have none.

.EXAMPLE
	pwsh ./.github/scripts/Test-Docs.ps1
	powershell -NoProfile -ExecutionPolicy Bypass -File .github\scripts\Test-Docs.ps1 -FixGuardrails
#>
[CmdletBinding()]
param(
	[string]$DocsRoot,
	[switch]$Strict,
	[switch]$FixGuardrails
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'

$RepoRoot = (Resolve-Path -LiteralPath (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))).Path
if (-not $DocsRoot) {
	$DocsRoot = Join-Path $RepoRoot 'documentation'
}
$DocsRoot = (Resolve-Path -LiteralPath $DocsRoot).Path
$CanonicalPath = Join-Path $DocsRoot '_snippets/fork-guardrails.md'
$StartMarker = '<!-- fork-guardrails:start -->'
$EndMarker = '<!-- fork-guardrails:end -->'
$IsCI = [bool]$env:GITHUB_ACTIONS

$script:Errors = 0
$script:Warnings = 0

function Write-Finding {
	param([string]$Level, [string]$Rule, [string]$File, [int]$Line, [string]$Message)
	$rel = $File.Substring($DocsRoot.Length).TrimStart('\', '/').Replace('\', '/')
	$isError = ($Level -eq 'error') -or $Strict
	if ($isError) { $script:Errors++ } else { $script:Warnings++ }
	$kind = 'warning'
	if ($isError) { $kind = 'error' }
	if ($IsCI) {
		Write-Host ("::{0} file=documentation/{1},line={2},title={3}::{4}" -f $kind, $rel, $Line, $Rule, $Message)
	}
	else {
		Write-Host ("{0,-7} {1,-12} {2}:{3}  {4}" -f $kind.ToUpperInvariant(), $Rule, $rel, $Line, $Message)
	}
}

function Get-NormalizedText {
	param([string]$Text)
	$lines = ($Text -replace "`r`n", "`n" -replace "`r", "`n").Split("`n") | ForEach-Object { $_.TrimEnd() }
	return (($lines -join "`n").Trim("`n"))
}

function Get-Slug {
	# Approximates kramdown auto_ids (GFM-style): lowercase, drop HTML badge tags (outside inline
	# code spans), drop punctuation, spaces -> '-'.
	param([string]$Heading)
	$h = $Heading -replace '\{:[^}]*\}', ''
	$h = [regex]::Replace($h, '(`[^`]*`)|</?[a-zA-Z][^>]*>', { param($m) if ($m.Groups[1].Success) { $m.Groups[1].Value } else { '' } })
	$h = $h -replace '`', '' -replace '\*', ''
	$h = [regex]::Replace($h, '\[([^\]]*)\]\([^)]*\)', '$1')
	$h = $h.Trim().ToLowerInvariant()
	$h = [regex]::Replace($h, '[^\p{L}\p{Nd}\s_-]', '')
	$h = [regex]::Replace($h, '\s', '-')
	return $h
}

function Get-FenceMap {
	# Returns, per line, 0 = prose, 1 = fence delimiter, 2 = inside a fence. A fence closes only on a
	# delimiter of the same character that is at least as long as the opener (CommonMark), so a
	# ``` line inside a ```` block does not end it.
	param([string[]]$Lines)
	$map = New-Object 'int[]' $Lines.Length
	$openChar = ''
	$openLen = 0
	for ($i = 0; $i -lt $Lines.Length; $i++) {
		$l = $Lines[$i]
		if ($openLen -eq 0) {
			if ($l -match '^\s{0,3}(`{3,}|~{3,})') {
				$openChar = $Matches[1].Substring(0, 1)
				$openLen = $Matches[1].Length
				$map[$i] = 1
			}
		}
		else {
			$closeRx = '^\s{0,3}' + [regex]::Escape($openChar) + '{' + $openLen + ',}\s*$'
			if ($l -match $closeRx) { $map[$i] = 1; $openLen = 0; $openChar = '' }
			else { $map[$i] = 2 }
		}
	}
	return , $map
}
if (-not (Test-Path -LiteralPath $CanonicalPath)) {
	throw "Canonical guardrails snippet not found: $CanonicalPath"
}
$canonical = Get-NormalizedText ([System.IO.File]::ReadAllText($CanonicalPath))
# Blank lines around the content keep kramdown from attaching the leading "{: .warning }"
# block IAL to the HTML comment instead of the blockquote that follows it.
$canonicalBlockLf = "$StartMarker`n`n$canonical`n`n$EndMarker"

$pages = @(Get-ChildItem -LiteralPath $DocsRoot -Recurse -Filter '*.md' -File |
	Where-Object {
		$rel = $_.FullName.Substring($DocsRoot.Length).TrimStart('\', '/')
		-not ($rel -match '^(_[^\\/]*|node_modules|vendor|ImplementationPlans)[\\/]')
	} |
	Sort-Object FullName)

# Forbidden patterns: rule text, regex (case-insensitive). Applied to every line outside allow regions
# and the guardrails block, in prose and code alike.
$cliAdd = 'dotnet\s+(add\s+(\S+\s+)?package|package\s+add)\s+'
$forbidden = @(
	@{ Msg = 'bare nuget.org install of a Dirkster.AvalonDock* package (resolves upstream)'; Rx = $cliAdd + 'Dirkster\.AvalonDock' },
	@{ Msg = 'Install-Package of a Dirkster.AvalonDock* package (resolves upstream)'; Rx = 'Install-Package\s+Dirkster\.AvalonDock' },
	@{ Msg = 'link to an upstream nuget.org package page'; Rx = 'nuget\.org/packages/Dirkster\.AvalonDock' },
	@{ Msg = 'PackageReference / PackageVersion for Dirkster.AvalonDock* outside an allow region (use ProjectReference or the documented local feed)'; Rx = '<?Package(Reference|Version)\b[^>]*?Include\s*=\s*"Dirkster\.AvalonDock' },
	@{ Msg = 'removed upstream XAML namespace (use https://github.com/NTLDR2/AvalonDox)'; Rx = 'xmlns:\w+\s*=\s*"https?://github\.com/Dirkster99/AvalonDock' },
	@{ Msg = 'pre-rebrand XAML namespace (use https://github.com/NTLDR2/AvalonDox)'; Rx = 'xmlns:\w+\s*=\s*"https?://github\.com/NTLDR2/AvalonDock\b' },
	@{ Msg = 'adding Microsoft.Extensions.* via CLI floats the version (pin [2.1.1] in the csproj instead)'; Rx = '(' + $cliAdd + '|Install-Package\s+)Microsoft\.Extensions\.' },
	@{ Msg = '"2.1.1+" misstates the exact [2.1.1] pin'; Rx = '2\.1\.1\+' },
	@{ Msg = '"floor" / "minimum" / ">=" misstates the exact [2.1.1] pin'; Rx = '(floor[^.\r\n]{0,40}2\.1\.1|2\.1\.1`?\s+floor|(minimum|at\s+least|>=|\u2265)\s*`?2\.1\.1|2\.1\.1`?\s+or\s+(later|newer|higher|above))' },
	@{ Msg = 'System.Text.Json is banned in this fork'; Rx = '(Package(Reference|Version)\s+Include\s*=\s*"|using\s+|' + $cliAdd + ')System\.Text\.Json' },
	@{ Msg = 'CommunityToolkit.Mvvm is banned in this fork'; Rx = '(Package(Reference|Version)\s+Include\s*=\s*"|using\s+|' + $cliAdd + ')CommunityToolkit' },
	@{ Msg = 'non-net48 target framework in a project snippet'; Rx = '<TargetFrameworks?>[^<]*(net[5-9]\.|net1\d\.|netcoreapp)' }
)

# Removed v4 / upstream-only APIs. Checked only inside code fences (prose may name them when explaining
# a migration); wrap a deliberate v4 "Before" snippet in a docs-lint allow region. Case-sensitive.
$forbiddenInCode = @(
	@{ Msg = 'removed namespace AvalonDock.Layout.Serialization (use AvalonDox.Serializer.Xml + AvalonDox.Core)'; Rx = 'AvalonDock\.Layout\.Serialization' },
	@{ Msg = 'legacy AvalonDock C# namespace in code fence (use AvalonDox* or wrap deliberate migration "Before" snippet in docs-lint:allow)'; Rx = '\b(using|namespace)\s+AvalonDock(\.|;|\s|$)' },
	@{ Msg = 'legacy AvalonDock pack URI or clr-namespace in code fence (use AvalonDox*)'; Rx = '(/AvalonDock(\.Themes\.\w+)?;component|clr-namespace:AvalonDock\b)' },
	@{ Msg = 'removed upstream theme assembly or namespace (use AvalonDox.Themes.Type1Legacy / Type2Hybrid / Type3New)'; Rx = 'AvalonDox?\.Themes\.(VS2013|VS2010|Arc|Aero|Expression|Metro|VS)\b(?![\w.])|/AvalonDox?\.Themes\.(VS2013|VS2010|Arc|Aero|Expression|Metro|VS);component' },
	@{ Msg = 'removed theme class (VS2010Theme is VisualStudio2010BlueTheme; the Arc themes were removed)'; Rx = '\b(VS2010Theme|ArcDarkTheme|ArcLightTheme)\b' },
	@{ Msg = 'removed upstream package Serializer.Json / Mvvm.CommunityToolkit'; Rx = 'AvalonDox?\.(Serializer\.Json|Mvvm\.CommunityToolkit)' },
	@{ Msg = 'obsolete Caliburn.Micro 6 lifecycle hook (override OnInitializedAsync / OnActivatedAsync instead)'; Rx = '\b(OnInitializeAsync|OnActivateAsync)\b' },
	@{ Msg = 'obsolete single-argument EventAggregator.Subscribe(subscriber) extension (use SubscribeOnUIThread, SubscribeOnPublishedThread, or SubscribeOnBackgroundThread)'; Rx = '\.Subscribe\s*\(\s*[^,)]+\s*\)' },
	@{ Msg = 'legacy synchronous Caliburn.Micro 3.x / removed API (use the *Async equivalent in Caliburn.Micro 6+)'; Rx = '\b(DisplayRootViewFor\s*(<|\()|OnInitialize\s*\(|OnActivate\s*\(|OnDeactivate\s*\(|ActivateItem\s*\(|DeactivateItem\s*\(|CloseItem\s*\(|TryActivate\s*\(|TryDeactivate\s*\(|CanClose\s*\(\s*Action|TryClose\s*\(|NotifyOfPropertyChange\s*\(\s*\(\s*\)\s*=>|PublishOnUIThread\s*\(|PublishOnBackgroundThread\s*\(|PublishOnCurrentThread\s*\(|IHandleWithTask\b|IHandleWithCoroutine\b|UriFor\s*<)|(?i)windowmanager\.(ShowDialog|ShowWindow|ShowPopup)\s*\(' },
	@{ Msg = 'synchronous blocking (.Wait() / .Result / .GetAwaiter().GetResult()) on a Caliburn.Micro *Async() Task deadlocks the WPF STA Dispatcher'; Rx = '\b(ActivateAsync|DeactivateAsync|ActivateItemAsync|DeactivateItemAsync|CloseItemAsync|TryActivateAsync|TryDeactivateAsync|TryCloseAsync|CanCloseAsync|ShowDialogAsync|ShowWindowAsync|ShowPopupAsync|DisplayRootViewForAsync|OnUIThreadAsync|PublishAsync|PublishOn\w+ThreadAsync)(?:\s*<[^>;\r\n]+>)?\s*\([^;\r\n]*\)\s*\.(Wait\s*\(|Result\b|GetAwaiter\s*\(\s*\)\s*\.GetResult)' }
)

# Pre-compute heading slugs per page for anchor checks.
$slugCache = @{}
function Get-PageSlugs {
	param([string]$Path)
	if ($slugCache.ContainsKey($Path)) { return $slugCache[$Path] }
	$set = New-Object 'System.Collections.Generic.HashSet[string]'
	$all = [System.IO.File]::ReadAllLines($Path)
	$fm = Get-FenceMap $all
	for ($n = 0; $n -lt $all.Length; $n++) {
		$l = $all[$n]
		if ($fm[$n] -eq 0 -and $l -match '^#{1,6}\s+(.+?)\s*#*\s*$') {
			$base = Get-Slug $Matches[1]
			$slug = $base
			$i = 1
			while ($set.Contains($slug)) { $slug = "$base-$i"; $i++ }
			[void]$set.Add($slug)
		}
	}
	$slugCache[$Path] = $set
	return $set
}

foreach ($page in $pages) {
	$path = $page.FullName
	$raw = [System.IO.File]::ReadAllText($path)

	# ---------- Guardrails fix-up (optional) ----------
	if ($FixGuardrails) {
		$nl = "`n"
		if ($raw.Contains("`r`n")) { $nl = "`r`n" }
		$block = $canonicalBlockLf.Replace("`n", $nl)
		# Markers count only when they stand alone on a line, so prose that mentions them inline is left alone.
		$pattern = '(?m)^[ \t]*' + [regex]::Escape($StartMarker) + '[ \t]*\r?$[\s\S]*?^[ \t]*' + [regex]::Escape($EndMarker) + '[ \t]*(?=\r?$)'
		if ([regex]::IsMatch($raw, '(?m)^[ \t]*' + [regex]::Escape($StartMarker) + '[ \t]*\r?$')) {
			$updated = [regex]::Replace($raw, $pattern, [System.Text.RegularExpressions.MatchEvaluator] { param($m) $block })
			# Enforce a blank line before the start marker and after the end marker (kramdown framing).
			$updated = [regex]::Replace($updated, '(?m)([^\r\n][ \t]*\r?\n)(' + [regex]::Escape($StartMarker) + ')', ('$1' + $nl + '$2'))
			$updated = [regex]::Replace($updated, '(' + [regex]::Escape($EndMarker) + '[ \t]*\r?\n)(?=[^\r\n])', ('$1' + $nl))
		}
		else {
			# Insert after the first H1 and any IAL lines that directly follow it.
			$lines = [System.Collections.Generic.List[string]]($raw -split "`r?`n")
			$h1 = -1
			$fmFix = Get-FenceMap ([string[]]$lines)
			for ($k = 0; $k -lt $lines.Count; $k++) {
				if ($fmFix[$k] -eq 0 -and $lines[$k] -match '^#\s+\S') { $h1 = $k; break }
			}
			if ($h1 -lt 0) {
				$updated = $raw
			}
			else {
				$at = $h1 + 1
				while ($at -lt $lines.Count -and $lines[$at] -match '^\{:.*\}\s*$') { $at++ }
				$lines.Insert($at, '')
				$lines.Insert($at + 1, $block.Replace($nl, "`n"))
				if ($at + 2 -lt $lines.Count -and $lines[$at + 2] -ne '') { $lines.Insert($at + 2, '') }
				$updated = (($lines -join "`n") -replace "`r?`n", $nl)
			}
		}
		if ($updated -ne $raw) {
			[System.IO.File]::WriteAllText($path, $updated, (New-Object System.Text.UTF8Encoding($false)))
			$raw = $updated
			Write-Host ("fixed   GUARDRAILS   {0}" -f $path.Substring($DocsRoot.Length).TrimStart('\', '/'))
		}
	}

	$lines = $raw -split "`r?`n"
	$fenceMap = Get-FenceMap $lines

	# ---------- Liquid hazards ----------
	# Jekyll runs Liquid over the whole page (code fences included), so unknown tags break the
	# build and stray {{ ... }} expressions render as empty text. Blank out {% raw %} spans first.
	$liquidScan = [regex]::Replace($raw, '\{%-?\s*raw\s*-?%\}[\s\S]*?\{%-?\s*endraw\s*-?%\}', { param($m) [regex]::Replace($m.Value, '[^\n]', ' ') })
	$allowedTags = @('link', 'include', 'highlight', 'endhighlight', 'raw', 'endraw')
	foreach ($m in [regex]::Matches($liquidScan, '\{%-?\s*(\w+)')) {
		if ($allowedTags -notcontains $m.Groups[1].Value.ToLowerInvariant()) {
			$ln = ($liquidScan.Substring(0, $m.Index) -split "`n").Length
			Write-Finding error 'LIQUID' $path $ln ("unexpected Liquid tag '{0}' (wrap literal text in {{% raw %}}...{{% endraw %}})" -f $m.Groups[1].Value)
		}
	}
	foreach ($m in [regex]::Matches($liquidScan, '\{\{(?!\s*(site|page)\.)')) {
		$ln = ($liquidScan.Substring(0, $m.Index) -split "`n").Length
		Write-Finding error 'LIQUID' $path $ln 'literal {{ is processed by Liquid (wrap it in {% raw %}...{% endraw %})'
	}
	foreach ($m in [regex]::Matches($liquidScan, '\{%-?\s*link\s*-?%\}')) {
		$ln = ($liquidScan.Substring(0, $m.Index) -split "`n").Length
		Write-Finding error 'LIQUID' $path $ln '{% link %} without a target breaks the Jekyll build'
	}

	# ---------- Front matter ----------
	if (-not ($raw -match '^---\r?\n[\s\S]*?\r?\n---') -or -not ($Matches[0] -match '(?m)^title:\s*\S')) {
		Write-Finding error 'FRONTMATTER' $path 1 'missing YAML front matter with a title'
	}

	# ---------- Guardrails ----------
	$startIdx = @()
	$endIdx = @()
	$firstH2 = -1
	for ($i = 0; $i -lt $lines.Length; $i++) {
		if ($fenceMap[$i] -ne 0) { continue }
		if ($lines[$i].Trim() -eq $StartMarker) { $startIdx += $i }
		if ($lines[$i].Trim() -eq $EndMarker) { $endIdx += $i }
		if ($firstH2 -lt 0 -and $lines[$i] -match '^##\s') { $firstH2 = $i }
	}
	if ($startIdx.Count -eq 0) {
		Write-Finding error 'GUARDRAILS' $path 1 'missing fork guardrails block (run Test-Docs.ps1 -FixGuardrails)'
	}
	elseif ($startIdx.Count -gt 1 -or $endIdx.Count -ne 1) {
		Write-Finding error 'GUARDRAILS' $path ($startIdx[0] + 1) 'guardrails block must appear exactly once with one start and one end marker'
	}
	else {
		$s = $startIdx[0]
		$e = $endIdx[0]
		$inner = Get-NormalizedText (($lines[($s + 1)..($e - 1)]) -join "`n")
		if ($e -le $s -or $inner -ne $canonical) {
			Write-Finding error 'GUARDRAILS' $path ($s + 1) 'guardrails block drifted from documentation/_snippets/fork-guardrails.md (run -FixGuardrails)'
		}
		if ($firstH2 -ge 0 -and $s -gt $firstH2) {
			Write-Finding error 'GUARDRAILS' $path ($s + 1) 'guardrails block must appear before the first H2 heading'
		}
		# Kramdown framing: blank line before the start marker, after it (so the block IAL attaches to
		# the blockquote), before the end marker, and after the end marker.
		$framed = ($s -eq 0 -or $lines[$s - 1].Trim() -eq '') -and ($lines[$s + 1].Trim() -eq '') -and
			($lines[$e - 1].Trim() -eq '') -and ($e + 1 -ge $lines.Length -or $lines[$e + 1].Trim() -eq '')
		if (-not $framed) {
			Write-Finding error 'GUARDRAILS' $path ($s + 1) 'guardrails block needs blank lines around both markers and inside them (run -FixGuardrails)'
		}
	}

	# ---------- Line classification: fences, allow regions, guardrails ----------
	$fenceLang = ''
	$fenceStart = 0
	$fenceBuf = New-Object System.Collections.Generic.List[string]
	$inAllow = $false
	$allowStart = 0
	$inGuard = $false
	$fenceOpen = $false
	# Text with allow-region and guardrail lines blanked, for multi-line FORBIDDEN checks.
	$scan = New-Object 'string[]' $lines.Length
	for ($i = 0; $i -lt $lines.Length; $i++) {
		$line = $lines[$i]
		$ln = $i + 1
		$scan[$i] = ''

		if ($fenceMap[$i] -eq 1) {
			# Get-FenceMap pairs delimiters correctly, so they strictly alternate open / close.
			$fenceOpen = -not $fenceOpen
			if ($fenceOpen) {
				$fenceLang = ''
				if ($line -match '^\s{0,3}(`{3,}|~{3,})\s*([\w+-]*)') { $fenceLang = $Matches[2].ToLowerInvariant() }
				$fenceStart = $ln
				$fenceBuf.Clear()
			}
			else {
				# Closing delimiter: XMLNS check on XAML fences, removed-API check on code fences.
				if ($fenceLang -in @('xml', 'xaml')) {
					$body = $fenceBuf -join "`n"
					$declared = @('x', 'd', 'mc', 'xml', 'xmlns', 'sys', 'po')
					foreach ($dm in [regex]::Matches($body, 'xmlns:(\w+)\s*=')) { $declared += $dm.Groups[1].Value }
					$used = @()
					foreach ($um in [regex]::Matches($body, '</?(\w+):\w')) { $used += $um.Groups[1].Value }
					foreach ($um in [regex]::Matches($body, '"\{x:Type\s+(\w+):')) { $used += $um.Groups[1].Value }
					$missing = $used | Sort-Object -Unique | Where-Object { $declared -notcontains $_ }
					if ($missing) {
						Write-Finding warning 'XMLNS' $path $fenceStart ("XAML fence uses undeclared prefix(es): {0}" -f ($missing -join ', '))
					}
					if (-not $inAllow -and [regex]::IsMatch($body, '(?m)^\s*</?(DockingManager|ToggleDockingManager)(\b|\.)')) {
						Write-Finding error 'FORBIDDEN' $path $fenceStart 'unprefixed <DockingManager> / <ToggleDockingManager> in XAML fence (default WPF presentation xmlns is not mapped; use avalonDox: prefix)'
					}
				}
			}
			continue
		}
		$inFence = ($fenceMap[$i] -eq 2)
		if ($inFence) { $fenceBuf.Add($line) }

		if (-not $inFence) {
			if ($line -match '^\s*<!--\s*docs-lint:allow\b') {
				if ($inAllow) { Write-Finding error 'ALLOW' $path $ln ("nested docs-lint:allow (region opened on line {0} is not closed)" -f $allowStart) }
				if ($line -notmatch 'reason\s*=\s*"[^"]+"') { Write-Finding error 'ALLOW' $path $ln 'docs-lint:allow needs a non-empty reason="..."' }
				$inAllow = $true
				$allowStart = $ln
				continue
			}
			if ($line -match '^\s*<!--\s*docs-lint:end\s*-->') {
				if (-not $inAllow) { Write-Finding error 'ALLOW' $path $ln 'docs-lint:end without a matching docs-lint:allow' }
				$inAllow = $false
				continue
			}
			if ($line.Trim() -eq $StartMarker) { $inGuard = $true; continue }
			if ($line.Trim() -eq $EndMarker) { $inGuard = $false; continue }
		}

		# FORBIDDEN (applies inside and outside fences, but not in allow regions or guardrails).
		if (-not $inAllow -and -not $inGuard) {
			$scan[$i] = $line
			foreach ($f in $forbidden) {
				if ([regex]::IsMatch($line, $f.Rx, 'IgnoreCase')) {
					Write-Finding error 'FORBIDDEN' $path $ln $f.Msg
				}
			}
			if ($inFence) {
				foreach ($f in $forbiddenInCode) {
					if ([regex]::IsMatch($line, $f.Rx)) {
						Write-Finding error 'FORBIDDEN' $path $ln $f.Msg
					}
				}
			}
		}

		if ($inFence) { continue }

		# CALLOUT: Just-the-Docs callout CSS applies only to <p> and <blockquote>. Putting {: .note }
		# directly above a bare list, table, or code fence (or an unquoted paragraph followed by a list /
		# second block) leaves trailing blocks outside the callout box.
		if ($line -match '^\{:\s*\.(note|warning|important|tip|new)\s*\}$' -and ($i + 1) -lt $lines.Length) {
			$nextLine = $lines[$i + 1]
			$afterNext = if (($i + 2) -lt $lines.Length) { $lines[$i + 2] } else { '' }
			if ($nextLine -match '^(\s*[-*+]\s+|\s*\d+\.\s+|`{3,}|~{3,}|\|)') {
				Write-Finding error 'CALLOUT' $path ($ln + 1) 'callout IAL sits above an unquoted list, fence, or table (prefix its lines with "> ")'
			}
			elseif ($nextLine -notmatch '^>' -and $afterNext -match '^(\s*[-*+]\s+|\s*\d+\.\s+|`{3,}|~{3,}|\|)') {
				Write-Finding error 'CALLOUT' $path ($ln + 2) 'multi-block callout is not blockquoted; trailing list, fence, or table renders outside the callout box (prefix all callout lines with "> ")'
			}
		}

		# SOURCE-PATH: **Source:** pointers under H2s must cite existing shipped component/build files on disk.
		if ($line -match '^\*\*Source:\*\*\s*(.*)$') {
			$srcBody = $Matches[1]
			$srcSpans = [regex]::Matches($srcBody, '`([^`]+)`')
			$srcRemainder = [regex]::Replace($srcBody, '`[^`]+`', '')
			if ($srcSpans.Count -eq 0 -or $srcRemainder -notmatch '^[,\s]*$') {
				Write-Finding error 'SOURCE-PATH' $path $ln '**Source:** pointer must consist solely of comma-separated backticked repo-relative paths'
			}
			foreach ($sm in $srcSpans) {
				$relSrc = $sm.Groups[1].Value
				if ($relSrc -notmatch '^source/(Components/|AvalonDox\.Components\.slnf$|Directory\.Build\.(props|targets)$)') {
					Write-Finding error 'SOURCE-PATH' $path $ln ("**Source:** path must point to source/Components/* or shipped build files (found '{0}')" -f $relSrc)
				}
				elseif (-not (Test-Path -LiteralPath (Join-Path $RepoRoot $relSrc) -PathType Leaf)) {
					Write-Finding error 'SOURCE-PATH' $path $ln ("**Source:** file not found on disk: {0}" -f $relSrc)
				}
			}
		}

		# LINKS: {% link %} targets (ignore inline code spans).
		$codeStrippedLine = [regex]::Replace($line, '`[^`]*`', '')
		foreach ($m in [regex]::Matches($codeStrippedLine, '\{%\s*link\s+([^\s%]+)\s*%\}')) {
			$target = Join-Path $DocsRoot $m.Groups[1].Value
			if (-not (Test-Path -LiteralPath $target)) {
				Write-Finding error 'LINK' $path $ln ("{{% link %}} target not found: {0}" -f $m.Groups[1].Value)
			}
			Write-Finding warning 'LIQUID-LINK' $path $ln ("convert to a relative .md link: {0}" -f $m.Groups[1].Value)
		}

		# LINKS: {{ site.baseurl }}/images/... references (ignore inline code spans).
		foreach ($m in [regex]::Matches($codeStrippedLine, '\{\{\s*site\.baseurl\s*\}\}/([^)\s"]+)')) {
			$t = $m.Groups[1].Value
			if ($t -match '\.(png|jpe?g|gif|svg)$' -and -not (Test-Path -LiteralPath (Join-Path $DocsRoot $t))) {
				Write-Finding error 'LINK' $path $ln ("asset not found: {0}" -f $t)
			}
			Write-Finding warning 'LIQUID-LINK' $path $ln ("convert {{{{ site.baseurl }}}}/{0} to a relative path" -f $t)
		}

		# LINKS: relative markdown links and images (ignore inline code spans such as `[x](y.md)`).
		$linkLine = $codeStrippedLine
		foreach ($m in [regex]::Matches($linkLine, '\]\(([^)\s]+)(\s+"[^"]*")?\)')) {
			$href = $m.Groups[1].Value
			if ($href -match '^#(.+)$') {
				$selfSlugs = Get-PageSlugs $path
				if (-not $selfSlugs.Contains($Matches[1].ToLowerInvariant())) {
					Write-Finding warning 'ANCHOR' $path $ln ("same-page anchor #{0} not found in headings" -f $Matches[1])
				}
				continue
			}
			if ($href -match '^(https?:|mailto:|#$|\{\{|\{%|/)') { continue }
			$parts = $href.Split('#')
			$fileRel = [uri]::UnescapeDataString($parts[0])
			if ($fileRel -eq '') { continue }
			$target = Join-Path (Split-Path -Parent $path) $fileRel
			if (-not (Test-Path -LiteralPath $target)) {
				Write-Finding error 'LINK' $path $ln ("relative link target not found: {0}" -f $href)
				continue
			}
			if ($parts.Length -gt 1 -and $parts[1] -ne '' -and $target -match '\.md$') {
				$slugs = Get-PageSlugs (Resolve-Path -LiteralPath $target).Path
				if (-not $slugs.Contains($parts[1].ToLowerInvariant())) {
					Write-Finding warning 'ANCHOR' $path $ln ("anchor #{0} not found in {1}" -f $parts[1], $fileRel)
				}
			}
		}
	}

	if ($inAllow) {
		Write-Finding error 'ALLOW' $path $allowStart 'docs-lint:allow without a matching docs-lint:end (it would exempt the rest of the page)'
	}

	# Multi-line FORBIDDEN check: Microsoft.Extensions.DependencyInjection* PackageReference /
	# PackageVersion elements whose Version attribute (possibly on another line) is not exactly [2.1.1].
	$scanText = $scan -join "`n"
	$diRx = '<Package(Reference|Version)\b[^>]*?Include\s*=\s*"Microsoft\.Extensions\.DependencyInjection(\.Abstractions)?"[^>]*>'
	foreach ($m in [regex]::Matches($scanText, $diRx, 'IgnoreCase')) {
		$tag = $m.Value
		$ver = [regex]::Match($tag, 'Version\s*=\s*"([^"]*)"')
		if ($ver.Success -and $ver.Groups[1].Value -ne '[2.1.1]') {
			$ln = ($scanText.Substring(0, $m.Index) -split "`n").Length
			Write-Finding error 'FORBIDDEN' $path $ln ('Microsoft.Extensions.DependencyInjection* must be pinned to exactly [2.1.1] (found "{0}")' -f $ver.Groups[1].Value)
		}
	}
}

Write-Host ''
Write-Host ("Docs lint: {0} page(s), {1} error(s), {2} warning(s){3}" -f $pages.Count, $script:Errors, $script:Warnings, $(if ($Strict) { ' [strict]' } else { '' }))
if ($script:Errors -gt 0) { exit 1 }
exit 0
