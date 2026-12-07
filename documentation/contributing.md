---
title: Contributing
layout: default
nav_order: 10
description: "How to build, test, and contribute to AvalonDox."
permalink: /contributing/
---

# Contributing

<!-- fork-guardrails:start -->

{: .warning }
> **Fork guardrails: NTLDR2/AvalonDox v5.1.1** (fork of `Dirkster99/AvalonDock`). Read these before copying code from this page.
>
> - **App target:** WPF on `net48` only (`<TargetFramework>net48</TargetFramework>`, `<UseWPF>true</UseWPF>`), built with the .NET SDK 8.0+ and `<LangVersion>12</LangVersion>`. There are no `net8.0-windows`+ builds.
> - **Use `AvalonDox*` (`5.1.1`), never upstream `Dirkster.AvalonDock*` from nuget.org.** Install `AvalonDox*` (`AvalonDox`, `AvalonDox.Core`, `AvalonDox.Mvvm`, `AvalonDox.DependencyInjection`, `AvalonDox.Serializer.Xml`, `AvalonDox.Themes.{Type1Legacy,Type2Hybrid,Type3New}`) from `nuget.org`, consume via vendored `ProjectReference` to `source/Components/*/*.csproj`, or restore packed `.nupkg` artifacts from a local feed. `dotnet add package Dirkster.AvalonDock*` resolves the **upstream** `Dirkster99/AvalonDock` packages with incompatible namespaces, XAML URIs, and `System.Text.Json` / OOB dependencies. See `documentation/getting-started/installation.md`.
> - **No `System.Text.Json` and no Microsoft out-of-band (OOB) BCL packages.** Do not add `System.Text.Json`, `System.Memory`, `System.Threading.Tasks.Extensions`, `Microsoft.Bcl.*`, or newer `Microsoft.Extensions.*` packages.
> - **`Microsoft.Extensions.DependencyInjection` and `.Abstractions` are pinned to exactly `[2.1.1]`.** Never float or upgrade them.
> - **Exclusive XAML namespace:** `xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"`. Neither `Dirkster99/AvalonDock`, `NTLDR2/AvalonDock`, nor unprefixed default WPF presentation namespace tags resolve in `AvalonDox`.
> - **MVVM:** Caliburn.Micro `6.0.15-beta`+ is the application framework, and `AvalonDox.Mvvm` is the primitive layer underneath it. Do not use `CommunityToolkit.Mvvm`.
> - **Removed in `AvalonDox`:** `Serializer.Json`, `Themes.Arc`, `Mvvm.CommunityToolkit`. `VS2010Theme` is `VisualStudio2010BlueTheme`.

<!-- fork-guardrails:end -->

**[NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox)** is an open-source `v5.1.0` fork of [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock), and focused contributions are welcome! Here is everything you need to set up your environment, run tests, and open a pull request.

---

## Ways to Contribute

- **Star** the [NTLDR2/AvalonDox repository](https://github.com/NTLDR2/AvalonDox) (and upstream [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock))
- **Report fork bugs or roadmap feedback** via [NTLDR2/AvalonDox Issues](https://github.com/NTLDR2/AvalonDox/issues) with reproduction steps and Windows OS version
- **Submit pull requests** with focused bug fixes, tests, or documentation improvements
- **Improve documentation**: the Jekyll documentation site source lives in `documentation/` and deploys via `.github/workflows/docs.yml`. Follow the [Documentation Standards](#documentation-standards) below.

---

## Development Setup

### Prerequisites

- **OS:** Windows (required — WPF projects only build and run on Windows)
- **.NET SDKs & Targeting Packs:** **.NET Framework 4.8 Developer Pack** plus the **.NET 8.0 SDK** (the only SDK needed) (see `source/Directory.Build.props`)
- **IDE:** Visual Studio 2022 / 2026, JetBrains Rider, or any editor with C# and .NET CLI support

### Restore & Build

All warnings are treated as errors in CI (`TreatWarningsAsErrors` is enabled in `source/Directory.Build.props`, and `AvalonDox.Core` plus all component packages enforce `GenerateDocumentationFile` so public members must carry XML documentation comments).

```powershell
git clone https://github.com/NTLDR2/AvalonDox.git
cd AvalonDox

dotnet restore source/AvalonDox.sln
dotnet build source/AvalonDox.sln --configuration Release --no-restore --warnaserror
```

### Running Tests

{: .important }
> Always pass `-m:1` (single-threaded MSBuild execution), and build `source/AvalonDox.sln` in `Release` before passing `--no-build`. Multiple test targets use WPF STA threads on `.NET Framework 4.8`, which cannot execute in parallel safely.

#### 1. Fast Unit & Layout Regression Tests

Run the non-UI unit test suite first:

```powershell
dotnet test source/AvalonDox.sln --configuration Release --no-build --filter "Category!=FlaUI" -m:1
```

#### 2. FlaUI Desktop UI Automation Tests

FlaUI tests launch interactive WPF windows on `.NET Framework 4.8` and drive UIA3 mouse/keyboard input:

```powershell
dotnet test source/AvalonDox.sln --configuration Release --no-build --filter "Category=FlaUI" --framework net48 -m:1
```

---

## Pull Request Guidelines

1. **Fork** the repository and create a branch from `master`.
2. Keep each PR **focused** — one bug fix or feature per pull request.
3. Follow the existing **code style** enforced by `source/.editorconfig` (`root = true` hermetic isolation: tabs for indentation, UTF-8 without BOM, CRLF line endings via `.gitattributes`, no final newline `SA1518`, `#nullable disable` in legacy files where present, and complete XML doc comments on public/protected APIs).
4. Add or update **unit or FlaUI regression tests** in `source/AutomationTest/AvalonDoxTest/` for behavioral changes.
5. Verify that `dotnet build ... --warnaserror` succeeds with **zero warnings** and tests pass before opening the PR.

### Commit Message Format

```text
[Fix|Feature] #<IssueNumber> - [<Topic>] <What was done>
```

Examples:
- `[Fix] #696 - [Serializer] Relink LayoutAnchorGroup.PreviousContainer on layout restore`
- `[Fix] #683 - [Themes] VisualStudio2010-Blue theme supports ToggleDockingManager without Arc resources`

---

## Documentation Standards

These rules apply to every page under `documentation/`. They exist so that copy-pasted snippets build in a consumer project, and so that AI coding agents are not steered toward upstream packages, `System.Text.Json`, or out-of-band (OOB) BCL DLLs. `.github/scripts/Test-Docs.ps1` enforces the mechanical parts in CI.

### Assumed Consumer Project

Every snippet assumes the canonical consumer project from [Installation](getting-started/installation.md#canonical-consumer-project):

| Setting | Value |
|:--------|:------|
| Toolchain | .NET SDK 8.0+ (LTS) with the .NET Framework 4.8 targeting pack |
| App target | `<TargetFramework>net48</TargetFramework>` + `<UseWPF>true</UseWPF>` only |
| Language | `<LangVersion>12</LangVersion>`, `<Nullable>enable</Nullable>`, `<ImplicitUsings>disable</ImplicitUsings>` |
| AvalonDox references | `ProjectReference` to `source/Components/*/*.csproj`, or the documented local feed |
| MVVM framework | Caliburn.Micro `6.0.15-beta`+, with `AvalonDox.Mvvm` as the primitive layer |

### Snippet Rules

1. **C# 12 syntax** is the default (file-scoped namespaces, primary constructors, collection expressions, switch expressions, `using var`, nullable annotations). All of these compile for `net48` with `LangVersion` 12.
2. **Avoid features that need runtime types or runtime support `net48` lacks:** positional `record`s and `init` accessors (`IsExternalInit`), `required` members, the index/range operators `^` and `..`, default and static abstract interface members, and `IAsyncEnumerable<T>` / `Span<T>`-targeted collection expressions (they need the banned OOB packages). Use a `sealed class` with get-only properties instead of a positional record. See the list in [Installation](getting-started/installation.md#canonical-consumer-project).
3. **Every C# snippet lists its `using` directives**, because implicit usings are disabled. Types the reader must write are either defined in the snippet or marked `// app-defined`.
4. **Every XAML snippet declares the prefixes it uses**: `xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"` for AvalonDox types (it maps `AvalonDox`, `AvalonDox.Layout`, `AvalonDox.Controls`, `AvalonDox.Converters`, `AvalonDox.Themes`, and the three theme root namespaces—default WPF presentation `xmlns` is intentionally not mapped; other namespaces, such as the `*.Themes` `ResourceKeys` namespaces, need a `clr-namespace` declaration), plus `cal:`, `i:` and so on as needed.
5. **Never show** `dotnet add package` or `Install-Package` commands for `Dirkster.AvalonDock*` packages, links to the upstream nuget.org package pages, floating `Microsoft.Extensions.*` versions, `System.Text.Json`, or `CommunityToolkit.Mvvm`. Point to [Installation](getting-started/installation.md) instead.
6. **Caliburn.Micro first.** Any snippet with ViewModels uses Caliburn.Micro 6 (`Screen`, `Conductor<T>`, `SimpleContainer`). Code-behind and `Microsoft.Extensions.DependencyInjection` variants are labelled as secondary paths.
7. **Samples are optional.** Core pages must not depend on reading a sample application. Mention sample apps only in a closing "See also" list.

### Fork Guardrails Block

Every page carries the same literal guardrails callout before its first H2, wrapped in `fork-guardrails:start` and `fork-guardrails:end` HTML comment markers (each on its own line). The canonical text lives in `documentation/_snippets/fork-guardrails.md` (folders that start with `_` are not published). Do not edit a page's copy by hand. Edit the canonical file, then run:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .github\scripts\Test-Docs.ps1 -FixGuardrails
```

### Fork Attribution Badges

Use one of exactly three labels when a heading or table row needs fork-vs-upstream attribution, instead of long inline attribution sentences:

| Label | Meaning | Markup |
|:------|:--------|:-------|
| Fork-only | Exists only in NTLDR2/AvalonDox | `<span class="label label-purple">Fork-only</span>` |
| Changed in fork | Exists upstream but behaves or is named differently here | `<span class="label label-yellow">Changed in fork</span>` |
| Upstream v5 | Introduced by upstream Dirkster99 v5.x and unchanged here | `<span class="label label-blue">Upstream v5</span>` |

### Source Pointers (`**Source:**`)

Under H2 sections that document shipped engine, API, theme, or architectural behavior, include a single-line repo-relative pointer directly below the heading (for example, `**Source:** \`source/Components/AvalonDox/Controls/TabControlEx.cs\``). Skip `**Source:**` lines on TOC/meta/`See Also` headings and purely consumer-authored ViewModel/Bootstrapper headings. `Test-Docs.ps1` verifies every cited `source/...` path exists on disk (`SOURCE-PATH`).

### Links

Write cross-links as relative Markdown links (`[MVVM](../guides/mvvm.md)`); `jekyll-relative-links` rewrites them for the published site. Never use the legacy {% raw %}`{{ site.baseurl }}{% link %}`{% endraw %} form (`Test-Docs.ps1 -Strict` rejects `LIQUID-LINK` in CI).

### Lint Locally

```powershell
# Windows PowerShell 5.1
powershell -NoProfile -ExecutionPolicy Bypass -File .github\scripts\Test-Docs.ps1

# PowerShell 7+ (Windows, Linux, macOS; this is what CI runs)
pwsh ./.github/scripts/Test-Docs.ps1

# Fail on warnings too (LIQUID-LINK, ANCHOR, XMLNS)
pwsh ./.github/scripts/Test-Docs.ps1 -Strict
```

Use `<!-- docs-lint:allow reason="..." -->` ... `<!-- docs-lint:end -->` around content that must show a forbidden pattern on purpose, such as a v4 "Before" snippet or the single nuget.org warning on the Installation page.

---

## Code Quality Standards

When `EnableAvalonDoxAnalyzers` is `true` (default in `source/Directory.Build.props`; pass `-p:EnableAvalonDoxAnalyzers=false` only for offline/air-gapped host builds), projects in `source/` run static analysis during compilation:

- **StyleCop.Analyzers** *(projects whose name does not contain `Test`)* — formatting, ordering, and XML documentation rules
- **Microsoft.CodeAnalysis.NetAnalyzers** (`10.0.404`) — .NET API and performance guidelines
- **SonarAnalyzer.CSharp** — reliability and maintainability rules
- **Microsoft.CodeAnalysis.Metrics** (`source/CodeMetricsConfig.txt`) — code complexity metrics
- **`TreatWarningsAsErrors`** — globally enabled in `source/Directory.Build.props`

---

## License

By contributing to AvalonDox, you agree that your contributions will be licensed under the project's [Microsoft Public License (Ms-PL)](https://github.com/NTLDR2/AvalonDox/blob/master/LICENSE).
