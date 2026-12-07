---
title: Known Engine Quirks
layout: default
parent: API Reference
nav_order: 7
description: "Shipped AvalonDox engine behaviors that differ from what the API names suggest, with source locations and workarounds."
---

# Known Engine Quirks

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

This page lists behaviors of the shipped `source/Components` code that differ from what an API's name or a reasonable reading suggests. Each entry has a stable ID (`KQ-nn`), the exact source location, and a workaround that needs no engine change. The documentation describes the engine **as it behaves today**. Engine fixes are tracked separately.

Lifecycle problems with standalone `DetachedAnchorableWindow` ("Window" mode) on the classic `DockingManager` are documented as **KI-001** in the repository's [`KNOWN_ISSUES.md`](https://github.com/NTLDR2/AvalonDox/blob/master/KNOWN_ISSUES.md).

| ID | Area | Summary |
|:---|:-----|:--------|
| [KQ-01](#kq-01) | Controls | Setting `LayoutAnchorableItem.CanMove` writes `CanHide` instead |
| [KQ-02](#kq-02) | `DockingManager` | `IsVirtualizingDocument` / `IsVirtualizingAnchorable` = `true` means **no** presenter caching |
| [KQ-03](#kq-03) | Events | `ContentDocking` is not raised for direct `Dock()` / `DockAsDocument()` / `DockAllFloatingWindows()` calls |
| [KQ-04](#kq-04) | Events | The **Float** command raises `ContentFloating` and `ContentFloated` twice |
| [KQ-05](#kq-05) | Events | `LayoutFloatingWindowControlCreated` is raised only for drag and Float tear-offs |
| [KQ-06](#kq-06) | `DockingManager` | `DocumentPaneTemplate` and `AnchorablePaneTemplate` have no effect |
| [KQ-07](#kq-07) | `ToggleDockingManager` | `ToggleAnchorablePaneTitle.ShowMinimizeButton` / `ShowOptionsButton` have no effect |
| [KQ-08](#kq-08) | MVVM sync | `IDockable.Id` is copied to `ContentId` only for `IToolbox` anchorables on `ToggleDockingManager` |
| [KQ-09](#kq-09) | MVVM sync | `IDockable.CanFloat` is not applied to the layout item |
| [KQ-10](#kq-10) | MVVM sync | `IToolbox.IsOpen`, `IsOpenByDefault`, and `Shortcut` are honored only by `ToggleDockingManager` |
| [KQ-11](#kq-11) | MVVM sync | Binding `DockLayout` replaces `DocumentsSource` and `AnchorablesSource` |
| [KQ-12](#kq-12) | `ToggleDockingManager` | **Move To** a zone is not written back to `IToolbox.Zone` |
| [KQ-13](#kq-13) | `ToggleDockingManager` | After **Hide**, `LayoutAnchorable.Show()` does not bring the sidebar button back |
| [KQ-14](#kq-14) | Core | `FactoryBase.OnDockableAdded` and `OnActiveDockableChanged` are never called |
| [KQ-15](#kq-15) | Layout model | `LayoutRoot.Updated` is not raised when an element is detached |
| [KQ-16](#kq-16) | Dependency injection | `AddToolbox<T>()` can dispose an `IDisposable` toolbox twice |
| [KQ-17](#kq-17) | Controls | Setting `LayoutFloatingWindowControl.ResizeBorderThickness` throws on frozen theme `WindowChrome` |

---

## Controls

**Source:** `source/Components/AvalonDox/Controls/LayoutAnchorableItem.cs`, `source/Components/AvalonDox/Controls/LayoutFloatingWindowControl.cs`

### KQ-01

**Setting `LayoutAnchorableItem.CanMove` writes `CanHide` instead**

| | |
|:--|:--|
| **Symptom** | A `<Setter Property="CanMove" .../>` in `LayoutItemContainerStyle` (or any change of `LayoutAnchorableItem.CanMove`) updates `LayoutAnchorable.CanHide`. `LayoutAnchorable.CanMove` is never updated from the item. |
| **Source** | `source/Components/AvalonDox/Controls/LayoutAnchorableItem.cs:255`: the static `OnCanMoveChanged` callback calls `OnCanHideChanged(e)`. The instance `OnCanMoveChanged` at line 261 is never reached. |
| **Workaround** | Set `CanMove` on the `LayoutAnchorable` model (XAML or code), not on the item or its container style. |

### KQ-17

**Setting `LayoutFloatingWindowControl.ResizeBorderThickness` throws on frozen theme `WindowChrome`**

| | |
|:--|:--|
| **Symptom** | Setting `ResizeBorderThickness` to a non-default `Thickness` on a `LayoutFloatingWindowControl` throws `InvalidOperationException` (`Cannot set a property on object 'Microsoft.Windows.Shell.WindowChrome' because it is in a read-only state`) in `OnLoaded` or `OnResizeBorderThicknessChanged`. |
| **Source** | `source/Components/AvalonDox/Controls/LayoutFloatingWindowControl.cs:235`, `:247-251`, and `:658`: `ApplyResizeBorderThickness()` mutates `WindowChrome.GetWindowChrome(this).ResizeBorderThickness` in place, whereas every built-in `Style` (including `Themes/generic.xaml:1082, 1177` and all theme assemblies) assigns a `WindowChrome` inside a `Setter.Value` that WPF freezes when sealing the style. |
| **Workaround** | Defer setting `ResizeBorderThickness` until `window.Loaded` (after the style has attached `WindowChrome` and `OnLoaded` has run), clone the frozen `WindowChrome` via `WindowChrome.SetWindowChrome(window, (WindowChrome)chrome.Clone())`, and then assign `ResizeBorderThickness`. |

---

## DockingManager

**Source:** `source/Components/AvalonDox/DockingManager.cs`, `source/Components/AvalonDox/Controls/TabControlEx.cs`

### KQ-02

**`IsVirtualizingDocument` / `IsVirtualizingAnchorable` = `true` means no presenter caching**

| | |
|:--|:--|
| **Symptom** | With the default `true`, pane tab controls behave like a stock WPF `TabControl`: the selected tab's content is re-templated on every tab switch, so view state that is not bound to a view model is lost. Only `false` creates the hidden items holder that keeps the presenters of visited tabs alive. Changing the property after panes exist has no effect on those panes. |
| **Source** | `source/Components/AvalonDox/Controls/TabControlEx.cs:68` (and lines 101, 141, 156) returns early when virtualizing. `DockingManager.cs:270-271` sets the defaults, and `DockingManager.cs:2267` / `2274` pass the value into each pane control's constructor. |
| **Workaround** | Set `IsVirtualizingDocument="False"` / `IsVirtualizingAnchorable="False"` before the layout loads to keep tab views alive (at the cost of memory). Keep `true` to rebuild views on each switch. |

### KQ-06

**`DocumentPaneTemplate` and `AnchorablePaneTemplate` have no effect**

| | |
|:--|:--|
| **Symptom** | Both dependency properties can be set, but no pane control or theme reads them. |
| **Source** | `source/Components/AvalonDox/DockingManager.cs:594` and `:622` register them. `CreateUIElementForModel` binds only `DocumentPaneControlStyle` / `AnchorablePaneControlStyle` on pane controls. |
| **Workaround** | Use `DocumentPaneControlStyle` / `AnchorablePaneControlStyle` with a `Template` setter, based on the theme style. |

---

## Events

**Source:** `source/Components/AvalonDox/DockingManager.cs`, `source/Components/AvalonDox/Layout/LayoutContent.cs`

### KQ-03

**`ContentDocking` is not raised for direct `Dock()` / `DockAsDocument()` / `DockAllFloatingWindows()` calls**

| | |
|:--|:--|
| **Symptom** | `ContentDocking` (cancellable) fires for drag-and-drop onto a drop target and for the **Dock** / **Dock as Tabbed Document** commands. Calling `LayoutContent.Dock()`, `LayoutContent.DockAsDocument()`, or `DockingManager.DockAllFloatingWindows()` from code raises only `ContentDocked`, so those docks cannot be cancelled. |
| **Source** | `source/Components/AvalonDox/DockingManager.cs:2730-2748` (the only command callers of `RaiseContentDocking`, defined at line 2762). `Layout/LayoutContent.cs:620` and `:666` call only `RaiseContentDocked`, as does `DockingManager.cs:1297`. |
| **Workaround** | Run your own check before calling `Dock()` / `DockAsDocument()` in code. Use `ContentDocking` only to veto user-initiated docking. |

### KQ-04

**The Float command raises `ContentFloating` and `ContentFloated` twice**

| | |
|:--|:--|
| **Symptom** | Choosing **Float** from a menu raises `ContentFloating` → `ContentFloating` → `ContentFloated` → `ContentFloated` (plus the matching `IDockingManager` Core events) for one operation. |
| **Source** | `source/Components/AvalonDox/DockingManager.cs:2709-2726`: `ExecuteFloatCommand` raises both events around `LayoutContent.Float()`, and `Float()` (`Layout/LayoutContent.cs:544`) calls `StartDraggingFloatingWindowForContent`, which raises them again (`DockingManager.cs:2399`, `:2443`). |
| **Workaround** | Make handlers idempotent, for example by ignoring a second `ContentFloated` for content that is already floating. |

### KQ-05

**`LayoutFloatingWindowControlCreated` is raised only for drag and Float tear-offs**

| | |
|:--|:--|
| **Symptom** | The event fires when content or a pane is torn off by dragging or by the Float command or `Float()`. It does **not** fire for floating windows created while a layout loads (or when the host window is first loaded), nor for `DockingManager.CreateFloatingWindow(...)`, which also does not show the window. |
| **Source** | `source/Components/AvalonDox/DockingManager.cs:2428` and `:2475`, the only two invocations, in `StartDraggingFloatingWindowForContent` / `StartDraggingFloatingWindowForPane`. |
| **Workaround** | Subscribe to `LayoutFloatingWindowControlCreated` **and** enumerate `DockingManager.FloatingWindows` in `Loaded` and `LayoutChanged` (so restored windows are configured too), or override the implicit `LayoutAnchorableFloatingWindowControl` / `LayoutDocumentFloatingWindowControl` styles inside a custom theme dictionary (note: `App.xaml` implicit styles apply only when `DockingManager.Theme` is `null`, because each floating window merges the active theme into its own `Resources`). |

---

## ToggleDockingManager

**Source:** `source/Components/AvalonDox/ToggleDockingManager.cs`, `source/Components/AvalonDox/Controls/ToggleAnchorablePaneTitle.cs`

### KQ-07

**`ToggleAnchorablePaneTitle.ShowMinimizeButton` / `ShowOptionsButton` have no effect**

| | |
|:--|:--|
| **Symptom** | Setting either property on the title control does not show or hide its button. |
| **Source** | `source/Components/AvalonDox/Controls/ToggleAnchorablePaneTitle.cs:24` and `:40` declare them, but the templates bind button visibility to the ancestor `ToggleDockingManager` instead (`Themes/generic.xaml:426`, `:464`). |
| **Workaround** | Set `ToggleDockingManager.ShowHeaderMinimizeButton` / `ShowHeaderOptionsButton`. They apply to every toolbox header. |

### KQ-12

**Move To a zone is not written back to `IToolbox.Zone`**

| | |
|:--|:--|
| **Symptom** | `MoveAnchorableToZone` (invoked by both the **Move To** menu and the 6-zone drag-and-drop overlay) moves the panel for the current session only. When the sidebars are rebuilt (theme switch, layout reload), toolboxes are placed again from `IToolbox.Zone`, and a saved layout persists only the anchor side (left, right, bottom), not the top/bottom zone within that side. |
| **Source** | `source/Components/AvalonDox/ToggleDockingManager.cs:531` and `Controls/ToggleDockButtonBar.cs:809`. `ToggleDockingManager` raises no zone-move event, no code assigns `IToolbox.Zone`, and the bar rebuild reads `IToolbox.Zone` (for example lines 1285, 1299, 1313). |
| **Workaround** | Before a theme switch or shutdown, inspect the live `ToggleDockButton` controls in the visual tree (`button.Anchorable` → `button.Zone`) for non-detached toolboxes, copy their zones back to `IToolbox.Zone`, and persist them in application settings. |

### KQ-13

**After Hide, `LayoutAnchorable.Show()` does not bring the sidebar button back**

| | |
|:--|:--|
| **Symptom** | The **Hide** command removes the panel's sidebar button. Calling `LayoutAnchorable.Show()` afterwards restores the anchorable in the layout, but no button appears until the sidebars are rebuilt. |
| **Source** | `source/Components/AvalonDox/ToggleDockingManager.cs:651-658` (`ExecuteHideCommand` → `RemoveFromAllBars`). Only `RestoreHiddenAnchorable` (line 1809, used by the **Hidden Panels** menu) recreates a button. `ToggleDockingManager` subscribes only to toolbox `PropertyChanged` (line 1924), not to layout changes. |
| **Workaround** | Restore hidden panels through the **Hidden Panels** (⋯) menu, or avoid `Hide` for toolboxes and close them with `IToolbox.IsOpen = false` instead. |

---

## MVVM Sync

**Source:** `source/Components/AvalonDox/LayoutSyncBridge.cs`, `source/Components/AvalonDox/ToggleLayoutStrategy.cs`, `source/Components/AvalonDox/DockingManager.cs`, `source/Components/AvalonDox/ToggleDockingManager.cs`

### KQ-08

**`IDockable.Id` is copied to `ContentId` only for `IToolbox` anchorables on `ToggleDockingManager`**

| | |
|:--|:--|
| **Symptom** | With `DockLayout` (or `DocumentsSource`) bound, documents and non-toolbox anchorables get no `ContentId` unless you bind it. Layout serialization then cannot match them, and they are closed or re-added at default positions on restore. |
| **Source** | `source/Components/AvalonDox/ToggleLayoutStrategy.cs:24` is the only place that copies an id (`anchorableToShow.ContentId = toolbox.Id`). `LayoutSyncBridge.cs` never touches `ContentId`. |
| **Workaround** | Always bind it in `LayoutItemContainerStyle`: `<Setter Property="ContentId" Value="{Binding Model.Id}" />`. |

### KQ-09

**`IDockable.CanFloat` is not applied to the layout item**

| | |
|:--|:--|
| **Symptom** | Setting `CanFloat = false` on a view model does not stop users from floating it. |
| **Source** | Source-generated wrappers are created bare, for example `new LayoutDocument { Content = ... }` at `source/Components/AvalonDox/DockingManager.cs:3336` and `new LayoutAnchorable { Content = ... }` at `:3549`. No code maps `IDockable.CanFloat`. |
| **Workaround** | Bind `CanFloat` (and `CanClose`, the only other `IDockable.Can*` property with a `LayoutItem` DP) in `LayoutItemContainerStyle`: `<Setter Property="CanFloat" Value="{Binding Model.CanFloat}" />`. `LayoutItem` has no `CanPin`, `CanDrag`, or `CanDrop` DPs (and `LayoutAnchorableItem.CanMove` writes `CanHide` per [KQ-01](#kq-01)), so set `CanAutoHide`, `CanMove`, or `CanDock` on the `LayoutContent`/`LayoutAnchorable` model instead. |

### KQ-10

**`IToolbox.IsOpen`, `IsOpenByDefault`, and `Shortcut` are honored only by `ToggleDockingManager`**

| | |
|:--|:--|
| **Symptom** | On the classic `DockingManager`, toggling `IToolbox.IsOpen` (directly, through `SideToggleManager`, or through `IDockLayoutService.ShowAnchorable` / `HideAnchorable`) has no visual effect, and `Shortcut` key bindings are not registered. |
| **Source** | Only `ToggleDockingManager` reads these members, for example `ApplyInitialToolboxState` at `source/Components/AvalonDox/ToggleDockingManager.cs:732` and the toolbox `PropertyChanged` subscription at line 1924. |
| **Workaround** | Use `ToggleDockingManager` for toolbox toggling. On the classic `DockingManager`, synchronize visibility in code via `LayoutAnchorable.Show()` / `Hide()` and `LayoutAnchorable.IsVisibleChanged` (guarding against `DockingManager.IsDetached(anchorable)` when `AllowDetachedWindows` is enabled; see `ToolboxVisibilityBehavior` in [Caliburn.Micro Integration](../guides/caliburn-micro.md#7-seam-4-xaml-view-resolution-panesstyleselector-and-classic-dockingmanager-helpers)). |

### KQ-11

**Binding `DockLayout` replaces `DocumentsSource` and `AnchorablesSource`**

| | |
|:--|:--|
| **Symptom** | When `DockLayout` is set, any `DocumentsSource` / `AnchorablesSource` binding is overwritten with the bridge's own collections, and clearing `DockLayout` sets both to `null`. |
| **Source** | `source/Components/AvalonDox/LayoutSyncBridge.cs:51-52` (`Attach`). |
| **Workaround** | Use either `DockLayout` (with `IDockLayoutService`) or the classic `DocumentsSource` / `AnchorablesSource` bindings on a given manager, not both. |

---

## Core and Layout Model

**Source:** `source/Components/AvalonDox.Core/FactoryBase.Events.cs`, `source/Components/AvalonDox/Layout/LayoutElement.cs`

### KQ-14

**`FactoryBase.OnDockableAdded` and `OnActiveDockableChanged` are never called**

| | |
|:--|:--|
| **Symptom** | Overriding either hook in a `FactoryBase` subclass has no effect. Only `OnDockableMoved`, `OnDockablePinned`, `OnDockableFloated`, and `OnDockableClosed` are raised. |
| **Source** | `source/Components/AvalonDox.Core/FactoryBase.Events.cs:37` and `:44` declare them as empty `protected virtual` methods with no callers. |
| **Workaround** | React in the code that adds dockables, or observe `IDock.ActiveDockable` through `INotifyPropertyChanged` (the `AvalonDox.Mvvm` `DockBase` raises it), plus `IDock.VisibleDockables` if you assign an `ObservableCollection<IDockable>` to it. |

### KQ-15

**`LayoutRoot.Updated` is not raised when an element is detached**

| | |
|:--|:--|
| **Symptom** | `Updated` fires when an element's parent changes **and** the element is still under a `LayoutRoot`. Removing an element (`Parent = null`) does not raise it. |
| **Source** | `source/Components/AvalonDox/Layout/LayoutElement.cs:61`: `if (Root is LayoutRoot root) root.FireLayoutUpdated();` runs after the parent is set, so a detached element has no root. |
| **Workaround** | Also subscribe to `LayoutRoot.ElementRemoved`, or to the relevant collection's change notifications, to observe removals. |

---

## Dependency Injection

**Source:** `source/Components/AvalonDox.DependencyInjection/DockLayoutBuilder.cs`

### KQ-16

**`AddToolbox<T>()` can dispose an `IDisposable` toolbox twice**

| | |
|:--|:--|
| **Symptom** | `AddToolbox<T>()` registers the singleton `T` and forwards `IToolbox` to the same instance. `Microsoft.Extensions.DependencyInjection` tracks the instance once per registration, so disposing the provider can call `Dispose()` twice on the same toolbox. |
| **Source** | `source/Components/AvalonDox.DependencyInjection/DockLayoutBuilder.cs:111-112`. |
| **Workaround** | Make `Dispose()` idempotent (guard with a `_disposed` flag). |
