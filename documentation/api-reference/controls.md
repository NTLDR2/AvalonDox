---
title: Controls
layout: default
parent: API Reference
nav_order: 4
description: "Complete API reference for public WPF controls in AvalonDox.Controls and XAML value converters in AvalonDox.Converters."
---

# Controls & Converters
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

`AvalonDox.Controls` contains the WPF visual elements, item container wrappers, floating and standalone windows, sidebar toggle bars, and drag-drop overlay hosts that render a `LayoutRoot` tree, paired with XAML `MarkupExtension` converters in `AvalonDox.Converters`.
{: .fs-6 .fw-300 }

{: .note }
`DockingManager` creates almost every control on this page itself. `LayoutItem` and its subclasses, the two concrete floating window controls, the pane, grid, and anchor-side controls, `LayoutAutoHideWindowControl`, `NavigatorWindow`, and `OverlayWindow` have `internal` constructors, and `TabControlEx` has no public parameterless constructor. You cannot declare them in XAML, and you cannot subclass `LayoutItem` or `LayoutGridControl<T>` outside `AvalonDox.dll`. Customize them with a `Style` or `ControlTemplate` (through the `DockingManager` style properties or a theme).

## Table of Contents
{: .no_toc .text-delta }

1. TOC
{:toc}

---

## Item Container Wrappers (`LayoutItem`)

**Source:** `source/Components/AvalonDox/Controls/LayoutItem.cs`, `source/Components/AvalonDox/Controls/LayoutDocumentItem.cs`, `source/Components/AvalonDox/Controls/LayoutAnchorableItem.cs`

When `DockingManager` attaches a `LayoutDocument` or `LayoutAnchorable`, it creates a corresponding `LayoutDocumentItem` or `LayoutAnchorableItem` (`DataContext = this`, exposing your ViewModel or control on `Model`). Style these wrappers via `DockingManager.LayoutItemContainerStyle` or `LayoutItemContainerStyleSelector`—or retrieve them in code with `dockManager.GetLayoutItemFromModel(layoutContent)`.

{: .important }
Most `LayoutItem` properties push their value **one way, from the item to the model**: setting `Title`, `ContentId`, `IconSource`, `ToolTip`, `CanClose`, `CanFloat`, `CanHide`, or `Description` on the item (usually with a `<Setter>` in `LayoutItemContainerStyle`) writes the matching `LayoutContent` property, but later changes to the model property do not flow back to the item. Only `IsSelected`, `IsActive`, and an anchorable's `Visibility` are synchronized in both directions. `IsSelected`, `IsActive`, and `CanClose` are seeded from the model when the item is created. Unlike `CanClose` (which uses `SetCurrentValue`), `IsSelected`, `IsActive`, and an anchorable's `Visibility` are seeded via local `SetValue` without `BindsTwoWayByDefault`, so `LayoutItemContainerStyle` bindings on those three properties must specify `Mode=TwoWay`.

### `LayoutItem` (`public abstract class : FrameworkElement`)

| Property | Type | Kind / Default | Description |
|:---------|:-----|:---------------|:------------|
| `LayoutElement` | `LayoutContent` | CLR (read-only) | Underlying `LayoutDocument` or `LayoutAnchorable` model. |
| `Model` | `object` | CLR (read-only) | User content (`LayoutElement.Content`) — typically your MVVM ViewModel (`{Binding Model.*}` in container styles). |
| `View` | `ContentPresenter` | CLR (read-only) | Single `ContentPresenter` hosting `LayoutElement.Content` with `LayoutItemTemplate` / `LayoutItemTemplateSelector`. |
| `Title` | `string` | DP (`null`) | Display title, pushed to `LayoutElement.Title` when it changes (one-way). |
| `ContentId` | `string` | DP (`null`) | Serialization identifier, pushed to `LayoutElement.ContentId` (one-way). |
| `IconSource` | `ImageSource` | DP (`null`) | Tab/header icon, pushed to `LayoutElement.IconSource` (one-way). |
| `ToolTip` | `object` | DP (`null`) | Inherited `FrameworkElement.ToolTip` with a metadata override that pushes changes to `LayoutElement.ToolTip` (one-way). |
| `Visibility` | `Visibility` | DP (`Visible`) | **Document:** `Collapsed` closes it through the normal close path (`DocumentClosing` can cancel), even when `CanClose` is `false`; `Hidden` sets `LayoutDocument.IsVisible = false`. **Anchorable:** on a visible anchorable, `Hidden` and `Collapsed` both hide it into `LayoutRoot.Hidden` without raising `AnchorableHiding`, and the item's value ends up `Hidden`; `Collapsed` on an anchorable that is already hidden closes it (`AnchorableClosing` can cancel). `Visible` shows it again, and the item mirrors `LayoutAnchorable.IsVisible` back as `Visible` / `Hidden`. Prefer `HideCommand` / `CloseCommand`, which raise the cancelable events. |
| `IsSelected` | `bool` | DP (`false`) | Two-way synced with `LayoutElement.IsSelected`. |
| `IsActive` | `bool` | DP (`false`) | Two-way synced with `LayoutElement.IsActive`. |
| `CanClose` | `bool` | DP (`true` on `LayoutItem`, `false` on `LayoutAnchorableItem`) | Pushed to `LayoutElement.CanClose`. Seeded from the model via `SetCurrentValue`, so a `<Setter Property="CanClose" ... />` in `LayoutItemContainerStyle` always takes precedence over the model default. |
| `CanFloat` | `bool` | DP (`true`) | Pushed to `LayoutElement.CanFloat` (one-way); not seeded from the model. |

#### Commands on `LayoutItem`

All commands are DependencyProperties. When a command is still `null` after the container style is applied, the item assigns a built-in default command, so a style binding replaces the default:

| Command Property | Default Behavior |
|:-----------------|:-----------------|
| `CloseCommand` | Enabled when `LayoutElement.CanClose` is `true`. Closes the item through `DocumentClosing` → `DocumentClosed` or `AnchorableClosing` → `AnchorableClosed` (both cancelable). A detached anchorable is reattached first. |
| `FloatCommand` | Enabled when `LayoutElement.CanFloat` is `true`, `AllowFloatingWindows` is not `false`, and the item is not already in a floating window. Tears the item off into a `LayoutFloatingWindowControl`. Raises `ContentFloating` and `ContentFloated` twice per call ([KQ-04](known-engine-quirks.md#kq-04)). |
| `DockAsDocumentCommand` | Docks the item into a main-window `LayoutDocumentPane`. A detached anchorable is reattached, then the cancelable `ContentDocking` event is raised before the move. Enabled for a **document** only while it floats (`IsFloating`), and for an **anchorable** when it is not already in a `LayoutDocumentPane` and `LayoutAnchorable.CanDockAsTabbedDocument` is `true`. Calling `DockAsDocument()` in code skips `ContentDocking` ([KQ-03](known-engine-quirks.md#kq-03)). |
| `CloseAllButThisCommand` | Closes every other content whose parent is a `LayoutDocumentPane` or `LayoutDocumentFloatingWindow` and whose `CanClose` is `true` (and whose `CloseCommand` can execute; anchorables docked as documents default to `CanClose == false` and are skipped unless `CanClose = true`). `CanExecute` checks only that another such content exists. |
| `CloseAllCommand` | Closes all content whose parent is a `LayoutDocumentPane` or `LayoutDocumentFloatingWindow` and whose `CanClose` is `true` (and whose `CloseCommand` can execute; anchorables docked as documents are skipped unless `CanClose = true`). `CanExecute` checks only that at least one such content exists. |
| `ActivateCommand` | Sets `LayoutElement.IsActive = true`. |
| `NewVerticalTabGroupCommand` | Splits the current `LayoutDocumentPane` side-by-side (`Orientation.Horizontal`) and moves this item into the new pane. Enabled when the pane has more than one child, a `LayoutDocument` has `CanMove == true`, and the parent `LayoutDocumentPaneGroup` is absent, has one child, is already `Horizontal`, or `AllowMixedOrientation` is `true`. |
| `NewHorizontalTabGroupCommand` | Splits the current `LayoutDocumentPane` top-to-bottom (`Orientation.Vertical`) and moves this item into the new pane. Same conditions as above, with `Vertical` in place of `Horizontal`. |
| `MoveToNextTabGroupCommand` | Moves this item to the front of the next sibling `LayoutDocumentPane` in its `LayoutDocumentPaneGroup` and activates it. Enabled only when that sibling exists and is a `LayoutDocumentPane`. |
| `MoveToPreviousTabGroupCommand` | Moves this item to the front of the previous sibling `LayoutDocumentPane` in its `LayoutDocumentPaneGroup` and activates it. Enabled only when that sibling exists and is a `LayoutDocumentPane`. |

### `LayoutAnchorableItem` (`public class : LayoutItem`)

Overrides `CanCloseProperty` default metadata to `false` and adds tool-window properties and commands:

| Member | Type | Kind / Default | Description |
|:-------|:-----|:---------------|:------------|
| `CanHide` | `bool` | DP (`true`) | Pushed to `LayoutAnchorable.CanHide` (one-way). |
| `CanMove` | `bool` | DP (`true`) | **Writes `LayoutAnchorable.CanHide`, not `CanMove`** ([KQ-01](known-engine-quirks.md#kq-01)). |
| `HideCommand` | `ICommand` | DP | Enabled when `LayoutAnchorable.CanHide` is `true`. Reattaches a detached anchorable, then raises `AnchorableHiding`. If a handler sets `CloseInsteadOfHide = true`, the anchorable is closed instead (`AnchorableClosing` → `AnchorableClosed`); if it sets `Cancel`, nothing happens. Otherwise the anchorable moves into `LayoutRoot.Hidden` and `AnchorableHidden` is raised. |
| `AutoHideCommand` | `ICommand` | DP | Enabled when `LayoutAnchorable.CanAutoHide` is `true` and the anchorable is not in a floating window. Reattaches a detached anchorable, then toggles auto-hide. |
| `DockCommand` | `ICommand` | DP | Enabled only while the anchorable is in a `LayoutAnchorableFloatingWindow`. Raises the cancelable `ContentDocking`, then docks it back into the main layout. |
| `DetachToWindowCommand` | `ICommand` | DP | **Toggles standalone OS window mode ("Window" view mode):** calls `DetachAnchorableToWindow` when the anchorable is not currently detached (docked, floating, or auto-hidden), or `ReattachAnchorable` when it is. Enabled when `AllowDetachedWindows` and `LayoutAnchorable.CanFloat` are both `true`. |

{: .warning }
Do not set `CanMove` through `LayoutItemContainerStyle`: because of [KQ-01](known-engine-quirks.md#kq-01) the setter changes `LayoutAnchorable.CanHide`. Set `CanMove` on the `LayoutAnchorable` model instead.

### `LayoutDocumentItem` (`public class : LayoutItem`)

| Member | Type | Kind / Default | Description |
|:-------|:-----|:---------------|:------------|
| `Description` | `string` | DP (`null`) | Pushed to `LayoutDocument.Description` (one-way); displayed in `NavigatorWindow` details. |

---

## Floating & Standalone Window Controls

**Source:** `source/Components/AvalonDox/Controls/LayoutFloatingWindowControl.cs`, `source/Components/AvalonDox/Controls/LayoutDocumentFloatingWindowControl.cs`, `source/Components/AvalonDox/Controls/LayoutAnchorableFloatingWindowControl.cs`, `source/Components/AvalonDox/Controls/DetachedAnchorableWindow.cs`

### `LayoutFloatingWindowControl` (`public abstract class : Window, ILayoutControl`)

Base class for tear-off floating windows (`ShowInTaskbar = false` by default). It has `protected` constructors; the two concrete subclasses below have `internal` constructors and are created by `DockingManager`.

| Member | Type | Kind / Default | Description |
|:-------|:-----|:---------------|:------------|
| `Model` | `ILayoutElement` | `abstract` get | Underlying `LayoutFloatingWindow` model. |
| `OwnedByDockingManagerWindow` | `bool` | DP (`true`) | When `true`, assigns the host `Window` as `Owner`; set to `false` to decouple minimize/z-order from the main window. |
| `AllowMinimize` | `bool` | DP (`false`) | Allows minimizing the floating window when `true`. |
| `ResizeBorderThickness` | `Thickness` | DP (`default`) | Overrides `WindowChrome.ResizeBorderThickness` when non-default (requires cloning the frozen theme `WindowChrome` after `Loaded`; see [KQ-17](known-engine-quirks.md#kq-17)). |
| `IsMaximized` | `bool` | DP (`false`, `private set`) | Reflects and persists maximized window state. |
| `IsDragging` | `bool` | Read-only DP (`false`) | `true` while the floating window is being dragged by the user. |
| `IsContentImmutable` | `bool` | DP (`false`, `private set`) | Prevents replacing the `FloatingWindowContentHost` once loaded. |
| `TotalMargin` | `Thickness` | Read-only DP (`protected set`) | Computed chrome/border/title margin used when `DockingManager.AutoWindowSizeWhenOpened` is enabled. |
| `ContentMinWidth` / `ContentMinHeight` | `double` | Read-only DPs (`0.0`) | Engine-computed largest `MinWidth` / `MinHeight` of the hosted content. The `ContentMinWidthPropertyKey` / `ContentMinHeightPropertyKey` keys and the CLR setters are `public`, so code can overwrite the values; treat them as read-only. |
| `EnableBindings()` / `DisableBindings()` | `virtual void` | methods | Attaches or suspends model visibility/update bindings when `DockingManager` loads/unloads. |
| `FloatingWindowContentHost` | `HwndHost` | `protected internal` nested class | Child `HwndHost` presenting `RootVisual`, `Content` (`UIElement` DP), and `SizeToContent` (`SizeToContent` DP). |

### `LayoutAnchorableFloatingWindowControl` & `LayoutDocumentFloatingWindowControl`

| Control | Base Class | Public Members |
|:--------|:-----------|:---------------|
| `LayoutAnchorableFloatingWindowControl` | `LayoutFloatingWindowControl` | `Model` (`ILayoutElement`), `SingleContentLayoutItem` (`LayoutItem` DP — selected item when `IsSinglePane`), `HideWindowCommand` (`ICommand`), `CloseWindowCommand` (`ICommand`). |
| `LayoutDocumentFloatingWindowControl` | `LayoutFloatingWindowControl` | `Model` (`ILayoutElement`), `SingleContentLayoutItem` (`LayoutItem` DP — unbound/`null` by default), `HideWindowCommand` (`ICommand` — executes `CloseCommand` on hosted documents), `CloseWindowCommand` (`ICommand`), `HideOverlayWindow()` (`void`), `GetDropAreas(LayoutFloatingWindowControl)` (`IEnumerable<IDropArea>`). |

`DockingManager.LayoutFloatingWindowControlCreated` is raised only for windows created by a drag or Float tear-off ([KQ-05](known-engine-quirks.md#kq-05)).

### `DetachedAnchorableWindow` (`public class : Window`)

Standalone top-level OS window (`Owner = null`, `ShowInTaskbar = true`, `WindowStyle = SingleBorderWindow`, `ResizeMode = CanResize`) used by `DockingManager.DetachAnchorableToWindow`:

| Member | Signature | Description |
|:-------|:----------|:------------|
| Constructor | `DetachedAnchorableWindow(LayoutAnchorable model, ContentPresenter hostedView, FrameworkElement header = null)` | Hosts a disconnected `LayoutItem.View` presenter beneath an optional caption header, restoring saved bounds (or centering if off-screen). |
| `Model` | `LayoutAnchorable` | The anchorable whose content is hosted in this window. |
| `HasView` | `bool` | `true` while `hostedView` has not yet been released. |
| `IsClosed` | `bool` | `true` once `OnClosed` has fired. |
| `ReleaseView()` | `ContentPresenter` | Removes and returns `hostedView` so `DockingManager` can reinsert it into the docked layout. |
| `UpdateThemeResources(Theme oldTheme, Theme newTheme)` | `void` | Replaces the theme `ResourceDictionary` this window merged earlier with the one for `newTheme` when `DockingManager.Theme` changes (`oldTheme` is ignored). |

---

## Container, Pane & Splitter Controls

**Source:** `source/Components/AvalonDox/Controls/LayoutGridControl.cs`, `source/Components/AvalonDox/Controls/LayoutGridResizerControl.cs`, `source/Components/AvalonDox/Controls/TabControlEx.cs`, `source/Components/AvalonDox/Controls/LayoutDocumentPaneControl.cs`, `source/Components/AvalonDox/Controls/LayoutAnchorablePaneControl.cs`

| Control | Base Class | Key Public Members & Purpose |
|:--------|:-----------|:-----------------------------|
| `LayoutDocumentControl` | `Control` | Hosts a single document's view (`Model` `LayoutContent` DP, `LayoutItem` read-only DP). |
| `LayoutAnchorableControl` | `Control` | Hosts a single anchorable's view (`Model` `LayoutAnchorable` DP, `LayoutItem` read-only DP). |
| `TabControlEx` | `TabControl` | Base tab control of both pane controls. Constructor `TabControlEx(bool isVirtualizing, bool ignoreTabControlKeyBindingBindings)` (plus a `protected` parameterless one). Exposes read-only `IsVirtualiting` (`bool`, spelled this way) and `IgnoreTabControlKeyBindings` (`bool` — bypasses `TabControl.OnKeyDown` when `DockingManager.IgnoreTabControlKeyBindings` is `true`). `IsVirtualiting == true` (the default) means **no** presenter caching; only `false` builds a hidden items-holder `Grid` that keeps the views of visited tabs alive ([KQ-02](known-engine-quirks.md#kq-02)). |
| `LayoutDocumentPaneControl` | `TabControlEx`, `ILayoutControl` | Visual tab control for a `LayoutDocumentPane` (`Model` `ILayoutElement`). Styled via `DockingManager.DocumentPaneControlStyle`; `DocumentPaneTemplate` has no effect ([KQ-06](known-engine-quirks.md#kq-06)). |
| `LayoutAnchorablePaneControl` | `TabControlEx`, `ILayoutControl` | Visual tab control for a `LayoutAnchorablePane` (`Model` `ILayoutElement`). Styled via `DockingManager.AnchorablePaneControlStyle`; `AnchorablePaneTemplate` has no effect ([KQ-06](known-engine-quirks.md#kq-06)). |
| `LayoutGridControl<T>` | `Grid`, `ILayoutControl`, `IAdjustableSizeLayout` | Abstract dynamic `Grid` interleaving child pane visuals with `LayoutGridResizerControl` splitters (`Model`, read-only `Orientation` taken from the model, `AdjustFixedChildrenPanelSizes(Size?)`). |
| `LayoutPanelControl` | `LayoutGridControl<ILayoutPanelElement>` | Visual grid container for `LayoutPanel`. |
| `LayoutDocumentPaneGroupControl` | `LayoutGridControl<ILayoutDocumentPane>` | Visual splitter container for `LayoutDocumentPaneGroup`. |
| `LayoutAnchorablePaneGroupControl` | `LayoutGridControl<ILayoutAnchorablePane>` | Visual splitter container for `LayoutAnchorablePaneGroup`. |
| `LayoutGridResizerControl` | `Thumb` | Interactive splitter thumb between docked panes/panels. Exposes `BackgroundWhileDragging` (`Brush` DP, default `Brushes.Black`) and `OpacityWhileDragging` (`double` DP, default `0.5`). |

---

## Auto-Hide, Header & Tab Strip Controls

**Source:** `source/Components/AvalonDox/Controls/LayoutAutoHideWindowControl.cs`, `source/Components/AvalonDox/Controls/LayoutAnchorSideControl.cs`, `source/Components/AvalonDox/Controls/AnchorablePaneTitle.cs`, `source/Components/AvalonDox/Controls/DocumentPaneTabPanel.cs`, `source/Components/AvalonDox/Controls/AnchorablePaneTabPanel.cs`

### Auto-Hide & Header Controls

| Control | Base Class | Key Public Members & Purpose |
|:--------|:-----------|:-----------------------------|
| `LayoutAnchorSideControl` | `Control`, `ILayoutControl` | Edge strip hosting `Children` (`ObservableCollection<LayoutAnchorGroupControl>`), `Model`, and read-only DPs `IsLeftSide`, `IsTopSide`, `IsRightSide`, `IsBottomSide`. |
| `LayoutAnchorGroupControl` | `Control`, `ILayoutControl` | Visual group on an anchor side (`Model`, `Children` `ObservableCollection<LayoutAnchorControl>`). |
| `LayoutAnchorControl` | `Control`, `ILayoutControl` | Individual auto-hide edge tab (`Model`, `Side` `AnchorSide` read-only DP). Supports hover expand (`LayoutAnchorable.CanShowOnHover`), double-click docking (`DockingManager.AllowAnchorDoubleClickDock`), and a right-click context menu (`DockingManager.AllowAnchorRightClickContextMenu`). |
| `LayoutAutoHideWindowControl` | `HwndHost`, `ILayoutControl` | Slide-out Win32-hosted flyout window for auto-hidden panels (`Model`, `Background` `Brush` DP, `AnchorableStyle` `Style` DP for the inner `LayoutAnchorableControl`, and `AnchorableGridStyle` `Style` DP for styling the enclosing `Grid`). |
| `AnchorablePaneTitle` | `Control` | Draggable title bar of a docked, floating, or detached anchorable (`Model` `LayoutAnchorable` DP, `LayoutItem` read-only DP). |

### Tab Items & Tab Strip Panels

| Control | Base Class | Key Public Members & Purpose |
|:--------|:-----------|:-----------------------------|
| `LayoutDocumentTabItem` | `ContentControl` | Document tab header (`Model` `LayoutContent` DP, `LayoutItem` read-only DP). Supports middle-click close (`CloseCommand`), drag reordering, and drag-out floating. |
| `LayoutAnchorableTabItem` | `Control` | Tool-window tab header (`Model` `LayoutContent` DP, `LayoutItem` read-only DP). Supports drag reordering and drag-out floating. |
| `DocumentPaneTabPanel` | `Panel` | Horizontal tab strip for document panes; hides overflowing tabs and promotes a selected hidden tab to index `0`. |
| `AnchorablePaneTabPanel` | `Panel` | Horizontal tab strip for anchorable panes; shrinks tab widths evenly when total desired width exceeds available width. |

---

## Toggle Docking Controls (`ToggleDockingManager`)

**Source:** `source/Components/AvalonDox/Controls/ToggleDock.cs`, `source/Components/AvalonDox/Controls/ToggleDockButtonBar.cs`, `source/Components/AvalonDox/Controls/ToggleAnchorablePaneTitle.cs`

Used by `AvalonDox.ToggleDockingManager` for Rider / VS Code-style click-to-toggle sidebars:

| Type | Kind | Summary |
|:-----|:-----|:--------|
| `ToggleDock` | `static class` | Exactly three attached properties, read from a `LayoutAnchorable` when its sidebar button is created: `Icon` (`object`), `ToolTip` (`object`), and `IconTemplate` (`DataTemplate`), each with `Get*` / `Set*` accessors. `ToggleLayoutStrategy` copies `IToolbox.Icon` and `IToolbox.ToolTipText` into `Icon` and `ToolTip`. There are no `Zone`, `Order`, `Shortcut`, or `IsOpenByDefault` attached properties: zone, shortcut, and open state come from `IToolbox` (`Zone`, `Shortcut`, `IsOpenByDefault`, `IsOpen`), which only `ToggleDockingManager` honors ([KQ-10](known-engine-quirks.md#kq-10)). |
| `ToggleDockButtonBar` | `ItemsControl` | One zone button strip; `ToggleDockingManager` creates six (UI Automation IDs `ToggleDockBar_LeftTop` … `ToggleDockBar_BottomRight`). Members: `Zone` (`DockZone` DP, default `LeftTop`), `Orientation` (`Orientation` DP, default `Vertical`), and `SetAnchorables(IEnumerable<LayoutAnchorable>, DockZone)`, which replaces the items with one `ToggleDockButton` per anchorable. No events. The button size is `ToggleDockingManager.ButtonSize` (`double`, default `25.0`). |
| `ToggleDockButton` | `ToggleButton` | Individual sidebar toggle button. DPs: `Anchorable` (`LayoutAnchorable`), `Zone` (`DockZone`, default `LeftTop`), `IconSource` (`ImageSource`), `IconContent` (`object`), `IconTemplate` (`DataTemplate`), and `IsAnchorableFocused` (`bool`, set by the manager while the toolbox is open and its content is active). The static `ForegroundBrushKey` (`ComponentResourceKey`) is the resource key every theme uses for the button foreground. When `Anchorable` is set, the button takes `Content` from `Title`, `IsChecked` from `!IsAutoHidden`, the icon from `ToggleDock.Icon`, else `IToolbox.Icon` (into `IconContent`), else `LayoutAnchorable.IconSource` (into `IconSource`), `IconTemplate` from `ToggleDock.IconTemplate`, and the tooltip from `ToggleDock.ToolTip` or `Title`, with `" (<Shortcut>)"` appended when `IToolbox.Shortcut` is set. |
| `ToggleAnchorablePaneTitle` | `AnchorablePaneTitle` | Compact header with minimize (`—`) and options (`⋮`) buttons; the options menu opens from the `PART_OptionsButton` (`Button`) template part. Its `ShowMinimizeButton` / `ShowOptionsButton` DPs (`bool`, default `true`) have no effect; use `ToggleDockingManager.ShowHeaderMinimizeButton` / `ShowHeaderOptionsButton` ([KQ-07](known-engine-quirks.md#kq-07)). |
| `NullToFalseConverter` | `sealed class : IValueConverter` | One-way: returns `true` for any non-null value (including a boxed `false`) and `false` for `null`. `ConvertBack` throws `NotSupportedException`. It is not a `MarkupExtension`; use the shared `NullToFalseConverter.Instance`. |

See the [ToggleDockingManager API Reference](toggle-docking-manager.md) for full member signatures.

---

## Navigator, Overlay & Menu Utility Controls

**Source:** `source/Components/AvalonDox/Controls/NavigatorWindow.cs`, `source/Components/AvalonDox/Controls/OverlayWindow.cs`, `source/Components/AvalonDox/Controls/ContextMenuEx.cs`, `source/Components/AvalonDox/Controls/MenuItemEx.cs`, `source/Components/AvalonDox/Controls/DropDownButton.cs`

### `NavigatorWindow` (`public class : Window`)

Modal popup window displayed when pressing `Ctrl+Tab` (while `DockingManager.ShowNavigator` is `true` and the layout has content). Supports `Tab` / `Up` / `Down` to cycle items and `Left` / `Right` to jump between the Documents and Tool Windows lists.

- **Template Parts:** `PART_AnchorableListBox` (`ListBox`), `PART_DocumentListBox` (`ListBox`)

| Property | Type | Kind / Default | Description |
|:---------|:-----|:---------------|:------------|
| `DocumentsLabel` | `string` | DP (localized `"Active Files"`) | Customizable header text displayed above the documents list. |
| `AnchorablesLabel` | `string` | DP (localized `"Active Tool Windows"`) | Customizable header text displayed above the tool windows list. |
| `Documents` | `LayoutDocumentItem[]` | Read-only DP | Open documents ordered by `LastActivationTimeStamp` descending. |
| `Anchorables` | `IEnumerable<LayoutAnchorableItem>` | Read-only DP | Visible anchorables ordered by `LastActivationTimeStamp` descending. |
| `SelectedDocument` | `LayoutDocumentItem` | DP (`null`) | Currently highlighted document item. |
| `SelectedAnchorable` | `LayoutAnchorableItem` | DP (`null`) | Currently highlighted anchorable item. |

`NavigatorWindow` is a separate top-level window, so WPF resource lookup never reaches `DockingManager.Resources` or your window's resources. Put an implicit style in `Application.Resources`:

```xml
<!-- App.xaml -->
<Application x:Class="MyApp.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
             StartupUri="MainWindow.xaml">
    <Application.Resources>
        <Style TargetType="{x:Type avalonDox:NavigatorWindow}"
               BasedOn="{StaticResource {x:Type avalonDox:NavigatorWindow}}">
            <Setter Property="DocumentsLabel" Value="Open Editors" />
            <Setter Property="AnchorablesLabel" Value="Panels &amp; Views" />
        </Style>
    </Application.Resources>
</Application>
```

{: .warning }
This style applies only while `DockingManager.Theme` is not set. `NavigatorWindow` merges the active theme into its own `Resources`, and every built-in theme contains an implicit `NavigatorWindow` style, which then wins over `Application.Resources`. With a theme, add the `NavigatorWindow` style to your own theme dictionary instead (see [Custom Themes](../guides/custom-themes.md)).

### `OverlayWindow` & Public Drop-Area Types

| Type | Kind | Public Members & Template Parts |
|:-----|:-----|:--------------------------------|
| `OverlayWindow` | `class : Window` | Transparent drag-drop indicator window (`IsHostedInFloatingWindow` `bool`). Styled in themes via template parts: `PART_DropTargetsContainer` (`Canvas`), `PART_DockingManagerDropTargets` (`Grid` + 4 `PART_DockingManagerDropTarget*` elements), `PART_AnchorablePaneDropTargets` (`Grid` + 5 `PART_AnchorablePaneDropTarget*` elements), `PART_DocumentPaneDropTargets` (`Grid` + 5 `PART_DocumentPaneDropTarget*` elements), `PART_DocumentPaneFullDropTargets` (`Grid` + 5 `PART_DocumentPaneFullDropTarget*` + 4 `PART_DocumentPaneDropTarget*AsAnchorablePane` elements), and `PART_PreviewBox` (`Path`). |
| `DropAreaType` | `enum` | `DockingManager`, `DocumentPane`, `DocumentPaneGroup`, `AnchorablePane`. |
| `IDropArea` | `interface` | `Rect DetectionRect { get; }`, `DropAreaType Type { get; }`, `Point TransformToDeviceDPI(Point dragPosition)`. |
| `DropArea<T>` | `class : IDropArea` | Typed drop region wrapper exposing `T AreaElement { get; }` (`where T : FrameworkElement`). |

{: .note }
Hit-test target implementations (`DockingManagerDropTarget`, `DocumentPaneDropTarget`, `DocumentPaneDropAsAnchorableTarget`, `DocumentPaneGroupDropTarget`, `AnchorablePaneDropTarget`) are `internal` to `AvalonDox` and driven automatically by the `PART_*` elements in `OverlayWindow`'s `ControlTemplate`.

### Menu, Dropdown & Tree Helper Types

| Type | Base Class | Key Public Members |
|:-----|:-----------|:-------------------|
| `DropDownButton` | `ToggleButton` | Opens `DropDownContextMenu` (`ContextMenu` DP) bound to `DropDownContextMenuDataContext` (`object` DP) on left-click (used for pane overflow/options buttons). |
| `DropDownControlArea` | `ContentControl` | Opens `DropDownContextMenu` (`ContextMenu` DP) with `DropDownContextMenuDataContext` (`object` DP) on right-click (`PreviewMouseRightButtonUp`) with multi-DPI placement handling. |
| `MenuItemEx` | `MenuItem` | Adds `IconTemplate` (`DataTemplate` DP) and `IconTemplateSelector` (`DataTemplateSelector` DP) to WPF `MenuItem`. |
| `ContextMenuEx` | `ContextMenu` | Generates `MenuItemEx` item containers and refreshes `ItemsSource` bindings when opened. |
| `Extensions` (`AvalonDox.Controls`) | `static class` | Visual/logical tree helpers on `DependencyObject`: `FindVisualChildren<T>()`, `FindLogicalChildren<T>()`, `FindVisualAncestor<T>()`, `FindLogicalAncestor<T>()`, and `FindVisualTreeRoot()`. |

---

## Value Converters (`AvalonDox.Converters`)

**Source:** `source/Components/AvalonDox/Converters/BoolToVisibilityConverter.cs`, `source/Components/AvalonDox/Converters/InverseBoolToVisibilityConverter.cs`, `source/Components/AvalonDox/Converters/NullToDoNothingConverter.cs`, `source/Components/AvalonDox/Converters/UriSourceToBitmapImageConverter.cs`

All 12 public converters in `AvalonDox.Converters` derive from `System.Windows.Markup.MarkupExtension`, so you can use them inline (`Converter={avalonDox:BoolToVisibilityConverter}`) without declaring static resources:

```xml
<UserControl x:Class="MyApp.Views.DetailsView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">
    <StackPanel>
        <CheckBox x:Name="ShowDetails" Content="Show details" />
        <TextBlock Text="Details"
                   Visibility="{Binding IsChecked, ElementName=ShowDetails, Converter={avalonDox:BoolToVisibilityConverter}}" />
    </StackPanel>
</UserControl>
```

{: .note }
`ProvideValue` returns one shared, cached instance per converter type, so converters must not hold per-use state, and a subclass used as a markup extension still returns the base converter unless it overrides `ProvideValue`. Unless a row says otherwise, `ConvertBack` throws `NotImplementedException`. The `AvalonDox`, `AvalonDox.Controls`, `AvalonDox.Converters`, `AvalonDox.Layout`, `AvalonDox.Themes`, and `AvalonDox.Themes.Type1Legacy` namespaces are also mapped into the default WPF XAML namespace, but always use the explicit `avalonDox:` prefix in shared XAML.

| Converter Class | Implements | Conversion Behavior |
|:----------------|:-----------|:--------------------|
| `BoolToVisibilityConverter` | `IValueConverter` | `true` → `Visibility.Visible`; `false` (when the target type is `Visibility`) or `null` → `ConverterParameter` if it is a `Visibility`, else `Visibility.Collapsed`; any other value → `Visibility.Visible`. `ConvertBack` returns `value == Visibility.Visible` and throws `ArgumentException` unless the value is a `Visibility` and the target type is `bool`. |
| `InverseBoolToVisibilityConverter` | `IValueConverter` | `false` → `Visibility.Visible`; `true` → `ConverterParameter` if it is a `Visibility`, else `Visibility.Collapsed`. Throws `ArgumentException` unless the value is a `bool` (so `null` throws) and the target type is `Visibility`. `ConvertBack` returns `value != Visibility.Visible`. |
| `NullToDoNothingConverter` | `IValueConverter` | Returns `Binding.DoNothing` when `value == null`, otherwise passes `value` through unchanged. |
| `AnchorSideToOrientationConverter` | `IValueConverter` | Maps `AnchorSide.Left` / `Right` → `Orientation.Vertical` and `Top` / `Bottom` → `Orientation.Horizontal`. |
| `AnchorSideToAngleConverter` | `IValueConverter` | Returns `90.0` for `AnchorSide.Left` / `Right` and `Binding.DoNothing` for `Top` / `Bottom`. `ConverterParameter` is ignored. |
| `UriSourceToBitmapImageConverter` | `IValueConverter` | Converts a `System.Uri` into a new `System.Windows.Controls.Image` whose `Source` is a `BitmapImage` (for `MenuItem.Icon`). The value must be a `Uri`; a `string` throws `InvalidCastException`. `null` → `Binding.DoNothing`. |
| `OverlayWindowToVisibilityConverter` | `IValueConverter` | Returns `Visibility.Hidden` when the value is an `OverlayWindow` with `IsHostedInFloatingWindow == true` and `ConverterParameter` parses as `true`; otherwise `Visibility.Visible`. Hides the large drop targets in `OverlayWindow` templates over floating windows. `ConvertBack` throws `NotSupportedException`. |
| `AnchorableContextMenuHideVisibilityConverter` | `IMultiValueConverter` | Takes `[Visibility, bool canClose]`: returns `Visibility.Collapsed` when the second value is `true`, otherwise the first value. Hides the **Hide** menu item for anchorables that can be closed. |
| `LayoutItemFromLayoutModelConverter` | `IValueConverter` | Resolves the `LayoutItem` wrapper for a given `LayoutContent` via `DockingManager.GetLayoutItemFromModel`. Returns `null` when the value is not a `LayoutContent` attached to a manager, and `Binding.DoNothing` when no item exists yet. |
| `ActivateCommandLayoutItemFromLayoutModelConverter` | `IValueConverter` | Resolves `LayoutItem.ActivateCommand` from a `LayoutContent` model (same `null` / `Binding.DoNothing` rules). |
| `AutoHideCommandLayoutItemFromLayoutModelConverter` | `IValueConverter` | Resolves `LayoutAnchorableItem.AutoHideCommand` from a `LayoutAnchorable` model (same rules; `Binding.DoNothing` for documents). |
| `HideCommandLayoutItemFromLayoutModelConverter` | `IValueConverter` | Resolves `LayoutAnchorableItem.HideCommand` from a `LayoutAnchorable` model (same rules; `Binding.DoNothing` for documents). |

---

## Other Public Types in `AvalonDox.dll`

**Source:** `source/Components/AvalonDox/Layout/ILayoutControl.cs`, `source/Components/AvalonDox/Layout/IAdjustableSizeLayout.cs`, `source/Components/AvalonDox/Controls/Shell/WindowChrome.cs`

| Type | Namespace | Notes |
|:-----|:----------|:------|
| `ILayoutControl` | `AvalonDox.Layout` | `ILayoutElement Model { get; }`. Implemented by the visual controls that render a layout element (pane, grid, anchor-side, and floating window controls). |
| `IAdjustableSizeLayout` | `AvalonDox.Layout` | `void AdjustFixedChildrenPanelSizes(Size? parentSize = null)`. Implemented by `LayoutGridControl<T>`. |
| `WindowChrome`, `SystemCommands`, `SystemParameters2` | `Microsoft.Windows.Shell` | Bundled copy of the WPF Shell Integration Library. Floating windows and the themes use this `WindowChrome`, not `System.Windows.Shell.WindowChrome`; in XAML declare `xmlns:shell="clr-namespace:Microsoft.Windows.Shell;assembly=AvalonDox"`. `WindowChrome` and `SystemCommands` share their names with WPF types in `System.Windows.Shell` / `System.Windows`, so qualify or alias them when a file imports both. |
