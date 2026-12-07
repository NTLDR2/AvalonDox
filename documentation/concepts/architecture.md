---
title: Architecture
layout: default
parent: Concepts
nav_order: 1
description: "High-level layered and package architecture of AvalonDox v5."
---

# Architecture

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

AvalonDox v5 is built on a modular, layered architecture that cleanly separates UI-agnostic contracts and view models (`netstandard2.0`) from WPF visual controls, themes, and persistence formats.

---

## Component Layers

**Source:** `source/AvalonDox.Components.slnf`

Each arrow below shows an actual assembly / `ProjectReference` dependency (`A --> B` means `A` depends on `B`). Notice that `AvalonDox.Mvvm`, `AvalonDox.DependencyInjection`, and `AvalonDox.Serializer.Xml` stay purely on `netstandard2.0` (`AvalonDox.Core` / `AvalonDox.Mvvm`, zero `AvalonDox` or WPF dependency), while the three theme assemblies depend on `AvalonDox` (`net48`):

```mermaid
flowchart TB
    App["Host Application (net48 WPF + Caliburn.Micro 6.0.15-beta)"]
    DI["AvalonDox.DependencyInjection (netstandard2.0, M.E.DI [2.1.1])"]
    Mvvm["AvalonDox.Mvvm (netstandard2.0)"]
    Xml["AvalonDox.Serializer.Xml (netstandard2.0)"]
    T1["AvalonDox.Themes.Type1Legacy (net48)"]
    T2["AvalonDox.Themes.Type2Hybrid (net48)"]
    T3["AvalonDox.Themes.Type3New (net48)"]
    AD["AvalonDox (net48: DockingManager, ToggleDockingManager, Layout*, Controls*)"]
    Core["AvalonDox.Core (netstandard2.0: Interfaces, Events, FactoryBase, DTOs)"]

    App --> AD
    App --> Mvvm
    App -. "optional" .-> DI
    App -. "optional" .-> Xml
    App -. "theme choice" .-> T1 & T2 & T3

    DI --> Mvvm
    DI --> Core
    Mvvm --> Core
    Xml --> Core

    T1 --> AD
    T2 --> AD
    T2 --> T3
    T3 --> AD
    AD --> Core
```

---

## Package Architecture (`NTLDR2 Fork v5.1.1`)

**Source:** `source/Directory.Build.props`, `source/AvalonDox.Components.slnf`

**[NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox) (`v5.1.1` fork)** ships as **8 focused libraries** with strict dependency boundaries:

{: .note }
**Fork vs. Upstream `v5.0.0` Scope:** Upstream [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock) `v5.0.0` introduced this layered architecture across 14 packages. `NTLDR2 Fork v5.1.1` omits `Serializer.Json`, `Themes.Arc`, and upstream's thin-library `Mvvm.CommunityToolkit` wrapper (standardizing instead on full-framework **Caliburn.Micro** + zero-dep `AvalonDox.Mvvm`), locks `DependencyInjection` to `Microsoft.Extensions.DependencyInjection*` `[2.1.1]` (zero transitive OOB dependencies), consolidates the remaining themes into 3 category packages (`Themes.{Type1Legacy,Type2Hybrid,Type3New}`) refactored to zero `System.Text.Json` dependencies, and maps XAML to `https://github.com/NTLDR2/AvalonDox` so all 8 libraries deploy cleanly on `.NET Framework 4.8` with zero binding-redirect conflicts.

### Core & WPF Host Packages

All 8 `AvalonDox*` (`5.1.1`) package IDs below are published on `nuget.org` (completely distinct from the upstream `Dirkster.AvalonDock*` packages on `nuget.org`) and can also be referenced directly from `source/Components/` when vendored, as described in [Installation](../getting-started/installation.md).

| Package | Target Frameworks | Purpose |
|:--------|:------------------|:--------|
| `AvalonDox.Core` | `netstandard2.0` | UI-agnostic interfaces (`IDockable`, `IDock`, `IRootDock`, `IToolbox`, `IDockLayoutService`, `IDockingManager`, `IFactory`, `ILayoutSerializer`), enums, `FactoryBase`, and serialization DTOs. Zero external or WPF dependencies. |
| `AvalonDox` | `net48` | Main WPF docking library containing `DockingManager`, `ToggleDockingManager`, `LayoutSyncBridge`, all layout model classes, WPF controls, `DictionaryTheme`, and `GenericTheme`. Depends only on `AvalonDox.Core`. |

### MVVM, DI & Serializer Extension Packages

All three extension packages target **`netstandard2.0`**, allowing your ViewModel, application service, and persistence layers to remain completely decoupled from WPF:

| Package | Target Frameworks | Purpose |
|:--------|:------------------|:--------|
| `AvalonDox.Mvvm` | `netstandard2.0` | Zero-dependency MVVM base classes (`DockableBase`, `ToolboxBase`, `DockBase`, `RootDock`, `DocumentDock`, `ToolDock`, `Document`, `Tool`), `DockLayoutService`, `SideToggleManager`, and `Factory`. |
| `AvalonDox.DependencyInjection` | `netstandard2.0` | `Microsoft.Extensions.DependencyInjection` extensions (`AddDockLayoutService`, `DockLayoutBuilder`, `DockingOptions`, `ToggleDockOptions`, `AddAvalonDox<TFactory>`; pins `Microsoft.Extensions.DependencyInjection` and `.Abstractions` to exactly `[2.1.1]`, zero OOB dependencies). |
| `AvalonDox.Serializer.Xml` | `netstandard2.0` | Zero-dependency XML layout persistence via `XmlLayoutSerializer` (reads both v5 DTO XML and legacy v4 XML layouts). |

### Theme Category Packages

Each of the **3 theme category packages** targets `net48` exclusively with zero third-party dependencies, matching its CLR namespace and direct base class (`Themes.Type2Hybrid` also references `Themes.Type3New`, whose `.vstheme` parser it reuses):

| Package | Depends On | CLR Namespace & Theme Classes |
|:--------|:-----------|:------------------------------|
| `AvalonDox.Themes.Type3New` | `AvalonDox` | `AvalonDox.Themes.Type3New` — `VS2026{Dark,Light,Blue}Theme`, `VS2022{Dark,Light,Blue}Theme`, `VS2015{Dark,Light,Blue}Theme`, plus `VsTheme` (`.vstheme` / `.vstheme.gz` / zero-dependency VS2026 JSON) |
| `AvalonDox.Themes.Type2Hybrid` | `AvalonDox`, **`AvalonDox.Themes.Type3New`** | `AvalonDox.Themes.Type2Hybrid` — `Vs2013DarkTheme`, `Vs2013LightTheme`, `Vs2013BlueTheme` (`DictionaryTheme`) |
| `AvalonDox.Themes.Type1Legacy` | `AvalonDox` | `AvalonDox.Themes.Type1Legacy` — `VisualStudio2010BlueTheme`, `ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, `AeroTheme` (`Theme` URI; paired with core `GenericTheme`) |

---

## Key Design Principles

**Source:** `source/Components/AvalonDox/LayoutSyncBridge.cs`, `source/Components/AvalonDox.Core/Serialization/LayoutSerializerBase.cs`, `source/Components/AvalonDox/Themes/ThemeResourceAttacher.cs`

### 1. Model-First Layout Tree

AvalonDox uses a **model-first** design: the docking workspace is represented as an observable tree of layout objects (`LayoutRoot`, `LayoutPanel`, `LayoutDocumentPane`, `LayoutAnchorablePane`, `LayoutDocument`, `LayoutAnchorable`). WPF visual controls (`LayoutPanelControl`, `LayoutDocumentPaneControl`, etc.) are generated from—and kept synchronized with—this model. This enables:

- Programmatic layout inspection and restructuring
- DTO-based serialization decoupled from live WPF visual trees
- Clean separation between content (views/view models) and layout chrome

### 2. MVVM Synchronization (`LayoutSyncBridge`)

When you bind `DockingManager.DockLayout` (or `ToggleDockingManager.DockLayout`) to an `IRootDock` tree built by `IDockLayoutService` (or a custom `IFactory`):

- **`DockLayout` owns `DocumentsSource` and `AnchorablesSource` ([KQ-11](../api-reference/known-engine-quirks.md#kq-11)):** `LayoutSyncBridge.Attach()` assigns its own `ObservableCollection<object>` instances to `DocumentsSource` and `AnchorablesSource` (and `Detach()` sets both to `null`). Never bind `DockLayout` and `DocumentsSource`/`AnchorablesSource` on the same manager.
- **Channel Directions:**

  | Channel | Direction | Behavior |
  |:--------|:----------|:---------|
  | `IRootDock.ActiveDockable` ↔ `DockingManager.ActiveContent` | **Two-way** | Focus changes in WPF update `ActiveDockable`, and ViewModel `ActiveDockable` changes update `ActiveContent`. |
  | `IDocumentDock.VisibleDockables` → `DocumentsSource` | **MVVM → WPF (+ document close ←)** | Adding/removing ViewModels updates tabs; closing a document tab in WPF removes the `IDockable` from `IDocumentDock.VisibleDockables`. |
  | `IToolDock.VisibleDockables` → `AnchorablesSource` | **One-way (MVVM → WPF)** | Records each tool's target side from `IToolDock.Alignment` *before* inserting it; WPF anchorable hides/drags do not mutate `IToolDock.VisibleDockables`. |
  | `IRootDock.AllowFloatingWindows` / `AllowDetachedWindows` → manager | **One-way (MVVM → WPF)** | Pushes the ViewModel window policy onto the manager without writing back. |
  | `IDockable.Id` / `CanFloat` | **Container style** | `ToggleLayoutStrategy` copies `IToolbox.Id` → `ContentId` for toolboxes on `ToggleDockingManager` (bind `ContentId` for documents and classic `DockingManager`; [KQ-08](../api-reference/known-engine-quirks.md#kq-08)). `CanFloat` is never copied—bind `CanFloat` in `LayoutItemContainerStyle` on both managers ([KQ-09](../api-reference/known-engine-quirks.md#kq-09)). |

- **Placement Strategies:** On the classic `DockingManager`, `DockAlignmentStrategy` places tool windows into an existing visible docked pane on their assigned side (`Left`, `Right`, `Top`, `Bottom`), or into that side's auto-hide `LayoutAnchorGroup` when no docked pane exists on that side. On `ToggleDockingManager`, `ToggleLayoutStrategy` wires `IToolbox` instances onto the six sidebar `DockZone` button bars (`LeftTop`..`BottomRight`; see [KQ-10](../api-reference/known-engine-quirks.md#kq-10)).
- **Caliburn.Micro ViewModels:** Because `DockableBase` is a class, Caliburn.Micro ViewModels subclass `Screen` and implement `IDockable` / `IToolbox` directly (with an explicit `bool IDockable.IsActive { get; set; }` implementation); see [Caliburn.Micro Integration](../guides/caliburn-micro.md).

### 3. Layout Engine Override & DTO Serialization

- **`ILayoutEngine` (`public virtual ILayoutEngine LayoutEngine { get; }`):** Overriding `LayoutEngine` in a `DockingManager` subclass customizes pane insertion when `LayoutAnchorable.ToggleAutoHide()` re-pins an auto-hidden group whose `PreviousContainer` no longer exists (interactive drag-and-drop mutates the tree directly). `ToggleDockingManager` uses its built-in `ToggleLayoutEngine` directly for 6-zone pane insertion, split orientation fix-ups, and `DockLayoutPriority` restructuring (`BottomFullWidth` / `SidesFullHeight`).
- **DTO Serialization (`LayoutSerializerBase`):** Layout persistence maps `ISerializableLayoutRoot` ↔ 17 plain DTOs (`LayoutRootDto`, `LayoutPanelDto`, `LayoutDocumentDto`, `LayoutAnchorableDto`, etc.) via `ILayoutDtoMapper`, allowing `XmlLayoutSerializer` and any custom `LayoutSerializerBase` subclass to share identical content-reconnection and fixup logic.

### 4. Runtime-Switchable Theme Isolation

Themes supply XAML `ResourceDictionary` styles and brushes (or dynamically constructed `DictionaryTheme` dictionaries). Setting `DockingManager.Theme` at design time or runtime swaps all docking chrome, tab strips, floating windows, detached windows, and `ToggleDockingManager` sidebars immediately without restarting the application (`ThemeResourceAttacher` tracks and removes the exact merged theme dictionary on each host).

### 5. Event-Driven Lifecycle Control

`DockingManager` exposes WPF lifecycle events—many of them cancellable—and implements UI-agnostic counterparts on `IDockingManager` (`AvalonDox.Core`, subscribed via an `(IDockingManager)` cast using `AvalonDox.Core.Events` argument types):

- **Documents:** `DocumentClosing` *(cancellable)*, `DocumentClosed`
- **Anchorables:** `AnchorableClosing` *(cancellable)*, `AnchorableClosed`, `AnchorableHiding` *(cancellable + `CloseInsteadOfHide`)*, `AnchorableHidden`
- **Floating & Docking:** `ContentFloating` *(cancellable; see [KQ-04](../api-reference/known-engine-quirks.md#kq-04))*, `ContentFloated`, `ContentDocking` *(cancellable for UI commands & drag-drop; see [KQ-03](../api-reference/known-engine-quirks.md#kq-03))*, `ContentDocked`, plus the WPF-only `LayoutFloatingWindowControlCreated` ([KQ-05](../api-reference/known-engine-quirks.md#kq-05)) and `LayoutFloatingWindowControlClosed` (not on `IDockingManager`)
- **Workspace State:** `ActiveContentChanged`, `LayoutChanging`, `LayoutChanged`

---

## Choosing an Entry-Point Control

**Source:** `source/Components/AvalonDox/DockingManager.cs`, `source/Components/AvalonDox/ToggleDockingManager.cs`

AvalonDox provides two root controls in `AvalonDox`:

| Control | Style | Best For |
|:--------|:------|:---------|
| [`DockingManager`](../api-reference/docking-manager.md) | Classic Visual Studio | Traditional auto-hide slide-out flyouts, 4 anchor sides, XAML-defined layouts, or `DocumentsSource`/`AnchorablesSource`/`DockLayout` bindings. |
| [`ToggleDockingManager`](../api-reference/toggle-docking-manager.md) | VS Code / JetBrains Rider | Compact 6-zone sidebar toggle bars, keyboard shortcut badges, `DockLayoutPriority` (`BottomFullWidth` / `SidesFullHeight`), and `IToolbox` discovery. |

The XAML below requires references to both `AvalonDox` and `AvalonDox.Themes.Type3New` (for `VS2026DarkTheme`):

```xml
<Window x:Class="MyApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        Title="MainWindow" Height="600" Width="900">

    <!-- Classic DockingManager -->
    <avalonDox:DockingManager x:Name="dockManager">
        <avalonDox:DockingManager.Theme>
            <avalonDox:VS2026DarkTheme />
        </avalonDox:DockingManager.Theme>

        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel>
                <avalonDox:LayoutDocumentPane />
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</Window>
```

```csharp
using System.Linq;
using AvalonDox;
using AvalonDox.Layout;
using AvalonDox.Themes.Type3New;

namespace MyApp;

public static class ArchitectureExamples
{
    public static LayoutAnchorable? SwitchThemeAndFindExplorer(DockingManager dockManager)
    {
        // Access the layout tree in code
        LayoutRoot layout = dockManager.Layout;

        // Switch themes dynamically at runtime
        dockManager.Theme = new VS2026LightTheme();

        // Query layout elements using AvalonDox.Layout.Extensions
        return layout.Descendents()
            .OfType<LayoutAnchorable>()
            .FirstOrDefault(a => a.ContentId == "explorer");
    }
}
```

See [Core, MVVM & DI Reference](../api-reference/core-and-mvvm.md) for complete interface and class specifications across the `netstandard2.0` layers.
