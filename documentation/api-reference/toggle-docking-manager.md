---
title: ToggleDockingManager
layout: default
parent: API Reference
nav_order: 2
description: "API reference for ToggleDockingManager, DockLayoutPriority, ToggleLayoutEngine, and ToggleDock controls."
---

# ToggleDockingManager Reference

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

`AvalonDox.ToggleDockingManager` subclasses [`DockingManager`](docking-manager.md) to provide a VS Code / JetBrains Rider-style 6-zone sidebar toggle docking experience.

---

## Inheritance & Defaults

**Source:** `source/Components/AvalonDox/ToggleDockingManager.cs`

```text
System.Windows.Controls.Control
  └── AvalonDox.DockingManager
        └── AvalonDox.ToggleDockingManager
```

Static metadata and constructor defaults on `ToggleDockingManager`:
- `DefaultStyleKey` overridden to `typeof(ToggleDockingManager)`, and `BorderThickness` default metadata overridden to `0`.
- `SupportsAutoHideFlyout = false` (disables classic hover/slide auto-hide popups).
- `LayoutUpdateStrategy` initialized to a `new ToggleLayoutStrategy()`.
- `AnchorablePaneControlStyle` initialized to the built-in `ToggleAnchorablePaneControlStyle` resource (replacing `AnchorablePaneControlStyle` without basing on that style removes the toggle minimize/options header).
- `LayoutEngine` overridden (`public override ILayoutEngine LayoutEngine`) to return the manager's `ToggleLayoutEngine` instance.

---

## Minimal XAML & `IToolbox` Usage

Bind `DockLayout` to `IDockLayoutService.Layout` and bind `LayoutItem.ContentId` to `Model.Id` in `LayoutItemContainerStyle` so documents as well as toolboxes keep stable IDs across serialization ([KQ-08](known-engine-quirks.md#kq-08)):

```xml
<UserControl x:Class="MyApp.Views.WorkspaceView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:ToggleDockingManager DockLayout="{Binding LayoutService.Layout}"
                                     LayoutPriority="BottomFullWidth"
                                     ButtonSize="28"
                                     DefaultDockWidth="260"
                                     DefaultDockHeight="200">
        <avalonDox:ToggleDockingManager.Theme>
            <avalonDox:VS2026DarkTheme />
        </avalonDox:ToggleDockingManager.Theme>
        <avalonDox:ToggleDockingManager.LayoutItemContainerStyle>
            <Style TargetType="{x:Type avalonDox:LayoutItem}">
                <Setter Property="Title" Value="{Binding Model.Title}" />
                <Setter Property="ContentId" Value="{Binding Model.Id}" />
                <Setter Property="CanClose" Value="{Binding Model.CanClose}" />
                <Setter Property="CanFloat" Value="{Binding Model.CanFloat}" />
            </Style>
        </avalonDox:ToggleDockingManager.LayoutItemContainerStyle>
    </avalonDox:ToggleDockingManager>
</UserControl>
```

```csharp
using AvalonDox.Core;
using AvalonDox.Mvvm;

namespace MyApp.ViewModels;

public sealed class ExplorerToolboxViewModel : ToolboxBase
{
    public ExplorerToolboxViewModel()
    {
        Id = "explorer";
        Title = "Explorer";
        ToolTipText = "Solution Explorer";
        Zone = DockZone.LeftTop;
        Shortcut = "Ctrl+Shift+E";
        IsOpenByDefault = true;
    }
}
```

{: .note }
In a Caliburn.Micro `6.0.15-beta` application where toolboxes subclass `Caliburn.Micro.Screen` and implement `IToolbox`, implement `bool IDockable.IsActive { get; set; }` explicitly (`Screen.IsActive` has a `private set`); see [Caliburn.Micro Integration](../guides/caliburn-micro.md).

---

## `ToggleDockingManager` Properties

**Source:** `source/Components/AvalonDox/ToggleDockingManager.cs`

In addition to all properties inherited from [`DockingManager`](docking-manager.md) (such as `DockLayout`, `Layout`, `Theme`, `ActiveContent`, `AllowFloatingWindows`, and `AllowDetachedWindows`), `ToggleDockingManager` defines six Dependency Properties:

| Dependency Property | Type | Default | Description |
|:--------------------|:-----|:--------|:------------|
| `LayoutPriority` | `DockLayoutPriority` | `DockLayoutPriority.BottomFullWidth` | Controls how side and bottom panels are nested when both are docked. |
| `ButtonSize` | `double` | `25.0` | Cross-axis size (and minimum length) of sidebar toggle buttons in pixels. |
| `DefaultDockWidth` | `double` | `250.0` | Initial pixel width applied when creating a **new** `LayoutAnchorablePane` for a left or right zone (re-docking into a remembered `PreviousContainer` keeps that pane's size). |
| `DefaultDockHeight` | `double` | `200.0` | Initial pixel height applied when creating a **new** `LayoutAnchorablePane` for a bottom zone (re-docking into a remembered `PreviousContainer` keeps that pane's size). |
| `ShowHeaderMinimizeButton` | `bool` | `true` | Whether docked tool pane headers display the minimize (`—`) button. |
| `ShowHeaderOptionsButton` | `bool` | `true` | Whether docked tool pane headers display the options (`⋯`) menu button. |

### Overridden CLR Property

| Property | Type | Access | Description |
|:---------|:-----|:-------|:------------|
| `LayoutEngine` | `ILayoutEngine` | `get` (`override`) | Returns the manager's `ToggleLayoutEngine` instance (not a Dependency Property). |

{: .note }
If you register `ToggleDockOptions` via `AvalonDox.DependencyInjection` (`dock.ConfigureToggleDock(...)`), note that `ToggleDockOptions.LayoutPriority` is typed as `string` (default `"BottomFullWidth"`) because `AvalonDox.DependencyInjection` targets `netstandard2.0`, and `AddDockLayoutService` only registers `ToggleDockOptions` as a singleton—your view or host code must copy or bind those option values onto the `ToggleDockingManager` control.

---

## `ToggleDockingManager` Methods

**Source:** `source/Components/AvalonDox/ToggleDockingManager.cs`

### Public Methods

| Method | Signature | Description |
|:-------|:----------|:------------|
| `ToggleAnchorable` | `void ToggleAnchorable(LayoutAnchorable anchorable, DockZone zone)` | Docks a collapsed anchorable into `zone` (collapsing any other anchorable currently docked in that same bar, applying `LayoutPriority`, and focusing it), or collapses a docked anchorable back onto its sidebar bar. If `anchorable` is detached in a standalone window, activates that window instead. |
| `MoveAnchorableToZone` | `void MoveAnchorableToZone(LayoutAnchorable anchorable, DockZone targetZone)` | Relocates `anchorable` (and its sidebar `ToggleDockButton`) to `targetZone` and opens it there. If `anchorable` is detached in a standalone window, updates the zone it will return to upon reattachment. Does **not** write `targetZone` back to `IToolbox.Zone` ([KQ-12](known-engine-quirks.md#kq-12)). |

*(Inherited standalone/floating window methods such as `DetachAnchorableToWindow`, `ReattachAnchorable`, `ReattachAllDetachedAnchorables`, `IsDetached`, `DetachedAnchorables`, and `DockAllFloatingWindows` are also available and integrate natively with sidebar zones. If a panel is hidden via the **Hide** command, restore it from the **Hidden Panels** (`⋯`) button rather than calling `LayoutAnchorable.Show()` directly; see [KQ-13](known-engine-quirks.md#kq-13).)*

### Protected Extensibility Hooks

| Method | Signature | Description |
|:-------|:----------|:------------|
| `OnDockLayoutChanged` | `protected override void OnDockLayoutChanged(IRootDock oldValue, IRootDock newValue)` | Rebuilds sidebar button bars and applies initial `IToolbox.IsOpen` / `IsOpenByDefault` states when `DockLayout` changes on a loaded manager. |
| `OnLayoutChanged` | `protected override void OnLayoutChanged(LayoutRoot oldLayout, LayoutRoot newLayout)` | Rebuilds sidebar button bars, toolbox subscriptions, and shortcut `KeyBinding`s when `Layout` is replaced (e.g., `XmlLayoutSerializer.Deserialize`), preserving the restored layout's open/collapsed states rather than re-applying `IsOpenByDefault`. |
| `OnThemeChanged` | `protected override void OnThemeChanged(DependencyPropertyChangedEventArgs e)` | Reapplies the toggle pane header style and refreshes sidebar button visuals after a runtime theme switch. |
| `DetachFromLayout` | `protected override object DetachFromLayout(LayoutAnchorable anchorable)` | Collapses the anchorable onto its sidebar stripe rather than hiding it when entering standalone window mode, remembering its `DockZone`. |
| `ReturnToLayout` | `protected override void ReturnToLayout(LayoutAnchorable anchorable, object restoreState)` | Restores a reattached standalone anchorable back into its remembered `DockZone`. |
| `CreateDetachedWindowHeader` | `protected override FrameworkElement CreateDetachedWindowHeader(LayoutAnchorable anchorable)` | Returns a `ToggleAnchorablePaneTitle` so standalone tool windows retain the three-dot (`⋯`) options menu. |
| `OnDetachedAnchorablesChanged` | `protected override void OnDetachedAnchorablesChanged(LayoutAnchorable anchorable)` | Synchronizes `IToolbox.IsOpen` and sidebar button visual states when standalone windows open or close. |

---

## `DockLayoutPriority`, `DockZone` & `IToolbox` Synchronization

**Source:** `source/Components/AvalonDox/ToggleDockingManager.cs`, `source/Components/AvalonDox.Core/Enums.cs`, `source/Components/AvalonDox.Core/Interfaces/IToolbox.cs`

### `DockLayoutPriority` Enum (`AvalonDox`)

| Value | Description |
|:------|:------------|
| `BottomFullWidth` | Bottom zone panels span the full width of the manager; left and right panels sit above them (JetBrains Rider layout). |
| `SidesFullHeight` | Left and right zone panels span the full height of the manager; bottom panels sit between them (VS Code layout). |
| `Default` | No automatic layout tree restructuring after docking. |

### `DockZone` Enum & `DockZoneExtensions` (`AvalonDox.Core`)

`DockZone` defines the 6 sidebar button bars (`LeftTop`, `LeftBottom`, `RightTop`, `RightBottom`, `BottomLeft`, `BottomRight`). `DockZoneExtensions.ToSide(this DockZone zone)` maps each zone to `ToolboxSide.Left`, `ToolboxSide.Right`, or `ToolboxSide.Bottom`.

### `IToolbox` Contract & Host-Window Shortcuts

`ToggleDockingManager` subscribes to `INotifyPropertyChanged` on each `IToolbox` in the layout (classic `DockingManager` ignores `IsOpen`, `IsOpenByDefault`, and `Shortcut`; see [KQ-10](known-engine-quirks.md#kq-10)):

| `IToolbox` Member | Type | `ToggleDockingManager` Behavior |
|:------------------|:-----|:--------------------------------|
| `Zone` | `DockZone` | Selects which of the 6 `ToggleDockButtonBar`s hosts the button on initial setup or bar rebuild ([KQ-12](known-engine-quirks.md#kq-12)). |
| `IsOpen` | `bool` | Two-way synchronized with whether the toolbox is currently docked (`true`) or collapsed on the sidebar (`false`), or open in a standalone window. |
| `IsOpenByDefault` | `bool` | Evaluated alongside `IsOpen` (`IsOpen || IsOpenByDefault`) in `ApplyInitialToolboxState()` on `Loaded`, `OnDockLayoutChanged`, `OnApplyTemplate`, and `OnThemeChanged` (note: runtime theme switches re-open `IsOpenByDefault == true` toolboxes); skipped when replacing `Layout` while already loaded (`OnLayoutChanged`). |
| `Shortcut` | `string?` | Parsed as a WPF `KeyGesture` (e.g., `"Ctrl+Shift+E"`). Valid gestures are registered as `KeyBinding`s (`ToggleToolboxCommand`) in the host `Window.InputBindings` and appended to the sidebar button tooltip. Invalid or empty strings are ignored. |
| `Icon` | `object?` | Copied to `ToggleDock.Icon` when non-`null`. Prefer a `UIElement` (e.g., `Path`/`Viewbox`) or supply `ToggleDock.IconTemplate` when using `ImageSource`. |
| `ToolTipText` | `string?` | Copied to `ToggleDock.ToolTip` when non-`null` (falls back to `Title`). |

---

## `ToggleLayoutEngine` & `ToggleLayoutStrategy`

**Source:** `source/Components/AvalonDox/ToggleLayoutEngine.cs`, `source/Components/AvalonDox/ToggleLayoutStrategy.cs`

Defined in `namespace AvalonDox`:

### `ToggleLayoutEngine : ILayoutEngine`

Zone-aware layout tree engine operating purely on the `LayoutRoot` model (implements all `ILayoutEngine` members plus 6-zone overloads):

| Member | Signature | Description |
|:-------|:----------|:------------|
| `IsBottomZone` | `static bool IsBottomZone(DockZone zone)` | `true` for `BottomLeft` or `BottomRight`. |
| `IsLeftZone` | `static bool IsLeftZone(DockZone zone)` | `true` for `LeftTop` or `LeftBottom`. |
| `IsRightZone` | `static bool IsRightZone(DockZone zone)` | `true` for `RightTop` or `RightBottom`. |
| `ZoneToAnchorSide` | `static AnchorSide ZoneToAnchorSide(DockZone zone)` | Maps a 6-way `DockZone` to `AnchorSide.Left`, `Right`, or `Bottom`. |
| `GetDesiredOrientationForZone` | `static Orientation GetDesiredOrientationForZone(DockZone zone)` | `Horizontal` for bottom zones; `Vertical` for left/right zones. |
| `GetDesiredOrientation` | `Orientation GetDesiredOrientation(AnchorSide side)` | `ILayoutEngine` implementation: `Horizontal` for `Top`/`Bottom`, `Vertical` for `Left`/`Right`. |
| `FindOrCreateContentPanel` | `LayoutPanel FindOrCreateContentPanel(LayoutRoot root, Orientation orientation)` | `ILayoutEngine` implementation: finds or creates a `LayoutPanel` with the requested `Orientation`. |
| `InsertPane` | `void InsertPane(LayoutRoot root, LayoutAnchorablePane pane, AnchorSide side)` | `ILayoutEngine` implementation: inserts `pane` on `side` of `root`. |
| `InsertPaneForZone` | `void InsertPaneForZone(LayoutRoot root, LayoutAnchorablePane pane, DockZone zone)` | Inserts `pane` into `root` respecting upper/lower (`LeftTop` vs `LeftBottom`, `RightTop` vs `RightBottom`) and left/right (`BottomLeft` vs `BottomRight`) ordering. |
| `FixSplitOrientation` | `void FixSplitOrientation(LayoutAnchorable anchorable, AnchorSide side)` | `ILayoutEngine` implementation: ensures the parent split orientation matches `side`. |
| `FixSplitOrientationForZone` | `void FixSplitOrientationForZone(LayoutAnchorable anchorable, DockZone zone)` | Groups contiguous anchorable panes vertically on left/right edges or horizontally on the bottom edge. |
| `EnsureBottomFullWidth` | `void EnsureBottomFullWidth(LayoutRoot root)` | Restructures `root` so bottom panes span full width. |
| `EnsureSidesFullHeight` | `void EnsureSidesFullHeight(LayoutRoot root)` | Restructures `root` so left/right panes span full height. |

### `ToggleLayoutStrategy : ILayoutUpdateStrategy`

Default `ILayoutUpdateStrategy` installed by `ToggleDockingManager`:
- **`BeforeInsertAnchorable`:** If `anchorableToShow.Content is IToolbox toolbox`, copies `Title`, `Id` → `ContentId` ([KQ-08](known-engine-quirks.md#kq-08)), `Icon` → `ToggleDock.Icon` (when non-`null`), and `ToolTipText` → `ToggleDock.ToolTip` (when non-`null`), appends the anchorable to the first `LayoutAnchorGroup` (creating one if needed) on `LayoutRoot.LeftSide`, `RightSide`, or `BottomSide` matching `toolbox.Zone`, and returns `true`. If `Content` is not `IToolbox`, returns `false` so AvalonDox's default placement runs.
- **`BeforeInsertDocument` / `AfterInsert*`:** No-ops (`BeforeInsertDocument` returns `false`, so documents use default document-pane insertion and do **not** have `ContentId` set by this strategy).

---

## Supporting Controls (`AvalonDox.Controls`)

**Source:** `source/Components/AvalonDox/Controls/ToggleDock.cs`, `source/Components/AvalonDox/Controls/ToggleDockButtonBar.cs`, `source/Components/AvalonDox/Controls/ToggleAnchorablePaneTitle.cs`

### `ToggleDock` (Attached Properties)

Static helper class providing XAML attached properties for `LayoutAnchorable` elements:

| Attached Property | CLR Accessors | Type | Description |
|:------------------|:--------------|:-----|:------------|
| `ToggleDock.IconProperty` | `GetIcon` / `SetIcon` | `object` | Sidebar button icon content (`UIElement` directly, or `ImageSource` / custom object when paired with `ToggleDock.IconTemplate`). |
| `ToggleDock.ToolTipProperty` | `GetToolTip` / `SetToolTip` | `object` | Custom tooltip base text (shortcut from `IToolbox.Shortcut` is appended automatically). |
| `ToggleDock.IconTemplateProperty` | `GetIconTemplate` / `SetIconTemplate` | `DataTemplate` | Optional `DataTemplate` for rendering `IconContent`. |

### `ToggleDockButtonBar : ItemsControl` & `NullToFalseConverter`

Container hosting `ToggleDockButton` items for a single `DockZone` (assigned `AutomationProperties.AutomationId="ToggleDockBar_<Zone>"` and exposes a UI Automation peer on `.NET Framework 4.8`):

| Member | Type / Signature | Description |
|:-------|:-----------------|:------------|
| `Zone` | `DockZone` (DP) | Zone represented by this bar (default `DockZone.LeftTop`). |
| `Orientation` | `Orientation` (DP) | Registered (`Orientation.Vertical` default), but currently inert/unread—`ToggleDockButtonBar` uses `ItemsControl`'s default vertical `StackPanel`. |
| `SetAnchorables` | `void SetAnchorables(IEnumerable<LayoutAnchorable> anchorables, DockZone zone)` | Clears `Items` and populates a `ToggleDockButton` for each anchorable. |

`AvalonDox.Controls.NullToFalseConverter` (`IValueConverter`, singleton `NullToFalseConverter.Instance`) is defined alongside `ToggleDockButtonBar`: `Convert` returns `value != null` (note: a boxed `false` is non-`null` and returns `true`); `ConvertBack` throws `NotSupportedException`.

### `ToggleDockButton : ToggleButton`

Individual sidebar toggle button supporting click-to-toggle, right-click context menu, and drag-to-zone gestures:

| Member | Type | Description |
|:-------|:-----|:------------|
| `ForegroundBrushKey` *(static)* | `ComponentResourceKey` | Shared foreground brush key (`new ComponentResourceKey(typeof(ToggleDockButton), "ForegroundBrush")`). |
| `Anchorable` | `LayoutAnchorable` (DP) | Linked layout anchorable model. |
| `Zone` | `DockZone` (DP) | Current `DockZone` of the button. |
| `IconSource` | `ImageSource` (DP) | Bitmap/drawing image icon source. |
| `IconContent` | `object` (DP) | Arbitrary WPF icon content (`UIElement`, or custom data rendered with `IconTemplate`). |
| `IconTemplate` | `DataTemplate` (DP) | Template applied to `IconContent`. |
| `IsAnchorableFocused` | `bool` (DP) | `true` when `Anchorable` is docked and is the manager's `ActiveContent`. |

### `ToggleAnchorablePaneTitle : AnchorablePaneTitle`

Header control used on toggle-docked tool panes and standalone detached tool windows:

| Property | Type | Default | Description |
|:---------|:-----|:--------|:------------|
| `ShowMinimizeButton` | `bool` (DP) | `true` | **Currently inert ([KQ-07](known-engine-quirks.md#kq-07)).** Templates bind button visibility to ancestor `ToggleDockingManager.ShowHeaderMinimizeButton` (`FallbackValue=Visible`), so set `ShowHeaderMinimizeButton` on the manager instead (in standalone `DetachedAnchorableWindow`s there is no manager ancestor, so the button stays `Visible`). |
| `ShowOptionsButton` | `bool` (DP) | `true` | **Currently inert ([KQ-07](known-engine-quirks.md#kq-07)).** Templates bind button visibility to ancestor `ToggleDockingManager.ShowHeaderOptionsButton` (`FallbackValue=Visible`), so set `ShowHeaderOptionsButton` on the manager instead (stays `Visible` in standalone `DetachedAnchorableWindow`s). |
