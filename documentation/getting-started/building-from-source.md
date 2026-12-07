---
title: Building from Source
layout: default
parent: Getting Started
nav_order: 3
description: "Clone, compile, pack local NuGet artifacts, and run tests for AvalonDock from source code."
---

# Building from Source

<!-- fork-guardrails:start -->

{: .warning }
> **Fork guardrails: NTLDR2/AvalonDock `v5.1.0`.** Read these before copying code from this page.
>
> - **App target:** WPF on `net48` only (`<TargetFramework>net48</TargetFramework>`, `<UseWPF>true</UseWPF>`), built with the .NET SDK 8.0+ and `<LangVersion>12</LangVersion>`. There are no `net8.0-windows`+ builds.
> - **Consume from source, never from nuget.org.** Use a `ProjectReference` to `source/Components/*/*.csproj`, or a local feed packed from this repository. `dotnet add package Dirkster.AvalonDock*` against nuget.org resolves the **upstream** Dirkster99 packages. See `documentation/getting-started/installation.md`.
> - **No `System.Text.Json` and no Microsoft out-of-band (OOB) BCL packages.** Do not add `System.Text.Json`, `System.Memory`, `System.Threading.Tasks.Extensions`, `Microsoft.Bcl.*`, or newer `Microsoft.Extensions.*` packages.
> - **`Microsoft.Extensions.DependencyInjection` and `.Abstractions` are pinned to exactly `[2.1.1]`.** Never float or upgrade them.
> - **XAML namespace:** `xmlns:avalonDock="https://github.com/NTLDR2/AvalonDock"`. The `Dirkster99` URI does not resolve in this fork.
> - **MVVM:** Caliburn.Micro `6.0.15-beta`+ is the application framework, and `AvalonDock.Mvvm` is the primitive layer underneath it. Do not use `CommunityToolkit.Mvvm`.
> - **Removed in this fork:** `Serializer.Json`, `Themes.Arc`, `Mvvm.CommunityToolkit`. `VS2010Theme` is now `VisualStudio2010BlueTheme`.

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
git clone https://github.com/NTLDR2/AvalonDock.git
cd AvalonDock

# Build only the 8 shipped component libraries (fast, no sample or test projects):
dotnet build source/AvalonDock.Components.slnf --configuration Release --warnaserror

# Or restore and build the full 14-project solution:
dotnet restore source/AvalonDock.sln
dotnet build source/AvalonDock.sln --configuration Release --no-restore --warnaserror
```

### Produce Local `.nupkg` Artifacts

To pack the 8 component libraries into a local NuGet folder (using a distinct version suffix so NuGet never confuses them with upstream `5.1.0` packages; see [Installation, Path 2](installation.md#path-2-local-nuget-feed-alternative)):

```powershell
dotnet pack source/AvalonDock.Components.slnf --configuration Release --version-suffix ntldr2 --output artifacts/nuget
```

{: .note }
> `TreatWarningsAsErrors` is enabled globally in `source/Directory.Build.props`, and CI builds with `--warnaserror`. Every `public` and `protected` member in the 8 component projects requires XML documentation comments (`GenerateDocumentationFile=true`). Pass `-p:EnableAvalonDockAnalyzers=false` if an air-gapped build environment needs to skip Roslyn analyzer `PackageReference`s.

---

## Run Tests

{: .important }
> Tests **must** run single-threaded (`-m:1`) because WPF requires STA threads on `.NET Framework 4.8`, which cannot run in parallel without cross-window interference. Build `source/AvalonDock.sln` in `Release` before passing `--no-build`.

| Suite | Command | Description |
|:------|:--------|:------------|
| **Unit & STA Layout Tests** | `dotnet test source/AvalonDock.sln --configuration Release --no-build --filter "Category!=FlaUI" -m:1` | Fast unit, XML serialization, DI, MVVM, theme-freeze, and STA layout regression tests on `net48` |
| **FlaUI Desktop UI Tests** | `dotnet test source/AvalonDock.sln --configuration Release --no-build --filter "Category=FlaUI" --framework net48 -m:1` | Interactive desktop UIA3 tests automating drag-and-drop, floating windows, and toggle-dock gestures on `net48` |

---

## Repository & Solution Structure

```text
<repo-root>/
├── NuGet.Config                                # Maps Microsoft.Extensions.DependencyInjection* [2.1.1] to source/vendor/nuget
├── .gitattributes                              # Enforces CRLF line endings across text files
├── LICENSE                                     # Microsoft Public License (Ms-PL)
└── source/
    ├── AvalonDock.sln                          # Full Visual Studio / dotnet CLI solution (14 projects)
    ├── AvalonDock.Components.slnf              # Components-only solution filter (8 shipped library projects)
    ├── Directory.Build.props                   # TFMs (net48 / netstandard2.0), LangVersion 12, CPM isolation, analyzers
    ├── Directory.Build.targets                 # Root-stopping MSBuild targets barrier for vendored builds
    ├── .editorconfig                           # Hermetic (root = true) formatting & StyleCop rules (tabs, CRLF)
    ├── CodeMetricsConfig.txt                   # Roslyn maintainability / coupling metric thresholds
    ├── vendor/nuget/                           # Vendored signed Microsoft.Extensions.DependencyInjection* 2.1.1 .nupkgs
    ├── Components/                             # 8 shipped library projects (see Concepts -> Source Code Map)
    │   ├── AvalonDock/                         # Main WPF docking library (DockingManager, ToggleDockingManager, GenericTheme)
    │   ├── AvalonDock.Core/                    # UI-agnostic interfaces, enums, and 17 serialization DTOs (netstandard2.0)
    │   ├── AvalonDock.Mvvm/                    # Zero-dependency MVVM base classes & DockLayoutService (netstandard2.0)
    │   ├── AvalonDock.DependencyInjection/     # IServiceCollection & DockLayoutBuilder extensions (netstandard2.0)
    │   ├── AvalonDock.Serializer.Xml/          # XML layout serializer (netstandard2.0)
    │   ├── AvalonDock.Themes.Type1Legacy/      # Classic URI themes (Aero, Expression Dark/Light, Metro, VisualStudio2010-Blue)
    │   ├── AvalonDock.Themes.Type2Hybrid/      # DictionaryTheme Visual Studio 2013 Dark, Light & Blue themes
    │   └── AvalonDock.Themes.Type3New/         # VsTheme Visual Studio 2015, 2022 & 2026 themes + .vstheme / JSON loader
    ├── AutomationTest/                         # NUnit unit, STA, and FlaUI UIA3 test project
    ├── AvalonDockCodeApp/                      # Sample project
    ├── CaliburnDockTestApp/                    # Sample project
    ├── ExperimentalTestApp/                    # Sample project
    ├── FrameWorklessMVVMTestApp/               # Sample project
    └── TestApp/                                # FlaUI target executable
```

---

## Code Quality Analyzers

When `EnableAvalonDockAnalyzers` is `true` (the default in `source/Directory.Build.props`), projects run:
- **StyleCop.Analyzers** *(non-`Test` projects)* — formatting and XML documentation rules
- **Microsoft.CodeAnalysis.NetAnalyzers** (`10.0.404`) — .NET design and performance rules
- **SonarAnalyzer.CSharp** — code reliability and maintainability checks
- **Microsoft.CodeAnalysis.Metrics** (`source/CodeMetricsConfig.txt`) — maintainability and coupling checks

See [Source Code Map](../concepts/source-code-map.md) for a file-by-file tour of `source/Components/`, and [Contributing](../contributing.md) for pull request, commit message, and documentation standards.
