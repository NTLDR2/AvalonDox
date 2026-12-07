---
title: Concepts
layout: default
nav_order: 3
has_children: true
description: "Core architecture, layout tree model, dockable content types, and windowing modes in AvalonDock v5."
permalink: /concepts/
---

# Concepts
{: .no_toc }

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

Understand how AvalonDock v5 separates its UI-agnostic core from the WPF layout tree, how panels and panes nest to form complex workspaces, and how documents, tool windows, floating windows, and standalone detached windows behave.
{: .fs-6 .fw-300 }

---

## Core Topics

| Page | Summary |
|:-----|:--------|
| [Architecture](architecture.md) | The 8-library NTLDR2 fork architecture: `AvalonDock.Core`, `AvalonDock.Mvvm`, `LayoutSyncBridge`, `ILayoutEngine`, DTO serialization, and the 3-tier theme assemblies. |
| [Layout Model](layout-model.md) | How `LayoutRoot`, `LayoutPanel`, pane groups, panes, auto-hide sides, `Hidden`, and `FloatingWindows` form a live layout tree—and how `ILayoutEngine` and `ILayoutUpdateStrategy` manipulate it. |
| [Documents & Anchorables](documents-and-anchorables.md) | Differences between `LayoutDocument` and `LayoutAnchorable`, programmatic placement (`AddToLayout` vs `Show`), auto-hide (`ToggleAutoHide` vs `ToggleSingleAutoHide`), and lifecycle events. |
| [Floating & Detached Windows](floating-windows.md) | Comparing AvalonDock tear-off `LayoutFloatingWindowControl` instances with standalone OS-level `DetachedAnchorableWindow` windows, multi-monitor clamping, and global switches. |
| [Source Code Map](source-code-map.md) | **Engine Source Atlas** mapping all 9 subsystems across `source/Components/*`: folders, key `.cs`/`.xaml` files, entry points, and 3–5 step runtime call-flows. |

*(For a catalog of non-obvious runtime behaviors in the shipped engine, see [Known Engine Quirks](../api-reference/known-engine-quirks.md); for fork-specific changes across the 8 component libraries, see [Fork Differences](../fork-differences.md).)*

---

## Choosing an Authoring Model

AvalonDock v5 supports four ways to build and drive a docking workspace—all backed by the same `LayoutRoot` model at runtime:

| Approach | Entry Point | Best For |
|:---------|:------------|:---------|
| **Caliburn.Micro 6 + `DockLayout`** *(Primary)* | `Screen` / `Conductor<T>` + `IDockLayoutService` (`DockLayout`) on `ToggleDockingManager` or `DockingManager` | Full-featured `net48` WPF applications with `Screen` lifecycles, async `CanCloseAsync` guards, `SimpleContainer`, and convention-bound views — see [Caliburn.Micro Integration](../guides/caliburn-micro.md) and the [MVVM Guide](../guides/mvvm.md). |
| **`AvalonDock.Mvvm` + M.E.DI** *(Secondary)* | `DockableBase` / `ToolboxBase` + `AddDockLayoutService` (`Microsoft.Extensions.DependencyInjection` `[2.1.1]`) | Applications using `IServiceCollection` without Caliburn.Micro — see the [MVVM Guide](../guides/mvvm.md) and [Dependency Injection Guide](../guides/dependency-injection.md). |
| **Classic Collection MVVM** | `DocumentsSource` + `AnchorablesSource` + `LayoutItemContainerStyleSelector` | Existing AvalonDock v4 MVVM apps binding `ObservableCollection<T>` directly to `DockingManager` (mutually exclusive with `DockLayout`; see [KQ-11](../api-reference/known-engine-quirks.md#kq-11)). |
| **Declarative XAML / Code-Behind** | `<avalonDock:LayoutRoot>` in XAML or `new LayoutRoot()` in C# | Static tool layouts, rapid prototypes, or custom dynamic layout builders. |
