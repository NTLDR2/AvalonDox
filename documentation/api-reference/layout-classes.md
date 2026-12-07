---
title: Layout Classes
layout: default
parent: API Reference
nav_order: 3
description: "Complete API reference for AvalonDox.Layout classes, enums, extension methods, ILayoutEngine, and layout interfaces."
---

# Layout Classes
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

All layout tree classes, enums, traversal extension methods, and structural interfaces reside in `AvalonDox.Layout` (with `ILayoutEngine` and `DefaultLayoutEngine` in `AvalonDox`).
{: .fs-6 .fw-300 }

## Table of Contents
{: .no_toc .text-delta }

1. TOC
{:toc}

---

## Exact Class Inheritance Hierarchy

**Source:** `source/Components/AvalonDox/Layout/LayoutElement.cs`, `source/Components/AvalonDox/Layout/LayoutGroup.cs`, `source/Components/AvalonDox/Layout/LayoutRoot.cs`

```text
System.Windows.DependencyObject
└── LayoutElement (abstract : ILayoutElement, ISerializableLayoutElement)
    ├── LayoutRoot (: ILayoutContainer, ILayoutRoot, ISerializableLayoutRoot)
    ├── LayoutContent (abstract : IComparable<LayoutContent>, ILayoutPreviousContainer, ISerializableLayoutContent, ISerializablePreviousContainer)
    │   ├── LayoutDocument (: ISerializableLayoutDocument)
    │   └── LayoutAnchorable (: ISerializableLayoutAnchorable)
    ├── LayoutGroupBase (abstract : ISerializableLayoutContainer)
    │   └── LayoutGroup<T> (abstract : ILayoutGroup)
    │       ├── LayoutAnchorSide (: LayoutGroup<LayoutAnchorGroup>)
    │       ├── LayoutAnchorGroup (: LayoutGroup<LayoutAnchorable>, ILayoutPreviousContainer, ILayoutPaneSerializable, ...)
    │       └── LayoutPositionableGroup<T> (abstract : LayoutGroup<T>)
    │           ├── LayoutPanel (: LayoutPositionableGroup<ILayoutPanelElement>, ILayoutPanelElement, ILayoutOrientableGroup, ILayoutElementWithVisibility)
    │           ├── LayoutDocumentPaneGroup (: LayoutPositionableGroup<ILayoutDocumentPane>, ILayoutDocumentPane, ILayoutOrientableGroup)
    │           ├── LayoutDocumentPane (: LayoutPositionableGroup<LayoutContent>, ILayoutDocumentPane, ILayoutContentSelector, ILayoutPaneSerializable, ...)
    │           ├── LayoutAnchorablePaneGroup (: LayoutPositionableGroup<ILayoutAnchorablePane>, ILayoutAnchorablePane, ILayoutOrientableGroup)
    │           └── LayoutAnchorablePane (: LayoutPositionableGroup<LayoutAnchorable>, ILayoutAnchorablePane, ILayoutContentSelector, ILayoutPaneSerializable, ...)
    └── LayoutFloatingWindow (abstract : ILayoutContainer)
        ├── LayoutDocumentFloatingWindow (: ILayoutElementWithVisibility)
        └── LayoutAnchorableFloatingWindow (: ILayoutElementWithVisibility)
```

{: .note }
> - `LayoutRoot` and `LayoutFloatingWindow` inherit directly from `LayoutElement` (implementing `ILayoutContainer`), **not** from `LayoutGroup<T>`.
> - `LayoutElement`, `LayoutGroup<T>`, and `LayoutContent` declare `internal` constructors, so custom subclasses outside `AvalonDox.dll` must inherit from concrete leaf classes (`LayoutDocument`, `LayoutAnchorable`, `LayoutPanel`, etc.) if needed.
> - In MVVM applications (`DockLayout` + `IDockLayoutService` or Caliburn.Micro `Conductor<T>`), open, activate, and close items through your ViewModels rather than mutating `Children` collections directly; see [Caliburn.Micro Integration](../guides/caliburn-micro.md).

---

## `LayoutElement` (Abstract Base)

**Source:** `source/Components/AvalonDox/Layout/LayoutElement.cs`

Base class for every node in the layout tree.

| Member | Type | Access | Description |
|:-------|:-----|:-------|:------------|
| `Parent` | `ILayoutContainer` | `get; set` | Parent container (`null` on `LayoutRoot` or detached elements). Attaching or re-parenting an element inside a `LayoutRoot` fires `LayoutRoot.Updated`; detaching (`Parent = null`) does **not** fire `Updated` ([KQ-15](known-engine-quirks.md#kq-15)). |
| `Root` | `ILayoutRoot` | `get` | Walks `Parent` pointers up to the owning `LayoutRoot` (or `null` if unparented). |
| `PropertyChanging` / `PropertyChanged` | `event` | — | Standard `INotifyPropertyChanging` and `INotifyPropertyChanged` notifications. |
| `FixCachedRootOnDeserialize()` | `void` | method | Refreshes cached root reference after deserialization. |

---

## `LayoutRoot`

**Source:** `source/Components/AvalonDox/Layout/LayoutRoot.cs`

Root container of the layout tree (`[ContentProperty(nameof(RootPanel))]`).

| Property | Type | Access | Description |
|:---------|:-----|:-------|:------------|
| `Manager` | `DockingManager` | `get` (`internal set`) | Owning `DockingManager` (assigned when set on `DockingManager.Layout`). |
| `RootPanel` | `LayoutPanel` | `get; set` | Primary docked panel tree. Assigning `null` initializes a new `LayoutPanel(new LayoutDocumentPane())`. |
| `TopSide` / `BottomSide` / `LeftSide` / `RightSide` | `LayoutAnchorSide` | `get; set` | Auto-hide edge containers initialized automatically by the constructor. |
| `FloatingWindows` | `ObservableCollection<LayoutFloatingWindow>` | `get` | Active `LayoutDocumentFloatingWindow` and `LayoutAnchorableFloatingWindow` models. |
| `Hidden` | `ObservableCollection<LayoutAnchorable>` | `get` | Hidden tool windows (`IsHidden == true`). |
| `ActiveContent` | `LayoutContent` | `get; set` | Currently focused `LayoutDocument` or `LayoutAnchorable`. |
| `LastFocusedDocument` | `LayoutContent` | `get` | Most recently active document-well item. |
| `Children` / `ChildrenCount` | `IEnumerable<ILayoutElement>` / `int` | `get` | Enumerates `RootPanel`, `FloatingWindows`, all 4 `LayoutAnchorSide`s, and `Hidden`. |

| Method / Event | Signature | Description |
|:---------------|:----------|:------------|
| `CollectGarbage()` | `void` | Removes empty panes, pane groups, panels, floating windows, and stale `PreviousContainer` references while preserving at least one main-window `LayoutDocumentPane` (re-homing the last floating document pane into the main window if needed). |
| `RemoveChild(ILayoutElement)` / `ReplaceChild(old, new)` | `void` | `ILayoutContainer` child management. |
| `Updated` | `event EventHandler` | Raised when an element's `Parent` changes **and** its new `Root` is this `LayoutRoot`. Not raised when an element is detached (`Parent = null`); use `ElementRemoved` to observe removals ([KQ-15](known-engine-quirks.md#kq-15)). |
| `ElementAdded` / `ElementRemoved` | `event EventHandler<LayoutElementEventArgs>` | Raised when an element enters or leaves this `LayoutRoot` (`LayoutElementEventArgs.Element` exposes the affected `LayoutElement`). |

---

## Group & Positionable Base Classes

**Source:** `source/Components/AvalonDox/Layout/LayoutGroupBase.cs`, `source/Components/AvalonDox/Layout/LayoutGroup.cs`, `source/Components/AvalonDox/Layout/LayoutPositionableGroup.cs`

### `LayoutGroupBase` & `LayoutGroup<T>`

| Member | Type | Description |
|:-------|:-----|:------------|
| `Children` | `ObservableCollection<T>` | Typed child collection; adding an element automatically detaches it from its old parent and sets `element.Parent = this`. |
| `ChildrenCount` | `int` | Number of direct children (`get`). |
| `IsVisible` | `bool` | Computed visibility based on child visibility (`ComputeVisibility()`, `get`). |
| `MoveChild(oldIndex, newIndex)` | `void` | Reorders a child within `Children`. |
| `IndexOfChild` / `InsertChildAt` / `RemoveChildAt` / `RemoveChild` / `ReplaceChild` / `ReplaceChildAt` | methods | `ILayoutGroup` / `ILayoutContainer` manipulation methods. |
| `ChildrenCollectionChanged` | `event EventHandler` | Raised when `Children` changes directly. |
| `ChildrenTreeChanged` | `event EventHandler<ChildrenTreeChangedEventArgs>` | Bubbles `ChildrenTreeChangedEventArgs` (`Change`: `DirectChildrenChanged` or `TreeChanged`) up ancestor groups. Note: `Add` actions raise `DirectChildrenChanged` on every ancestor group as well, whereas non-`Add` changes propagate `TreeChanged` to ancestors. |

### `LayoutPositionableGroup<T>`

Inherited by `LayoutPanel`, `LayoutDocumentPane`, `LayoutDocumentPaneGroup`, `LayoutAnchorablePane`, and `LayoutAnchorablePaneGroup`:

| Property / Method | Type | Default | Description |
|:------------------|:-----|:--------|:------------|
| `DockWidth` / `DockHeight` | `GridLength` | `1*` | Docked width and height (`Pixel`, `Star`, or `Auto`). |
| `DockMinWidth` / `DockMinHeight` | `double` | `25.0` | Minimum docked pixel dimensions. |
| `FixedDockWidth` / `FixedDockHeight` | `double` | — | Effective pixel size clamped to `DockMinWidth` / `DockMinHeight`. |
| `ResizableAbsoluteDockWidth` / `ResizableAbsoluteDockHeight` | `double` | `0.0` | Runtime pixel dimensions adjusted by `LayoutGridControl<T>.AdjustFixedChildrenPanelSizes` when container space shrinks below preferred size (active only when `DockWidth` / `DockHeight` is `Pixel`/`IsAbsolute`; splitter drags update `DockWidth` / `DockHeight` directly). |
| `CalculatedDockMinWidth()` / `CalculatedDockMinHeight()` | `double` | — | Effective minimum width/height accounting for visible children and splitter thickness. |
| `FloatingLeft` / `FloatingTop` / `FloatingWidth` / `FloatingHeight` | `double` | `0.0` | Saved/active floating window geometry. |
| `IsMaximized` | `bool` | `false` | Whether the floating window for this group is maximized. |
| `AllowDuplicateContent` | `bool` | `true` | Whether duplicate content items are permitted. |
| `CanRepositionItems` | `bool` | `true` | Whether child tabs can be reordered by dragging. |
| `FloatingPropertiesUpdated` | `event EventHandler` | — | Raised when `KeepInsideNearestMonitor` clamps off-screen `RootPanel` bounds on floating-window creation, and when `LayoutFloatingWindowControl` updates bounds or `IsMaximized` on resize, move completion (`WM_EXITSIZEMOVE`), or `IsMaximized` changes. |

---

## `LayoutPanel`

**Source:** `source/Components/AvalonDox/Layout/LayoutPanel.cs`

Primary structural split container (`[ContentProperty(nameof(Children))]`).

| Member | Type | Default | Description |
|:-------|:-----|:--------|:------------|
| `LayoutPanel()` / `LayoutPanel(ILayoutPanelElement firstChild)` | constructors | — | Creates an empty panel or one seeded with `firstChild`. |
| `Orientation` | `Orientation` | `Horizontal` | `Orientation.Horizontal` (left-to-right) or `Orientation.Vertical` (top-to-bottom). |
| `CanDock` | `bool` (DP) | `true` | Whether interactive docking into this panel is allowed. |
| `Children` | `ObservableCollection<ILayoutPanelElement>` | empty | Child panels, pane groups, and panes. |

---

## `LayoutContent`, `LayoutDocument` & `LayoutAnchorable`

**Source:** `source/Components/AvalonDox/Layout/LayoutContent.cs`, `source/Components/AvalonDox/Layout/LayoutDocument.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorable.cs`

### `LayoutContent` (Abstract Base)

`[ContentProperty(nameof(Content))]` — shared by `LayoutDocument` and `LayoutAnchorable`. `LayoutDtoMapper` persists `Title`, `ContentId`, `IsSelected`, `IsLastFocusedDocument`, `FloatingLeft`/`Top`/`Width`/`Height`, `IsMaximized`, `CanClose`, `CanFloat`, `CanShowOnHover`, `LastActivationTimeStamp`, `PreviousContainerId`, and `PreviousContainerIndex`; runtime-only members are noted below.

| Property | Type | Default | Description |
|:---------|:-----|:--------|:------------|
| `Title` | `string` (DP) | `null` | Display title on tabs and headers (persisted). |
| `ContentId` | `string` (DP) | `null` | Serialization identifier (persisted; falls back to `FrameworkElement.Name` when `Content` is a named `FrameworkElement`; see [KQ-08](known-engine-quirks.md#kq-08) for MVVM bindings). |
| `Content` | `object` | `null` | Hosted `UIElement` or MVVM ViewModel (runtime-only; re-linked via `ContentId` on restore). |
| `IconSource` | `ImageSource` | `null` | Optional tab/header icon (runtime-only). |
| `ToolTip` | `object` | `null` | Tab tooltip (**not serialized in v5**; bind in XAML styles or ViewModels). |
| `IsActive` | `bool` | `false` | Whether this item is the active content of `LayoutRoot` (runtime-only; active document restore uses `IsLastFocusedDocument`). |
| `IsSelected` | `bool` | `false` | Whether this item is selected in its parent pane (persisted). |
| `IsLastFocusedDocument` | `bool` | `false` | Read-only (`get`); `true` for `LayoutRoot.LastFocusedDocument` (persisted). |
| `IsFloating` | `bool` | — | Read-only (`get`); `true` when parented inside a `LayoutFloatingWindow`. |
| `IsEnabled` | `bool` | `true` | Whether the tab can be selected/activated (runtime-only; not serialized). |
| `CanClose` | `bool` | `true` (`LayoutDocument`), `false` (`LayoutAnchorable`) | Whether closing is permitted (persisted). |
| `CanFloat` | `bool` | `true` | Whether tearing off into a floating window is permitted (persisted; see [KQ-09](known-engine-quirks.md#kq-09) for MVVM). |
| `CanShowOnHover` | `bool` | `true` | Whether hovering an auto-hide tab expands the flyout (persisted). |
| `FloatingLeft` / `FloatingTop` / `FloatingWidth` / `FloatingHeight` | `double` | `0.0` | Floating (and detached) window coordinates and size (persisted). |
| `IsMaximized` | `bool` | `false` | Maximized state when floating or detached (persisted). |
| `LastActivationTimeStamp` | `DateTime?` | `null` | Timestamp updated whenever `IsActive` becomes `true` (persisted; orders `Ctrl+Tab` navigation). |
| `PreviousContainerIndex` | `int` | `-1` | Tab index inside `PreviousContainer` (persisted when `PreviousContainerId` is set). |
| `TabItem` | `LayoutDocumentTabItem` | `null` | Associated document tab visual (`get`, `internal set`; runtime-only). |

*(Note: `PreviousContainer` and `PreviousContainerId` are `protected` on `LayoutContent` and exposed publicly via explicit `ILayoutPreviousContainer` implementation.)*

| Method | Signature | Description |
|:-------|:----------|:------------|
| `Float()` | `void` | If `PreviousContainer` is already inside a `LayoutFloatingWindow`, swaps the item back into that container directly; otherwise starts a new floating window via `DockingManager` (gated by `AllowFloatingWindows`, `CanFloat`, and the cancellable `ContentFloating` event; see also [KQ-04](known-engine-quirks.md#kq-04)). |
| `Dock()` | `void` | Returns a floating item to its `PreviousContainer` (or docks via `InternalDock()`), raising `DockingManager.ContentDocked` without raising `ContentDocking` ([KQ-03](known-engine-quirks.md#kq-03)). |
| `DockAsDocument()` | `void` | Docks the item as a tab inside a main-window `LayoutDocumentPane`, raising `ContentDocked` (without `ContentDocking`, [KQ-03](known-engine-quirks.md#kq-03)) if previously floating. |
| `Close()` | `abstract void` | Closes the item (invokes `DockingManager` close pipeline when attached to a manager). |
| `CompareTo(LayoutContent other)` | `int` | Compares `Content` if `IComparable`, otherwise compares `Title`. |

| Event | Signature | Description |
|:------|:----------|:------------|
| `Closing` | `event EventHandler<CancelEventArgs>` | Raised before the item closes; set `e.Cancel = true` to veto. |
| `Closed` | `event EventHandler` | Raised after the item has closed. |
| `IsSelectedChanged` | `event EventHandler` | Raised when `IsSelected` changes. |
| `IsActiveChanged` | `event EventHandler` | Raised when `IsActive` changes. |
| `FloatingPropertiesUpdated` | `event EventHandler` | Raised when floating window bounds or maximized state are updated. |

### `LayoutDocument`

| Member | Type | Default | Description |
|:-------|:-----|:--------|:------------|
| `Description` | `string` | `null` | Extended description (persisted in `LayoutDocumentDto` and shown in `NavigatorWindow`). |
| `CanMove` | `bool` | `true` | Whether the document tab can be dragged/reordered (persisted). |
| `CanHide` | `bool` | `false` | Read-only (`get`) `false`. |
| `IsVisible` | `bool` | `true` | Publicly read-only (`get`, `internal set`); mirrors `LayoutDocumentItem.Visibility == Visibility.Visible` (default `true`, so a `Visibility` setter in `LayoutItemContainerStyle` can set it to `false` while the document remains open). |
| `Close()` | `void` | — | Raises `DocumentClosing` / `Closing`, removes from pane, and raises `DocumentClosed` / `Closed`. |

### `LayoutAnchorable`

| Member | Type | Default | Description |
|:-------|:-----|:--------|:------------|
| `CanHide` | `bool` | `true` | Whether hiding into `LayoutRoot.Hidden` is allowed (persisted). |
| `CanAutoHide` | `bool` | `true` | Whether auto-hiding onto a `LayoutAnchorSide` is allowed (persisted). |
| `CanDockAsTabbedDocument` | `bool` | `true` | Whether docking into a `LayoutDocumentPane` is allowed (persisted). |
| `CanMove` | `bool` | `true` | Whether dragging/repositioning is allowed (persisted; set on `LayoutAnchorable` rather than `LayoutAnchorableItem` due to [KQ-01](known-engine-quirks.md#kq-01)). |
| `AutoHideWidth` / `AutoHideHeight` | `double` | `0.0` | Flyout size when auto-hidden (persisted). When `0.0`, the flyout uses `AutoHideMinWidth` / `AutoHideMinHeight`; assigning any value clamps it up to `Math.Max(value, AutoHideMin*)`. |
| `AutoHideMinWidth` / `AutoHideMinHeight` | `double` | `100.0` | Minimum flyout dimensions (`>= 0`, persisted; negative values throw `ArgumentOutOfRangeException`). |
| `IsVisible` | `bool` | — | `true` when parented outside `LayoutRoot.Hidden`; setter calls `Show()` or `Hide()`. |
| `IsHidden` | `bool` | — | Read-only (`get`); `true` when parked in `LayoutRoot.Hidden`. |
| `IsAutoHidden` | `bool` | — | Read-only (`get`); `true` when inside a `LayoutAnchorGroup`. |
| `IsDetached` | `bool` | `false` | Persisted flag maintained by `DockingManager.DetachAnchorableToWindow` / `ReattachAnchorable` when hosted in a standalone `DetachedAnchorableWindow` (setting `IsDetached` manually does not open or close a window). |
| `AddToLayout(DockingManager manager, AnchorableShowStrategy strategy)` | `void` | — | Inserts a **new unparented** anchorable (`!IsVisible && !IsHidden`) into `manager.Layout`. Throws `InvalidOperationException` if already visible or hidden. |
| `Show()` | `void` | — | Restores a **hidden** anchorable (`IsHidden == true`) via `ILayoutUpdateStrategy.BeforeInsertAnchorable` / `AfterInsertAnchorable`, `PreviousContainer`, or an existing/new docked `LayoutAnchorablePane` (no-op if already `IsVisible`; throws `InvalidOperationException` if unparented—use `AddToLayout` instead; see also [KQ-13](known-engine-quirks.md#kq-13)). |
| `Hide()` | `void` | — | When attached to a `DockingManager`, runs `ExecuteHideCommand` (reattaches if in a `DetachedAnchorableWindow`, raises `AnchorableHiding` where `CloseInsteadOfHide = true` redirects to close and `Cancel = true` vetoes, then calls `HideAnchorable(true)` and raises `AnchorableHidden`); otherwise calls `HideAnchorable(true)`. |
| `HideAnchorable(bool cancelable)` | `bool` | — | Moves a visible anchorable into `LayoutRoot.Hidden`, optionally raising `LayoutAnchorable.Hiding`. |
| `RemoveFromLayout()` | `void` | — | Detaches from both visible containers and `LayoutRoot.Hidden` without raising close events or disturbing auto-hidden siblings. |
| `ParkInHidden()` | `void` | — | Deserialization helper (`UnresolvedContentHandling.Hide`) for anchorables **already in the layout tree**: clears `IsDetached` and calls `HideAnchorable(false)` when `!IsHidden`, leaving selection/activation untouched. |
| `ToggleAutoHide()` | `void` | — | Toggles auto-hide for **all tabs** in the parent `LayoutAnchorablePane` or `LayoutAnchorGroup`. |
| `ToggleSingleAutoHide()` | `void` | — | Toggles auto-hide for **only this anchorable**, leaving sibling tabs in place. |

| Event | Signature | Description |
|:------|:----------|:------------|
| `Hiding` | `event EventHandler<CancelEventArgs>` | Raised by `HideAnchorable(cancelable: true)` before moving into `LayoutRoot.Hidden`; set `e.Cancel = true` to veto. |
| `IsVisibleChanged` | `event EventHandler` | Raised on every `Parent` change (even when `IsVisible` stays `true`) and again on `Hide`/`Show`; re-read `IsVisible` in the handler. |

### Minimal XAML & `AddToLayout` vs `Show()` Example

```xml
<UserControl x:Class="MyApp.Views.DockHostView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager x:Name="DockManager">
        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel Orientation="Horizontal">
                <avalonDox:LayoutAnchorablePane DockWidth="240">
                    <avalonDox:LayoutAnchorable Title="Explorer" ContentId="explorer" />
                </avalonDox:LayoutAnchorablePane>
                <avalonDox:LayoutDocumentPane>
                    <avalonDox:LayoutDocument Title="Welcome" ContentId="welcome" />
                </avalonDox:LayoutDocumentPane>
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</UserControl>
```

```csharp
using AvalonDox;
using AvalonDox.Layout;

namespace MyApp.Services;

public static class AnchorableHelpers
{
    public static void OpenOrRestoreTool(DockingManager manager, LayoutAnchorable tool)
    {
        if (tool.IsVisible)
        {
            tool.IsActive = true;
        }
        else if (tool.IsHidden)
        {
            // Already parked in manager.Layout.Hidden -> restore it:
            tool.Show();
        }
        else
        {
            // Brand-new unparented LayoutAnchorable -> insert into manager.Layout:
            tool.AddToLayout(manager, AnchorableShowStrategy.Right);
        }
    }
}
```

---

## Pane, Side & Floating Window Classes

**Source:** `source/Components/AvalonDox/Layout/LayoutDocumentPane.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorablePane.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorSide.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorGroup.cs`, `source/Components/AvalonDox/Layout/LayoutFloatingWindow.cs`

### `LayoutDocumentPane` & `LayoutAnchorablePane`

| Class | Key Members |
|:------|:------------|
| `LayoutDocumentPane` | `LayoutDocumentPane()`, `LayoutDocumentPane(LayoutContent firstChild)`, `Children` (`ObservableCollection<LayoutContent>`), `ChildrenSorted` (`IEnumerable<LayoutContent>`), `ShowHeader` (`bool`, default `true`), `SelectedContentIndex` (`int`), `SelectedContent` (`LayoutContent`), `IsHostedInFloatingWindow` (`bool`), `IsDirectlyHostedInFloatingWindow` (`bool`), `IndexOf(LayoutContent)`. |
| `LayoutAnchorablePane` | `LayoutAnchorablePane()`, `LayoutAnchorablePane(LayoutAnchorable anchorable)`, `Children` (`ObservableCollection<LayoutAnchorable>`), `Name` (`string`), `CanHide` (`bool`, read-only: `Children.All(a => a.CanHide)`), `CanClose` (`bool`, read-only: `Children.All(a => a.CanClose)`), `SelectedContentIndex` (`int`), `SelectedContent` (`LayoutContent`), `IsHostedInFloatingWindow` (`bool`, read-only), `IsDirectlyHostedInFloatingWindow` (`bool`, read-only), `IndexOf(LayoutContent)`. |

### `LayoutDocumentPaneGroup` & `LayoutAnchorablePaneGroup`

- **`LayoutDocumentPaneGroup`** — Constructors `()` and `(LayoutDocumentPane documentPane)`; `Orientation` (`Orientation`), `Children` (`ObservableCollection<ILayoutDocumentPane>`).
- **`LayoutAnchorablePaneGroup`** — Constructors `()` and `(LayoutAnchorablePane firstChild)`; `Orientation` (`Orientation`), `Children` (`ObservableCollection<ILayoutAnchorablePane>`). Propagates absolute `DockWidth` / `DockHeight` to a single child automatically.

### `LayoutAnchorSide` & `LayoutAnchorGroup`

- **`LayoutAnchorSide`** — `Side` (`AnchorSide`, read-only / `private set`: automatically updated from whichever `LayoutRoot` slot `LeftSide`, `TopSide`, `RightSide`, or `BottomSide` holds it), `Children` (`ObservableCollection<LayoutAnchorGroup>`).
- **`LayoutAnchorGroup`** — `Children` (`ObservableCollection<LayoutAnchorable>`); implements `ILayoutPreviousContainer` and `ILayoutPaneSerializable` **explicitly** (cast to the interface to read/write `PreviousContainer`, `PreviousContainerId`, or `Id`) so the group remembers the `LayoutAnchorablePane` it was unpinned from across save/restore.

### `LayoutFloatingWindow`, `LayoutDocumentFloatingWindow` & `LayoutAnchorableFloatingWindow`

- **`LayoutFloatingWindow`** *(abstract)* — `Children`, `ChildrenCount`, `IsValid`, `RemoveChild`, `ReplaceChild`.
- **`LayoutDocumentFloatingWindow`** — `RootPanel` (`LayoutDocumentPaneGroup`), `IsSinglePane` (`bool`), `SinglePane` (`LayoutDocumentPane`), `IsVisible` (`bool`), `IsVisibleChanged` event.
- **`LayoutAnchorableFloatingWindow`** — `RootPanel` (`LayoutAnchorablePaneGroup`), `IsSinglePane` (`bool`), `SinglePane` (`ILayoutAnchorablePane`), `IsVisible` (`bool`), `IsVisibleChanged` event.

---

## Enums & Traversal Extensions (`AvalonDox.Layout`)

**Source:** `source/Components/AvalonDox/Layout/AnchorSide.cs`, `source/Components/AvalonDox/Layout/AnchorableShowStrategy.cs`, `source/Components/AvalonDox/Layout/Extensions.cs`

### Enums

| Enum | Values | Description |
|:-----|:-------|:------------|
| `AnchorSide` | `Left`, `Top`, `Right`, `Bottom` | Identifies which edge of `LayoutRoot` an anchor side or pane belongs to. |
| `AnchorableShowStrategy` (`[Flags]`) | `Most = 0x01`, `Left = 0x02`, `Right = 0x04`, `Top = 0x10`, `Bottom = 0x20` | Placement flags passed to `LayoutAnchorable.AddToLayout(dockManager, strategy)`. Combine `Most` with a side flag to force a new outer pane. |
| `ChildrenTreeChange` | `DirectChildrenChanged`, `TreeChanged` | Reported via `ChildrenTreeChangedEventArgs.Change` on `LayoutGroupBase.ChildrenTreeChanged`. Note: `Add` operations report `DirectChildrenChanged` on every ancestor group as well; non-`Add` operations report `DirectChildrenChanged` on the modified group and `TreeChanged` on ancestors. |

### `AvalonDox.Layout.Extensions`

| Extension Method | Description |
|:-----------------|:------------|
| `element.Descendents()` | Depth-first `IEnumerable<ILayoutElement>` over all nested children of `element` (if `element` is an `ILayoutContainer`). |
| `element.FindParent<T>()` | Walks `Parent` ancestors and returns the first ancestor of type `T` (or `default`). |
| `element.GetRoot()` | Returns `element` if it is an `ILayoutRoot`, otherwise walks up to the owning `ILayoutRoot`. |
| `container.ContainsChildOfType<T>()` / `ContainsChildOfType<T, S>()` | Returns `true` if any descendant matches `T` (or `S`). |
| `container.IsOfType<T, S>()` | Returns `true` if `container` itself is `T` or `S`. |
| `element.GetSide()` | Infers the `AnchorSide` (`Left`, `Right`, `Top`, `Bottom`) of a docked pane from its enclosing `LayoutPanel`. |

---

## `ILayoutEngine` & Public Layout Interfaces

**Source:** `source/Components/AvalonDox/ILayoutEngine.cs`, `source/Components/AvalonDox/DefaultLayoutEngine.cs`, `source/Components/AvalonDox/Layout/ILayoutUpdateStrategy.cs`

### `AvalonDox.ILayoutEngine` (Implemented by `DefaultLayoutEngine` and `ToggleLayoutEngine`)

`DockingManager.LayoutEngine` (`public virtual ILayoutEngine LayoutEngine { get; }`) returns `DefaultLayoutEngine` by default, and `ToggleDockingManager` overrides it to return `ToggleLayoutEngine` (which adds 6-zone methods such as `InsertPaneForZone` and `FixSplitOrientationForZone`; see [ToggleDockingManager](toggle-docking-manager.md#togglelayoutengine--togglelayoutstrategy)). Subclass `DockingManager` or `ToggleDockingManager` and override `LayoutEngine` to supply a custom implementation.

| Method | Signature | Description |
|:-------|:----------|:------------|
| `InsertPane` | `void InsertPane(LayoutRoot root, LayoutAnchorablePane pane, AnchorSide side)` | Inserts `pane` on `side` of `root`. |
| `FindOrCreateContentPanel` | `LayoutPanel FindOrCreateContentPanel(LayoutRoot root, Orientation orientation)` | Locates or creates a `LayoutPanel` with the requested `Orientation`. |
| `FixSplitOrientation` | `void FixSplitOrientation(LayoutAnchorable anchorable, AnchorSide side)` | Groups contiguous side panes with `Vertical` orientation (Left/Right) or `Horizontal` orientation (Top/Bottom). |
| `EnsureBottomFullWidth` | `void EnsureBottomFullWidth(LayoutRoot root)` | Lifts bottom panes to the outermost vertical panel so they span full window width. |
| `EnsureSidesFullHeight` | `void EnsureSidesFullHeight(LayoutRoot root)` | Lifts left/right panes to the outermost horizontal panel so they span full window height. |
| `GetDesiredOrientation` | `Orientation GetDesiredOrientation(AnchorSide side)` | Returns `Horizontal` for `Top`/`Bottom` and `Vertical` for `Left`/`Right`. |

### Public Interfaces in `AvalonDox.Layout`

| Interface | Description |
|:----------|:------------|
| `ILayoutElement` | Base interface (`Parent`, `Root`, `INotifyPropertyChanged`, `INotifyPropertyChanging`). |
| `ILayoutContainer` | Container element (`Children`, `ChildrenCount`, `RemoveChild`, `ReplaceChild`). |
| `ILayoutGroup` | Indexed container (`ChildrenCollectionChanged`, `IndexOfChild`, `InsertChildAt`, `RemoveChildAt`, `ReplaceChildAt`). |
| `ILayoutOrientableGroup` | `ILayoutGroup` with `Orientation` (`Horizontal` / `Vertical`). |
| `ILayoutPane` | `ILayoutContainer` + `ILayoutElementWithVisibility` (`MoveChild`, `RemoveChildAt`). |
| `ILayoutPanelElement` | Element allowed inside `LayoutPanel.Children` (`IsVisible`). |
| `ILayoutDocumentPane` | Marker combining `ILayoutPanelElement` and `ILayoutPane` for document panes/groups. |
| `ILayoutAnchorablePane` | Marker combining `ILayoutPanelElement` and `ILayoutPane` for anchorable panes/groups. |
| `ILayoutContentSelector` | Tab selection contract (`SelectedContentIndex`, `SelectedContent`, `IndexOf`). |
| `ILayoutContentElement` | Exposes a hosted WPF `FrameworkElement Content { get; }`. |
| `ILayoutControl` | Implemented by visual `AvalonDox.Controls` classes (`ILayoutElement Model { get; }`). |
| `ILayoutRoot` | Root contract (`Manager`, `RootPanel`, 4 `LayoutAnchorSide`s, `ActiveContent`, `FloatingWindows`, `Hidden`, `CollectGarbage()`). |
| `ILayoutUpdateStrategy` | Placement hooks invoked when inserting anchorables or documents: `bool BeforeInsertAnchorable(LayoutRoot layout, LayoutAnchorable anchorableToShow, ILayoutContainer destinationContainer)`, `void AfterInsertAnchorable(LayoutRoot layout, LayoutAnchorable anchorableShown)`, `bool BeforeInsertDocument(LayoutRoot layout, LayoutDocument anchorableToShow, ILayoutContainer destinationContainer)`, and `void AfterInsertDocument(LayoutRoot layout, LayoutDocument anchorableShown)`. Returning `true` from a `BeforeInsert*` method indicates the strategy handled placement itself and skips AvalonDox's default insertion; returning `false` falls back to default placement. |
| `ILayoutPreviousContainer` | Tracks `ILayoutContainer PreviousContainer { get; set; }` and `string PreviousContainerId { get; set; }` for re-docking and `Show()`. Implemented **explicitly** on `LayoutContent` and `LayoutAnchorGroup` (requires an `(ILayoutPreviousContainer)` cast). |
| `ILayoutPaneSerializable` | Assigns a persistent `string Id { get; set; }` to panes/groups referenced by `PreviousContainerId`. Implemented **explicitly** on `LayoutDocumentPane`, `LayoutAnchorablePane`, and `LayoutAnchorGroup` (requires an `(ILayoutPaneSerializable)` cast). |
| `ILayoutElementWithVisibility` | Exposes `void ComputeVisibility()`. |
| `IAdjustableSizeLayout` | Exposes `void AdjustFixedChildrenPanelSizes(Size? parentSize = null)`. |
