---
title: Building from Source
layout: default
parent: Getting Started
nav_order: 3
description: "Clone, compile, pack local NuGet artifacts, and run tests for AvalonDox from source code."
---

# Building from Source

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

This guide covers cloning the repository, compiling the 8 shipped component libraries (or the full solution), packing local `.nupkg` artifacts, and running the automated test suites on Windows.

---

## Prerequisites

- **OS:** Windows (WPF projects only build and execute on Windows)
- **.NET SDKs & Targeting Packs:** **.NET Framework 4.8 Developer Pack** plus the **.NET 8.0 SDK** (`LangVersion` is 12 in `source/Directory.Build.props`)
- **IDE:** Visual Studio 2022 / 2026, JetBrains Rider, or VS Code with .NET CLI support

---

## Clone, Build & Pack

```powershell
git clone https://github.com/NTLDR2/AvalonDox.git
cd AvalonDox

# Build only the 8 shipped component libraries (fast, no sample or test projects):
dotnet build source/AvalonDox.Components.slnf --configuration Release --warnaserror

# Or restore and build the full 14-project solution:
dotnet restore source/AvalonDox.sln
dotnet build source/AvalonDox.sln --configuration Release --no-restore --warnaserror
```

### Produce Local `.nupkg` & `.snupkg` Artifacts

To pack the 8 component libraries into a local NuGet folder (`AvalonDox*.5.1.1.nupkg` and `.snupkg` symbol packages embedding `LICENSE`, `README.md`, `ATTRIBUTION.md`, and XML IntelliSense docs; see [Installation, Path 2](installation.md#path-2-local-nuget-feed-alternative)):

```powershell
dotnet pack source/AvalonDox.Components.slnf --configuration Release --output artifacts/nuget
```

{: .note }
> `TreatWarningsAsErrors` is enabled globally in `source/Directory.Build.props`, and CI builds with `--warnaserror`. Every `public` and `protected` member in the 8 component projects requires XML documentation comments (`GenerateDocumentationFile=true`). Pass `-p:EnableAvalonDoxAnalyzers=false` if an air-gapped build environment needs to skip Roslyn analyzer `PackageReference`s.

---

## Run Tests

{: .important }
> Tests **must** run single-threaded (`-m:1`) because WPF requires STA threads on `.NET Framework 4.8`, which cannot run in parallel without cross-window interference. Build `source/AvalonDox.sln` in `Release` before passing `--no-build`.

| Suite | Command | Description |
|:------|:--------|:------------|
| **Unit & STA Layout Tests** | `dotnet test source/AvalonDox.sln --configuration Release --no-build --filter "Category!=FlaUI" -m:1` | Fast unit, XML serialization, DI, MVVM, theme-freeze, and STA layout regression tests on `net48` |
| **FlaUI Desktop UI Tests** | `dotnet test source/AvalonDox.sln --configuration Release --no-build --filter "Category=FlaUI" --framework net48 -m:1` | Interactive desktop UIA3 tests automating drag-and-drop, floating windows, and toggle-dock gestures on `net48` |

---

## Repository & Solution Structure

```text
<repo-root>/
├── NuGet.Config                                # Maps Microsoft.Extensions.DependencyInjection* [2.1.1] to source/vendor/nuget
├── .gitattributes                              # Enforces CRLF line endings across text files
├── LICENSE                                     # Microsoft Public License (Ms-PL)
├── ATTRIBUTION.md                              # Upstream lineage & contributor credits (packed into every .nupkg)
└── source/
    ├── AvalonDox.sln                          # Full Visual Studio / dotnet CLI solution (14 projects)
    ├── AvalonDox.Components.slnf              # Components-only solution filter (8 shipped library projects)
    ├── Directory.Build.props                   # TFMs (net48 / netstandard2.0), LangVersion 12, CPM isolation, analyzers
    ├── Directory.Build.targets                 # Root-stopping MSBuild targets barrier for vendored builds
    ├── .editorconfig                           # Hermetic (root = true) formatting & StyleCop rules (tabs, CRLF)
    ├── CodeMetricsConfig.txt                   # Roslyn maintainability / coupling metric thresholds
    ├── vendor/nuget/                           # Vendored signed Microsoft.Extensions.DependencyInjection* 2.1.1 .nupkgs
    ├── Components/                             # 8 shipped library projects (see Concepts -> Source Code Map)
    │   ├── AvalonDox/                         # Main WPF docking library (DockingManager, ToggleDockingManager, GenericTheme)
    │   ├── AvalonDox.Core/                    # UI-agnostic interfaces, enums, and 17 serialization DTOs (netstandard2.0)
    │   ├── AvalonDox.Mvvm/                    # Zero-dependency MVVM base classes & DockLayoutService (netstandard2.0)
    │   ├── AvalonDox.DependencyInjection/     # IServiceCollection & DockLayoutBuilder extensions (netstandard2.0)
    │   ├── AvalonDox.Serializer.Xml/          # XML layout serializer (netstandard2.0)
    │   ├── AvalonDox.Themes.Type1Legacy/      # Classic URI themes (Aero, Expression Dark/Light, Metro, VisualStudio2010-Blue)
    │   ├── AvalonDox.Themes.Type2Hybrid/      # DictionaryTheme Visual Studio 2013 Dark, Light & Blue themes
    │   └── AvalonDox.Themes.Type3New/         # VsTheme Visual Studio 2015, 2022 & 2026 themes + .vstheme / JSON loader
    ├── AutomationTest/                         # NUnit unit, STA, and FlaUI UIA3 test project
    ├── AvalonDoxCodeApp/                      # Sample project
    ├── CaliburnDockTestApp/                    # Sample project
    ├── ExperimentalTestApp/                    # Sample project
    ├── FrameWorklessMVVMTestApp/               # Sample project
    └── TestApp/                                # FlaUI target executable
```

---

## Code Quality Analyzers

When `EnableAvalonDoxAnalyzers` is `true` (the default in `source/Directory.Build.props`), projects run:
- **StyleCop.Analyzers** *(non-`Test` projects)* — formatting and XML documentation rules
- **Microsoft.CodeAnalysis.NetAnalyzers** (`10.0.404`) — .NET design and performance rules
- **SonarAnalyzer.CSharp** — code reliability and maintainability checks
- **Microsoft.CodeAnalysis.Metrics** (`source/CodeMetricsConfig.txt`) — maintainability and coupling checks

See [Source Code Map](../concepts/source-code-map.md) for a file-by-file tour of `source/Components/`, and [Contributing](../contributing.md) for pull request, commit message, and documentation standards.
