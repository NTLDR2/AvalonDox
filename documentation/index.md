---
title: Home
layout: home
nav_order: 1
description: "AvalonDock — A powerful WPF docking layout library for building Visual Studio, VS Code, and Rider-like interfaces."
permalink: /
---

# AvalonDock v5.1.0 (NTLDR2 Fork)
{: .fs-9 }

A powerful WPF Document and Tool Window layout container for building Visual Studio, VS Code, and JetBrains Rider-like docking interfaces — hardened strictly for `.NET Framework 4.8` (`net48`) and `.NET Standard 2.0` (`netstandard2.0`) with zero `System.Text.Json` dependencies.
{: .fs-6 .fw-300 }

[Get Started](getting-started/index.md){: .btn .btn-primary .fs-5 .mb-4 .mb-md-0 .mr-2 }
[View Fork on GitHub](https://github.com/NTLDR2/AvalonDock){: .btn .fs-5 .mb-4 .mb-md-0 .mr-2 }
[Upstream (Dirkster99)](https://github.com/Dirkster99/AvalonDock){: .btn .fs-5 .mb-4 .mb-md-0 }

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

---

## What is AvalonDock?

AvalonDock is a mature WPF docking layout system for arranging tabbed documents and dockable tool windows. Version 5 modernizes the framework with a modular package architecture, first-class MVVM and `Microsoft.Extensions.DependencyInjection` support, a VS Code / Rider-style `ToggleDockingManager` sidebar control, DTO-based XML layout serialization with zero third-party serializer dependencies, standalone detached top-level tool windows, and Visual Studio 2013–2026 `.vstheme` / JSON themes.

{: .important }
> <span class="label label-yellow">Changed in fork</span> This site documents **[NTLDR2/AvalonDock](https://github.com/NTLDR2/AvalonDock) (`v5.1.0`)**, a hardened `net48`-only WPF fork of [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock) shipping **8 zero-`System.Text.Json`, zero-OOB component libraries** with first-class **Caliburn.Micro `6.0.15-beta`+** guidance. See [Fork Differences](fork-differences.md) for the complete comparison and [Source Code Map](concepts/source-code-map.md) for the engine atlas.

![AvalonDock v5 ToggleDockingManager](images/AvalonDockCodeApp_Dark_Welcome.png)

AvalonDock is used by [many open source and commercial projects](https://github.com/search?p=4&q=%22dirkster.avalondock%22&type=Code), including [Stride](https://github.com/stride3d/stride) (game engine), [Optick](https://github.com/bombomby/optick) (profiler), [RoslynPad](https://github.com/roslynpad/roslynpad) (C# editor), [WpfDesigner](https://github.com/icsharpcode/WpfDesigner) (SharpDevelop WPF designer), [DaxStudio](https://github.com/DaxStudio/DaxStudio) (DAX query tool), [Macad3D](https://github.com/Macad3D/Macad3D) (3D CAD), [Edi](https://dirkster99.github.io/Edi/) (text editor IDE), and Microsoft's [Profile Explorer](https://github.com/microsoft/profile-explorer).

---

## Key Features

| Feature | Description |
|:--------|:------------|
| **Classic & Toggle Docking** | Choose between classic Visual Studio-style `DockingManager` (auto-hide flyouts) or VS Code / Rider-style `ToggleDockingManager` (6-zone sidebar buttons). |
| **Tabbed Documents** | Organize documents in tabbed groups, split horizontally or vertically, with optional tab icons and overflow menus. |
| **Floating & Standalone Windows** | Tear off panels into owned floating windows or detach tool windows into independent top-level OS windows with taskbar entries. |
| **DTO Layout Serialization** | Save and restore layouts via XML (`XmlLayoutSerializer`) with backward-compatible reading of v4 XML layouts and extensible `LayoutSerializerBase` DTO hooks. |
| **First-Class MVVM** | Bind view-model trees via first-class **Caliburn.Micro `6.0.15-beta`+** integration (`Screen`, `Conductor<T>`, `SimpleContainer`) over zero-dependency `AvalonDock.Mvvm` (`DockableBase`, `ToolboxBase`, `DockLayoutService`). |
| **Dependency Injection** | Register `IDockLayoutService` and toolboxes in Caliburn.Micro's `SimpleContainer` (primary) or via `AvalonDock.DependencyInjection` (`Microsoft.Extensions.DependencyInjection` pinned to `[2.1.1]`). |
| **3 Theme Category Packages + `GenericTheme`** | `Type3New` (VS 2015, 2022 & 2026 Dark/Light/Blue + `.vstheme`/JSON loader), `Type2Hybrid` (VS 2013 Dark/Light/Blue), and `Type1Legacy` (`VisualStudio2010-Blue`, `Expression` Dark & Light, `Metro`, `Aero`), plus `GenericTheme` built into `AvalonDock` (`AvalonDock.Themes.Type1Legacy` namespace) — 18 built-in themes with live runtime switching. |
| **Focused `.NET Framework 4.8` & `netstandard2.0` Targets** | Targets `.NET Framework 4.8` (`net48`) across all WPF controls, themes, samples, and test suites (Windows 7 SP1 through Windows 11 with zero `System.Text.Json` dependencies), plus `netstandard2.0` core/MVVM/DI/serializer packages. |

---

## Quick Example

```xml
<Window x:Class="MyApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDock="https://github.com/NTLDR2/AvalonDock">

    <avalonDock:DockingManager>
        <avalonDock:DockingManager.Theme>
            <avalonDock:VS2026DarkTheme />
        </avalonDock:DockingManager.Theme>

        <avalonDock:LayoutRoot>
            <avalonDock:LayoutPanel Orientation="Horizontal">
                <avalonDock:LayoutAnchorablePane DockWidth="250">
                    <avalonDock:LayoutAnchorable Title="Solution Explorer"
                                                  ContentId="solutionExplorer">
                        <TextBlock Text="Explorer content here" />
                    </avalonDock:LayoutAnchorable>
                </avalonDock:LayoutAnchorablePane>

                <avalonDock:LayoutDocumentPane>
                    <avalonDock:LayoutDocument Title="Document1.txt"
                                               ContentId="doc1">
                        <TextBox Text="Document content here" AcceptsReturn="True" />
                    </avalonDock:LayoutDocument>
                </avalonDock:LayoutDocumentPane>
            </avalonDock:LayoutPanel>
        </avalonDock:LayoutRoot>
    </avalonDock:DockingManager>
</Window>
```

This XAML needs references to the `AvalonDock` and `AvalonDock.Themes.Type3New` projects (for `VS2026DarkTheme`). See [Installation](getting-started/installation.md) and the [Quick Start](getting-started/quick-start.md).

---

## Component Libraries & Package IDs (`NTLDR2 Fork v5.1.0`)

This fork builds **8 modular libraries** (all with embedded XML IntelliSense documentation, zero `System.Text.Json` references, and zero Microsoft OOB BCL dependencies). The package IDs keep the `Dirkster.AvalonDock*` prefix and the upstream version `5.1.0` until the planned `AvalonDox` rebrand. **The fork is not published on nuget.org.** Reference the projects under `source/Components/` or pack a local feed, as described in [Installation](getting-started/installation.md). Installing these IDs from nuget.org pulls the upstream Dirkster99 packages.

### Core, MVVM & Dependency Injection

| Library (package ID) | Target | Description |
|:---------------------|:-------|:------------|
| `AvalonDock` (`Dirkster.AvalonDock`) | `net48` | Main WPF docking controls (`DockingManager`, `ToggleDockingManager`, layout model, generic theme) |
| `AvalonDock.Core` (`Dirkster.AvalonDock.Core`) | `netstandard2.0` | UI-agnostic interfaces (`IDockable`, `IRootDock`, `IToolbox`, `IDockLayoutService`), enums, and DTO contracts |
| `AvalonDock.Mvvm` (`Dirkster.AvalonDock.Mvvm`) | `netstandard2.0` | MVVM base classes (`DockableBase`, `ToolboxBase`, `DockLayoutService`, `SideToggleManager`) with zero external dependencies |
| `AvalonDock.DependencyInjection` (`Dirkster.AvalonDock.DependencyInjection`) | `netstandard2.0` | `IServiceCollection` builder extensions (`AddDockLayoutService`, `DockLayoutBuilder`, `DockingOptions`, `ToggleDockOptions`). Pins `Microsoft.Extensions.DependencyInjection` and `.Abstractions` to exactly `[2.1.1]` (zero OOB dependencies) |

### Layout Serializer

| Library (package ID) | Target | Description |
|:---------------------|:-------|:------------|
| `AvalonDock.Serializer.Xml` (`Dirkster.AvalonDock.Serializer.Xml`) | `netstandard2.0` | XML layout persistence (`XmlLayoutSerializer`) with backward-compatible v4 layout loading and zero external dependencies |

### Theme Category Packages

| Library (package ID) | Variants | Description |
|:---------------------|:---------|:------------|
| `AvalonDock.Themes.Type3New` (`Dirkster.AvalonDock.Themes.Type3New`) | VS2015, VS2022, VS2026 (Dark, Light, Blue) | `VsTheme : DictionaryTheme` Visual Studio 2015/2022/2026 themes plus `.vstheme`, `.vstheme.gz`, and zero-dependency VS2026 JSON loading (`AvalonDock.Themes.Type3New`) |
| `AvalonDock.Themes.Type2Hybrid` (`Dirkster.AvalonDock.Themes.Type2Hybrid`) | Dark, Light, Blue | `DictionaryTheme` flat Visual Studio 2013 themes (`Vs2013DarkTheme`, `Vs2013LightTheme`, `Vs2013BlueTheme` in `AvalonDock.Themes.Type2Hybrid`). Requires `AvalonDock.Themes.Type3New` |
| `AvalonDock.Themes.Type1Legacy` (`Dirkster.AvalonDock.Themes.Type1Legacy`) | VisualStudio2010-Blue, Expression Dark/Light, Metro, Aero | Classic URI-based `Theme` subclasses (`VisualStudio2010BlueTheme`, `ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, `AeroTheme` in `AvalonDock.Themes.Type1Legacy`) |

---

## Platform Support

| Target Framework | Status | Introduced In / Scope |
|:-----------------|:-------|:----------------------|
| `.NET Framework 4.8` (`net48`) | ✅ Supported | **Exclusive desktop WPF target in `NTLDR2 Fork v5.1.0`** (supported since `Upstream v5.0.0`, Win7 SP1 64-bit – Win11) |
| `.NET Standard 2.0` (`netstandard2.0`) | ✅ Supported | UI-agnostic packages (`Core`, `Mvvm`, `DependencyInjection`, `Serializer.Xml`) since `Upstream v5.0.0` |
| `.NET 8`–`.NET 11` (`net8.0-windows`..`net11.0-windows`) | Upstream only | `NTLDR2 Fork v5.1.0` targets `net48` strictly on WPF assemblies (`Upstream v5.0.2`–`v5.1.0` additionally ships `net8.0-windows`–`net11.0-windows` builds) |

{: .note }
> `Dirkster.AvalonDock` and `Dirkster.AvalonDock.Themes.*` are WPF libraries targeting `.NET Framework 4.8` (`net48`) on Windows. Your UI-agnostic ViewModel and service projects can reference `Dirkster.AvalonDock.Core`, `Dirkster.AvalonDock.Mvvm`, `Dirkster.AvalonDock.DependencyInjection`, and `Dirkster.AvalonDock.Serializer.Xml` via `netstandard2.0` without a WPF dependency.

---

## Upgrading from v4?

If you are migrating from AvalonDock v4.x, read [Fork Differences](fork-differences.md), the [Migration Guide](migration/index.md), and [Breaking Changes](migration/breaking-changes.md).

---

## License

AvalonDock is licensed under the [Microsoft Public License (Ms-PL)](https://github.com/NTLDR2/AvalonDock/blob/master/LICENSE) (forked from [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock)) and is free for both commercial and open source use.
