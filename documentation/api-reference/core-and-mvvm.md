---
title: Core, MVVM & DI
layout: default
parent: API Reference
nav_order: 6
description: "API reference for AvalonDox.Core, AvalonDox.Mvvm, and AvalonDox.DependencyInjection."
---

# Core, MVVM & Dependency Injection Reference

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

{: .new }
> New in v5

This page documents the UI-agnostic `netstandard2.0` packages in AvalonDox v5:

- **`AvalonDox.Core`** — Core interfaces, enums, event args, drop-zone geometry rules, and `FactoryBase`
- **`AvalonDox.Mvvm`** — Zero-dependency view-model base classes, `DockLayoutService`, `SideToggleManager`, and `Factory`
- **`AvalonDox.DependencyInjection`** — `IServiceCollection` extensions (pins `Microsoft.Extensions.DependencyInjection` and `.Abstractions` to exactly `[2.1.1]`, zero OOB dependencies), `DockLayoutBuilder`, `DockingOptions`, and `ToggleDockOptions`

Install these `AvalonDox*` (`5.1.1`) packages from `nuget.org` or reference the projects under `source/Components/` from vendored source as described in [Installation](../getting-started/installation.md).

*(For `AvalonDox.Core.Serialization` and DTO types, see [Layout Serialization](../guides/serialization.md).)*

---

## 1. `AvalonDox.Core` Interfaces

**Source:** `source/Components/AvalonDox.Core/Interfaces/IDockable.cs`, `source/Components/AvalonDox.Core/Interfaces/IToolbox.cs`, `source/Components/AvalonDox.Core/Interfaces/IRootDock.cs`, `source/Components/AvalonDox.Core/Interfaces/IDockLayoutService.cs`, `source/Components/AvalonDox.Core/Interfaces/IThemeManager.cs`

### `IDockable`

Fundamental unit of dockable content or containers (`namespace AvalonDox.Core`). All properties are read/write.

| Member | Type | Description |
|:-------|:-----|:------------|
| `Id` | `string` | Unique identifier for lookup and serialization. The engine copies it to `LayoutContent.ContentId` only for `IToolbox` anchorables on `ToggleDockingManager` ([KQ-08](known-engine-quirks.md#kq-08)); otherwise bind `ContentId` to `Model.Id` in `LayoutItemContainerStyle`. |
| `Title` | `string` | Display title shown on tabs or headers. Copied once on insertion only for `IToolbox` anchorables on `ToggleDockingManager`; always bind `<Setter Property="Title" Value="{Binding Model.Title}" />` in `LayoutItemContainerStyle`. |
| `Context` | `object?` | Optional associated runtime data context. |
| `Owner` | `IDockable?` | Parent dock container that owns this dockable. |
| `Factory` | `IFactory?` | Factory managing this dockable. |
| `CanClose` | `bool` | Whether the dockable may be closed. |
| `CanPin` | `bool` | Whether the dockable may be pinned/auto-hidden. Checked by `FactoryBase.PinDockable`. |
| `CanFloat` | `bool` | Whether the dockable may be floated. Checked by `FactoryBase.FloatDockable`, but not applied to the WPF layout item ([KQ-09](known-engine-quirks.md#kq-09)). |
| `CanDrag` | `bool` | Whether the dockable may be dragged. |
| `CanDrop` | `bool` | Whether other dockables may be dropped onto this one. |
| `IsModified` | `bool` | Whether the content has unsaved changes. |
| `IsActive` | `bool` | Whether this dockable is currently active. |
| `DockState` | `DockState` | Current docking state (`Docked`, `AutoHidden`, `Float`, `Hidden`). Written by the `FactoryBase` operations. |
| `OnClose()` | `bool` | Called by `FactoryBase.CloseDockable` before closing; return `false` to veto. `DockingManager` never calls it when the user closes a tab. |
| `OnSelected()` | `void` | Application hook. No shipped code calls it. |

{: .note }
> The WPF engine reads only part of this tree when `DockLayout` is bound: `IDock.VisibleDockables`, `IRootDock.ActiveDockable`, `IDockable.Context` (to match the active content), `IToolDock.Alignment`, and `IRootDock.AllowFloatingWindows` / `AllowDetachedWindows` (plus one-time `IToolbox` seeding on `ToggleDockingManager`). `Title`, `Id`, the `Can*` flags, `IsModified`, `DockState`, `OnClose()`, and `OnSelected()` are view-model state: bind `Title`, `ContentId` ([KQ-08](known-engine-quirks.md#kq-08)), `CanClose`, and `CanFloat` ([KQ-09](known-engine-quirks.md#kq-09)) in `LayoutItemContainerStyle` (`LayoutItem` has no `CanPin`, `CanDrag`, or `CanDrop` DPs). To veto user closes in a Caliburn.Micro app, route `DocumentClosing` to the conductor as shown in [Caliburn.Micro Integration](../guides/caliburn-micro.md).

---

### `IDock`, `IRootDock`, `IDocumentDock` & `IToolDock`

Container interfaces extending `IDockable` (`namespace AvalonDox.Core`).

#### `IDock : IDockable`

| Property | Type | Description |
|:---------|:-----|:------------|
| `VisibleDockables` | `IList<IDockable>?` | Currently visible child dockables. |
| `ActiveDockable` | `IDockable?` | Currently active child dockable. |
| `DefaultDockable` | `IDockable?` | Fallback that `FactoryBase` makes active when the active dockable is pinned, floated, or closed. |
| `FocusedDockable` | `IDockable?` | Currently focused dockable. |
| `CanGoBack` | `bool` | Read-only. Whether backward navigation is available (`DockBase` returns `false`; override to implement). |
| `CanGoForward` | `bool` | Read-only. Whether forward navigation is available (`DockBase` returns `false`; override to implement). |

#### `IRootDock : IDock`

| Member | Type | Description |
|:-------|:-----|:------------|
| `FloatingDockables` | `IList<IDockable>?` | Dockables currently in floating windows. |
| `PinnedDockables` | `IList<IDockable>?` | Dockables currently pinned/auto-hidden to a side. |
| `DefaultLayout` | `IDockable?` | Default layout tree for reset scenarios. |
| `AllowFloatingWindows` | `bool` | Manager-wide policy allowing or disabling tear-off floating windows (`true` by default). When bound through `DockLayout`, pushed one way onto `DockingManager.AllowFloatingWindows`. |
| `AllowDetachedWindows` | `bool` | Manager-wide policy allowing or disabling standalone top-level tool windows (`true` by default). When bound through `DockLayout`, pushed one way onto `DockingManager.AllowDetachedWindows`. |
| `ShowWindows()` | `void` | Hook for showing floating windows associated with the root dock. `RootDock` implements it as an empty virtual and the engine never calls it. |
| `HideWindows()` | `void` | Hook for hiding floating windows associated with the root dock. `RootDock` implements it as an empty virtual and the engine never calls it. |

#### `IDocumentDock : IDock`

| Property | Type | Description |
|:---------|:-----|:------------|
| `CanCreateDocument` | `bool` | Whether new documents may be created in this dock. |

#### `IToolDock : IDock`

| Property | Type | Description |
|:---------|:-----|:------------|
| `Alignment` | `DockAlignment` | Side where this tool dock is aligned (`Left`, `Right`, `Top`, `Bottom`). With `DockLayout`, it selects the anchor side used to place the dock's children. |
| `IsExpanded` | `bool` | Whether the tool dock is expanded. View-model state only; the engine does not read it. |
| `AutoHide` | `bool` | Whether the tool dock uses auto-hide behavior. View-model state only; the engine does not read it. |

---

### `IToolbox : IDockable`

Contract for tool-window view models participating in `ToggleDockingManager` and `IDockLayoutService` (`namespace AvalonDox.Core`).

{: .important }
> `IsOpen`, `IsOpenByDefault`, `Shortcut`, `Icon`, and `ToolTipText` are honored only by `ToggleDockingManager`. On the classic `DockingManager` they have no visual effect ([KQ-10](known-engine-quirks.md#kq-10)).

| Property | Type | Description |
|:---------|:-----|:------------|
| `ToolTipText` | `string?` | Tooltip shown on the sidebar toggle button. Copied to the attached `ToggleDock.ToolTip` when `ToggleLayoutStrategy` inserts the anchorable; the button falls back to `Title` when no tooltip is set. |
| `Zone` | `DockZone` | Target sidebar zone (`LeftTop`, `LeftBottom`, `RightTop`, `RightBottom`, `BottomLeft`, `BottomRight`). The sidebar **Move To** menu does not write the new zone back ([KQ-12](known-engine-quirks.md#kq-12)). |
| `Shortcut` | `string?` | Optional WPF `KeyGesture` string (e.g. `"Ctrl+Shift+E"`). `ToggleDockingManager` registers a host-window `KeyBinding` and appends the shortcut to the button tooltip. |
| `IsOpenByDefault` | `bool` | Declarative startup visibility seed for fresh layouts. |
| `IsOpen` | `bool` | Live visibility state (`true` when docked or in a standalone window; `false` when collapsed to the sidebar). Setting it in code toggles the panel on `ToggleDockingManager`. |
| `Icon` | `object?` | Sidebar button icon: `ImageSource`, `DrawingImage`, a `UIElement` such as `Path`/`Viewbox`, or a string for font-icon glyphs. The button uses the attached `ToggleDock.Icon` first, then `IToolbox.Icon`, then `LayoutAnchorable.IconSource`; with none of them it shows the vertical rotated title text. |

---

### `IDockLayoutService` & `DockLayoutServiceExtensions`

Central MVVM layout orchestration service (`namespace AvalonDox.Core`). The behavior notes describe the default `AvalonDox.Mvvm.DockLayoutService` implementation.

| Member | Source | Signature & Description |
|:-------|:-------|:------------------------|
| `Layout` | `IDockLayoutService` | `IRootDock Layout { get; }` — Bind to `DockingManager.DockLayout` or `ToggleDockingManager.DockLayout`. |
| `ActiveDockable` | `IDockLayoutService` | `IDockable? ActiveDockable { get; set; }` — Active document or tool. `DockLayoutService` stores it on `Layout.ActiveDockable`, which the `DockLayout` bridge syncs with `DockingManager.ActiveContent`. |
| `Documents` | `IDockLayoutService` | `IEnumerable<IDockable> Documents { get; }` — Open documents. |
| `Anchorables` | `IDockLayoutService` | `IEnumerable<IDockable> Anchorables { get; }` — Registered toolboxes/anchorables. |
| `OpenDocument` | `IDockLayoutService` | `void OpenDocument(IDockable document)` — Adds the document if absent (setting its `Owner` to the document dock) and makes it active. |
| `CloseDocument` | `IDockLayoutService` | `void CloseDocument(IDockable document)` — Removes the document. If it was `ActiveDockable`, the last remaining document (or `null`) becomes active; otherwise the active dockable is unchanged. |
| `AnchorableStateChanged` | `IDockLayoutService` | `event EventHandler? AnchorableStateChanged` — Raised when a toolbox's `IsOpen` changes. `DockLayoutService` subscribes only to the toolboxes passed to its constructor. |
| `FindDocument<T>` | Extension | `T? FindDocument<T>(Func<T, bool> predicate) where T : class, IDockable` |
| `OpenOrActivateDocument<T>` | Extension | `T OpenOrActivateDocument<T>(Func<T, bool> predicate, Func<T> factory) where T : class, IDockable` — Activates the first match, or opens the result of `factory`. |
| `GetAnchorable<T>` | Extension | `T? GetAnchorable<T>() where T : class, IToolbox` |
| `ShowAnchorable` | Extension | `void ShowAnchorable(IDockable anchorable)` — Sets `IToolbox.IsOpen = true` (no effect for non-toolboxes; visible only on `ToggleDockingManager`, [KQ-10](known-engine-quirks.md#kq-10)). |
| `HideAnchorable` | Extension | `void HideAnchorable(IDockable anchorable)` — Sets `IToolbox.IsOpen = false` (same limits as `ShowAnchorable`). |
| `IsAnchorableOpen` | Extension | `bool IsAnchorableOpen(IDockable anchorable)` |
| `IsSideOpen` | Extension | `bool IsSideOpen(ToolboxSide side)` |

---

### `IFactory` & `FactoryBase`

Abstract factory and base orchestration class for creating and manipulating MVVM dock trees (`namespace AvalonDox.Core`). `FactoryBase` is abstract; `AvalonDox.Mvvm.Factory` is the shipped concrete subclass.

| Member | Signature | Description |
|:-------|:----------|:------------|
| `ContextLocator` | `IDictionary<string, Func<object?>>?` | Maps dockable `Id` strings to runtime `Context` factories, consulted by `InitLayout`. |
| `DockableLocator` | `IDictionary<string, Func<IDockable?>>?` | Storage slot for `Id` → `IDockable` factories. `FactoryBase` never reads it; use it from your subclass. |
| `CreateRootDock()` | `IRootDock` | Creates a new root dock container. |
| `CreateDocumentDock()` | `IDocumentDock` | Creates a new document dock container. |
| `CreateToolDock()` | `IToolDock` | Creates a new tool dock container. |
| `CreateList<T>(params T[])` | `IList<T>` | Creates an observable list populated with `items`. |
| `CreateLayout()` | `IRootDock` | Creates the initial layout tree. Abstract in `FactoryBase`; `Mvvm.Factory` returns an empty `RootDock`, so override it to compose children. |
| `InitLayout(IDockable)` | `void` | Recursively sets `Owner`, `Factory`, and `Context` (from `ContextLocator`) across the tree. |
| `MoveDockable(IDock, IDock, IDockable)` | `void` | Moves `dockable` from `source` to `target` and activates it. |
| `PinDockable(IDockable)` | `void` | Toggles `dockable` between `PinnedDockables` (`AutoHidden`) and its `Owner` dock (`Docked`) when `CanPin` is `true`. |
| `FloatDockable(IDockable)` | `void` | Moves `dockable` into the root's `FloatingDockables` (`Float`) when `CanFloat` is `true`. |
| `CloseDockable(IDockable)` | `void` | Calls `dockable.OnClose()` and removes it (`DockState.Hidden`) if not vetoed. Does not check `CanClose`. |

`FactoryBase` raises four `protected virtual` lifecycle hooks: `OnDockableMoved(IDockable, IDock source, IDock target)` from `MoveDockable`, `OnDockablePinned(IDockable)` from `PinDockable`, `OnDockableFloated(IDockable)` from `FloatDockable`, and `OnDockableClosed(IDockable)` from `CloseDockable`. It also declares `OnDockableAdded(IDockable, IDock parent)` and `OnActiveDockableChanged(IDock, IDockable?)`, but no `FactoryBase` method calls them; raise them yourself from your subclass ([KQ-14](known-engine-quirks.md#kq-14)).

---

### UI-Agnostic Host & Service Interfaces

| Interface | Key Members | Shipped implementation / consumer |
|:----------|:------------|:----------------------------------|
| `IDockingManager` | `DockLayout`, `ActiveContent`, `DocumentsSource`, `AnchorablesSource`, `AutoHideDelay`, `SupportsAutoHideFlyout`, `AllowMixedOrientation`, `AllowFloatingWindows`, `AllowDetachedWindows`, plus UI-agnostic `DocumentClosing`/`Closed`, `AnchorableClosing`/`Closed`/`Hiding`/`Hidden`, `ContentFloating`/`Floated`/`Docking`/`Docked`, `ActiveContentChanged`, `LayoutChanging`, and `LayoutChanged` events. Inherits `ISerializableDockingManager` (`AvalonDox.Core.Serialization`): `Layout` (`ISerializableLayoutRoot`), `SuspendDocumentsSourceBinding` and `SuspendAnchorablesSourceBinding` (`bool` properties), and `DtoMapper` (`ILayoutDtoMapper`, read-only). | `DockingManager` and `ToggleDockingManager`. |
| `ILayoutSerializer` | `LayoutSerializationCallback`, `Serialize(Stream)`, `Deserialize(Stream)`, `Serialize(string filepath)`, `Deserialize(string filepath)`, plus `LayoutSerializerExtensions.Serialize(TextWriter)` and `Deserialize(TextReader)`. | `LayoutSerializerBase` (abstract) and `XmlLayoutSerializer`; see [Layout Serialization](../guides/serialization.md). |
| `IDockState` | `void Save(IRootDock rootDock)`, `void Restore(IRootDock rootDock)`. | Contract only: no shipped implementation, and `DockingManager` never resolves or calls it. |
| `IAutoHideManager` | `int AutoHideDelayMs { get; set; }`, `void ShowAutoHide(string contentId)`, `void HideAutoHide()`, `bool IsAutoHideVisible { get; }`, `string CurrentAutoHideContentId { get; }`. | Contract only: no shipped implementation, and `DockingManager` never resolves or calls it. |
| `IFloatingWindowService` | `bool Float(string contentId)`, `int FloatingWindowCount { get; }`, `void CloseAllFloatingWindows()`, `FloatingWindowCreated`, `FloatingWindowClosed`. | Contract only: no shipped implementation, and `DockingManager` never resolves or calls it. |
| `IDragDropHandler` | `bool CanDrop(string contentId, string targetContentId, DockPosition position)`, `bool IsDragDropEnabled { get; set; }`. | Contract only: no shipped implementation, and `DockingManager` never resolves or calls it. |
| `IThemeInfo` / `IThemeManager` | `IThemeInfo` (`Name`, `ResourceUri`); `IThemeManager` (`CurrentThemeName`, `IReadOnlyList<IThemeInfo> AvailableThemes`, `bool ApplyTheme(string themeName)`, `ThemeChanged`). | `AvalonDox.Themes.Theme` implements `IThemeInfo`. `AvalonDox.ThemeManager` implements `IThemeManager`: `ThemeManager(IEnumerable<Theme> themes = null)`, `RegisterTheme(Theme)` (first registration of a name wins, case-insensitive), `Attach(DockingManager)`, and `ApplyTheme(name)`, which sets `DockingManager.Theme` on the attached manager. Register it with `AddAvalonDoxThemeManager<ThemeManager>()`, then call `Attach` from the view. |

---

## 2. `AvalonDox.Core` Enums, Events & Geometry Helpers

**Source:** `source/Components/AvalonDox.Core/Enums.cs`, `source/Components/AvalonDox.Core/DockZoneExtensions.cs`, `source/Components/AvalonDox.Core/DockLayoutServiceExtensions.cs`, `source/Components/AvalonDox.Core/Controls/OverlayPreviewRules.cs`

### Enumerations

| Enum | Namespace | Values |
|:-----|:----------|:-------|
| `DockState` | `AvalonDox.Core` | `Docked`, `AutoHidden`, `Float`, `Hidden` |
| `DockAlignment` | `AvalonDox.Core` | `Left`, `Right`, `Top`, `Bottom` |
| `DockZone` | `AvalonDox.Core` | `LeftTop`, `LeftBottom`, `RightTop`, `RightBottom`, `BottomLeft`, `BottomRight` *(convert to `ToolboxSide` with the `DockZoneExtensions.ToSide()` extension: `zone.ToSide()`)* |
| `ToolboxSide` | `AvalonDox.Core` | `Left`, `Right`, `Bottom` |
| `DockPosition` | `AvalonDox.Core` | `None`, `Left`, `Right`, `Top`, `Bottom`, `Center`, `Float` |
| `UnresolvedContentHandling` | `AvalonDox.Core` | `Remove`, `Hide` |
| `DropTargetType` | `AvalonDox.Controls` *(in `AvalonDox.Core`)* | `DockingManagerDockLeft`/`Top`/`Right`/`Bottom`, `DocumentPaneDockLeft`/`Top`/`Right`/`Bottom`/`Inside`, `DocumentPaneGroupDockInside`, `AnchorablePaneDockLeft`/`Top`/`Right`/`Bottom`/`Inside`, `DocumentPaneDockAsAnchorableLeft`/`Top`/`Right`/`Bottom` |

### UI-Agnostic Event Args (`AvalonDox.Core.Events`)

| Class | Base Type | Key Properties |
|:------|:----------|:---------------|
| `DocumentEventArgs` | `EventArgs` | `ISerializableLayoutDocument Document` |
| `DocumentCancelEventArgs` | `CancelEventArgs` | `ISerializableLayoutDocument Document`, `bool Cancel` |
| `AnchorableEventArgs` | `EventArgs` | `ISerializableLayoutAnchorable Anchorable` |
| `AnchorableCancelEventArgs` | `CancelEventArgs` | `ISerializableLayoutAnchorable Anchorable`, `bool Cancel`, `bool CloseInsteadOfHide` |
| `ContentEventArgs` | `EventArgs` | `ISerializableLayoutContent Content` |
| `ContentCancelEventArgs` | `CancelEventArgs` | `ISerializableLayoutContent Content`, `bool Cancel` |

### Shared Overlay Geometry Helpers (`AvalonDox.Controls` in `AvalonDox.Core`)

- **`OverlayPreviewRules`:** `TryComputePanePreviewRect(...)` and `TryComputeManagerPreviewRect(...)` — pure logical-pixel drop preview rectangle calculations shared without WPF dependencies.
- **`OverlayTabTargetRules`:** `ShouldUseAsTrailingTabCandidate(...)` and `TryComputeTrailingTabDropArea(...)` — tab strip trailing drop-zone calculations.

---

## 3. `AvalonDox.Mvvm` Classes

**Source:** `source/Components/AvalonDox.Mvvm/DockableBase.cs`, `source/Components/AvalonDox.Mvvm/ToolboxBase.cs`, `source/Components/AvalonDox.Mvvm/DockLayoutService.cs`, `source/Components/AvalonDox.Mvvm/SideToggleManager.cs`, `source/Components/AvalonDox.Mvvm/Factory.cs`

Zero-dependency `INotifyPropertyChanged` implementations (`namespace AvalonDox.Mvvm`, decorated with `[DataContract]` / `[DataMember]` attributes for ViewModel state persistence):

| Type | Inherits / Implements | Purpose |
|:-----|:----------------------|:--------|
| `DockableBase` *(abstract)* | `INotifyPropertyChanged`, `IDockable` | Base view model with `protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)` (returns `false` when the value is unchanged), `protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)`, and `protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)`. Defaults `CanClose`, `CanPin`, `CanFloat`, `CanDrag`, `CanDrop` to `true`, and `DockState` to `DockState.Docked`. `OnClose()` returns `true` and `OnSelected()` does nothing (both virtual). `Context`, `Owner`, `Factory`, and `IsActive` are `[IgnoreDataMember]`. |
| `ToolboxBase` *(abstract)* | `DockableBase`, `IToolbox` | Base class for sidebar toolboxes (`Zone` defaults to `DockZone.LeftTop`, `IsOpenByDefault` to `false`). `IsOpen` and `Icon` are `[IgnoreDataMember]`. |
| `DockBase` *(abstract)* | `DockableBase`, `IDock` | Base container for child dockables (`VisibleDockables`, `ActiveDockable`, `DefaultDockable`, `FocusedDockable`; virtual `CanGoBack` / `CanGoForward` return `false`). |
| `RootDock` | `DockBase`, `IRootDock` | Root layout VM (`FloatingDockables`, `PinnedDockables`, `DefaultLayout`, `AllowFloatingWindows`, `AllowDetachedWindows`). An `[OnDeserializing]` callback resets both `Allow*` policies to `true` before data-contract deserialization. `ShowWindows()` / `HideWindows()` are empty virtuals. |
| `DocumentDock` | `DockBase`, `IDocumentDock` | Document tab container VM (`CanCreateDocument` defaults to `true`). |
| `ToolDock` | `DockBase`, `IToolDock` | Tool pane container VM (`Alignment` defaults to `DockAlignment.Left`; `IsExpanded`, `AutoHide`). |
| `Document` | `DockableBase` | Concrete leaf view model for documents. |
| `Tool` | `DockableBase` | Concrete leaf view model for tools/anchorables. |
| `DockLayoutService` | `IDockLayoutService` | Default layout service. `DockLayoutService(IEnumerable<IToolbox> toolboxes)` builds the tree once, in the constructor: a `RootDock` (`Id = "Root"`) containing a `DocumentDock` (`Id = "Documents"`) and one `ToolDock` for each side that has toolboxes (`Id = "Tools_Left"`, `"Tools_Right"`, `"Tools_Bottom"`). Pass every toolbox up front; the service has no API to add toolboxes later. |
| `SideToggleManager` | — | `SideToggleManager(IDockLayoutService layoutService)`. `Toggle(ToolboxSide)` hides all open toolboxes on `Left`, `Right`, or `Bottom` while remembering which ones were open, so the next call restores them. If nothing on that side is open and nothing is remembered, it opens the first toolbox on the side. Works through `IToolbox.IsOpen`, so it has a visible effect only on `ToggleDockingManager` ([KQ-10](known-engine-quirks.md#kq-10)). |
| `Factory` | `FactoryBase` | Concrete `IFactory` creating `RootDock`, `DocumentDock`, `ToolDock`, and `ObservableCollection<T>`. `CreateLayout()` returns an empty `RootDock`. |

### Registering without `Microsoft.Extensions.DependencyInjection`

`AddDockLayoutService` is a thin wrapper. With Caliburn.Micro's `SimpleContainer` (or any other container), construct the services yourself and apply the window policy that `DockingOptions` would set:

```csharp
using AvalonDox.Core;
using AvalonDox.Mvvm;
using Caliburn.Micro;

public sealed class ExplorerViewModel : ToolboxBase // app-defined
{
	public ExplorerViewModel()
	{
		Id = "Explorer";
		Title = "Explorer";
		Zone = DockZone.LeftTop;
		IsOpenByDefault = true;
	}
}

public static class DockContainerSetup
{
	// Call from your BootstrapperBase.Configure() override.
	public static void Register(SimpleContainer container)
	{
		var explorer = new ExplorerViewModel();

		// DockLayoutService builds its tree in the constructor, so pass every toolbox now.
		var layoutService = new DockLayoutService(new IToolbox[] { explorer });
		layoutService.Layout.AllowFloatingWindows = true;
		layoutService.Layout.AllowDetachedWindows = false;

		container.Instance(explorer);
		container.Instance<IDockLayoutService>(layoutService);
		container.Instance(new SideToggleManager(layoutService));
	}
}
```

See [Caliburn.Micro Integration](../guides/caliburn-micro.md) for the bootstrapper, the conductor sync, and close routing.

---

## 4. `AvalonDox.DependencyInjection` Classes

**Source:** `source/Components/AvalonDox.DependencyInjection/ServiceCollectionExtensions.cs`, `source/Components/AvalonDox.DependencyInjection/DockLayoutBuilder.cs`, `source/Components/AvalonDox.DependencyInjection/DockingOptions.cs`, `source/Components/AvalonDox.DependencyInjection/ToggleDockOptions.cs`

DI registration types (`namespace AvalonDox.DependencyInjection`):

| Type | Key Members |
|:-----|:------------|
| `ServiceCollectionExtensions` | `AddDockLayoutService(Action<DockLayoutBuilder> configure)`, `AddDockLayoutService()`, `AddDockLayoutService<TService>()`, `AddAvalonDox<TFactory>(ServiceLifetime lifetime = ServiceLifetime.Singleton)` (registers `TFactory` and `IFactory`), `AddAvalonDoxSerializer<TSerializer>()`, `AddAvalonDoxState<TState>()`, `AddAvalonDoxThemeManager<TThemeManager>()` (registers `TThemeManager` and `IThemeManager`), `AddDockingManager(Func<IServiceProvider, IDockingManager> factory)`, `AddAutoHideManager<TAutoHide>()`, `AddFloatingWindowService<TFloating>()`, `AddDragDropHandler<TDragDrop>()`. All registrations are singletons except `AddAvalonDox`, which uses `lifetime`. The `IDockState`, `IAutoHideManager`, `IFloatingWindowService`, and `IDragDropHandler` helpers only register your own implementation; nothing in AvalonDox resolves those services. |
| `DockLayoutBuilder` | `ConfigureDocking(Action<DockingOptions>? configure = null)`, `ConfigureToggleDock(Action<ToggleDockOptions>? configure = null)`, `AddToolbox<T>()`, `AddToolbox<T>(Func<IServiceProvider, T> factory)`. Both `Configure*` methods mutate one shared `ToggleDockOptions` instance, registered as both `ToggleDockOptions` and `DockingOptions`. `AddToolbox<T>` registers singleton `T` and forwards `IToolbox` to it ([KQ-16](known-engine-quirks.md#kq-16)). |
| `DockingOptions` | `AllowFloatingWindows` (`true`), `AllowDetachedWindows` (`true`). |
| `ToggleDockOptions : DockingOptions` | `ButtonSize` (`25`), `DefaultDockWidth` (`250`), `DefaultDockHeight` (`200`), `LayoutPriority` (`string`, default `"BottomFullWidth"`; a name of the `AvalonDox.DockLayoutPriority` enum for `ToggleDockingManager.LayoutPriority`), `ShowHeaderMinimizeButton` (`true`), `ShowHeaderOptionsButton` (`true`). |

What each `AddDockLayoutService` overload registers:

| Overload | Registers |
|:---------|:----------|
| `AddDockLayoutService(Action<DockLayoutBuilder> configure)` | The builder's options (`ToggleDockOptions` + `DockingOptions`, even if no `Configure*` method was called), the toolboxes added with `AddToolbox<T>`, a singleton `IDockLayoutService` (`DockLayoutService` over all registered `IToolbox` services, with `DockingOptions` copied onto `Layout.AllowFloatingWindows` / `AllowDetachedWindows`), and a singleton `SideToggleManager`. |
| `AddDockLayoutService()` | A singleton `IDockLayoutService` (`DockLayoutService` over all registered `IToolbox` services) and a singleton `SideToggleManager`. Registers no options; `DockingOptions` are applied only if you registered them yourself. |
| `AddDockLayoutService<TService>()` | Only `IDockLayoutService` → `TService` (singleton). No `SideToggleManager`, no options. |

{: .note }
> `DockingOptions` reach the docking manager automatically (through `Layout` and the `DockLayout` binding). Nothing in AvalonDox reads `ToggleDockOptions`: resolve it and copy its values onto your `ToggleDockingManager` yourself, parsing `LayoutPriority` with `Enum.TryParse<DockLayoutPriority>`. See the [Dependency Injection guide](../guides/dependency-injection.md).
