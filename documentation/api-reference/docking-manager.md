---
title: DockingManager
layout: default
parent: API Reference
nav_order: 1
description: "API reference for AvalonDox.DockingManager: dependency and CLR properties, public methods, protected extension points, and events."
---

# DockingManager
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

`AvalonDox.DockingManager` (`AvalonDox`) is the root WPF control that renders a `LayoutRoot` tree, synchronizes MVVM bindings (`DockLayout` or `DocumentsSource`/`AnchorablesSource`), manages tear-off floating windows and standalone detached windows, coordinates drag-and-drop overlays, and applies themes.
{: .fs-6 .fw-300 }

## Table of Contents
{: .no_toc .text-delta }

1. TOC
{:toc}

---

## Declaration & Inheritance

**Source:** `source/Components/AvalonDox/DockingManager.cs`

```text
System.Windows.Controls.Control
  └── AvalonDox.DockingManager
        └── AvalonDox.ToggleDockingManager
```

- **Namespace:** `AvalonDox`
- **Assembly / Package:** `AvalonDox.dll` (`AvalonDox`; reference it as described in [Installation](../getting-started/installation.md))
- **Attributes:** `[ContentProperty(nameof(Layout))]`, `[TemplatePart(Name = "PART_AutoHideArea")]`
- **Implements:** `AvalonDox.Core.IDockingManager` (which extends `AvalonDox.Core.Serialization.ISerializableDockingManager`), plus the internal `AvalonDox.Controls.IOverlayWindowHost`

{: .note }
Some interface members are implemented **explicitly** and are reachable only through an interface-typed reference: `ISerializableDockingManager.DtoMapper` (the interface's `Layout`, `SuspendDocumentsSourceBinding`, and `SuspendAnchorablesSourceBinding` forward to the public members), and the ten `IDockingManager` lifecycle events that use `AvalonDox.Core.Events` argument types. See [Events Overview](#events-overview).

---

## Properties

**Source:** `source/Components/AvalonDox/DockingManager.cs`

### Layout, Theme & Strategy

| Property | Type | Kind / Default | Description |
|:---------|:-----|:---------------|:------------|
| `Layout` | `LayoutRoot` | DP (coerced non-null) | Root of the WPF layout model tree (`[ContentProperty]`). The constructor and the `null` coercion both create `new LayoutRoot { RootPanel = new LayoutPanel(new LayoutDocumentPaneGroup(new LayoutDocumentPane())) }`. |
| `DockLayout` | `IRootDock` | DP (`null`) | UI-agnostic v5 MVVM layout tree (`AvalonDox.Core.IRootDock`). When non-null, attaches `LayoutSyncBridge` and installs `DockAlignmentStrategy` if `LayoutUpdateStrategy` is unset. The bridge overwrites any `DocumentsSource` / `AnchorablesSource` binding with its own collections ([KQ-11](known-engine-quirks.md#kq-11)). |
| `Theme` | `Theme` | DP (`null`) | Active theme (`VS2026DarkTheme`, `ExpressionDarkTheme`, `VisualStudio2010BlueTheme`, etc.). Changing at runtime updates `DockingManager`, all `FloatingWindows`, all `DetachedAnchorables` windows, `NavigatorWindow`, and `OverlayWindow`. |
| `ActiveContent` | `object` | DP (`null`) | On UI/layout focus changes, updated to `Layout.ActiveContent?.Content` (your ViewModel when items come from `DockLayout` / `DocumentsSource` / `AnchorablesSource`, or whatever is in `LayoutContent.Content`). The setter accepts either a `LayoutContent` or its `Content` (note: assigning a `LayoutContent` or unmatched object directly via the setter retains that assigned object in the DP getter). Not `BindsTwoWayByDefault`, so bind with `Mode=TwoWay`. Active anchorables also become `ActiveContent`, so filter by type in the bound property. |
| `LayoutUpdateStrategy` | `ILayoutUpdateStrategy` | DP (`null`) | Custom hook invoked before and after inserting documents or anchorables. |
| `LayoutEngine` | `ILayoutEngine` | `virtual` get (`DefaultLayoutEngine`) | Strategy performing structural tree insertions and orientation fixes. Overridden by `ToggleDockingManager` (`ToggleLayoutEngine`). |
| `SuspendDocumentsSourceBinding` | `bool` | CLR (`false`) | Suspends `DocumentsSource` `CollectionChanged` processing while `true` (managed automatically during deserialization). |
| `SuspendAnchorablesSourceBinding` | `bool` | CLR (`false`) | Suspends `AnchorablesSource` `CollectionChanged` processing while `true` (managed automatically during deserialization). |
| `LogicalChildrenPublic` | `IEnumerator` | CLR (read-only) | Enumerates logical children ordered by descending visual tree depth so inheritable WPF properties propagate reliably. |

### MVVM Data Binding & Item Containers

| Property | Type | Kind / Default | Description |
|:---------|:-----|:---------------|:------------|
| `DocumentsSource` | `IEnumerable` | DP (`null`) | Collection of document ViewModels or controls for classic collection-bound MVVM. Overwritten while `DockLayout` is set ([KQ-11](known-engine-quirks.md#kq-11)). |
| `AnchorablesSource` | `IEnumerable` | DP (`null`) | Collection of tool window ViewModels or controls for classic collection-bound MVVM. Overwritten while `DockLayout` is set ([KQ-11](known-engine-quirks.md#kq-11)). |
| `LayoutItemTemplate` | `DataTemplate` | DP (`null`) | `DataTemplate` for the body of documents and anchorables, applied through each `LayoutItem.View` presenter. Its `DataContext` depends on the host; see the warning below. |
| `LayoutItemTemplateSelector` | `DataTemplateSelector` | DP (`null`) | Selects a body `DataTemplate` per item, applied the same way as `LayoutItemTemplate`. If both are set, `LayoutItemTemplate` wins (standard `ContentPresenter` rule). |
| `LayoutItemContainerStyle` | `Style` | DP (`null`) | `Style` applied to every `LayoutItem` wrapper (`LayoutDocumentItem` / `LayoutAnchorableItem`) to bind `Title`, `ContentId`, `CanClose`, `CloseCommand`, etc. Takes precedence over `LayoutItemContainerStyleSelector`. Bind `ContentId` ([KQ-08](known-engine-quirks.md#kq-08)) and `CanFloat` ([KQ-09](known-engine-quirks.md#kq-09)) here. |
| `LayoutItemContainerStyleSelector` | `StyleSelector` | DP (`null`) | Used only while `LayoutItemContainerStyle` is `null`. Called as `SelectStyle(item, container)` with `item` = `LayoutItem.Model` (the `LayoutContent.Content`, typically your ViewModel) and `container` = the `LayoutItem`. |

{: .warning }
There is no `DocumentTemplate` property on `DockingManager`. Prefer implicit `<DataTemplate DataType="{x:Type ...}">` resources (in `Application.Resources`, so floating and detached windows find them too); `LayoutItemTemplate` and `LayoutItemTemplateSelector` also exist. If you set `LayoutItemTemplate`, do not bind to ViewModel members from it: in docked and floating panes the built-in themes apply it with the `LayoutItem.View` `ContentPresenter` as `DataContext`, while in a `DetachedAnchorableWindow` the `DataContext` is the ViewModel. See [Caliburn.Micro: XAML View Resolution](../guides/caliburn-micro.md#7-seam-4-xaml-view-resolution-panesstyleselector-and-classic-dockingmanager-helpers).

### Header, Title, Icon & Context Menu Customization

**Selector wins (with one coercion caveat).** For the `DocumentHeader*`, `DocumentTitle*`, `AnchorableHeader*`, and `AnchorableTitle*` pairs, setting the `*TemplateSelector` clears the matching `*Template`, and a `*Template` assigned while its selector is set is coerced to `null`. For `DocumentPaneMenuItemHeader*`, clearing `DocumentPaneMenuItemHeaderTemplate` to `null` coerces it to `DocumentHeaderTemplate`—so `DocumentPaneMenuItemHeaderTemplateSelector` takes effect on `MenuItemEx` only when `DocumentHeaderTemplate` is also `null` (for example when using `DocumentHeaderTemplateSelector`). `IconContentTemplate` and `IconContentTemplateSelector` have no clearing rule.

**Theme defaults.** Rows marked *theme* have a `null` metadata default, but the built-in `DockingManager` style and every theme's `DockingManager` style set them. A custom `DockingManager` style without `BasedOn` drops those values.

| Property | Type | Kind / Default | Description |
|:---------|:-----|:---------------|:------------|
| `DocumentHeaderTemplate` | `DataTemplate` | DP (`null`; theme) | Template for document tab headers. |
| `DocumentHeaderTemplateSelector` | `DataTemplateSelector` | DP (`null`) | Selector for document tab headers (also populates `DocumentPaneMenuItemHeaderTemplateSelector` if unset). |
| `DocumentTitleTemplate` | `DataTemplate` | DP (`null`; theme) | Template for document titles (for example, in floating window title bars). |
| `DocumentTitleTemplateSelector` | `DataTemplateSelector` | DP (`null`) | Selector for document titles. |
| `DocumentPaneMenuItemHeaderTemplate` | `DataTemplate` | DP (`null`; theme; a `null` value coerces to `DocumentHeaderTemplate`) | Template for items in the document pane overflow dropdown menu. |
| `DocumentPaneMenuItemHeaderTemplateSelector` | `DataTemplateSelector` | DP (`null`) | Selector for items in the document pane overflow dropdown menu. |
| `AnchorableHeaderTemplate` | `DataTemplate` | DP (`null`; theme) | Template for docked anchorable tab headers. |
| `AnchorableHeaderTemplateSelector` | `DataTemplateSelector` | DP (`null`) | Selector for docked anchorable tab headers. |
| `AnchorableTitleTemplate` | `DataTemplate` | DP (`null`; theme) | Template for anchorable pane caption bars. |
| `AnchorableTitleTemplateSelector` | `DataTemplateSelector` | DP (`null`) | Selector for anchorable pane caption bars. |
| `IconContentTemplate` | `DataTemplate` | DP (`null`; theme) | Template for rendering content icons. |
| `IconContentTemplateSelector` | `DataTemplateSelector` | DP (`null`) | Selector for content icons. |
| `DocumentContextMenu` | `ContextMenu` | DP (`null`; theme) | Custom right-click `ContextMenu` for document tabs (its `Resources` are set to `DockingManager.Resources`). |
| `AnchorableContextMenu` | `ContextMenu` | DP (`null`; theme) | Custom right-click `ContextMenu` for anchorable headers/tabs (its `Resources` are set to `DockingManager.Resources`). |

### Pane Control Templates, Styles & Grid Splitters

| Property | Type | Kind / Default | Description |
|:---------|:-----|:---------------|:------------|
| `DocumentPaneTemplate` | `ControlTemplate` | DP (`null`) | Registered but **not used** by any pane control or theme ([KQ-06](known-engine-quirks.md#kq-06)). Use `DocumentPaneControlStyle` with a `Template` setter instead. |
| `AnchorablePaneTemplate` | `ControlTemplate` | DP (`null`) | Registered but **not used** by any pane control or theme ([KQ-06](known-engine-quirks.md#kq-06)). Use `AnchorablePaneControlStyle` with a `Template` setter instead. |
| `AnchorSideTemplate` | `ControlTemplate` | DP (`null`; theme) | `ControlTemplate` for `LayoutAnchorSideControl`. |
| `AnchorGroupTemplate` | `ControlTemplate` | DP (`null`; theme) | `ControlTemplate` for `LayoutAnchorGroupControl`. |
| `AnchorTemplate` | `ControlTemplate` | DP (`null`; theme) | `ControlTemplate` for `LayoutAnchorControl` (individual auto-hide edge tabs). |
| `DocumentPaneControlStyle` | `Style` | DP (`null`; theme) | `Style` applied to `LayoutDocumentPaneControl`. |
| `AnchorablePaneControlStyle` | `Style` | DP (`null`; theme) | `Style` applied to `LayoutAnchorablePaneControl`. |
| `GridSplitterWidth` | `double` | DP (`6.0`) | Width in pixels of vertical `LayoutGridResizerControl` splitters. |
| `GridSplitterHeight` | `double` | DP (`6.0`) | Height in pixels of horizontal `LayoutGridResizerControl` splitters. |
| `GridSplitterVerticalStyle` | `Style` | DP (`null`) | Custom `Style` for vertical `LayoutGridResizerControl` splitters. |
| `GridSplitterHorizontalStyle` | `Style` | DP (`null`) | Custom `Style` for horizontal `LayoutGridResizerControl` splitters. |

### Behavior, Keyboard, Virtualization & Windowing

`IgnoreTabControlKeyBindings`, `IsVirtualizingDocument`, and `IsVirtualizingAnchorable` are read only when a pane control is created (they are passed to its constructor). Set them before the layout loads; changing them later does not affect existing panes.

| Property | Type | Kind / Default | Description |
|:---------|:-----|:---------------|:------------|
| `IgnoreTabControlKeyBindings` | `bool` | DP (`false`) | Document panes only. When `true`, the document `TabControlEx` skips the base `TabControl` key handling (`Ctrl+Tab`, `Ctrl+Shift+Tab`, `Home`, `End`) so hosted editors and grids receive those keys. Arrow-key navigation between tabs is not affected. With `ShowNavigator` on, `Ctrl+Tab` is taken earlier by the navigator. |
| `IsVirtualizingDocument` | `bool` | CLR (`true`) | `true` (default): document panes behave like a stock `TabControl`, and the selected tab's content is re-templated on every tab switch. `false`: the presenters of visited tabs are kept alive, preserving view state at the cost of memory ([KQ-02](known-engine-quirks.md#kq-02)). |
| `IsVirtualizingAnchorable` | `bool` | CLR (`true`) | Same as `IsVirtualizingDocument`, for `LayoutAnchorablePaneControl` ([KQ-02](known-engine-quirks.md#kq-02)). |
| `ShowNavigator` | `bool` | DP (`true`) | Enables the `Ctrl+Tab` `NavigatorWindow` popup for keyboard switching between documents and tool windows. |
| `AllowMixedOrientation` | `bool` | DP (`false`) | Allows splitting document panes perpendicular to their parent group's current orientation. |
| `AllowFloatingWindows` | `bool` | DP (`true`) | Global switch for tear-off floating windows. Setting it to `false` docks all open floating windows immediately (`DockAllFloatingWindows()`), disables the Float commands (command availability is re-queried), and docks floating windows in subsequently loaded layouts. Setting it back to `true` does not reopen them. |
| `AllowDetachedWindows` | `bool` | DP (`true`) | Global switch for standalone OS tool windows (`DetachedAnchorableWindow`). Setting it to `false` returns all detached panels (`ReattachAllDetachedAnchorables()`), disables `DetachToWindowCommand`, and keeps detached panels docked on layout load. |
| `AutoWindowSizeWhenOpened` | `bool` | DP (`false`) | Sizes newly dragged floating windows from their content's minimum size and margins. |
| `AllowMovingFloatingWindowWithKeyboard` | `bool` | DP (`false`) | Allows moving a focused floating window with keyboard arrow keys. |
| `ShowSystemMenu` | `bool` | DP (`true`) | Shows the standard window system menu on floating windows when a custom context menu is not set. |
| `AutoHideDelay` | `int` | DP (`500`) | Delay in milliseconds before an expanded auto-hide flyout slides closed after losing focus (recommended range: `0`–`1500`). |
| `SupportsAutoHideFlyout` | `bool` | CLR (`true`, `protected set`) | Whether auto-hidden anchorables open in the classic slide-out flyout (`false` on `ToggleDockingManager`). |
| `AllowAnchorDoubleClickDock` | `bool` | DP (`false`) | When `true`, double-clicking an auto-hide edge tab toggles it back to its docked (pinned) pane. |
| `AllowAnchorRightClickContextMenu` | `bool` | DP (`false`) | When `true`, right-clicking an auto-hide edge tab opens `AnchorableContextMenu`. |

### Visual Tree & Active Window Collections

| Property | Type | Kind | Description |
|:---------|:-----|:-----|:------------|
| `FloatingWindows` | `IEnumerable<LayoutFloatingWindowControl>` | CLR (read-only) | Active `LayoutFloatingWindowControl` windows currently managed by this `DockingManager`. |
| `DetachedAnchorables` | `IEnumerable<LayoutAnchorable>` | CLR (read-only) | Snapshot of the `LayoutAnchorable` models currently hosted in standalone `DetachedAnchorableWindow` OS windows. |
| `AutoHideWindow` | `LayoutAutoHideWindowControl` | Read-only DP | Currently active auto-hide flyout control. |
| `LayoutRootPanel` | `LayoutPanelControl` | DP | Root `LayoutPanelControl` visual generated for `Layout.RootPanel`. |
| `LeftSidePanel` / `RightSidePanel` / `TopSidePanel` / `BottomSidePanel` | `LayoutAnchorSideControl` | DP | Visual side strip controls generated for the four `LayoutAnchorSide` properties of `LayoutRoot`. |

---

## Public Methods

**Source:** `source/Components/AvalonDox/DockingManager.cs`

| Method | Return Type | Description |
|:-------|:------------|:------------|
| `GetLayoutItemFromModel(LayoutContent content)` | `LayoutItem` | Returns the `LayoutDocumentItem` or `LayoutAnchorableItem` wrapper associated with `content`, or `null` if none exists. `CloseCommand` and `FloatCommand` live on `LayoutItem`; `HideCommand` and `DetachToWindowCommand` live on `LayoutAnchorableItem`. |
| `CreateFloatingWindow(LayoutContent contentModel, bool isContentImmutable)` | `LayoutFloatingWindowControl` | Moves `contentModel` into a new floating window and returns its control **without showing it** (call `Show()` yourself). Returns `null` when `AllowFloatingWindows` is `false` or `contentModel.CanFloat` is `false`. Raises neither `ContentFloating` / `ContentFloated` nor `LayoutFloatingWindowControlCreated` ([KQ-05](known-engine-quirks.md#kq-05)). |
| `DockAllFloatingWindows()` | `void` | Docks the content of every floating window back into the main layout (using each item's `PreviousContainer` or creating a main-window pane) and closes all emptied floating windows. Raises `ContentDocked` but not the cancellable `ContentDocking` ([KQ-03](known-engine-quirks.md#kq-03)). |
| `DetachAnchorableToWindow(LayoutAnchorable anchorable)` | `void` | Moves the content presenter of `anchorable` into a standalone top-level `DetachedAnchorableWindow` with its own taskbar entry and independent minimize/z-order state. Does nothing when `AllowDetachedWindows` is `false`. |
| `ReattachAnchorable(LayoutAnchorable anchorable)` | `void` | Closes the standalone `DetachedAnchorableWindow` for `anchorable` and returns its content to its remembered layout position. |
| `ReattachAllDetachedAnchorables()` | `void` | Closes all standalone detached windows and returns every detached anchorable to the layout. |
| `IsDetached(LayoutAnchorable anchorable)` | `bool` | Returns `true` if `anchorable` is currently hosted in a standalone `DetachedAnchorableWindow`. |

---

## Protected Extension Points

**Source:** `source/Components/AvalonDox/DockingManager.cs`

For subclasses such as `ToggleDockingManager`. Base implementations that do work should be called from overrides.

| Member | Description |
|:-------|:------------|
| `protected virtual void OnLayoutChanged(LayoutRoot oldLayout, LayoutRoot newLayout)` | Called after `Layout` changes. The base implementation rewires the manager to the new layout (event hooks, floating and detached windows, source collections). |
| `protected virtual void OnDockLayoutChanged(IRootDock oldValue, IRootDock newValue)` | Called after `DockLayout` changes. The base implementation creates or destroys the `LayoutSyncBridge` and installs or removes the automatic `DockAlignmentStrategy`. |
| `protected virtual object DetachFromLayout(LayoutAnchorable anchorable)` | Takes the anchorable out of the layout before its presenter moves into a `DetachedAnchorableWindow`. The default hides it (recording its previous container) and returns `null`. The return value is passed to `ReturnToLayout`. |
| `protected virtual void ReturnToLayout(LayoutAnchorable anchorable, object restoreState)` | Puts a detached anchorable back. The default calls `anchorable.Show()` if it is hidden. |
| `protected virtual FrameworkElement CreateDetachedWindowHeader(LayoutAnchorable anchorable)` | Creates the header of a detached window. The default is `new AnchorablePaneTitle { Model = anchorable }`; return `null` for no header. |
| `protected virtual void OnDetachedAnchorablesChanged(LayoutAnchorable anchorable)` | Called after an anchorable was detached or returned; `IsDetached` already reports the new state. |
| `protected void ActivateDetachedWindow(LayoutAnchorable anchorable)` | Restores a minimized detached window and activates it. |
| `protected void SetAutoHideWindow(LayoutAutoHideWindowControl value)` | Sets the read-only `AutoHideWindow` dependency property. |
| `protected virtual void On<Property>Changed(DependencyPropertyChangedEventArgs e)` | Change hooks for most dependency properties (for example `OnThemeChanged`, `OnActiveContentChanged`, `OnDocumentsSourceChanged`, `OnAllowFloatingWindowsChanged`). Several base implementations do real work. |

---

## Events Overview

**Source:** `source/Components/AvalonDox/DockingManager.cs`

| Category | Events |
|:---------|:-------|
| **Documents** | `DocumentClosing` (`DocumentClosingEventArgs`, cancellable), `DocumentClosed` (`DocumentClosedEventArgs`) |
| **Anchorables** | `AnchorableClosing` (`AnchorableClosingEventArgs`, cancellable), `AnchorableClosed` (`AnchorableClosedEventArgs`), `AnchorableHiding` (`AnchorableHidingEventArgs`, cancellable + `CloseInsteadOfHide`), `AnchorableHidden` (`AnchorableHiddenEventArgs`) |
| **Floating & Docking** | `ContentFloating` (`ContentFloatingEventArgs`, cancellable), `ContentFloated` (`ContentFloatedEventArgs`); the Float command raises both twice ([KQ-04](known-engine-quirks.md#kq-04)). `ContentDocking` (`ContentDockingEventArgs`, cancellable; not raised for direct `Dock()` / `DockAsDocument()` / `DockAllFloatingWindows()` calls, [KQ-03](known-engine-quirks.md#kq-03)), `ContentDocked` (`ContentDockedEventArgs`). `LayoutFloatingWindowControlCreated` (`LayoutFloatingWindowControlCreatedEventArgs`; drag and Float tear-offs only, [KQ-05](known-engine-quirks.md#kq-05)), `LayoutFloatingWindowControlClosed` (`LayoutFloatingWindowControlClosedEventArgs`) |
| **Layout & Focus** | `ActiveContentChanged` (`EventArgs`), `LayoutChanging` (`EventArgs`), `LayoutChanged` (`EventArgs`) |

`DockingManager` also implements the UI-agnostic `AvalonDox.Core.IDockingManager` versions of the ten lifecycle events (`DocumentClosing` through `ContentDocked`) with `AvalonDox.Core.Events` argument types (`DocumentCancelEventArgs`, `DocumentEventArgs`, `AnchorableCancelEventArgs`, `AnchorableEventArgs`, `ContentCancelEventArgs`, `ContentEventArgs`). They are explicit interface implementations, so subscribe through an `IDockingManager` reference:

```csharp
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.Core.Events;

namespace MyApp;

public static class CoreEventSubscription
{
    public static void Subscribe(DockingManager dockManager)
    {
        IDockingManager core = dockManager;
        core.DocumentClosing += (object? sender, DocumentCancelEventArgs e) =>
        {
            // e.Document is ISerializableLayoutDocument (no WPF types).
            string contentId = e.Document.ContentId;
        };
    }
}
```

See the [Events API Reference](events.md) for full signatures and examples.

---

## XAML Usage Example

{: .note }
This is the classic collection-bound setup (`DocumentsSource` / `AnchorablesSource` plus a two-way `ActiveContent` binding). In a Caliburn.Micro app, bind `DockLayout` instead and do not bind `ActiveContent` to the conductor's `ActiveItem`. See [Caliburn.Micro: Synchronizing the conductor with the layout](../guides/caliburn-micro.md#5-seam-2-synchronizing-conductortcollectiononeactive-with-idocklayoutservice). `VS2026DarkTheme` needs a reference to `AvalonDox.Themes.Type3New`.

```xml
<Window x:Class="MyApp.ShellView"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        xmlns:local="clr-namespace:MyApp">
    <Window.Resources>
        <!-- local:DocumentViewModel is app-defined (Title, Id, Text).
             Move this template to Application.Resources so floating and detached windows also find it. -->
        <DataTemplate DataType="{x:Type local:DocumentViewModel}">
            <TextBox Text="{Binding Text}" />
        </DataTemplate>
    </Window.Resources>

    <avalonDox:DockingManager
        x:Name="dockManager"
        DocumentsSource="{Binding Documents}"
        AnchorablesSource="{Binding Tools}"
        ActiveContent="{Binding ActiveDocument, Mode=TwoWay}"
        IgnoreTabControlKeyBindings="True"
        AllowMixedOrientation="True"
        AllowAnchorDoubleClickDock="True">

        <avalonDox:DockingManager.Theme>
            <avalonDox:VS2026DarkTheme />
        </avalonDox:DockingManager.Theme>

        <avalonDox:DockingManager.LayoutItemContainerStyle>
            <Style TargetType="{x:Type avalonDox:LayoutItem}">
                <Setter Property="Title" Value="{Binding Model.Title}" />
                <Setter Property="ContentId" Value="{Binding Model.Id}" />
            </Style>
        </avalonDox:DockingManager.LayoutItemContainerStyle>

        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel Orientation="Horizontal">
                <avalonDox:LayoutAnchorablePane Name="LeftTools" DockWidth="250" />
                <avalonDox:LayoutDocumentPane />
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</Window>
```

---

## C# Usage Example

{: .note }
The `MessageBox` prompt in `DocumentClosing` is a code-behind pattern. In a Caliburn.Micro app, cancel the AvalonDox close and route it to `IConductor.CloseItemAsync` so the screen's `CanCloseAsync` decides. See [Caliburn.Micro: Routing AvalonDox closes](../guides/caliburn-micro.md#6-seam-3-routing-synchronous-documentclosing-to-async-cancloseasync).

```csharp
using System.Windows;
using AvalonDox;
using AvalonDox.Layout;
using AvalonDox.Themes.Type3New;

namespace MyApp;

// app-defined: implemented by your document ViewModels
public interface IEditableDocument
{
    bool IsDirty { get; }
}

public static class DockingManagerFactory
{
    public static DockingManager Create()
    {
        var dockManager = new DockingManager
        {
            Theme = new VS2026DarkTheme(),
            IgnoreTabControlKeyBindings = true, // read when panes are created
            IsVirtualizingDocument = false,     // keep visited document tabs alive (KQ-02)
            ShowNavigator = true,
            Layout = new LayoutRoot
            {
                RootPanel = new LayoutPanel(new LayoutDocumentPaneGroup(new LayoutDocumentPane()))
            }
        };

        dockManager.DocumentClosing += (_, args) =>
        {
            if (args.Document.Content is IEditableDocument doc && doc.IsDirty)
            {
                var choice = MessageBox.Show(
                    $"Save changes to '{args.Document.Title}'?",
                    "Unsaved Changes",
                    MessageBoxButton.YesNoCancel);

                if (choice == MessageBoxResult.Cancel)
                {
                    args.Cancel = true;
                }
            }
        };

        return dockManager;
    }
}
```
