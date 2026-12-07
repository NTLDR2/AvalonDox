---
title: Floating Windows
layout: default
parent: Concepts
nav_order: 4
description: "How tear-off floating windows, standalone detached OS windows, overlay drop targets, and multi-monitor persistence work in AvalonDox v5."
---

# Floating & Detached Windows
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

AvalonDox v5 offers two distinct multi-window modes: **Tear-Off Floating Windows** (`LayoutFloatingWindowControl`) that participate in interactive drag-and-drop docking, and **Standalone Detached Windows** (`DetachedAnchorableWindow`, the IDE **"Window"** view mode) that behave as independent operating-system windows with their own taskbar entry and z-order.
{: .fs-6 .fw-300 }

## Table of Contents
{: .no_toc .text-delta }

1. TOC
{:toc}

---

## Floating Windows vs Standalone Detached Windows

**Source:** `source/Components/AvalonDox/Controls/LayoutFloatingWindowControl.cs`, `source/Components/AvalonDox/Controls/DetachedAnchorableWindow.cs`

| Characteristic | Tear-Off Floating Window (`LayoutFloatingWindowControl`) | Standalone Window (`DetachedAnchorableWindow`) |
|:---------------|:---------------------------------------------------------|:-----------------------------------------------|
| **Supported content** | Both `LayoutDocument` and `LayoutAnchorable` | `LayoutAnchorable` tool windows |
| **Window chrome** | Custom themed borderless chrome (`WindowChrome`) | Standard OS window chrome (`SingleBorderWindow`) |
| **Owner & z-order** | Owned by main window by default (`OwnedByDockingManagerWindow = true`); stays above main window | Unowned (`Owner = null`); can move behind the main window freely |
| **Taskbar & minimize** | `ShowInTaskbar = false`; minimizes with owner by default | `ShowInTaskbar = true`; minimizes and restores independently |
| **Multi-tab & splits** | Hosts full `LayoutDocumentPaneGroup` or `LayoutAnchorablePaneGroup` trees | Hosts a single `LayoutAnchorable`'s content presenter |
| **Drag-docking overlays** | Participates in drag-and-drop docking as both drag source and drop host | Moved by the OS window manager; closing returns the panel to the layout |
| **Global switch** | `DockingManager.AllowFloatingWindows` (default `true`) | `DockingManager.AllowDetachedWindows` (default `true`) |

---

## Tear-Off Floating Windows

**Source:** `source/Components/AvalonDox/Layout/LayoutFloatingWindow.cs`, `source/Components/AvalonDox/Controls/LayoutDocumentFloatingWindowControl.cs`, `source/Components/AvalonDox/Controls/LayoutAnchorableFloatingWindowControl.cs`

Users can float any `LayoutDocument` or `LayoutAnchorable` (when `AllowFloatingWindows` and `CanFloat` are `true`) by:
1. **Dragging** a tab (`LayoutDocumentTabItem` / `LayoutAnchorableTabItem`) or pane header (`AnchorablePaneTitle`) out of its pane.
2. Selecting **Float** from the tab/header context menu (`LayoutItem.FloatCommand`).
3. Calling `content.Float()` in C#.

{: .note }
Prefer `content.Float()` for programmatic floating. `dockManager.CreateFloatingWindow(contentModel, isContentImmutable)` is a low-level factory: it builds the `LayoutFloatingWindow` model and returns the `LayoutFloatingWindowControl` (or `null` if `!CanFloat` or floating is disabled), **without** calling `Show()` and **without** raising `ContentFloating`, `ContentFloated`, or `LayoutFloatingWindowControlCreated` ([KQ-05](../api-reference/known-engine-quirks.md#kq-05)).

```csharp
using System.Linq;
using AvalonDox;
using AvalonDox.Layout;

namespace MyApp;

public static class FloatingExamples
{
    public static void FloatPropertiesPanel(DockingManager dockManager)
    {
        var properties = dockManager.Layout.Descendents()
            .OfType<LayoutAnchorable>()
            .First(a => a.ContentId == "properties");

        properties.FloatingWidth = 360;
        properties.FloatingHeight = 480;
        properties.Float();
    }
}
```

AvalonDox creates one of two concrete window controls paired with its layout model:

| Layout Model (`AvalonDox.Layout`) | WPF Window Control (`AvalonDox.Controls`) | Hosts |
|:-----------------------------------|:-------------------------------------------|:------|
| `LayoutAnchorableFloatingWindow` | `LayoutAnchorableFloatingWindowControl` | `LayoutAnchorablePaneGroup` (one or more split tool panes) |
| `LayoutDocumentFloatingWindow` | `LayoutDocumentFloatingWindowControl` | `LayoutDocumentPaneGroup` (one or more split document wells) |

---

## Controlling Floating & Detached Policies

**Source:** `source/Components/AvalonDox/DockingManager.cs`, `source/Components/AvalonDox/LayoutSyncBridge.cs`

### Disable Floating Per Item (`CanFloat`)

In XAML layouts, set `CanFloat="False"` directly on the `LayoutDocument` or `LayoutAnchorable`. In MVVM (`DockLayout` or `DocumentsSource` / `AnchorablesSource`), `IDockable.CanFloat` is **not** mapped automatically onto `LayoutContent.CanFloat` ([KQ-09](../api-reference/known-engine-quirks.md#kq-09))—bind `LayoutItem.CanFloat` to `Model.CanFloat` in `LayoutItemContainerStyle`:

```xml
<UserControl x:Class="MyApp.Views.PinnedExplorerSampleView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager>
        <!-- MVVM: forward IDockable.CanFloat onto LayoutItem.CanFloat -->
        <avalonDox:DockingManager.LayoutItemContainerStyle>
            <Style TargetType="{x:Type avalonDox:LayoutItem}">
                <Setter Property="CanFloat" Value="{Binding Model.CanFloat}" />
            </Style>
        </avalonDox:DockingManager.LayoutItemContainerStyle>

        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel>
                <avalonDox:LayoutAnchorablePane>
                    <!-- XAML layout: set CanFloat directly on the model -->
                    <avalonDox:LayoutAnchorable Title="Pinned Explorer"
                                                  ContentId="explorer"
                                                  CanFloat="False" />
                </avalonDox:LayoutAnchorablePane>
                <avalonDox:LayoutDocumentPane />
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</UserControl>
```

{: .note }
`LayoutAnchorableItem.DetachToWindowCommand` (used by the classic `DockingManager` **Window** context-menu item) checks both `DockingManager.AllowDetachedWindows` and `LayoutAnchorable.CanFloat`, so `CanFloat="False"` disables that command as well. Note that calling `DockingManager.DetachAnchorableToWindow(anchorable)` directly or using `ToggleDockingManager`'s **View Mode → Window** menu item checks only `AllowDetachedWindows`.

### Turn Tear-Off Floating Off Globally (`AllowFloatingWindows`)

{: .new }
New in AvalonDox v5: `DockingManager.AllowFloatingWindows` disables tear-off floating across the entire workspace with a single property.

```xml
<UserControl x:Class="MyApp.Views.NoFloatingSampleView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager AllowFloatingWindows="False" />
</UserControl>
```

While `AllowFloatingWindows` is `false`:
- Dragging tabs or tool window headers outside their pane does not tear them off.
- `LayoutItem.FloatCommand` reports `CanExecute == false`, disabling **Float** menu items automatically.
- `LayoutContent.Float()` does nothing unless `PreviousContainer` is already in an open floating window, and `DockingManager.CreateFloatingWindow(...)` returns `null`.
- Setting `AllowFloatingWindows = false` at runtime immediately docks all open floating windows back into the main layout via `DockAllFloatingWindows()`.
- Loading a saved XML layout that contains floating windows automatically docks their content into the main window before creating visuals.

You can also call `dockManager.DockAllFloatingWindows()` directly (for example, from a **Window → Dock All Floating Windows** menu command) while keeping `AllowFloatingWindows = true`.

### Turn Standalone Windows Off Globally (`AllowDetachedWindows`)

{: .new }
New in AvalonDox v5: `DockingManager.AllowDetachedWindows` controls standalone OS tool windows independently of `AllowFloatingWindows`.

```xml
<UserControl x:Class="MyApp.Views.NoDetachedSampleView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager AllowDetachedWindows="False" />
</UserControl>
```

While `AllowDetachedWindows` is `false`:
- `DockingManager.DetachAnchorableToWindow(anchorable)` is a no-op and `LayoutAnchorableItem.DetachToWindowCommand` is disabled.
- Setting `AllowDetachedWindows = false` at runtime calls `ReattachAllDetachedAnchorables()`, closing any open standalone windows and returning their content to the layout.
- Saved layouts with `IsDetached="true"` clear `IsDetached` instead of opening standalone windows (on `ToggleDockingManager`, those tools remain collapsed on their sidebar stripe in the main window; on classic `DockingManager`, detached tools saved under `<Hidden>` remain in `LayoutRoot.Hidden` until `Show()` is called).

### MVVM (`IRootDock`) and Dependency Injection Configuration

In Caliburn.Micro `6.0.15-beta`+ (`SimpleContainer`) or `AvalonDox.Mvvm` applications binding `DockLayout`, configure both switches directly on `IDockLayoutService.Layout` (`IRootDock`). In secondary `Microsoft.Extensions.DependencyInjection` hosts, you can also configure them via `ConfigureDocking`:

```csharp
using AvalonDox.Core;
using AvalonDox.DependencyInjection;
using AvalonDox.Mvvm;
using Caliburn.Micro;
using Microsoft.Extensions.DependencyInjection;

namespace MyApp;

// app-defined toolbox
public sealed class ExplorerViewModel : ToolboxBase { }

// Primary path: Caliburn.Micro Screen shell with IDockLayoutService
public sealed class ShellViewModel : Screen
{
    public IDockLayoutService LayoutService { get; }

    public ShellViewModel(IDockLayoutService layoutService)
    {
        LayoutService = layoutService;
        LayoutService.Layout.AllowFloatingWindows = false;
        LayoutService.Layout.AllowDetachedWindows = true;
    }

    // Secondary path: Microsoft.Extensions.DependencyInjection ([2.1.1])
    public static void RegisterWithServiceCollection(IServiceCollection services)
    {
        services.AddDockLayoutService(dock =>
        {
            dock.AddToolbox<ExplorerViewModel>();
            dock.ConfigureDocking(options =>
            {
                options.AllowFloatingWindows = false;
                options.AllowDetachedWindows = true;
            });
        });
    }
}
```

{: .warning }
**`DockLayout` Precedence:** Binding `DockingManager.DockLayout` synchronizes `IRootDock.AllowFloatingWindows` and `IRootDock.AllowDetachedWindows` onto the `DockingManager`. If you set `AllowFloatingWindows="False"` in XAML *and* bind a `DockLayout` whose `IRootDock` leaves `AllowFloatingWindows` at its `true` default, the `DockLayout` value wins and re-enables floating. Configure the switches in one place—either on `IRootDock` / DI options when using `DockLayout`, or on `DockingManager` in XAML/code-behind mode.

---

## Customizing Floating Window Chrome, Ownership & Behavior

**Source:** `source/Components/AvalonDox/Controls/LayoutFloatingWindowControl.cs`, `source/Components/AvalonDox/Controls/Shell/WindowChrome.cs`

### Configurable & State Properties on `LayoutFloatingWindowControl`

`LayoutFloatingWindowControl` (`abstract : Window`) exposes three writable DependencyProperties for chrome/ownership policy alongside three read-only state DependencyProperties:

| Property | Type | Access / Default | Description |
|:---------|:-----|:-----------------|:------------|
| `ResizeBorderThickness` | `Thickness` | `get; set` (`default`, theme `WindowChrome`) | Overrides the interactive resize grip thickness on the floating window's `WindowChrome` (requires cloning the frozen theme `WindowChrome` after `Loaded`; see [KQ-17](../api-reference/known-engine-quirks.md#kq-17)). |
| `AllowMinimize` | `bool` | `get; set` (`false`) | Allows minimizing floating windows instead of forcing non-maximized windows back to `WindowState.Normal`. |
| `OwnedByDockingManagerWindow` | `bool` | `get; set` (`true`) | Controls whether the main window owns the floating window. Set to `false` to allow minimizing the main window while keeping floating windows visible on other monitors. |
| `IsMaximized` | `bool` | `get` / `private set` (`false`) | Read-only state tracking and persisting maximized state across owner minimize/restore cycles and layout serialization. |
| `IsContentImmutable` | `bool` | `get` / `private set` (`false`) | Read-only flag set from `CreateFloatingWindow(..., isContentImmutable)`. |
| `IsDragging` | `bool` | `get` (`false`, read-only DP) | `true` while an interactive window drag operation is in progress. |

{: .warning }
> - `LayoutFloatingWindowControl` is `abstract`, so an implicit `<Style TargetType="{x:Type avalonDox:LayoutFloatingWindowControl}">` never applies to concrete instances.
> - Floating windows are separate visual roots (`Window`), and when `DockingManager.Theme` is set, each floating window merges the active theme's dictionary—including its implicit `LayoutAnchorableFloatingWindowControl` and `LayoutDocumentFloatingWindowControl` styles—directly into its own `Window.Resources`, which shadows `Application.Resources`.
> - To apply `AllowMinimize`, `OwnedByDockingManagerWindow`, or `ResizeBorderThickness` reliably across **both** newly torn-off and restored floating windows when using a theme, configure them in `LayoutFloatingWindowControlCreated` **and** enumerate `dockManager.FloatingWindows` in `Loaded` and `LayoutChanged` ([KQ-05](../api-reference/known-engine-quirks.md#kq-05)). Because built-in theme styles freeze their `WindowChrome` instance, clone `WindowChrome` after `window.Loaded` before setting `ResizeBorderThickness` ([KQ-17](../api-reference/known-engine-quirks.md#kq-17)):

```csharp
using System.Windows;
using AvalonDox;
using AvalonDox.Controls;
using Microsoft.Windows.Shell;

namespace MyApp;

public static class FloatingWindowConfigurator
{
    public static void Attach(DockingManager dockManager)
    {
        static void Configure(LayoutFloatingWindowControl window)
        {
            window.AllowMinimize = true;
            window.OwnedByDockingManagerWindow = false;

            // Built-in theme styles freeze WindowChrome; clone it after Loaded before setting ResizeBorderThickness (KQ-17).
            static void ApplyResizeGrip(LayoutFloatingWindowControl w)
            {
                if (WindowChrome.GetWindowChrome(w) is { IsFrozen: true } chrome)
                {
                    WindowChrome.SetWindowChrome(w, (WindowChrome)chrome.Clone());
                }

                w.ResizeBorderThickness = new Thickness(8);
            }

            if (window.IsLoaded)
            {
                ApplyResizeGrip(window);
            }
            else
            {
                window.Loaded += (_, _) => ApplyResizeGrip(window);
            }
        }

        // Newly torn-off windows (drag or Float command)
        dockManager.LayoutFloatingWindowControlCreated += (_, e) =>
            Configure(e.LayoutFloatingWindowControl);

        // Floating windows created on initial load or layout deserialization (KQ-05)
        void ConfigureExisting()
        {
            foreach (var window in dockManager.FloatingWindows)
            {
                Configure(window);
            }
        }

        dockManager.Loaded += (_, _) => ConfigureExisting();
        dockManager.LayoutChanged += (_, _) => ConfigureExisting();
    }
}
```

When `DockingManager.Theme` is left `null` (`GenericTheme`), you can also style both concrete types in `App.xaml` with `BasedOn`:

```xml
<Application x:Class="MyApp.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">
    <Application.Resources>
        <Style TargetType="{x:Type avalonDox:LayoutAnchorableFloatingWindowControl}"
               BasedOn="{StaticResource {x:Type avalonDox:LayoutAnchorableFloatingWindowControl}}">
            <Setter Property="AllowMinimize" Value="True" />
            <Setter Property="OwnedByDockingManagerWindow" Value="False" />
        </Style>
        <Style TargetType="{x:Type avalonDox:LayoutDocumentFloatingWindowControl}"
               BasedOn="{StaticResource {x:Type avalonDox:LayoutDocumentFloatingWindowControl}}">
            <Setter Property="AllowMinimize" Value="True" />
            <Setter Property="OwnedByDockingManagerWindow" Value="False" />
        </Style>
    </Application.Resources>
</Application>
```

### Additional `DockingManager` Floating Options

- **`AutoWindowSizeWhenOpened`** (`bool`, default `false`) — Automatically sizes newly floated windows from the hosted content's `MinWidth` / `MinHeight` plus window chrome margins (`TotalMargin`).
- **`AllowMovingFloatingWindowWithKeyboard`** (`bool`, default `false`) — Allows moving a focused floating window in `10px` increments with the `Left`, `Right`, `Up`, and `Down` arrow keys.
- **`ShowSystemMenu`** (`bool`, default `true`) — Displays the standard Windows system menu when right-clicking a floating window title bar if no custom `DocumentContextMenu` / `AnchorableContextMenu` handles the click.

### Engine & Lifecycle Guarantees in v5

- **Deferred Owner & Show Before Host Window Handle Creation:** Calling `Float()` or assigning a layout before the host `Window` has created its Win32 `HWND` defers ownership attachment to `Window.SourceInitialized` and postpones `Show()` until `DockingManager.Loaded`, preventing `InvalidOperationException` and orphaned windows.
- **Inheritable Property Mirroring:** Because a WPF `Window` is the root of its own tree and cannot inherit properties through the logical tree, `DockingManager` explicitly mirrors inheritable DependencyProperties (`FontFamily`, `FontSize`, `FlowDirection`, `TextOptions.TextFormattingMode`, `TextOptions.TextRenderingMode`, etc.) onto open floating windows without overriding local or style-set values on the floating window itself.
- **Consistent System Close (`Alt+F4` / System Menu) Routing:** Closing a `LayoutAnchorableFloatingWindowControl` via `Alt+F4` or `WM_CLOSE` executes `HideWindowCommand` (or `CloseWindowCommand` when `CanHide` is `false` and `CanClose` is `true`), matching the title-bar button behavior rather than bypassing `AnchorableHiding`. Closing a `LayoutDocumentFloatingWindowControl` routes through `CloseWindowCommand` so `DocumentClosing` handlers can cancel unsaved closes.

---

## Docking Targets & `OverlayWindow` Reuse

**Source:** `source/Components/AvalonDox/Controls/DragService.cs`, `source/Components/AvalonDox/Controls/OverlayWindow.cs`

Dragging a floating window over `DockingManager` or another floating window displays vector XAML drop indicators crisp at any DPI (100%–400%):
- **Outer Manager Targets (4):** Dock to the outer Top, Bottom, Left, or Right edge of `DockingManager`.
- **Pane Targets (5):** Split Left, Top, Right, or Bottom, or drop **Into** the pane as a tab (dropping directly onto an existing tab header inserts at that tab index).
- **Document Pane Full Targets (9):** When dragging a floating `LayoutAnchorable` with `CanDockAsTabbedDocument = true` over a main-window `LayoutDocumentPane`, four inner split buttons (`Left`, `Top`, `Right`, `Bottom`) plus one inner **Into** (tab) button target the document well (`5`), while four outer `*AsAnchorablePane` buttons dock an anchorable pane adjacent to the document well (`4`, totaling `9`).

### Single `OverlayWindow` Per Host

Each drop host (`DockingManager` and each open `LayoutFloatingWindowControl`) allocates **at most one `OverlayWindow`** and hides/reuses it across drags instead of creating and closing a new window per drag. If Windows terminates a modal drag loop without a final message (for example, across monitors with different DPI scaling), every drag start and drag end clears all hosts' overlay windows—ensuring transparent overlay windows never accumulate over long sessions and are closed only when their owning host closes.

---

## Floating & Docking Events

**Source:** `source/Components/AvalonDox/DockingManager.cs`, `source/Components/AvalonDox/ContentFloatingEventArgs.cs`, `source/Components/AvalonDox/ContentDockedEventArgs.cs`

`DockingManager` exposes pre-operation cancellable events and post-operation notifications for the complete float/dock lifecycle:

| Event | EventArgs | Cancellable | When It Fires |
|:------|:----------|:------------|:--------------|
| `ContentFloating` | `ContentFloatingEventArgs` | Yes (`Cancel = true`) | Before docked content (or an anchorable pane drag) is torn off into a new floating window. On the **Float** command (`FloatCommand`), both `ContentFloating` and `ContentFloated` fire **twice** ([KQ-04](../api-reference/known-engine-quirks.md#kq-04)). |
| `ContentFloated` | `ContentFloatedEventArgs` | No | After tear-off completes (note: on `FloatCommand` it fires twice, and when `Show()` is deferred via `Dispatcher.BeginInvoke` the window may not yet be visible—keep handlers idempotent; [KQ-04](../api-reference/known-engine-quirks.md#kq-04)). |
| `ContentDocking` | `ContentDockingEventArgs` | Yes (`Cancel = true`) | Before floating content is docked via **interactive drag-and-drop** onto an `OverlayWindow` target or via the **Dock** / **Dock as Tabbed Document** UI commands. **Not** raised for direct `content.Dock()`, `content.DockAsDocument()`, or `dockManager.DockAllFloatingWindows()` calls in code ([KQ-03](../api-reference/known-engine-quirks.md#kq-03)). |
| `ContentDocked` | `ContentDockedEventArgs` | No | After floating content settles into its docked pane (via drag-and-drop, UI commands, `Dock()`, `DockAsDocument()`, or `DockAllFloatingWindows()`). |
| `LayoutFloatingWindowControlCreated` | `LayoutFloatingWindowControlCreatedEventArgs` | No | Raised **only** on interactive drag tear-offs and `Float()` / `FloatCommand` when a new `LayoutFloatingWindowControl` is created ([KQ-05](../api-reference/known-engine-quirks.md#kq-05)). Not raised for windows created on layout load / `Loaded` or via `CreateFloatingWindow(...)`. |
| `LayoutFloatingWindowControlClosed` | `LayoutFloatingWindowControlClosedEventArgs` | No | When a `LayoutFloatingWindowControl` closes and leaves `DockingManager.FloatingWindows`. |

```csharp
using AvalonDox;

namespace MyApp;

public static class FloatingEventSubscriptions
{
    public static void Subscribe(DockingManager dockManager)
    {
        dockManager.ContentFloating += (_, args) =>
        {
            if (args.Content.ContentId == "lockedEditor")
            {
                args.Cancel = true; // Prevent tearing off this item
            }
        };

        dockManager.ContentDocking += (_, args) =>
        {
            if (args.Content.ContentId == "externalScopeMonitor")
            {
                args.Cancel = true; // Keep this panel floating on UI dock / drag-drop
            }
        };

        dockManager.LayoutFloatingWindowControlCreated += (_, args) =>
        {
            args.LayoutFloatingWindowControl.AllowMinimize = true;
        };
    }
}
```

---

## Standalone Windows ("Window" View Mode)

**Source:** `source/Components/AvalonDox/Controls/DetachedAnchorableWindow.cs`, `source/Components/AvalonDox/DockingManager.cs`, `source/Components/AvalonDox/ToggleDockingManager.cs`

{: .new }
New in AvalonDox v5: `DetachAnchorableToWindow` hosts a tool window inside an independent OS `DetachedAnchorableWindow`—ideal for parking terminals, profilers, or inspectors on a secondary monitor with their own taskbar button and independent minimize/z-order behavior.

### Programmatic & Command APIs

```csharp
using System.Collections.Generic;
using AvalonDox;
using AvalonDox.Layout;

namespace MyApp;

public static class DetachedWindowExamples
{
    public static void ManageDetached(DockingManager dockManager, LayoutAnchorable anchorable)
    {
        // Move an anchorable into a standalone top-level OS window
        dockManager.DetachAnchorableToWindow(anchorable);

        // Query detached state
        bool isInWindow = dockManager.IsDetached(anchorable);
        IEnumerable<LayoutAnchorable> allDetached = dockManager.DetachedAnchorables;

        // Close the standalone window and return the panel to its layout slot
        if (isInWindow)
        {
            dockManager.ReattachAnchorable(anchorable);
        }

        // Return every standalone tool window to the main window
        dockManager.ReattachAllDetachedAnchorables();
    }
}
```

In the UI:
- On classic **`DockingManager`**, users toggle standalone mode via the flat **Window** item in the tool window's header/tab options menu (`Resources.Anchorable_DetachToWindow`, bound to `LayoutAnchorableItem.DetachToWindowCommand`, which detaches when docked and reattaches when already detached).
- On **`ToggleDockingManager`**, users select **View Mode → Window** in either the sidebar toggle button's context menu or the tool header options (`⋯`) menu (which invokes `DetachAnchorableToWindow` / `ReattachAnchorable` directly whenever `AllowDetachedWindows` is `true`).

Closing the `DetachedAnchorableWindow` with the OS **×** button returns the panel to the layout automatically.

{: .warning }
**Classic `DockingManager` Detached Lifecycle Quirks (`KI-001`):** Because classic `DockingManager` parks a detached `LayoutAnchorable` in `LayoutRoot.Hidden`, `anchorable.IsVisible` reports `false` while the standalone window is open, and calling `anchorable.Show()` while detached throws `InvalidOperationException` (or corrupts presenter ownership). Always check `dockManager.IsDetached(anchorable)` and reattach via `dockManager.ReattachAnchorable(anchorable)`; see [`KNOWN_ISSUES.md` (`KI-001`)](https://github.com/NTLDR2/AvalonDox/blob/master/KNOWN_ISSUES.md) for details and workarounds.

### Layout Slot, Multi-Monitor Safety & Lifetime

1. **Single Presenter Ownership:** Because a WPF visual can have only one parent, `DetachAnchorableToWindow` disconnects `LayoutItem.View` (`ContentPresenter`) from the main visual/logical tree and places it inside `DetachedAnchorableWindow` beneath the panel's `AnchorablePaneTitle` (or `ToggleAnchorablePaneTitle`) header, merging the active `DockingManager.Theme` resources into the standalone window.
2. **Manager-Specific Slot Behavior:** Classic `DockingManager` parks the detached `LayoutAnchorable` in `LayoutRoot.Hidden` (remembering `PreviousContainer` and `PreviousContainerIndex`) so `ReattachAnchorable` restores its exact tab position. `ToggleDockingManager` collapses the panel onto its sidebar rail so its `ToggleDockButton` remains visible—clicking the sidebar button activates and brings the standalone window to the front.
3. **Serialization & Off-Screen Protection:** `LayoutAnchorable.IsDetached` (`LayoutAnchorableDto.IsDetached`) and window bounds (`FloatingLeft`, `FloatingTop`, `FloatingWidth`, `FloatingHeight`) round-trip through `XmlLayoutSerializer`. On restore, `DetachedAnchorableWindow` verifies that at least an `80 × 80` DIP region intersects `SystemParameters.VirtualScreen*`; if a secondary monitor was disconnected, it falls back to `WindowStartupLocation.CenterScreen` so the window is never stranded off-screen.
4. **Clean Shutdown:** Even though `DetachedAnchorableWindow` has `Owner = null`, `DockingManager` hooks the host window's `Closed` event (and `OnLayoutChanged`) to close all standalone windows automatically so ownerless windows never keep the process alive under `ShutdownMode.OnLastWindowClose`.

---

## Related Documentation

- [Controls API Reference](../api-reference/controls.md) — Member tables for `LayoutFloatingWindowControl`, `DetachedAnchorableWindow`, `OverlayWindow`, and `LayoutAnchorableItem`.
- [DockingManager API Reference](../api-reference/docking-manager.md) — Global windowing switches and detached/floating management methods.
- [Events API Reference](../api-reference/events.md) — Full `EventArgs` reference for all floating and docking events.
- [Known Engine Quirks](../api-reference/known-engine-quirks.md) — `KQ-03`–`KQ-05`, `KQ-09`, and `KQ-17` floating/docking behavior notes.
- [Layout Serialization Guide](../guides/serialization.md) — How floating windows and `IsDetached` panels are persisted.
