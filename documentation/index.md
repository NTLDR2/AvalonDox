---
title: Home
layout: home
nav_order: 1
description: "AvalonDox — A powerful WPF docking layout library for building Visual Studio, VS Code, and Rider-like interfaces."
permalink: /
---

# AvalonDox v5.1.1
{: .fs-9 }

A powerful WPF Document and Tool Window layout container for building Visual Studio, VS Code, and JetBrains Rider-like docking interfaces — hardened strictly for `.NET Framework 4.8` (`net48`) and `.NET Standard 2.0` (`netstandard2.0`) with zero `System.Text.Json` dependencies.
{: .fs-6 .fw-300 }

[Get Started](getting-started/index.md){: .btn .btn-primary .fs-5 .mb-4 .mb-md-0 .mr-2 }
[NuGet (AvalonDox)](https://www.nuget.org/packages?q=AvalonDox){: .btn .fs-5 .mb-4 .mb-md-0 .mr-2 }
[GitHub (NTLDR2/AvalonDox)](https://github.com/NTLDR2/AvalonDox){: .btn .fs-5 .mb-4 .mb-md-0 .mr-2 }
[Upstream (Dirkster99/AvalonDock)](https://github.com/Dirkster99/AvalonDock){: .btn .fs-5 .mb-4 .mb-md-0 }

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

---

## What is AvalonDox?

AvalonDox is a mature WPF docking layout system for arranging tabbed documents and dockable tool windows. Version 5 modernizes the framework with a modular package architecture, first-class MVVM and `Microsoft.Extensions.DependencyInjection` support, a VS Code / Rider-style `ToggleDockingManager` sidebar control, DTO-based XML layout serialization with zero third-party serializer dependencies, standalone detached top-level tool windows, and Visual Studio 2013–2026 `.vstheme` / JSON themes.

{: .important }
> <span class="label label-yellow">Changed in fork</span> This site documents **[NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox) (`v5.1.1`)**, a hardened `net48`-only WPF fork of [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock) shipping **8 zero-`System.Text.Json`, zero-OOB component libraries** on `nuget.org` (and for vendored `ProjectReference` integration) with first-class **Caliburn.Micro `6.0.15-beta`+** guidance. See [Fork Differences](fork-differences.md) for the complete comparison and [Source Code Map](concepts/source-code-map.md) for the engine atlas.

![AvalonDox v5 ToggleDockingManager](images/AvalonDoxCodeApp_Dark_Welcome.png)

Upstream `Dirkster99/AvalonDock` powers [many open source and commercial projects](https://github.com/search?p=4&q=%22dirkster.avalondock%22&type=Code), including [Stride](https://github.com/stride3d/stride) (game engine), [Optick](https://github.com/bombomby/optick) (profiler), [RoslynPad](https://github.com/roslynpad/roslynpad) (C# editor), [WpfDesigner](https://github.com/icsharpcode/WpfDesigner) (SharpDevelop WPF designer), [DaxStudio](https://github.com/DaxStudio/DaxStudio) (DAX query tool), [Macad3D](https://github.com/Macad3D/Macad3D) (3D CAD), [Edi](https://dirkster99.github.io/Edi/) (text editor IDE), and Microsoft's [Profile Explorer](https://github.com/microsoft/profile-explorer).

---

## Key Features

| Feature | Description |
|:--------|:------------|
| **Classic & Toggle Docking** | Choose between classic Visual Studio-style `DockingManager` (auto-hide flyouts) or VS Code / Rider-style `ToggleDockingManager` (6-zone sidebar buttons). |
| **Tabbed Documents** | Organize documents in tabbed groups, split horizontally or vertically, with optional tab icons and overflow menus. |
| **Floating & Standalone Windows** | Tear off panels into owned floating windows or detach tool windows into independent top-level OS windows with taskbar entries. |
| **DTO Layout Serialization** | Save and restore layouts via XML (`XmlLayoutSerializer`) with backward-compatible reading of v4 XML layouts and extensible `LayoutSerializerBase` DTO hooks. |
| **First-Class MVVM** | Bind view-model trees via first-class **Caliburn.Micro `6.0.15-beta`+** integration (`Screen`, `Conductor<T>`, `SimpleContainer`) over zero-dependency `AvalonDox.Mvvm` (`DockableBase`, `ToolboxBase`, `DockLayoutService`). |
| **Dependency Injection** | Register `IDockLayoutService` and toolboxes in Caliburn.Micro's `SimpleContainer` (primary) or via `AvalonDox.DependencyInjection` (`Microsoft.Extensions.DependencyInjection` pinned to `[2.1.1]`). |
| **3 Theme Category Packages + `GenericTheme`** | `Type3New` (VS 2015, 2022 & 2026 Dark/Light/Blue + `.vstheme`/JSON loader), `Type2Hybrid` (VS 2013 Dark/Light/Blue), and `Type1Legacy` (`VisualStudio2010-Blue`, `Expression` Dark & Light, `Metro`, `Aero`), plus `GenericTheme` built into `AvalonDox` (`AvalonDox.Themes.Type1Legacy` namespace) — 18 built-in themes with live runtime switching. |
| **Focused `.NET Framework 4.8` & `netstandard2.0` Targets** | Targets `.NET Framework 4.8` (`net48`) across all WPF controls, themes, samples, and test suites (Windows 7 SP1 through Windows 11 with zero `System.Text.Json` dependencies), plus `netstandard2.0` core/MVVM/DI/serializer packages. |

---

## Quick Example

```xml
<Window x:Class="MyApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager>
        <avalonDox:DockingManager.Theme>
            <avalonDox:VS2026DarkTheme />
        </avalonDox:DockingManager.Theme>

        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel Orientation="Horizontal">
                <avalonDox:LayoutAnchorablePane DockWidth="250">
                    <avalonDox:LayoutAnchorable Title="Solution Explorer"
                                                  ContentId="solutionExplorer">
                        <TextBlock Text="Explorer content here" />
                    </avalonDox:LayoutAnchorable>
                </avalonDox:LayoutAnchorablePane>

                <avalonDox:LayoutDocumentPane>
                    <avalonDox:LayoutDocument Title="Document1.txt"
                                               ContentId="doc1">
                        <TextBox Text="Document content here" AcceptsReturn="True" />
                    </avalonDox:LayoutDocument>
                </avalonDox:LayoutDocumentPane>
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</Window>
```

This XAML needs references to the `AvalonDox` and `AvalonDox.Themes.Type3New` projects (for `VS2026DarkTheme`). See [Installation](getting-started/installation.md) and the [Quick Start](getting-started/quick-start.md).

---

## Component Libraries & Package IDs (`AvalonDox v5.1.1`)

`AvalonDox` builds **8 modular libraries** with top-level `AvalonDox*` package IDs, assembly names, and root namespaces, signed with a dedicated RSA-2048 strong-name keypair (`PublicKeyToken=8450d0a5e6bfe430`, NGEN-ready on 32-bit and 64-bit `.NET Framework 4.8`), embedded XML IntelliSense documentation, `.snupkg` SourceLink symbols, zero `System.Text.Json` references, and zero Microsoft OOB BCL dependencies. **Install `AvalonDox*` (`5.1.1`) directly from `nuget.org`** (never `Dirkster.AvalonDock*`, which resolves the separate upstream library), reference the projects under `source/Components/` from vendored source, or consume packed `.nupkg` artifacts from a local feed, as described in [Installation](getting-started/installation.md).

### Core, MVVM & Dependency Injection

| Library (package ID) | NuGet | Target | Description |
|:---------------------|:------|:-------|:------------|
| [`AvalonDox`](https://www.nuget.org/packages/AvalonDox) | [![NuGet](https://badgen.net/nuget/v/AvalonDox)](https://www.nuget.org/packages/AvalonDox) | `net48` | Main WPF docking controls (`DockingManager`, `ToggleDockingManager`, layout model, generic theme) |
| [`AvalonDox.Core`](https://www.nuget.org/packages/AvalonDox.Core) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.Core)](https://www.nuget.org/packages/AvalonDox.Core) | `netstandard2.0` | UI-agnostic interfaces (`IDockable`, `IRootDock`, `IToolbox`, `IDockLayoutService`), enums, and DTO contracts |
| [`AvalonDox.Mvvm`](https://www.nuget.org/packages/AvalonDox.Mvvm) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.Mvvm)](https://www.nuget.org/packages/AvalonDox.Mvvm) | `netstandard2.0` | MVVM base classes (`DockableBase`, `ToolboxBase`, `DockLayoutService`, `SideToggleManager`) with zero external dependencies |
| [`AvalonDox.DependencyInjection`](https://www.nuget.org/packages/AvalonDox.DependencyInjection) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.DependencyInjection)](https://www.nuget.org/packages/AvalonDox.DependencyInjection) | `netstandard2.0` | `IServiceCollection` builder extensions (`AddDockLayoutService`, `DockLayoutBuilder`, `DockingOptions`, `ToggleDockOptions`). Pins `Microsoft.Extensions.DependencyInjection` and `.Abstractions` to exactly `[2.1.1]` (zero OOB dependencies) |

### Layout Serializer

| Library (package ID) | NuGet | Target | Description |
|:---------------------|:------|:-------|:------------|
| [`AvalonDox.Serializer.Xml`](https://www.nuget.org/packages/AvalonDox.Serializer.Xml) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.Serializer.Xml)](https://www.nuget.org/packages/AvalonDox.Serializer.Xml) | `netstandard2.0` | XML layout persistence (`XmlLayoutSerializer`) with backward-compatible v4 layout loading and zero external dependencies |

### Theme Category Packages

| Library (package ID) | NuGet | Variants | Description |
|:---------------------|:------|:---------|:------------|
| [`AvalonDox.Themes.Type3New`](https://www.nuget.org/packages/AvalonDox.Themes.Type3New) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.Themes.Type3New)](https://www.nuget.org/packages/AvalonDox.Themes.Type3New) | VS2015, VS2022, VS2026 (Dark, Light, Blue) | `VsTheme : DictionaryTheme` Visual Studio 2015/2022/2026 themes plus `.vstheme`, `.vstheme.gz`, and zero-dependency VS2026 JSON loading (`AvalonDox.Themes.Type3New`) |
| [`AvalonDox.Themes.Type2Hybrid`](https://www.nuget.org/packages/AvalonDox.Themes.Type2Hybrid) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.Themes.Type2Hybrid)](https://www.nuget.org/packages/AvalonDox.Themes.Type2Hybrid) | Dark, Light, Blue | `DictionaryTheme` flat Visual Studio 2013 themes (`Vs2013DarkTheme`, `Vs2013LightTheme`, `Vs2013BlueTheme` in `AvalonDox.Themes.Type2Hybrid`). Requires `AvalonDox.Themes.Type3New` |
| [`AvalonDox.Themes.Type1Legacy`](https://www.nuget.org/packages/AvalonDox.Themes.Type1Legacy) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.Themes.Type1Legacy)](https://www.nuget.org/packages/AvalonDox.Themes.Type1Legacy) | VisualStudio2010-Blue, Expression Dark/Light, Metro, Aero | Classic URI-based `Theme` subclasses (`VisualStudio2010BlueTheme`, `ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, `AeroTheme` in `AvalonDox.Themes.Type1Legacy`) |

---

## Platform Support

| Target Framework | Status | Introduced In / Scope |
|:-----------------|:-------|:----------------------|
| `.NET Framework 4.8` (`net48`) | ✅ Supported | **Exclusive desktop WPF target in `NTLDR2 Fork v5.1.1`** (supported since `Upstream v5.0.0`, Win7 SP1 64-bit – Win11) |
| `.NET Standard 2.0` (`netstandard2.0`) | ✅ Supported | UI-agnostic packages (`Core`, `Mvvm`, `DependencyInjection`, `Serializer.Xml`) since `Upstream v5.0.0` |
| `.NET 8`–`.NET 11` (`net8.0-windows`..`net11.0-windows`) | Upstream only | `NTLDR2 Fork v5.1.1` targets `net48` strictly on WPF assemblies (`Upstream v5.0.2`–`v5.1.0` additionally ships `net8.0-windows`–`net11.0-windows` builds) |

{: .note }
> `AvalonDox` and `AvalonDox.Themes.*` are WPF libraries targeting `.NET Framework 4.8` (`net48`) on Windows. Your UI-agnostic ViewModel and service projects can reference `AvalonDox.Core`, `AvalonDox.Mvvm`, `AvalonDox.DependencyInjection`, and `AvalonDox.Serializer.Xml` via `netstandard2.0` without a WPF dependency.

---

## Upgrading from v4?

If you are migrating from AvalonDock v4.x, read [Fork Differences](fork-differences.md), the [Migration Guide](migration/index.md), and [Breaking Changes](migration/breaking-changes.md).

---

## Attribution & License

`AvalonDox` is a specialized `.NET Framework 4.8` WPF fork of **[Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock)**, maintained upstream by **Dirk Bahle (`Dirkster99`)** with foundational contributions by original creator **Adolfo Marinucci**, **Xceed Software Inc.**, **Stefan Kneidl (`sharpSteff`)**, **Lex Li (`lextm`)**, **Liu Xiaoqing (`LyonJack`)**, **Noisrev**, **Dmitry Vodich**, **Marco Konijnenburg**, **Benny Bürger**, **Benjamin Buchfink (`Khaos`)**, **Andrey Makoldin**, and the open-source community. See [ATTRIBUTION.md](https://github.com/NTLDR2/AvalonDox/blob/master/ATTRIBUTION.md) for complete credits.

AvalonDox is licensed under the [Microsoft Public License (Ms-PL)](https://github.com/NTLDR2/AvalonDox/blob/master/LICENSE) and is free for both commercial and open source use.
