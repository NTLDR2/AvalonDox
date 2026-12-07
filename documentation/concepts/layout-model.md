---
title: Layout Model
layout: default
parent: Concepts
nav_order: 2
description: "Understanding the LayoutRoot tree, sizing rules, tree traversal, ILayoutUpdateStrategy, and ILayoutEngine in AvalonDox v5."
---

# Layout Model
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

AvalonDox represents every docking workspace as an observable **layout model tree** in the `AvalonDox.Layout` namespace, completely separate from the WPF controls (`AvalonDox.Controls`) that render it on screen.
{: .fs-6 .fw-300 }

## Table of Contents
{: .no_toc .text-delta }

1. TOC
{:toc}

---

## The Layout Tree

**Source:** `source/Components/AvalonDox/Layout/LayoutRoot.cs`, `source/Components/AvalonDox/Layout/LayoutElement.cs`

Every `DockingManager` (and `ToggleDockingManager`) owns a `LayoutRoot` instance in its `Layout` property (`[ContentProperty(nameof(Layout))]`). Calling `new LayoutRoot()` pre-creates all four `LayoutAnchorSide` properties plus `RootPanel = new LayoutPanel(new LayoutDocumentPane())`, and assigning `dockManager.Layout = null` coerces the value to a fresh default `LayoutRoot` (`LayoutPanel` → `LayoutDocumentPaneGroup` → `LayoutDocumentPane`). Note that `LayoutRoot` and `LayoutFloatingWindow` inherit directly from `LayoutElement` (implementing `ILayoutContainer`), **not** from `LayoutGroup<T>`.

A typical IDE layout tree looks like this:

```text
LayoutRoot
├── RootPanel: LayoutPanel (Orientation = Horizontal)
│   ├── LayoutAnchorablePane (DockWidth = 250)
│   │   └── LayoutAnchorable (Title = "Solution Explorer", ContentId = "explorer")
│   ├── LayoutDocumentPaneGroup (Orientation = Horizontal)
│   │   ├── LayoutDocumentPane
│   │   │   ├── LayoutDocument (Title = "Program.cs", ContentId = "program")
│   │   │   └── LayoutDocument (Title = "MainWindow.xaml", ContentId = "mainWindow")
│   │   └── LayoutDocumentPane
│   │       └── LayoutDocument (Title = "README.md", ContentId = "readme")
│   └── LayoutAnchorablePaneGroup (Orientation = Vertical, DockWidth = 280)
│       ├── LayoutAnchorablePane
│       │   └── LayoutAnchorable (Title = "Properties", ContentId = "properties")
│       └── LayoutAnchorablePane
│           └── LayoutAnchorable (Title = "Outline", ContentId = "outline")
├── TopSide: LayoutAnchorSide
├── LeftSide: LayoutAnchorSide
├── RightSide: LayoutAnchorSide
├── BottomSide: LayoutAnchorSide
│   └── LayoutAnchorGroup
│       └── LayoutAnchorable (Title = "Output", ContentId = "output")   [IsAutoHidden = true]
├── FloatingWindows: ObservableCollection<LayoutFloatingWindow>
│   └── LayoutAnchorableFloatingWindow
│       └── RootPanel: LayoutAnchorablePaneGroup
│           └── LayoutAnchorablePane
│               └── LayoutAnchorable (Title = "Diagnostics")            [IsFloating = true]
└── Hidden: ObservableCollection<LayoutAnchorable>
    └── LayoutAnchorable (Title = "Terminal", ContentId = "terminal")   [IsHidden = true]
```

{: .note }
When you bind `DockingManager.DockLayout` to an `IRootDock` (`IDockLayoutService.Layout`), `LayoutSyncBridge` populates `DocumentsSource` and `AnchorablesSource` ([KQ-11](../api-reference/known-engine-quirks.md#kq-11)), and the installed `ILayoutUpdateStrategy` (`DockAlignmentStrategy` or `ToggleLayoutStrategy`) places the generated `LayoutDocument` and `LayoutAnchorable` wrappers into `LayoutRoot`. See [Architecture](architecture.md) for details.

---

## Element Roles

**Source:** `source/Components/AvalonDox/Layout/LayoutPanel.cs`, `source/Components/AvalonDox/Layout/LayoutDocumentPane.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorablePane.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorSide.cs`

### Root & Structural Containers

| Class | Children Type | Purpose |
|:------|:--------------|:--------|
| `LayoutRoot` | `RootPanel`, 4 `LayoutAnchorSide`s, `FloatingWindows`, `Hidden` | Root of the layout tree (`dockManager.Layout`). Tracks `ActiveContent`, `LastFocusedDocument`, and `Manager`. |
| `LayoutPanel` | `ILayoutPanelElement` | Primary split container arranging nested panels, pane groups, and panes horizontally or vertically. |
| `LayoutDocumentPaneGroup` | `ILayoutDocumentPane` | Splits multiple `LayoutDocumentPane` instances (or nested `LayoutDocumentPaneGroup`s) horizontally or vertically. |
| `LayoutDocumentPane` | `LayoutContent` | Tabbed document well holding `LayoutDocument` tabs (and `LayoutAnchorable` items when `CanDockAsTabbedDocument` is `true`). |
| `LayoutAnchorablePaneGroup` | `ILayoutAnchorablePane` | Splits multiple `LayoutAnchorablePane` instances (or nested `LayoutAnchorablePaneGroup`s) along a side. |
| `LayoutAnchorablePane` | `LayoutAnchorable` | Tabbed tool window container with header, pin/auto-hide button, and options menu. |

### Auto-Hide, Floating & Hidden Containers

| Container / Collection | Holds | Purpose |
|:-----------------------|:------|:--------|
| `LayoutAnchorSide` (`TopSide`, `BottomSide`, `LeftSide`, `RightSide`) | `LayoutAnchorGroup` | Border strip along one edge of the `DockingManager`. Exposes `Side` (`AnchorSide`). |
| `LayoutAnchorGroup` | `LayoutAnchorable` | Groups auto-hidden tool windows that were unpinned together; remembers `PreviousContainer` so re-pinning returns to the original pane. |
| `LayoutDocumentFloatingWindow` | `RootPanel` (`LayoutDocumentPaneGroup`) | Model for a tear-off floating window containing document panes. |
| `LayoutAnchorableFloatingWindow` | `RootPanel` (`LayoutAnchorablePaneGroup`) | Model for a tear-off floating window containing tool panes. |
| `LayoutRoot.Hidden` | `LayoutAnchorable` | Holds hidden tool windows (`IsHidden == true`) so `anchorable.Show()` can restore them later. |

---

## Orientation and Sizing

**Source:** `source/Components/AvalonDox/Layout/LayoutPositionableGroup.cs`, `source/Components/AvalonDox/Controls/LayoutGridControl.cs`, `source/Components/AvalonDox/Controls/LayoutGridResizerControl.cs`

### Split Orientation

`LayoutPanel`, `LayoutDocumentPaneGroup`, and `LayoutAnchorablePaneGroup` implement `ILayoutOrientableGroup` and arrange their `Children` using `System.Windows.Controls.Orientation`:

- **`Orientation.Horizontal`** — Stacks children left-to-right with vertical `LayoutGridResizerControl` splitters between them.
- **`Orientation.Vertical`** — Stacks children top-to-bottom with horizontal `LayoutGridResizerControl` splitters between them.

### `DockWidth`, `DockHeight`, and Minimum Sizes

All positionable containers (`LayoutPanel`, `LayoutDocumentPane`, `LayoutDocumentPaneGroup`, `LayoutAnchorablePane`, and `LayoutAnchorablePaneGroup`) inherit from `LayoutPositionableGroup<T>` and use WPF `GridLength` values for `DockWidth` and `DockHeight` (defaulting to `1*`):

| Sizing Mode | XAML Syntax | C# `GridLength` Equivalent | Behavior |
|:------------|:------------|:---------------------------|:---------|
| **Fixed pixels** | `DockWidth="250"` | `new GridLength(250, GridUnitType.Pixel)` (or `new GridLength(250)`) | Fixed pixel width/height; user splitter drags rewrite `DockWidth` / `DockHeight` directly (`Pixel`). When the host window shrinks below the sum of fixed pixel sizes, `LayoutGridControl.AdjustFixedChildrenPanelSizes` temporarily lowers `ResizableAbsoluteDockWidth` / `ResizableAbsoluteDockHeight` so `DockWidth` / `DockHeight` returns the smaller shrink-to-fit size. |
| **Proportional (star)** | `DockWidth="*"` or `DockWidth="2*"` | `new GridLength(1, GridUnitType.Star)` / `new GridLength(2, GridUnitType.Star)` | Shares remaining space proportionally across star-sized siblings; splitter drags rescale the star weights. |
| **Auto** | `DockWidth="Auto"` | `GridLength.Auto` | Sizes to child content until a user drags an adjacent splitter, which converts the `Auto` length into a `Pixel` `GridLength`. |

Zero or negative `GridLength` values (`<= 0`) assigned to `DockWidth` or `DockHeight` are ignored. `DockMinWidth` and `DockMinHeight` default to `25.0` pixels, and `CalculatedDockMinWidth()` / `CalculatedDockMinHeight()` aggregate minimum dimensions across visible children and grid splitters so panes cannot be crushed to zero size.

{: .note }
> **Split-Axis Coercion (`OnFixChildrenDockLengths`):** Along a group's split axis, `LayoutDocumentPaneGroupControl` and `LayoutAnchorablePaneGroupControl` coerce non-`Star` (`Pixel` or `Auto`) child sizes to `1*`. In a `LayoutPanel` that contains a document pane/group, `LayoutPanelControl` forces document branches to `1*` (if non-`Star`) and converts `Star` tool siblings into `Pixel` lengths once measured (preserving `Pixel` and `Auto` on tool siblings; in tool-only `LayoutPanel`s with no document descendants, non-`Star` child split-axis sizes coerce to `1*`).

```xml
<UserControl x:Class="MyApp.Views.SplitWorkspaceView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager>
        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel Orientation="Vertical">
                <avalonDox:LayoutPanel Orientation="Horizontal" DockHeight="*">
                    <avalonDox:LayoutAnchorablePane DockWidth="260" DockMinWidth="150">
                        <avalonDox:LayoutAnchorable Title="Explorer" ContentId="explorer" />
                    </avalonDox:LayoutAnchorablePane>
                    <avalonDox:LayoutDocumentPane DockWidth="*" />
                </avalonDox:LayoutPanel>

                <avalonDox:LayoutAnchorablePane DockHeight="180" DockMinHeight="80">
                    <avalonDox:LayoutAnchorable Title="Output" ContentId="output" />
                </avalonDox:LayoutAnchorablePane>
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</UserControl>
```

---

## Navigating the Layout Tree in Code

**Source:** `source/Components/AvalonDox/Layout/Extensions.cs`, `source/Components/AvalonDox/Layout/LayoutRoot.cs`

Import `AvalonDox.Layout` to bring the `Descendents()`, `FindParent<T>()`, `GetRoot()`, `ContainsChildOfType<T>()`, and `GetSide()` extension methods into scope:

```csharp
using System.Collections.Generic;
using System.Linq;
using AvalonDox;
using AvalonDox.Layout;

namespace MyApp;

public static class LayoutQueries
{
    public static (List<LayoutDocument> Documents, AnchorSide? ExplorerSide) Inspect(DockingManager dockManager)
    {
        LayoutRoot layout = dockManager.Layout;

        // Enumerate every element across RootPanel, Side panels, FloatingWindows, and Hidden
        var documents = layout.Descendents()
            .OfType<LayoutDocument>()
            .ToList();

        // Locate a specific anchorable (whether docked, auto-hidden, floating, or hidden)
        var explorer = layout.Descendents()
            .OfType<LayoutAnchorable>()
            .FirstOrDefault(a => a.ContentId == "explorer");

        // Check which side a docked pane sits on
        AnchorSide? side = null;
        var explorerPane = explorer?.FindParent<LayoutAnchorablePane>();
        if (explorerPane != null && !explorerPane.IsHostedInFloatingWindow)
        {
            side = explorerPane.GetSide(); // Left, Right, Top, or Bottom
        }

        return (documents, side);
    }
}
```

{: .tip }
Because `LayoutRoot.Children` yields `RootPanel`, `FloatingWindows`, `TopSide`, `RightSide`, `BottomSide`, `LeftSide`, and `Hidden`, calling `layout.Descendents()` finds content items regardless of whether they are docked, auto-hidden, floating, or hidden.

---

## Building a Layout Programmatically

**Source:** `source/Components/AvalonDox/Layout/LayoutRoot.cs`, `source/Components/AvalonDox/Layout/LayoutGroup.cs`

You can construct a `LayoutRoot` tree in C# and assign it directly to `dockManager.Layout`:

```csharp
using System.Windows;
using System.Windows.Controls;
using AvalonDox;
using AvalonDox.Layout;

namespace MyApp;

public static class ProgrammaticLayoutBuilder
{
    public static void ApplyDefaultLayout(DockingManager dockManager)
    {
        var explorerPane = new LayoutAnchorablePane
        {
            Name = "LeftToolsPane",
            DockWidth = new GridLength(250, GridUnitType.Pixel),
            DockMinWidth = 140
        };
        explorerPane.Children.Add(new LayoutAnchorable
        {
            Title = "Explorer",
            ContentId = "explorer",
            Content = new TextBlock { Text = "Workspace files" }
        });

        var documentPane = new LayoutDocumentPane();
        documentPane.Children.Add(new LayoutDocument
        {
            Title = "Welcome.md",
            ContentId = "welcome",
            Content = new TextBox { Text = "# Welcome to AvalonDox v5" }
        });

        var rootPanel = new LayoutPanel { Orientation = Orientation.Horizontal };
        rootPanel.Children.Add(explorerPane);
        rootPanel.Children.Add(new LayoutDocumentPaneGroup(documentPane));

        var layout = new LayoutRoot { RootPanel = rootPanel };

        // Optionally add an auto-hidden tool window on the bottom border
        var bottomGroup = new LayoutAnchorGroup();
        bottomGroup.Children.Add(new LayoutAnchorable
        {
            Title = "Output",
            ContentId = "output",
            AutoHideHeight = 180
        });
        layout.BottomSide.Children.Add(bottomGroup);

        dockManager.Layout = layout;
    }
}
```

### Garbage Collection (`LayoutRoot.CollectGarbage()`)

When panels are closed, floated, or hidden, empty panes and redundant nested groups can remain in the tree. `layout.CollectGarbage()` cleans up:
- **Dangling `PreviousContainer` links:** Clears `PreviousContainer` pointers targeting detached containers or another root, and clears `PreviousContainer` / `PreviousContainerIndex` on `LayoutContent` items referencing an empty pane unless the item is a hidden `LayoutAnchorable` in `LayoutRoot.Hidden` (`IsVisible == false`; auto-hidden groups preserve their return target on `LayoutAnchorGroup.PreviousContainer`).
- **Empty panes and groups with `PreviousContainer` protection:** Removes empty `LayoutAnchorablePane`, `LayoutDocumentPane`, `LayoutAnchorablePaneGroup`, `LayoutDocumentPaneGroup`, and `LayoutAnchorGroup` instances **unless** another element still references them as its `PreviousContainer`. Always preserves at least one main-window `LayoutDocumentPane` (re-homing the last floating `LayoutDocumentPane` into `RootPanel` if the main window has none left).
- **Empty `LayoutFloatingWindow` and `LayoutPanel` containers:** Empty `LayoutFloatingWindow` containers are removed unconditionally when `ChildrenCount == 0` (no `PreviousContainer` check), and empty `LayoutPanel` containers left behind when panes or pane groups are pruned in that pass are removed as well (resetting `RootPanel` to a default `LayoutPanel(new LayoutDocumentPane())` if emptied).
- **Redundant nested pane groups:** Collapses single-child `LayoutAnchorablePaneGroup`-in-`LayoutAnchorablePaneGroup` and `LayoutDocumentPaneGroup`-in-`LayoutDocumentPaneGroup` wrappers (adopting the inner group's `Orientation`).
- **Stale focus references:** Clears `ActiveContent` and `LastFocusedDocument` if their `Root` is no longer this `LayoutRoot`.

AvalonDox calls `CollectGarbage()` automatically after built-in close, float, dock, and deserialization operations; call `dockManager.Layout.CollectGarbage()` manually only if you mutate `Children` collections directly in custom layout code.

---

## `ILayoutUpdateStrategy` vs `ILayoutEngine`

**Source:** `source/Components/AvalonDox/Layout/ILayoutUpdateStrategy.cs`, `source/Components/AvalonDox/DockAlignmentStrategy.cs`, `source/Components/AvalonDox/ToggleLayoutStrategy.cs`, `source/Components/AvalonDox/DefaultLayoutEngine.cs`, `source/Components/AvalonDox/ToggleLayoutEngine.cs`

AvalonDox v5 provides two distinct extension points for customizing how panels enter and rearrange the layout tree:

| Mechanism | Property on `DockingManager` | Purpose |
|:----------|:-----------------------------|:--------|
| **`ILayoutUpdateStrategy`** (`AvalonDox.Layout`) | `LayoutUpdateStrategy` (DependencyProperty) | Application-level hook invoked **before and after** inserting a `LayoutAnchorable` or `LayoutDocument` (for example, routing ViewModels from `AnchorablesSource` into named `LayoutAnchorablePane`s). On classic `DockingManager`, `OnDockLayoutChanged` installs `DockAlignmentStrategy` **only when `LayoutUpdateStrategy` is `null`**. `ToggleDockingManager` assigns `ToggleLayoutStrategy` unconditionally in its constructor. |
| **`ILayoutEngine`** (`AvalonDox`) | `LayoutEngine` (read-only `virtual` property) | Structural engine whose `LayoutEngine` property can be overridden in a `DockingManager` subclass to customize pane insertion when `LayoutAnchorable.ToggleAutoHide()` re-pins an auto-hidden group whose `PreviousContainer` is gone (`DefaultLayoutEngine` by default). `ToggleDockingManager` exposes and invokes its built-in `ToggleLayoutEngine` directly for 6-zone insertion, split orientation fix-ups, and `DockLayoutPriority` corner priority (`EnsureBottomFullWidth` / `EnsureSidesFullHeight`). |

{: .warning }
Setting a custom `LayoutUpdateStrategy` on a manager using `DockLayout` replaces `DockAlignmentStrategy` (whose side map lives on the internal `LayoutSyncBridge`) or `ToggleLayoutStrategy` (disabling `IToolbox.Zone` placement and automatic `IToolbox.Id` → `ContentId` copying). Use a custom `ILayoutUpdateStrategy` primarily with classic `AnchorablesSource` / `DocumentsSource` bindings, or delegate to `new ToggleLayoutStrategy()` inside your custom strategy on `ToggleDockingManager`.

### Custom `ILayoutUpdateStrategy` Example

When using `AnchorablesSource`, implement `ILayoutUpdateStrategy` to route tool ViewModels into named XAML panes:

```csharp
using System.Linq;
using AvalonDox.Layout;

namespace MyApp;

// app-defined: implemented by your tool ViewModels (e.g., a Caliburn.Micro Screen)
public interface IMyTool
{
    string TargetPaneName { get; }
}

public sealed class NamedPaneUpdateStrategy : ILayoutUpdateStrategy
{
    public bool BeforeInsertAnchorable(
        LayoutRoot layout,
        LayoutAnchorable anchorableToShow,
        ILayoutContainer destinationContainer)
    {
        if (anchorableToShow.Content is IMyTool tool)
        {
            var targetPane = layout.Descendents()
                .OfType<LayoutAnchorablePane>()
                .FirstOrDefault(p => p.Name == tool.TargetPaneName);

            if (targetPane != null)
            {
                targetPane.Children.Add(anchorableToShow);
                return true; // Handled — skip default placement
            }
        }

        return false; // Fall back to default placement
    }

    public void AfterInsertAnchorable(LayoutRoot layout, LayoutAnchorable anchorableShown) { }

    public bool BeforeInsertDocument(
        LayoutRoot layout,
        LayoutDocument documentToShow,
        ILayoutContainer destinationContainer) => false;

    public void AfterInsertDocument(LayoutRoot layout, LayoutDocument documentShown) { }
}
```

---

## Related Documentation

- [Documents & Anchorables](documents-and-anchorables.md) — Detailed comparison of `LayoutDocument` and `LayoutAnchorable`.
- [Layout Classes API Reference](../api-reference/layout-classes.md) — Complete class hierarchy, properties, methods, and interfaces in `AvalonDox.Layout`.
- [Layout Serialization Guide](../guides/serialization.md) — How `LayoutRoot` maps to and from `LayoutRootDto` for XML and custom DTO persistence.
