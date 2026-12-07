---
title: Source Code Map
layout: default
parent: Concepts
nav_order: 5
description: "Engine Source Atlas mapping AvalonDox v5's 9 subsystems across the 8 component libraries in source/Components/."
---

# Source Code Map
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

This **Engine Source Atlas** maps every subsystem of the 8 shipped component libraries under `source/Components/`—their folders, key `.cs` and `.xaml` files, entry points, and runtime call-flows—so humans and AI coding agents can jump directly from any concept or API to its exact implementation.
{: .fs-6 .fw-300 }

## Table of Contents
{: .no_toc .text-delta }

1. TOC
{:toc}

---

## Subsystem Overview

**Source:** `source/AvalonDox.Components.slnf`

```mermaid
flowchart LR
    subgraph Agnostic["netstandard2.0 (Zero WPF)"]
        Core["AvalonDox.Core (Interfaces, Enums, 17 DTOs)"]
        Mvvm["AvalonDox.Mvvm (DockableBase, DockLayoutService)"]
        DI["AvalonDox.DependencyInjection (M.E.DI [2.1.1])"]
        Xml["AvalonDox.Serializer.Xml (XmlLayoutSerializer)"]
    end

    subgraph Wpf["net48 WPF"]
        Engine["AvalonDox (Managers, Layout, Controls, GenericTheme)"]
        T1["Themes.Type1Legacy (Aero, Expression, Metro, VS2010-Blue)"]
        T3["Themes.Type3New (VsTheme, VS2015/2022/2026)"]
        T2["Themes.Type2Hybrid (Vs2013Blue/Dark/Light)"]
    end

    Mvvm --> Core
    DI --> Mvvm
    DI --> Core
    Xml --> Core
    Engine --> Core
    T1 --> Engine
    T3 --> Engine
    T2 --> Engine
    T2 --> T3
```

---

## 1. Root Docking Controls (`DockingManager` & `ToggleDockingManager`)

**Source:** `source/Components/AvalonDox/DockingManager.cs`, `source/Components/AvalonDox/ToggleDockingManager.cs`

| File | Responsibility |
|:-----|:---------------|
| `source/Components/AvalonDox/DockingManager.cs` | Classic Visual Studio-style root `Control` (`IDockingManager`, `ISerializableDockingManager`, `IOverlayWindowHost`): dependency properties (`Layout`, `DockLayout`, `DocumentsSource`, `AnchorablesSource`, `ActiveContent`, `Theme`, `AllowFloatingWindows`, `AllowDetachedWindows`), visual factory (`CreateUIElementForModel`), depth-sorted `LogicalChildren`, and lifecycle events. |
| `source/Components/AvalonDox/ToggleDockingManager.cs` | Subclasses `DockingManager` (`SupportsAutoHideFlyout = false`) for VS Code / JetBrains Rider 6-zone click-to-toggle sidebars (`LayoutPriority`, `ButtonSize`, `DefaultDockWidth`, `DefaultDockHeight`, `IToolbox.IsOpen` two-way sync, `IToolbox.Shortcut` `KeyBinding`s, standalone window sidebar tracking). |
| `source/Components/AvalonDox/Controls/ToggleDock.cs` | Attached properties (`ToggleDock.Icon`, `IconTemplate`, `ToolTip`) for declarative XAML `LayoutAnchorable` configuration on `ToggleDockingManager`. |
| `source/Components/AvalonDox/Controls/ToggleDockButtonBar.cs` | `ToggleDockButtonBar` (with custom `net48` UI Automation peers), `ToggleDockButton`, and `ToggleDockDragOverlay` (6-zone drag drop overlay). |
| `source/Components/AvalonDox/Themes/generic.xaml` | Default control templates for `DockingManager`, `ToggleDockingManager`, `ToggleDockButtonBar`, `ToggleDockButton`, `ToggleAnchorablePaneTitle`, panes, tabs, and floating chrome. |

- **Entry points:** `DockingManager.OnApplyTemplate()`, `DockingManager.DockingManager_Loaded`, `DockingManager.OnLayoutChanged(LayoutRoot, LayoutRoot)`, `DockingManager.CreateUIElementForModel(ILayoutElement)`, `ToggleDockingManager.ToggleAnchorable(LayoutAnchorable, DockZone)`, `ToggleDockingManager.MoveAnchorableToZone(LayoutAnchorable, DockZone)`.
- **Call-flow (XAML / Model → Visual Tree):**
  1. `DockingManager.OnLayoutChanged` detaches old model handlers, runs `AttachLayoutItems()` (wrapping every `LayoutDocument` in a `LayoutDocumentItem` and every `LayoutAnchorable` in a `LayoutAnchorableItem` and applying `LayoutItemContainerStyle[Selector]`) plus `AttachDocumentsSource` / `AttachAnchorablesSource`, and enforces `AllowFloatingWindows` (`DockAllFloatingWindows()` if `false`).
  2. When loaded (`DockingManager_Loaded` on initial `Loaded` event, or immediately inside `OnLayoutChanged` when `IsLoaded == true`), `DockingManager` builds `LayoutPanelControl` and the 4 `LayoutAnchorSideControl`s via `CreateUIElementForModel` (`OnApplyTemplate()` resolves `PART_AutoHideArea`).
  3. `InternalAddLogicalChild` inserts `LayoutItem.View` presenters sorted by descending visual tree depth (`GetOrderedLogicalChildren`) so inheritable WPF properties propagate to hosted views.
  4. On `ToggleDockingManager`, `ToggleDockingManager_Loaded` collapses the 4 classic auto-hide side panels, injects left/right `DockPanel` rails hosting 6 `ToggleDockButtonBar`s (`SetupToggleDockButtonBars`), and runs `ApplyInitialToolboxState()` + `RefreshShortcuts()`.

---

## 2. Layout Model Tree (`AvalonDox.Layout`)

**Source:** `source/Components/AvalonDox/Layout/LayoutRoot.cs`, `source/Components/AvalonDox/Layout/LayoutContent.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorable.cs`, `source/Components/AvalonDox/Layout/LayoutDocument.cs`

| File | Responsibility |
|:-----|:---------------|
| `source/Components/AvalonDox/Layout/LayoutElement.cs` | Base `DependencyObject` node (`Parent`, `Root`, `INotifyPropertyChanged`, `INotifyPropertyChanging`). |
| `source/Components/AvalonDox/Layout/LayoutRoot.cs` | Root container (`ILayoutRoot`, `ISerializableLayoutRoot`; inherits `LayoutElement`, **not** `LayoutGroup<T>`) owning 7 child branches (`RootPanel`, `TopSide`, `BottomSide`, `LeftSide`, `RightSide`, `FloatingWindows`, `Hidden`), `ActiveContent`, `LastFocusedDocument`, and `CollectGarbage()`. |
| `source/Components/AvalonDox/Layout/LayoutGroup.cs` | Generic `LayoutGroup<T>` container with automatic child reparenting (`ChildrenCollectionChanged` → `ChildrenTreeChanged` bubbling). |
| `source/Components/AvalonDox/Layout/LayoutPositionableGroup.cs` | Base group carrying proportional/pixel sizing (`DockWidth`, `DockHeight`, `DockMinWidth`, `DockMinHeight`, `ResizableAbsoluteDockWidth/Height`, `Floating*`). |
| `source/Components/AvalonDox/Layout/LayoutPanel.cs` | Nested `Horizontal` / `Vertical` split container (`RootPanel` and inner split panels). |
| `source/Components/AvalonDox/Layout/LayoutDocumentPaneGroup.cs`, `source/Components/AvalonDox/Layout/LayoutDocumentPane.cs` | Document split groups and tabbed document panes (`SelectedContentIndex`, `ShowHeader`). |
| `source/Components/AvalonDox/Layout/LayoutAnchorablePaneGroup.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorablePane.cs` | Tool window split groups (`Orientation`) and tabbed/single tool panes (`SelectedContentIndex`, `CanHide`, `CanClose`, `IsDirectlyHostedInFloatingWindow`, `IndexOf(LayoutContent)`). |
| `source/Components/AvalonDox/Layout/LayoutAnchorSide.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorGroup.cs` | Edge auto-hide containers (`AnchorSide` → `LayoutAnchorGroup` with `PreviousContainer`). |
| `source/Components/AvalonDox/Layout/LayoutContent.cs` | Abstract base for `LayoutDocument` and `LayoutAnchorable` (`Title`, `Content`, `ContentId`, `IsSelected`, `IsActive`, `Float()`, `Dock()`, `DockAsDocument()`, `Close()`). |
| `source/Components/AvalonDox/Layout/LayoutDocument.cs` | Document tab model (`CanClose` defaults `true`, `CloseDocument()`, `Description`). |
| `source/Components/AvalonDox/Layout/LayoutAnchorable.cs` | Tool window model (`CanClose` defaults `false`, `CanHide`, `CanAutoHide`, `IsHidden`, `IsAutoHidden`, `IsDetached`, `AddToLayout`, `Show()`, `Hide()`, `ParkInHidden()`, `ToggleAutoHide()`, `ToggleSingleAutoHide()`, `RemoveFromLayout()`). |
| `source/Components/AvalonDox/Layout/Extensions.cs` | Tree traversal helpers (`Descendents()`, `FindParent<T>()`, `ContainsChildOfType<T>()`). |

- **Entry points:** `LayoutAnchorable.AddToLayout(DockingManager, AnchorableShowStrategy)`, `LayoutAnchorable.Show()`, `LayoutAnchorable.Hide()`, `LayoutDocument.Close()`, `LayoutRoot.CollectGarbage()`.
- **Call-flow (Mutating & Pruning the Layout Tree):**
  1. Adding a child to `LayoutGroup<T>.Children` detaches it from its old `Parent`, sets `element.Parent = this`, and calls `RaiseChildrenTreeChanged()`, bubbling `DirectChildrenChanged` up `LayoutGroupBase` ancestors (non-`Add` mutations bubble `TreeChanged`, stopping before `LayoutRoot`, which is notified separately via `OnLayoutElementAdded` / `FireLayoutUpdated`).
  2. Visual `LayoutGridControl<T>` instances coalesce `DirectChildrenChanged` at `DispatcherPriority.Normal` and reconcile child `ILayoutControl`s and splitters.
  3. Built-in close/hide/float/dock/deserialize operations invoke `LayoutRoot.CollectGarbage()`, which prunes empty panes/groups/floating windows **not** referenced by any surviving item's `ILayoutPreviousContainer.PreviousContainer`, collapses single-child nested groups, and always preserves at least one main-window `LayoutDocumentPane`.

---

## 3. Visual Controls, Grid Splitters, Virtualized Tabs & `LayoutItem` Wrappers

**Source:** `source/Components/AvalonDox/Controls/LayoutItem.cs`, `source/Components/AvalonDox/Controls/LayoutGridControl.cs`, `source/Components/AvalonDox/Controls/TabControlEx.cs`

| File | Responsibility |
|:-----|:---------------|
| `source/Components/AvalonDox/Controls/LayoutItem.cs` | Base wrapper (`DataContext = this`, `LayoutElement`, `Model = LayoutElement.Content`, single lazily created `View` `ContentPresenter`, `CanClose` `SetCurrentValue` seeding in `_SetDefaultBindings()`, `CloseCommand`, `FloatCommand`, `DockAsDocumentCommand`). |
| `source/Components/AvalonDox/Controls/LayoutDocumentItem.cs`, `source/Components/AvalonDox/Controls/LayoutAnchorableItem.cs` | Concrete wrappers: `LayoutDocumentItem` adds `Description`, while `LayoutAnchorableItem` adds `HideCommand`, `AutoHideCommand`, `DetachToWindowCommand`, `CanHide`, `CanMove`, and local `Visibility` sync. |
| `source/Components/AvalonDox/Controls/LayoutGridControl.cs`, `source/Components/AvalonDox/Controls/LayoutGridResizerControl.cs` | Generic `Grid` base (`LayoutPanelControl`, `LayoutDocumentPaneGroupControl`, `LayoutAnchorablePaneGroupControl`) that interleaves `LayoutGridResizerControl` (`Thumb`) splitters, renders `_resizerGhost` during drag, and scales neighbor `Star` / `Pixel` `DockWidth`/`DockHeight` on `DragCompleted`. |
| `source/Components/AvalonDox/Controls/TabControlEx.cs` | Tab host used by `LayoutDocumentPaneControl` and `LayoutAnchorablePaneControl`: when `IsVirtualizingDocument` / `IsVirtualizingAnchorable` is `true` (default), behaves like a stock WPF `TabControl` with no presenter caching; setting **`false`** builds a hidden `ItemsHolderPanel` `Grid` and toggles `Visibility` to keep visited tab views alive (see [KQ-02](../api-reference/known-engine-quirks.md#kq-02)). Also honors `IgnoreTabControlKeyBindings`. |
| `source/Components/AvalonDox/Controls/LayoutDocumentPaneControl.cs`, `source/Components/AvalonDox/Controls/LayoutAnchorablePaneControl.cs` | Tabbed pane controls (`DocumentPaneTabPanel`, `AnchorablePaneTabPanel`, `LayoutDocumentTabItem`, `LayoutAnchorableTabItem`). |
| `source/Components/AvalonDox/Controls/AnchorablePaneTitle.cs`, `source/Components/AvalonDox/Controls/ToggleAnchorablePaneTitle.cs` | Docked tool window title bars (drag-to-float/move initiation, pin/hide/close buttons, options dropdown). |
| `source/Components/AvalonDox/Controls/NavigatorWindow.cs` | `Ctrl+Tab` document/tool switcher window (`Themes` updated via `ThemeResourceAttacher`). |
| `source/Components/AvalonDox/Controls/ContextMenuEx.cs`, `source/Components/AvalonDox/Controls/MenuItemEx.cs`, `source/Components/AvalonDox/Controls/DropDownButton.cs`, `source/Components/AvalonDox/Controls/DropDownControlArea.cs` | Context menu and overflow menu controls used by tab headers and pane title bars. |

- **Entry points:** `LayoutItem.Attach(LayoutContent)`, `LayoutGridControl<T>.UpdateChildren()`, `TabControlEx.UpdateSelectedItem()`.
- **Call-flow (`Model` → `LayoutItem` → Hosted View):**
  1. `DockingManager.CreateDocumentLayoutItem` / `CreateAnchorableLayoutItem` creates the `LayoutItem`, calls `Attach(model)` (running `InitDefaultCommands()` and setting `DataContext = this`), and calls `ApplyStyleToLayoutItem`, which applies `LayoutItemContainerStyle[Selector]` and runs `_SetDefaultBindings()` (seeding `CanCloseProperty` via `SetCurrentValue` and binding `IsSelected`/`IsActive`).
  2. When a pane tab is selected, `LayoutItem.View` creates a single `ContentPresenter` whose `Content` binds to `LayoutElement.Content`.
  3. With `DockingManager.LayoutItemTemplate` left `null`, WPF resolves implicit `<DataTemplate DataType="{x:Type ...}">` resources with `DataContext == ViewModel` identically in docked panes, floating windows, and `DetachedAnchorableWindow`s.

---

## 4. Drag-and-Drop, Drop Targets & `OverlayWindow`

**Source:** `source/Components/AvalonDox/Controls/DragService.cs`, `source/Components/AvalonDox/Controls/OverlayWindow.cs`, `source/Components/AvalonDox.Core/Controls/OverlayPreviewRules.cs`

| File | Responsibility |
|:-----|:---------------|
| `source/Components/AvalonDox/Controls/DragService.cs` | Coordinates live window drag hit-testing across z-ordered `IOverlayWindowHost` instances (`DockingManager` and `LayoutDocumentFloatingWindowControl`), preview ghosts, drop execution, and DPI/abort cleanup (`HideAllOverlayWindows()`). |
| `source/Components/AvalonDox/Controls/OverlayWindow.cs`, `source/Components/AvalonDox/Controls/IOverlayWindowHost.cs` | Transparent docking compass overlay window (one reused instance per host via `HideOverlay()`, never recreated per drag). |
| `source/Components/AvalonDox/Controls/DropTarget.cs`, `source/Components/AvalonDox/Controls/DockingManagerDropTarget.cs`, `source/Components/AvalonDox/Controls/DocumentPaneDropTarget.cs`, `source/Components/AvalonDox/Controls/DocumentPaneGroupDropTarget.cs`, `source/Components/AvalonDox/Controls/DocumentPaneDropAsAnchorableTarget.cs`, `source/Components/AvalonDox/Controls/AnchorablePaneDropTarget.cs` | Concrete compass and tab-strip `IDropTarget` implementations computing preview geometries and performing layout tree insertion on drop. |
| `source/Components/AvalonDox.Core/Controls/DropTargetType.cs`, `source/Components/AvalonDox.Core/Controls/OverlayPreviewRules.cs`, `source/Components/AvalonDox.Core/Controls/OverlayTabTargetRules.cs` | UI-agnostic preview/tab drop geometry rules in `AvalonDox.Core`. |

- **Entry points:** `DockingManager.StartDraggingFloatingWindowForContent(LayoutContent, bool)`, `DockingManager.StartDraggingFloatingWindowForPane(LayoutAnchorablePane)`, `DragService.UpdateMouseLocation(Point)`, `DragService.Drop(Point, out bool)`.
- **Call-flow (Interactive Tear-Off & Compass Drop):**
  1. Dragging a tab or pane header past `SystemParameters.MinimumHorizontalDragDistance` invokes `StartDraggingFloatingWindowForContent` (on `ToggleDockingManager`, tool drags instead open `ToggleDockDragOverlay` to pick one of the 6 `DockZone`s).
  2. `LayoutFloatingWindowControl` enters a Win32 move loop (`WM_MOVING`), forwarding screen coordinates to `DragService.UpdateMouseLocation`, which walks `GetOverlayWindowHostsByZOrder()` (Win32 `GW_HWNDFIRST` → `GW_HWNDNEXT`) and highlights the hovered `IDropTarget`.
  3. Releasing the mouse calls `DragService.Drop` → `DropTarget<T>.Drop`, which fires `DockingManager.RaiseContentDocking` **before** mutating `LayoutRoot` (canceling cleanly if `e.Cancel == true`), reparents the model node, fires `RaiseContentDocked`, and calls `CollectGarbage()`.

---

## 5. Dual Multi-Windowing & Focus / Win32 Airspace

**Source:** `source/Components/AvalonDox/Controls/LayoutFloatingWindowControl.cs`, `source/Components/AvalonDox/Controls/DetachedAnchorableWindow.cs`, `source/Components/AvalonDox/Controls/FocusElementManager.cs`, `source/Components/AvalonDox/Controls/AutoHideWindowManager.cs`

| File | Responsibility |
|:-----|:---------------|
| `source/Components/AvalonDox/Controls/LayoutFloatingWindowControl.cs` | Base borderless `WindowChrome` tear-off window (`FloatingWindowContentHost : HwndHost`, pre-HWND deferred ownership, `ResizeBorderThickness` [KQ-17](../api-reference/known-engine-quirks.md#kq-17), `Alt+F4`/`WM_CLOSE` routing). |
| `source/Components/AvalonDox/Controls/LayoutDocumentFloatingWindowControl.cs`, `source/Components/AvalonDox/Controls/LayoutAnchorableFloatingWindowControl.cs` | Concrete document and anchorable tear-off window controls (`LayoutDocumentFloatingWindow`, `LayoutAnchorableFloatingWindow` in `Layout/`). |
| `source/Components/AvalonDox/Controls/DetachedAnchorableWindow.cs` | Unowned top-level OS `SingleBorderWindow` (**Window** mode, `ShowInTaskbar = true`, `AllowDetachedWindows`), single-presenter `LayoutItem.View` transfer, `80 × 80` DIP off-screen display clamping, host-close shutdown hook, and live `UpdateThemeResources`. |
| `source/Components/AvalonDox/Controls/AutoHideWindowManager.cs`, `source/Components/AvalonDox/Controls/LayoutAutoHideWindowControl.cs` | Classic slide-out auto-hide flyout hosted inside `HwndHost` (rendering cleanly above Win32/DirectX/WinForms airspace) with `AutoHideDelay` collapse timer. |
| `source/Components/AvalonDox/Controls/FocusElementManager.cs`, `source/Components/AvalonDox/Controls/WindowHookHandler.cs` | Per-`LayoutContent` focus memory across both WPF `IInputElement`s and child Win32 `HWND`s (`SetFocusOnLastElement`). |
| `source/Components/AvalonDox/Controls/Shell/WindowChrome.cs`, `source/Components/AvalonDox/Controls/Shell/WindowChromeWorker.cs` | Built-in Win32 custom non-client chrome worker for floating windows. |

- **Entry points:** `LayoutContent.Float()`, `DockingManager.DetachAnchorableToWindow(LayoutAnchorable)`, `DockingManager.ReattachAnchorable(LayoutAnchorable)`, `AutoHideWindowManager.ShowAutoHideWindow(LayoutAnchorControl)`.
- **Call-flow (Standalone Detached Window Lifecycle):**
  1. Executing `LayoutAnchorableItem.DetachToWindowCommand` (**Window** menu item) calls `DockingManager.DetachAnchorableToWindow(anchorable)` (no-op if `!AllowDetachedWindows`).
  2. `DetachFromLayout` moves the model into `LayoutRoot.Hidden` on `DockingManager` (or collapses its zone pane while keeping its sidebar button active on `ToggleDockingManager`).
  3. `DisconnectFromVisualParent` + `InternalRemoveLogicalChild` severs `layoutItem.View` from its docked presenter and hands the single `ContentPresenter` to `new DetachedAnchorableWindow(...)`, clamping coordinates to `SystemParameters.VirtualScreen*` and setting `anchorable.IsDetached = true`.
  4. Closing the OS window (or calling `ReattachAnchorable`) returns `layoutItem.View` to `DockingManager`, clears `IsDetached`, and calls `ReturnToLayout(anchorable, entry.RestoreState)`.

---

## 6. MVVM Synchronization, Placement Strategies & Layout Engines

**Source:** `source/Components/AvalonDox/LayoutSyncBridge.cs`, `source/Components/AvalonDox/DockAlignmentStrategy.cs`, `source/Components/AvalonDox/ToggleLayoutStrategy.cs`, `source/Components/AvalonDox/DefaultLayoutEngine.cs`, `source/Components/AvalonDox/ToggleLayoutEngine.cs`

| File | Responsibility |
|:-----|:---------------|
| `source/Components/AvalonDox/LayoutSyncBridge.cs` | Bridges `IRootDock` (`DockingManager.DockLayout`) to internal `_documentModels` / `_anchorableModels` collections assigned to `DocumentsSource` / `AnchorablesSource`, syncs `AllowFloatingWindows`/`AllowDetachedWindows` one-way to WPF, syncs `ActiveContent` ↔ `IRootDock.ActiveDockable`, and removes closed documents from `IDocumentDock.VisibleDockables`. |
| `source/Components/AvalonDox/Layout/ILayoutUpdateStrategy.cs` | Item-insertion routing contract (`BeforeInsertAnchorable`, `AfterInsertAnchorable`, `BeforeInsertDocument`, `AfterInsertDocument`). |
| `source/Components/AvalonDox/DockAlignmentStrategy.cs` | Default `ILayoutUpdateStrategy` auto-installed by `DockingManager` when `DockLayout` is bound and `LayoutUpdateStrategy == null` (routes `IToolDock.Alignment` to a visible side pane or auto-hide `LayoutAnchorGroup`). |
| `source/Components/AvalonDox/ToggleLayoutStrategy.cs` | Default `ILayoutUpdateStrategy` installed by `ToggleDockingManager` (maps `IToolbox.Title`, `Id` → `ContentId`, `Icon` → `ToggleDock.Icon`, `ToolTipText` → `ToggleDock.ToolTip`, and `Zone` → side `LayoutAnchorGroup`). |
| `source/Components/AvalonDox/ILayoutEngine.cs`, `source/Components/AvalonDox/DefaultLayoutEngine.cs` | Structural layout-tree placement engine on `DockingManager` (`InsertPane`, `FindOrCreateContentPanel`, `FixSplitOrientation`, `EnsureBottomFullWidth`, `EnsureSidesFullHeight`). |
| `source/Components/AvalonDox/ToggleLayoutEngine.cs` | 6-zone structural engine on `ToggleDockingManager` (`InsertPaneForZone`, `FixSplitOrientationForZone`, `DockLayoutPriority` corner restructuring). |

- **Entry points:** `DockingManager.OnDockLayoutChanged`, `LayoutSyncBridge.Attach()`, `DockingManager.AttachDocumentsSource`, `DockingManager.AttachAnchorablesSource`, `ILayoutUpdateStrategy.BeforeInsertAnchorable`, `ToggleLayoutEngine.InsertPaneForZone`.
- **Call-flow (`DockLayout` Attachment & Runtime Item Insertion):**
  1. Setting `DockingManager.DockLayout = rootDock` constructs `LayoutSyncBridge` and calls `Attach()`, recording `_contentToSide[tool] = side` **before** adding each tool to `_anchorableModels`.
  2. `LayoutSyncBridge` assigns `_manager.DocumentsSource` and `_manager.AnchorablesSource` and pushes `IRootDock.AllowFloatingWindows` / `AllowDetachedWindows` onto `DockingManager`.
  3. Adding a ViewModel to `IDocumentDock.VisibleDockables` or `IToolDock.VisibleDockables` triggers `DocumentsSourceElementsChanged` / `AnchorablesSourceElementsChanged` → `ILayoutUpdateStrategy.BeforeInsert*` → `LayoutContent` creation; removing from `VisibleDockables` detaches the `LayoutContent` **without** firing `DocumentClosing`/`DocumentClosed` (enabling non-reentrant async `CanCloseAsync` conductors).

---

## 7. UI-Agnostic DTO & XML Serialization

**Source:** `source/Components/AvalonDox.Core/Serialization/LayoutSerializerBase.cs`, `source/Components/AvalonDox/Serialization/LayoutDtoMapper.cs`, `source/Components/AvalonDox.Serializer.Xml/XmlLayoutSerializer.cs`

| File | Responsibility |
|:-----|:---------------|
| `source/Components/AvalonDox.Core/Interfaces/ILayoutSerializer.cs`, `source/Components/AvalonDox.Core/Serialization/LayoutSerializerBase.cs`, `source/Components/AvalonDox.Core/Serialization/LayoutSerializerExtensions.cs` | Format-agnostic serialization base (`Serialize`, `Deserialize`, `CaptureCurrentState`, `FixupLayout`, `LayoutSerializationCallback`, `UnresolvedContentHandling`). |
| `source/Components/AvalonDox.Core/Serialization/ISerializableLayout.cs`, `source/Components/AvalonDox.Core/Serialization/ILayoutDtoMapper.cs` | UI-agnostic layout element and mapper abstractions (`ISerializableDockingManager`, `ISerializableLayoutRoot`, `ISerializableLayoutAnchorable.ParkInHidden()`, `ISerializableLayoutDocument`). |
| `source/Components/AvalonDox.Core/Serialization/Dto/LayoutRootDto.cs` *(+ 13 sibling files in `Dto/`)* | 14 `.cs` files defining all **17** plain serialization DTO classes (`LayoutElementDto`, `LayoutGroupDto`, `LayoutPositionableGroupDto`, `LayoutContentDto`, `LayoutFloatingWindowDto`, `LayoutDocumentFloatingWindowDto`, `LayoutAnchorableFloatingWindowDto`, `LayoutRootDto`, `LayoutPanelDto`, `LayoutDocumentPaneGroupDto`, `LayoutDocumentPaneDto`, `LayoutAnchorablePaneGroupDto`, `LayoutAnchorablePaneDto`, `LayoutDocumentDto`, `LayoutAnchorableDto`, `LayoutAnchorSideDto`, `LayoutAnchorGroupDto`). |
| `source/Components/AvalonDox/Serialization/LayoutDtoMapper.cs` | Bidirectional `LayoutRoot` ↔ `LayoutRootDto` mapper (`ToDto`, `FromDto`, `ReconcileSelectedContent`, `RestoreLastFocusedDocument`). |
| `source/Components/AvalonDox.Serializer.Xml/XmlLayoutSerializer.cs` | Zero-dependency `System.Xml.Serialization.XmlSerializer` implementation with legacy v4 BOM/encoding tolerance and 12-attribute `"True"`/`"False"` boolean normalization. |

- **Entry points:** `XmlLayoutSerializer.Serialize(Stream/TextWriter/string)`, `XmlLayoutSerializer.Deserialize(Stream/TextReader/string)`, `LayoutSerializerBase.SerializeCore`, `LayoutSerializerBase.DeserializeCore`, `LayoutSerializerBase.FixupLayout`.
- **Call-flow (`Deserialize` Fixup Pipeline):**
  1. `LayoutSerializerBase.Deserialize` suspends `SuspendDocumentsSourceBinding` and `SuspendAnchorablesSourceBinding` inside `try`/`finally` and snapshots pre-existing layout items via `CaptureCurrentState()`.
  2. `XmlLayoutSerializer.DeserializeCore` normalizes legacy v4 XML booleans/encodings and deserializes `LayoutRootDto`, which `LayoutDtoMapper.FromDto` converts into a new `LayoutRoot`.
  3. `FixupLayout` fixes cached roots, relinks `PreviousContainerId` → `PreviousContainer` across content items and `LayoutAnchorGroup`s, pre-seeds `args.Content` from matching `ContentId`s, invokes `LayoutSerializationCallback`, applies `UnresolvedContentHandling` (`RemoveFromLayout()` or `ParkInHidden()` on anchorables; `Close()` on documents), and calls `CollectGarbage()`.
  4. Assigning `Manager.Layout = layout` swaps the visual tree, reconciles source bindings (skipping already-matched items without duplicating tabs), and schedules `RestoreDetachedAnchorables`.

---

## 8. 3-Tier Theme Engine (`Type1Legacy`, `Type2Hybrid`, `Type3New`)

**Source:** `source/Components/AvalonDox/Themes/Theme.cs`, `source/Components/AvalonDox/Themes/DictionaryTheme.cs`, `source/Components/AvalonDox/Themes/ThemeResourceAttacher.cs`, `source/Components/AvalonDox/ThemeManager.cs`

| Folder / File | Responsibility |
|:--------------|:---------------|
| `source/Components/AvalonDox/Themes/Theme.cs`, `source/Components/AvalonDox/Themes/DictionaryTheme.cs`, `source/Components/AvalonDox/Themes/GenericTheme.cs` | Abstract `Theme` (`GetResourceUri()`, settable `Name` with `DefaultName`), abstract `DictionaryTheme` (`protected` constructors, lazy cached `CreateResourceDictionary()`), and built-in `GenericTheme` (in namespace `AvalonDox.Themes.Type1Legacy` inside `AvalonDox.dll`). |
| `source/Components/AvalonDox/Themes/ThemeResourceAttacher.cs`, `source/Components/AvalonDox/ThemeManager.cs` | Exact reference-tracked `ResourceDictionary` swapping across all 5 visual hosts (`DockingManager`, floating windows, `DetachedAnchorableWindow`, `NavigatorWindow`, `OverlayWindow`) and `ThemeManager : IThemeManager` (case-insensitive `Name` deduplication). |
| `source/Components/AvalonDox.Themes.Type1Legacy/` | Pack-URI XAML themes (`AeroTheme`, `ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, `VisualStudio2010BlueTheme` [`"VisualStudio2010-Blue"`]), `AeroColors`, and `AeroSplineBorder` / `ExpressionSplineBorder` controls with frozen `po:Freeze="True"` resources. |
| `source/Components/AvalonDox.Themes.Type2Hybrid/` | Flat VS2013 `DictionaryTheme` subclasses (`Vs2013BlueTheme`, `Vs2013DarkTheme`, `Vs2013LightTheme`), `VsThemePaletteFactory` (decompressing embedded `.vstheme.gz`), `Type2Hybrid.Themes.ResourceKeys` (`92` keys), and `MenuKeys` (depends on `Type3New`). |
| `source/Components/AvalonDox.Themes.Type3New/` | `VsTheme`, `VsThemeExtension` (`{avalonDox:VsTheme ...}`), `VS2015*`, `VS2022*`, and `VS2026*` themes, `EmbeddedVsThemeFactory`, `Vs2026ThemeFactory`, `VsThemeParser` (`.vstheme`/`.vstheme.gz`), pure-C# zero-dependency `VsJsonThemeParser` (VS2026 JSON), `VsThemeResourceBuilder`, `Type3New.Themes.ResourceKeys` (`88` keys), and `MenuKeys` (`14` keys / `13` populated menu brushes). |

- **Entry points:** `DockingManager.OnThemeChanged`, `ThemeResourceAttacher.Apply`, `DictionaryTheme.CreateResourceDictionary()`, `VsTheme.FromJson`, `ThemeManager.ApplyTheme(string)`.
- **Call-flow (Live Runtime Theme Switch):**
  1. Assigning `dockManager.Theme = newTheme` (directly or via `ThemeManager.ApplyTheme`) invokes `DockingManager.OnThemeChanged`.
  2. `ThemeResourceAttacher` resolves either `dictionaryTheme.ThemeResourceDictionary` (building and caching `CreateResourceDictionary()` lazily on first access, with 100% frozen brushes/geometries) or `new ResourceDictionary { Source = theme.GetResourceUri() }`.
  3. `ThemeResourceAttacher` removes the exact previously attached theme `ResourceDictionary` reference (leaving app-merged dictionaries untouched) and merges the new dictionary across `DockingManager` and all open floating, detached, navigator, and overlay windows; on `ToggleDockingManager`, `ReapplyThemeStyles()` refreshes the 6 sidebar bars while keeping open toolboxes open.

---

## 9. UI-Agnostic MVVM Primitives & `IServiceCollection` DI

**Source:** `source/Components/AvalonDox.Core/Interfaces/IDockLayoutService.cs`, `source/Components/AvalonDox.Mvvm/DockLayoutService.cs`, `source/Components/AvalonDox.Mvvm/SideToggleManager.cs`, `source/Components/AvalonDox.DependencyInjection/ServiceCollectionExtensions.cs`

| File | Responsibility |
|:-----|:---------------|
| `source/Components/AvalonDox.Core/Interfaces/IDockable.cs`, `source/Components/AvalonDox.Core/Interfaces/IToolbox.cs`, `source/Components/AvalonDox.Core/Interfaces/IDock.cs`, `source/Components/AvalonDox.Core/Interfaces/IRootDock.cs`, `source/Components/AvalonDox.Core/Interfaces/IDocumentDock.cs` | Core ViewModel contracts (`IDockable`, `IToolbox`, `IRootDock`, `IDocumentDock`, `IToolDock`). *(Note: `IDockState`, `IAutoHideManager`, `IFloatingWindowService`, and `IDragDropHandler` are contract-only interfaces with no shipped implementation.)* |
| `source/Components/AvalonDox.Core/Interfaces/IDockLayoutService.cs`, `source/Components/AvalonDox.Core/DockLayoutServiceExtensions.cs`, `source/Components/AvalonDox.Core/DockZoneExtensions.cs` | `IDockLayoutService` contract, generic `OpenOrActivateDocument<T>` / `GetAnchorable<T>` helpers, and `DockZone.ToSide()` (`DockZone` → `ToolboxSide`) mapping. |
| `source/Components/AvalonDox.Mvvm/DockableBase.cs`, `source/Components/AvalonDox.Mvvm/ToolboxBase.cs`, `source/Components/AvalonDox.Mvvm/DockBase.cs`, `source/Components/AvalonDox.Mvvm/DockViewModels.cs` | Zero-dependency `netstandard2.0` base ViewModels (`DockableBase`, `ToolboxBase`, `Document`, `Tool`, `RootDock`, `DocumentDock`, `ToolDock`). |
| `source/Components/AvalonDox.Mvvm/Factory.cs`, `source/Components/AvalonDox.Mvvm/DockLayoutService.cs`, `source/Components/AvalonDox.Mvvm/SideToggleManager.cs` | Default `IRootDock` tree builder (`Factory`), `DockLayoutService`, and workspace sidebar group toggle coordinator (`SideToggleManager` with focus/restore memory). |
| `source/Components/AvalonDox.DependencyInjection/ServiceCollectionExtensions.cs`, `source/Components/AvalonDox.DependencyInjection/DockLayoutBuilder.cs`, `source/Components/AvalonDox.DependencyInjection/DockingOptions.cs`, `source/Components/AvalonDox.DependencyInjection/ToggleDockOptions.cs` | Secondary `Microsoft.Extensions.DependencyInjection` (`[2.1.1]`) registration extensions (`AddDockLayoutService`, `AddToolbox<T>`, `ConfigureDocking`, `ConfigureToggleDock`, `AddAvalonDoxThemeManager<T>`, `AddAvalonDoxSerializer<T>`). |

- **Entry points:** `new DockLayoutService(IEnumerable<IToolbox>)` *(Caliburn.Micro `SimpleContainer` primary path)*, `new SideToggleManager(IDockLayoutService)`, `services.AddDockLayoutService(Action<DockLayoutBuilder>)` *(secondary `IServiceCollection` path)*.
- **Call-flow (Service Construction → Workspace Binding):**
  1. In Caliburn.Micro's `SimpleContainer` (or `AddDockLayoutService`), singleton `IToolbox` instances are passed to `new DockLayoutService(toolboxes)`, which directly constructs `RootDock` (`DocumentDock` + `Left`/`Right`/`Bottom` `ToolDock`s grouped by `IToolbox.Zone`; `Factory` provides a separate customizable `IFactory` base).
  2. Non-default window policy (`AllowFloatingWindows`, `AllowDetachedWindows`) is set on `IDockLayoutService.Layout`.
  3. The shell ViewModel exposes `public IRootDock DockLayout => DockService.Layout;` (synchronized with `Conductor<T>.Collection.OneActive` via app-owned `DockLayoutConductor<T>`), which binds to `<avalonDox:DockingManager DockLayout="{Binding DockLayout}" />` or `<avalonDox:ToggleDockingManager DockLayout="{Binding DockLayout}" />`.

---

## Related Documentation

- [Architecture](architecture.md) — Layering, dependency rules, and `LayoutSyncBridge` channel directions.
- [Layout Model](layout-model.md) — `LayoutRoot` hierarchy, proportional sizing, and `CollectGarbage()` invariants.
- [Known Engine Quirks](../api-reference/known-engine-quirks.md) — Line-referenced runtime edge cases (`KQ-01`–`KQ-17`) and verified workarounds.
- [Fork Differences](../fork-differences.md) — Consumer summary of `NTLDR2/AvalonDox` (`v5.1.0`) vs. upstream `Dirkster99/AvalonDock`.
