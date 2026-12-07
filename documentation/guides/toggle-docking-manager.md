---
title: ToggleDockingManager
layout: default
parent: Guides
nav_order: 3
description: "Build VS Code and JetBrains Rider-style 6-zone sidebar toggle interfaces with ToggleDockingManager and Caliburn.Micro 6.0.15-beta+."
---

# ToggleDockingManager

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

`ToggleDockingManager` extends `DockingManager` with a modern **VS Code / JetBrains Rider-style** sidebar interface. Instead of classic slide-out auto-hide flyouts, tool windows collapse onto vertical **toggle button bars** along the left and right edges, complete with vector or `UIElement` icons, keyboard shortcuts, 6-zone drag-and-drop relocation, standalone window detachment, and Rider/VS Code layout restructuring modes.

![ToggleDockingManager with Toolbox Open](../images/AvalonDoxCodeApp_Dark_Toolbox.png)

{: .tip }
> Build a complete `ToggleDockingManager` + **Caliburn.Micro `6.0.15-beta`** IDE step by step in [Tutorial: Build an MVVM IDE Application](../tutorials/mvvm-ide.md), or consult the [ToggleDockingManager API Reference](../api-reference/toggle-docking-manager.md) for full class and member tables.

---

## Quick Start

### XAML

Declare `xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"` (referencing `AvalonDox` and `AvalonDox.Themes.Type3New` from `source/Components`), bind `DockLayout` to `IDockLayoutService.Layout` (`public IRootDock DockLayout => _layoutService.Layout;`), and map `Model.Id` → `ContentId` in `LayoutItemContainerStyle`:

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <Window.Resources>
        <Style x:Key="DockItemStyle" TargetType="{x:Type avalonDox:LayoutItem}">
            <Setter Property="Title" Value="{Binding Model.Title}" />
            <Setter Property="ContentId" Value="{Binding Model.Id}" />
        </Style>
    </Window.Resources>

    <avalonDox:ToggleDockingManager
        x:Name="dockManager"
        ButtonSize="28"
        DefaultDockWidth="280"
        DefaultDockHeight="220"
        LayoutPriority="BottomFullWidth"
        DockLayout="{Binding DockLayout}"
        LayoutItemContainerStyle="{StaticResource DockItemStyle}">

        <avalonDox:ToggleDockingManager.Theme>
            <avalonDox:VS2026DarkTheme />
        </avalonDox:ToggleDockingManager.Theme>

        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel Orientation="Horizontal">
                <avalonDox:LayoutDocumentPaneGroup>
                    <avalonDox:LayoutDocumentPane />
                </avalonDox:LayoutDocumentPaneGroup>
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:ToggleDockingManager>
</Window>
```

### Applying `ToggleDockOptions` in Code-Behind

When using the secondary `AvalonDox.DependencyInjection` package (`ConfigureToggleDock`), note that `AddDockLayoutService` automatically copies **only** `AllowFloatingWindows` and `AllowDetachedWindows` onto `IRootDock`. Visual `ToggleDockOptions` properties (`ButtonSize`, `DefaultDockWidth`, `DefaultDockHeight`, `ShowHeader*`, and `string LayoutPriority`) are registered as a singleton that your view must copy onto `ToggleDockingManager` manually:

```csharp
using System;
using AvalonDox;
using AvalonDox.DependencyInjection;

namespace MyToggleApp
{
    public static class ToggleOptionsApplier
    {
        public static void Apply(ToggleDockingManager dockManager, ToggleDockOptions options)
        {
            dockManager.ButtonSize = options.ButtonSize;
            dockManager.DefaultDockWidth = options.DefaultDockWidth;
            dockManager.DefaultDockHeight = options.DefaultDockHeight;
            dockManager.ShowHeaderMinimizeButton = options.ShowHeaderMinimizeButton;
            dockManager.ShowHeaderOptionsButton = options.ShowHeaderOptionsButton;

            if (Enum.TryParse<DockLayoutPriority>(options.LayoutPriority, out var priority))
            {
                dockManager.LayoutPriority = priority;
            }
        }
    }
}
```

### Theme Support

`ToggleDockingManager` works out of the box with **every** AvalonDox theme category package:
- `AvalonDox.Themes.Type3New` (`VS2015*`, `VS2022*`, `VS2026*`) and `AvalonDox.Themes.Type2Hybrid` (`Vs2013*`)
- `AvalonDox.Themes.Type1Legacy` (`VisualStudio2010-Blue`, `Expression*`, `Metro`, `Aero`) and built-in `GenericTheme`

| Dark Theme | Light Theme |
|:-----------|:------------|
| ![ToggleDockingManager Dark](../images/AvalonDoxCodeApp_Dark_Toolbox.png) | ![ToggleDockingManager Light](../images/AvalonDoxCodeApp_Light_Toolbox.png) |

---

## Six-Zone Layout & Sidebar Architecture

**Source:** `source/Components/AvalonDox/ToggleDockingManager.cs`, `source/Components/AvalonDox/Controls/ToggleDockButtonBar.cs`

`ToggleDockingManager` organizes tool windows into **six `DockZone` regions** (two per left, right, and bottom workspace edge). Following the JetBrains Rider convention, all six `ToggleDockButtonBar` strips live along the **left and right vertical sidebars**, keeping the bottom edge of your window clean when bottom tools are collapsed:

```text
┌──────────────┬───────────────────────────────────────┬──────────────┐
│ [LeftTop]    │                                       │ [RightTop]   │
│   buttons    │                                       │   buttons    │
│ ──────────── │             Left / Right              │ ──────────── │
│ [LeftBottom] │            & Document Area            │ [RightBottom]│
│   buttons    │                                       │   buttons    │
│   [ ⋯ ]      │                                       │              │
│              ├───────────────────┬───────────────────┤              │
│              │  BottomLeft pane  │ BottomRight pane  │              │
│ [BottomLeft] │   (when open)     │   (when open)     │ [BottomRight]│
│   buttons    │                   │                   │   buttons    │
└──────────────┴───────────────────┴───────────────────┴──────────────┘
```

| `DockZone` | Sidebar Button Bar Position | Docked Panel Placement | UI Automation ID |
|:-----------|:----------------------------|:-----------------------|:-----------------|
| `LeftTop` | Left sidebar, above separator | Left side, upper split | `ToggleDockBar_LeftTop` |
| `LeftBottom` | Left sidebar, below separator | Left side, lower split | `ToggleDockBar_LeftBottom` |
| `RightTop` | Right sidebar, above separator | Right side, upper split | `ToggleDockBar_RightTop` |
| `RightBottom` | Right sidebar, below separator | Right side, lower split | `ToggleDockBar_RightBottom` |
| `BottomLeft` | Left sidebar, bottom corner | Bottom area, left split | `ToggleDockBar_BottomLeft` |
| `BottomRight` | Right sidebar, bottom corner | Bottom area, right split | `ToggleDockBar_BottomRight` |

- **Exclusive per zone, simultaneous across zones:** Each zone shows at most **one** docked panel at a time (clicking another button in `LeftTop` swaps it in), while `LeftTop` and `LeftBottom` can both be open simultaneously in a vertical split—and `BottomLeft` + `BottomRight` can both be open side by side in a horizontal bottom split.
- **Hidden Panels (`⋯`) button:** Located below `LeftBottom` on the left sidebar; clicking it lists hidden anchorables in `Layout.Hidden` whose `Content != null` and restores the selected panel immediately open into its `IToolbox.Zone` (or `LeftTop` for non-`IToolbox` anchorables).

---

## Configuration Properties

**Source:** `source/Components/AvalonDox/ToggleDockingManager.cs`

| Property | Type | Default | Description |
|:---------|:-----|:--------|:------------|
| `LayoutPriority` | `DockLayoutPriority` | `BottomFullWidth` | Controls how side and bottom panels share corner space (applied inside `ToggleAnchorable` when a panel opens—set before load). |
| `ButtonSize` | `double` | `25.0` | Sidebar toggle button size in DIPs. |
| `DefaultDockWidth` | `double` | `250.0` | Initial width applied to newly opened left/right panes. |
| `DefaultDockHeight` | `double` | `200.0` | Initial height applied to newly opened bottom panes. |
| `ShowHeaderMinimizeButton` | `bool` | `true` | Shows the minimize (`—`) button on `ToggleDockingManager` *(note [KQ-07](../api-reference/known-engine-quirks.md#kq-07) regarding `ToggleAnchorablePaneTitle`'s own DPs)*. |
| `ShowHeaderOptionsButton` | `bool` | `true` | Shows the three-dot (`⋯`) options menu button on `ToggleDockingManager`. |

---

## Layout Priority Modes

**Source:** `source/Components/AvalonDox/ToggleLayoutEngine.cs`, `source/Components/AvalonDox/ToggleDockingManager.cs`

`LayoutPriority` controls how `ToggleLayoutEngine` restructures the panel tree when panels are toggled open (set `LayoutPriority` before load; changing it at runtime takes effect on the next panel open/toggle):

| Mode | IDE Style | Behavior |
|:-----|:----------|:---------|
| `DockLayoutPriority.BottomFullWidth` | JetBrains Rider | Bottom panels span the full width between the sidebars; left and right panels sit above them. |
| `DockLayoutPriority.SidesFullHeight` | VS Code | Left and right panels span the full height; bottom panels sit constrained between them. |
| `DockLayoutPriority.Default` | Classic | No automatic corner restructuring; panes stay where inserted. |

---

## MVVM Integration with `IToolbox` and Caliburn.Micro `6.0.15-beta`+

**Source:** `source/Components/AvalonDox.Core/Interfaces/IToolbox.cs`, `source/Components/AvalonDox/ToggleLayoutStrategy.cs`, `source/Components/AvalonDox/ToggleDockingManager.cs`

In a **Caliburn.Micro `6.0.15-beta`+** application, derive tool-window ViewModels from `ToolboxScreen` (`: Screen, IToolbox` with explicit `bool IDockable.IsActive` and shared `Title` ↔ `DisplayName`; see [Caliburn.Micro Integration, Section 4](caliburn-micro.md#4-seam-1-dockablescreen-documentscreen-and-toolboxscreen))—or from `ToolboxBase` (`AvalonDox.Mvvm`) in a UI-agnostic ViewModels assembly—and register them as singletons in `SimpleContainer`:

```csharp
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using AvalonDox.Core;
using AvalonDox.Mvvm;
using Caliburn.Micro;

namespace MyToggleApp
{
    public sealed class ExplorerToolbox : ToolboxBase
    {
        public ExplorerToolbox()
        {
            Id = "Explorer";
            Title = "Explorer";
            CanClose = false;
            Zone = DockZone.LeftTop;
            IsOpenByDefault = true;
            ToolTipText = "Solution Explorer";
            Shortcut = "Ctrl+Shift+E"; // Appends " (Ctrl+Shift+E)" to the tooltip automatically
            // Pass a UIElement (Path / Viewbox / Image) for Icon — see Icon Rendering note below:
            Icon = new Path
            {
                Data = Geometry.Parse("M2,2 L8,2 L10,4 L14,4 L14,13 L2,13 Z"),
                Fill = Brushes.LightGray,
                Stretch = Stretch.Uniform,
                Width = 14,
                Height = 14
            };
        }
    }

    public static class SimpleContainerToggleSetup
    {
        public static void Register(SimpleContainer container)
        {
            container.Singleton<ExplorerToolbox>();
            container.RegisterHandler(typeof(IToolbox), null, c => c.GetInstance(typeof(ExplorerToolbox), null));

            IEnumerable<IToolbox> toolboxes = container.GetAllInstances(typeof(IToolbox)).Cast<IToolbox>().ToList();
            var layoutService = new DockLayoutService(toolboxes);
            container.Instance<IDockLayoutService>(layoutService);
            container.Instance(new SideToggleManager(layoutService));
        }
    }
}
```

*(For secondary `IServiceCollection` registration via `services.AddDockLayoutService(dock => { dock.ConfigureToggleDock(...); dock.AddToolbox<ExplorerToolbox>(); })`, see [Dependency Injection](dependency-injection.md).)*

### Startup, Saved Layouts & Runtime Visibility (`IsOpenByDefault` vs. `IsOpen`)

- `IsOpenByDefault` seeds startup visibility for a **fresh** layout. When a saved layout is deserialized (`OnLayoutChanged`), `ToggleDockingManager` deliberately ignores `IsOpenByDefault` so the user's saved open/collapsed state wins.
- `IsOpen` is the live two-way property reflecting whether the toolbox is currently showing. Because `ToggleDockingManager` checks `toolbox.IsOpen || toolbox.IsOpenByDefault` on initial load, setting `IsOpen = true` before the window loads opens the panel on startup.
- Because each zone shows one panel at a time, setting `IsOpenByDefault = true` on two toolboxes in the same zone leaves the last one open and updates the earlier sibling to `IsOpen == false`.
- A toolbox detached into a standalone top-level window (via the **Window** option in the header menu) counts as open (`IsOpen == true`); toggling it while detached brings that standalone window to the foreground. Calling `ReattachAnchorable(anchorable)` re-docks the panel **open** in its zone; set `toolbox.IsOpen = false` afterwards if you also want to collapse it onto the sidebar.

### Keyboard Shortcuts (`IToolbox.Shortcut`)

Setting `IToolbox.Shortcut` (before the host `Window` loads or before the toolbox is registered; runtime `Shortcut` changes are not observed automatically) to any valid WPF `KeyGesture` string (`"Ctrl+Shift+E"`, `"Ctrl+Shift+F"`, `"Ctrl+OemTilde"`) attaches a `KeyBinding` to `Window.InputBindings`.

`ToggleDockButton` appends `" (<Shortcut>)"` to the base tooltip (`ToggleDock.GetToolTip(anchorable) ?? anchorable.Title`). Note that `IToolbox.ToolTipText` is copied into `ToggleDock.ToolTip` by `ToggleLayoutStrategy.BeforeInsertAnchorable` during initial insertion, and `ToggleDockButton` does not read `LayoutContent.ToolTip` (`LayoutItemContainerStyle`); when `ToolTipText` differs from `Title`, restore it across XML deserialization by calling `ToggleDock.SetToolTip((DependencyObject)args.Model, toolbox.ToolTipText)` inside `LayoutSerializationCallback` before `Manager.Layout` is assigned. Unparsable gesture strings are ignored safely without throwing.

---

## Customizing Sidebar Buttons in Pure XAML

**Source:** `source/Components/AvalonDox/Controls/ToggleDock.cs`

When defining `LayoutAnchorable` elements directly in XAML without `IToolbox`, use the `ToggleDock` attached properties mapped directly onto `xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"`:

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <Window.Resources>
        <PathGeometry x:Key="ExplorerGeometry" Figures="M2,2 L8,2 L10,4 L14,4 L14,13 L2,13 Z" />
    </Window.Resources>

    <avalonDox:ToggleDockingManager>
        <avalonDox:LayoutRoot>
            <avalonDox:LayoutRoot.LeftSide>
                <avalonDox:LayoutAnchorSide>
                    <avalonDox:LayoutAnchorGroup>
                        <avalonDox:LayoutAnchorable
                            Title="Explorer"
                            ContentId="explorer"
                            avalonDox:ToggleDock.ToolTip="File Explorer">
                            <avalonDox:ToggleDock.Icon>
                                <Path Data="{StaticResource ExplorerGeometry}"
                                      Fill="LightGray" Stretch="Uniform" Width="14" Height="14" />
                            </avalonDox:ToggleDock.Icon>
                            <TextBlock Text="Explorer Content" Margin="8" />
                        </avalonDox:LayoutAnchorable>
                    </avalonDox:LayoutAnchorGroup>
                </avalonDox:LayoutAnchorSide>
            </avalonDox:LayoutRoot.LeftSide>
            <avalonDox:LayoutPanel>
                <avalonDox:LayoutDocumentPane />
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:ToggleDockingManager>
</Window>
```

*(Note: there is no attached `DockZone` XAML property—pure-XAML anchorables auto-hidden onto `LeftSide`, `RightSide`, and `BottomSide` map to `LeftTop`, `RightTop`, and `BottomLeft` respectively. Assigning `LeftBottom`, `RightBottom`, or `BottomRight` requires an `IToolbox` ViewModel or calling `MoveAnchorableToZone` in code.)*

| Attached Property | Type | Description |
|:------------------|:-----|:------------|
| `ToggleDock.Icon` | `object` | Button icon (`UIElement` such as `Path` / `Viewbox` / `Image`, or arbitrary model paired with `ToggleDock.IconTemplate`—see below). Overrides `IToolbox.Icon` and `LayoutAnchorable.IconSource`. |
| `ToggleDock.ToolTip` | `object` | Custom tooltip base text (overrides `LayoutAnchorable.Title`). |
| `ToggleDock.IconTemplate` | `DataTemplate` | `DataTemplate` applied when `ToggleDock.Icon` or `IToolbox.Icon` holds non-`UIElement` data (such as an `ImageSource` / `DrawingImage`). |

### Icon vs. Vertical Title Rendering

Each `ToggleDockButton` displays **either** an icon **or** its rotated title—never both:
- **With an icon** (`ToggleDock.Icon`, `IToolbox.Icon`, or `LayoutAnchorable.IconSource`): renders as a `ButtonSize × ButtonSize` square displaying the icon upright. Because `ToggleDock.Icon` and `IToolbox.Icon` bind to `ToggleDockButton.IconContent` (`ContentPresenter`), pass a `UIElement` (`Path`, `Viewbox`, `Image`, with `x:Shared="False"` if defined as a shared resource)—or supply `ToggleDock.IconTemplate` if you pass an `ImageSource` / `DrawingImage` (passing a raw `ImageSource` without `IconTemplate` renders its `.ToString()` text; `LayoutAnchorable.IconSource` binds directly to an `<Image>` part).
- **Without an icon:** renders the title rotated 90° vertically through `DockingManager.AnchorableHeaderTemplate`, growing along the bar axis so longer titles are never clipped.

To recolor the sidebar button text in `GenericTheme`, `Type2Hybrid` (`VS2013`), and `Type3New` (`VS2015`/`VS2022`/`VS2026`)—and the `Hidden Panels` (`⋯`) glyph across all themes—place a brush keyed by `ToggleDockButton.ForegroundBrushKey` (`AvalonDox.Controls.ToggleDockButton.ForegroundBrushKey`) in `ToggleDockingManager.Resources` when `Theme` is set *(the 5 `Type1Legacy` themes bind `ToggleDockButton.Foreground` to their own theme/system text keys such as `BaseColor2` or `ControlTextBrushKey`)*.

---

## Context Menus & View Modes

**Source:** `source/Components/AvalonDox/ToggleDockingManager.cs`, `source/Components/AvalonDox/Controls/DetachedAnchorableWindow.cs`

Right-clicking a sidebar `ToggleDockButton` (or clicking the `⋯` options button in a tool pane header) opens a built-in menu:

- **Hide** *(on sidebar button right-click; see [KQ-13](../api-reference/known-engine-quirks.md#kq-13))* — Hides the anchorable into `Layout.Hidden` and removes its sidebar button until restored from the **Hidden Panels (`⋯`)** button (calling `LayoutAnchorable.Show()` alone does not recreate the button; for programmatic show/collapse without removing the button, toggle `IToolbox.IsOpen` instead).
- **Move To** — Moves the panel to any of the six zones (`Left Top`, `Left Bottom`, `Right Top`, `Right Bottom`, `Bottom Left`, `Bottom Right`). *(Note [KQ-12](../api-reference/known-engine-quirks.md#kq-12): `MoveAnchorableToZone` does not write the new zone back to `IToolbox.Zone`, so update `IToolbox.Zone` in your ViewModel if you need sub-zone moves within the same side to survive bar rebuilds or layout reloads.)*
- **View Mode:**
  - **Float** — Tears the panel into an owned floating window (disabled when `AllowFloatingWindows == false`).
  - **Window** — Detaches the panel into an independent top-level OS window with its own taskbar entry, while keeping its sidebar toggle button active to bring the window forward (disabled when `AllowDetachedWindows == false`).
  - **Docked** — Docks (or reattaches) the panel into its assigned zone.
  - **Hidden** — Hides the panel into `Layout.Hidden`.

---

## Drag-and-Drop Zone Overlay

**Source:** `source/Components/AvalonDox/Controls/ToggleDockButtonBar.cs`

Dragging either a sidebar `ToggleDockButton` or a docked tool pane header intercepts tear-off floating and displays a semi-transparent **6-zone drop overlay** (`Left Top`, `Left Bottom`, `Right Top`, `Right Bottom`, `Bottom Left`, `Bottom Right`) plus sidebar insertion indicators (to float or detach a tool window in `ToggleDockingManager`, use **View Mode → Float** or **View Mode → Window**). Document tab drags continue to use the standard 5-arrow `OverlayWindow`. Press `Esc` while dragging to cancel.

| Dragging a Tool Window | Dragging a Document Tab |
|:-----------------------|:------------------------|
| ![6-Zone Tool Drag Overlay](../images/AvalonDoxCodeApp_Dark_Drag.png) | ![Document Tab Drag Overlay](../images/AvalonDoxCodeApp_Dark_Drag_Document.png) |

---

## Programmatic API

**Source:** `source/Components/AvalonDox/ToggleDockingManager.cs`

```csharp
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.Layout;
using AvalonDox.Mvvm;

namespace MyToggleApp
{
    public static class ProgrammaticToggleSamples
    {
        public static void FromViewModel(
            IToolbox explorerToolbox,
            IDockLayoutService dockLayoutService,
            SideToggleManager sideToggleManager)
        {
            // Show or collapse a single toolbox via IToolbox.IsOpen or IDockLayoutService extensions:
            explorerToolbox.IsOpen = true;
            dockLayoutService.ShowAnchorable(explorerToolbox);
            dockLayoutService.HideAnchorable(explorerToolbox);

            // Toggle an entire workspace edge (remembers which panels on that side were open):
            sideToggleManager.Toggle(ToolboxSide.Left);
            sideToggleManager.Toggle(ToolboxSide.Bottom);
            sideToggleManager.Toggle(ToolboxSide.Right);
        }

        public static void FromCodeBehind(ToggleDockingManager dockManager, LayoutAnchorable anchorable)
        {
            // Toggle an anchorable open/collapsed in a zone:
            dockManager.ToggleAnchorable(anchorable, DockZone.LeftTop);

            // Relocate an anchorable to another zone and open it:
            dockManager.MoveAnchorableToZone(anchorable, DockZone.RightBottom);

            // Detach to / reattach from a standalone top-level OS window (inherited from DockingManager):
            dockManager.DetachAnchorableToWindow(anchorable);
            dockManager.ReattachAnchorable(anchorable);
        }
    }
}
```

---

## Comparison: `DockingManager` vs. `ToggleDockingManager`

| Aspect | `DockingManager` | `ToggleDockingManager` |
|:-------|:-----------------|:-----------------------|
| Collapsed tool UI | Classic auto-hide tabs with slide-out flyout (`SupportsAutoHideFlyout == true`) | Vertical icon/title toggle bars (`SupportsAutoHideFlyout == false`) |
| Placement granularity | 4 sides (`Left`, `Right`, `Top`, `Bottom`) | 6 zones (`LeftTop`/`Bottom`, `RightTop`/`Bottom`, `BottomLeft`/`Right`) |
| Layout engine | `DefaultLayoutEngine` | `ToggleLayoutEngine` (with `DockLayoutPriority`) |
| Default update strategy | `DockAlignmentStrategy` (when `DockLayout` bound and `LayoutUpdateStrategy == null`) | `ToggleLayoutStrategy` |
| Tool drag behavior | Tears off into floating window / 5-arrow `OverlayWindow` | 6-zone relocation overlay (float via **View Mode → Float**) |

---

## See Also

- [Tutorial: Build an MVVM IDE Application](../tutorials/mvvm-ide.md) — Step-by-step `ToggleDockingManager` + Caliburn.Micro `6.0.15-beta` IDE walkthrough.
- [Caliburn.Micro Integration](caliburn-micro.md) — Async screen lifecycles, `DockLayoutConductor<T>`, and `CanCloseAsync`.
- [ToggleDockingManager API Reference](../api-reference/toggle-docking-manager.md).
- Companion repository sample *(optional)*: `source/AvalonDoxCodeApp`.
