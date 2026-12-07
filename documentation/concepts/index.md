---
title: Concepts
layout: default
nav_order: 3
has_children: true
description: "Core architecture, layout tree model, dockable content types, and windowing modes in AvalonDox v5."
permalink: /concepts/
---

# Concepts
{: .no_toc }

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

Understand how AvalonDox v5 separates its UI-agnostic core from the WPF layout tree, how panels and panes nest to form complex workspaces, and how documents, tool windows, floating windows, and standalone detached windows behave.
{: .fs-6 .fw-300 }

---

## Core Topics

| Page | Summary |
|:-----|:--------|
| [Architecture](architecture.md) | The 8-library NTLDR2 fork architecture: `AvalonDox.Core`, `AvalonDox.Mvvm`, `LayoutSyncBridge`, `ILayoutEngine`, DTO serialization, and the 3-tier theme assemblies. |
| [Layout Model](layout-model.md) | How `LayoutRoot`, `LayoutPanel`, pane groups, panes, auto-hide sides, `Hidden`, and `FloatingWindows` form a live layout tree—and how `ILayoutEngine` and `ILayoutUpdateStrategy` manipulate it. |
| [Documents & Anchorables](documents-and-anchorables.md) | Differences between `LayoutDocument` and `LayoutAnchorable`, programmatic placement (`AddToLayout` vs `Show`), auto-hide (`ToggleAutoHide` vs `ToggleSingleAutoHide`), and lifecycle events. |
| [Floating & Detached Windows](floating-windows.md) | Comparing AvalonDox tear-off `LayoutFloatingWindowControl` instances with standalone OS-level `DetachedAnchorableWindow` windows, multi-monitor clamping, and global switches. |
| [Source Code Map](source-code-map.md) | **Engine Source Atlas** mapping all 9 subsystems across `source/Components/*`: folders, key `.cs`/`.xaml` files, entry points, and 3–5 step runtime call-flows. |

*(For a catalog of non-obvious runtime behaviors in the shipped engine, see [Known Engine Quirks](../api-reference/known-engine-quirks.md); for fork-specific changes across the 8 component libraries, see [Fork Differences](../fork-differences.md).)*

---

## Choosing an Authoring Model

AvalonDox v5 supports four ways to build and drive a docking workspace—all backed by the same `LayoutRoot` model at runtime:

| Approach | Entry Point | Best For |
|:---------|:------------|:---------|
| **Caliburn.Micro 6 + `DockLayout`** *(Primary)* | `Screen` / `Conductor<T>` + `IDockLayoutService` (`DockLayout`) on `ToggleDockingManager` or `DockingManager` | Full-featured `net48` WPF applications with `Screen` lifecycles, async `CanCloseAsync` guards, `SimpleContainer`, and convention-bound views — see [Caliburn.Micro Integration](../guides/caliburn-micro.md) and the [MVVM Guide](../guides/mvvm.md). |
| **`AvalonDox.Mvvm` + M.E.DI** *(Secondary)* | `DockableBase` / `ToolboxBase` + `AddDockLayoutService` (`Microsoft.Extensions.DependencyInjection` `[2.1.1]`) | Applications using `IServiceCollection` without Caliburn.Micro — see the [MVVM Guide](../guides/mvvm.md) and [Dependency Injection Guide](../guides/dependency-injection.md). |
| **Classic Collection MVVM** | `DocumentsSource` + `AnchorablesSource` + `LayoutItemContainerStyleSelector` | Existing AvalonDock v4 MVVM apps binding `ObservableCollection<T>` directly to `DockingManager` (mutually exclusive with `DockLayout`; see [KQ-11](../api-reference/known-engine-quirks.md#kq-11)). |
| **Declarative XAML / Code-Behind** | `<avalonDox:LayoutRoot>` in XAML or `new LayoutRoot()` in C# | Static tool layouts, rapid prototypes, or custom dynamic layout builders. |
