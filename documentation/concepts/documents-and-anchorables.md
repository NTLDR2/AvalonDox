---
title: Documents & Anchorables
layout: default
parent: Concepts
nav_order: 3
description: "Understanding LayoutDocument and LayoutAnchorable lifecycle, placement strategies, auto-hide, and standalone detaching in AvalonDox v5."
---

# Documents & Anchorables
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

AvalonDox distinguishes between two concrete `LayoutContent` types: **`LayoutDocument`** (workspace documents in the central editor well) and **`LayoutAnchorable`** (supporting tool windows docked around the workspace, auto-hidden on an edge, floated, or detached into standalone OS windows).
{: .fs-6 .fw-300 }

## Table of Contents
{: .no_toc .text-delta }

1. TOC
{:toc}

---

## Comparison at a Glance

**Source:** `source/Components/AvalonDox/Layout/LayoutContent.cs`, `source/Components/AvalonDox/Layout/LayoutDocument.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorable.cs`

| Capability | `LayoutDocument` | `LayoutAnchorable` |
|:-----------|:-----------------|:-------------------|
| **Typical role** | Code editors, designers, data views, reports | Solution Explorer, Properties, Output, Terminal |
| **Primary container** | `LayoutDocumentPane` | `LayoutAnchorablePane` or `LayoutAnchorGroup` |
| **`CanClose` default** | `true` (closing removes it from the layout) | `false` (clicking **×** hides it into `LayoutRoot.Hidden`) |
| **`CanHide`** | Always `false` (documents have no hidden state) | `true` by default (`Hide()` / `Show()`) |
| **`CanAutoHide`** | Not supported | `true` by default (`ToggleAutoHide()` / `ToggleSingleAutoHide()`) |
| **`CanFloat`** | `true` by default (`LayoutDocumentFloatingWindow`) | `true` by default (`LayoutAnchorableFloatingWindow`) |
| **Standalone OS window** | Not supported | Supported via `DockingManager.DetachAnchorableToWindow` (`IsDetached`) |
| **Dock in document well** | Native | Supported when `CanDockAsTabbedDocument = true` (default) |

---

## `LayoutDocument`

**Source:** `source/Components/AvalonDox/Layout/LayoutDocument.cs`, `source/Components/AvalonDox/Controls/LayoutDocumentItem.cs`

A `LayoutDocument` represents primary user content in the document well. Closing a document runs in this exact order:
1. `DockingManager.DocumentClosing` (cancellable via `Cancel = true`, followed by the Core `IDockingManager.DocumentClosing` event if not cancelled).
2. `LayoutDocument.CloseDocument()`, which raises `LayoutDocument.Closing` (`CancelEventArgs`), removes the `LayoutDocument` from its parent pane, and raises `LayoutDocument.Closed`.
3. `DockingManager.DocumentClosed` (and Core `IDockingManager.DocumentClosed`) — **`Document.Content` is still populated inside `DocumentClosed` handlers**, allowing ViewModel cleanup.
4. `Document.Content` is cleared to `null`, and the preceding sibling (or selected document) is activated.

```xml
<UserControl x:Class="MyApp.Views.DocumentWellSampleView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager>
        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel>
                <avalonDox:LayoutDocumentPane>
                    <avalonDox:LayoutDocument Title="Program.cs"
                                               ContentId="src/Program.cs"
                                               Description="C# Source File — C:\App\Program.cs"
                                               CanClose="True"
                                               CanFloat="True"
                                               CanMove="True">
                        <TextBox Text="// Document content" AcceptsReturn="True" />
                    </avalonDox:LayoutDocument>
                </avalonDox:LayoutDocumentPane>
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</UserControl>
```

### Key `LayoutDocument` Properties

| Property | Type | Default | Description |
|:---------|:-----|:--------|:------------|
| `Title` | `string` | `null` | Text displayed on the document tab header. |
| `ContentId` | `string` | `null` | Stable identifier used during layout serialization (falls back to `FrameworkElement.Name` if `Content` is a named `FrameworkElement`). |
| `Description` | `string` | `null` | Extended description (for example, a full file path shown in the `Ctrl+Tab` navigator window and persisted in `LayoutDocumentDto`). |
| `Content` | `object` | `null` | Hosted WPF `UIElement` or MVVM ViewModel (`IDockable`). |
| `CanClose` | `bool` | `true` | Whether the user can close the document tab. |
| `CanFloat` | `bool` | `true` | Whether the tab can be torn off into a floating window (subject to `DockingManager.AllowFloatingWindows`). |
| `CanMove` | `bool` | `true` | Whether the user can reorder or drag the document tab. |
| `CanHide` | `bool` | `false` | Read-only `false` — documents cannot be hidden. |
| `IsEnabled` | `bool` | `true` | Whether the tab can be selected/activated (runtime-only; not serialized). |
| `IsActive` | `bool` | `false` | Whether this document currently holds logical focus (`LayoutRoot.ActiveContent == this`). |
| `IsSelected` | `bool` | `false` | Whether this tab is the selected tab inside its `LayoutDocumentPane`. |
| `IsLastFocusedDocument` | `bool` | `false` | Read-only flag indicating the most recently focused item in the document well. |
| `IconSource` | `ImageSource` | `null` | Optional tab icon. |
| `ToolTip` | `object` | `null` | Optional tab tooltip (not serialized; bind from the view or `LayoutItemContainerStyle`). |

{: .note }
> **Tab Icons Across Themes:** The 6 `Type1Legacy` themes (`GenericTheme`, `VisualStudio2010-Blue`, `Expression` Dark/Light, `Metro`, and `Aero`) render `IconSource` in `DocumentHeaderTemplate` and `AnchorableHeaderTemplate` out of the box, whereas the 12 `Type2Hybrid` (`VS2013`) and `Type3New` (`VS` 2015/2022/2026) themes render tab headers as `Title` text only by default (matching Visual Studio's modern text-only tab bar; supply a custom `DockingManager.DocumentHeaderTemplate` or `AnchorableHeaderTemplate` to opt into tab icons there).

---

## `LayoutAnchorable`

**Source:** `source/Components/AvalonDox/Layout/LayoutAnchorable.cs`, `source/Components/AvalonDox/Controls/LayoutAnchorableItem.cs`

A `LayoutAnchorable` represents a tool window or auxiliary panel. By default, clicking its header close button (`×`) **hides** the panel rather than destroying it—parking it in `LayoutRoot.Hidden` alongside its `PreviousContainer` and `PreviousContainerIndex` so `Show()` brings it back to the exact same pane and tab position.

```xml
<UserControl x:Class="MyApp.Views.ToolPaneSampleView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager>
        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel>
                <avalonDox:LayoutAnchorablePane Name="LeftPane" DockWidth="260">
                    <avalonDox:LayoutAnchorable Title="Solution Explorer"
                                                  ContentId="solutionExplorer"
                                                  CanHide="True"
                                                  CanClose="False"
                                                  CanAutoHide="True"
                                                  CanFloat="True"
                                                  CanDockAsTabbedDocument="False">
                        <TreeView />
                    </avalonDox:LayoutAnchorable>
                </avalonDox:LayoutAnchorablePane>
                <avalonDox:LayoutDocumentPane />
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</UserControl>
```

### Key `LayoutAnchorable` Properties

| Property | Type | Default | Description |
|:---------|:-----|:--------|:------------|
| `Title` | `string` | `null` | Header caption and tab title. |
| `ContentId` | `string` | `null` | Unique identifier persisted by layout serializers. |
| `Content` | `object` | `null` | Hosted `UIElement` or ViewModel (`IDockable` / `IToolbox`). |
| `CanHide` | `bool` | `true` | Whether the tool window can be hidden into `LayoutRoot.Hidden`. |
| `CanClose` | `bool` | `false` | Whether the tool window can be permanently closed (`Close()`). |
| `CanAutoHide` | `bool` | `true` | Whether the pin button and Auto-Hide command are enabled. |
| `CanFloat` | `bool` | `true` | Whether the panel can be torn off into a floating window. |
| `CanDockAsTabbedDocument` | `bool` | `true` | Whether dragging the panel allows dropping onto the central document well. |
| `CanMove` | `bool` | `true` | Whether the panel can be dragged/repositioned (set on `LayoutAnchorable`, not `LayoutAnchorableItem`; see [KQ-01](../api-reference/known-engine-quirks.md#kq-01)). |
| `CanShowOnHover` | `bool` | `true` | Inherited from `LayoutContent`: whether hovering an auto-hidden tab expands the flyout. |
| `IsEnabled` | `bool` | `true` | Inherited from `LayoutContent`: whether the panel tab can be selected/activated (runtime-only; not serialized). |
| `AutoHideWidth` / `AutoHideHeight` | `double` | `0.0` | Flyout size when expanded from an auto-hide edge (`0.0` uses `AutoHideMinWidth` / `AutoHideMinHeight`; any assigned value is clamped up to `Math.Max(value, AutoHideMin*)`). |
| `AutoHideMinWidth` / `AutoHideMinHeight` | `double` | `100.0` | Minimum flyout dimensions (must be non-negative). |
| `IsVisible` | `bool` | — | `true` when parented in the layout outside `LayoutRoot.Hidden`. Setting `IsVisible = true` calls `Show()`; setting `false` calls `Hide()`. |
| `IsHidden` | `bool` | — | Read-only; `true` when parked in `LayoutRoot.Hidden` (`Parent is LayoutRoot`). |
| `IsAutoHidden` | `bool` | — | Read-only; `true` when unpinned inside a `LayoutAnchorGroup` (`Parent is LayoutAnchorGroup`). |
| `IsFloating` | `bool` | — | Read-only (inherited from `LayoutContent`); `true` when inside a `LayoutFloatingWindow`. |
| `IsDetached` | `bool` | `false` | `true` while hosted in a standalone top-level `DetachedAnchorableWindow` via `DockingManager.DetachAnchorableToWindow`. |

{: .tip }
If you want a tool window's **×** button to close rather than hide on a case-by-case basis, either set `CanClose="True"` and `CanHide="False"` on the `LayoutAnchorable`, or set `args.CloseInsteadOfHide = true` in a `DockingManager.AnchorableHiding` handler.

---

## Adding vs Showing Anchorables (`AddToLayout` vs `Show`)

**Source:** `source/Components/AvalonDox/Layout/LayoutAnchorable.cs`, `source/Components/AvalonDox/Layout/AnchorableShowStrategy.cs`

AvalonDox separates **inserting a brand-new unparented anchorable** from **restoring a hidden anchorable**:

| Method | When to Use | Precondition |
|:-------|:------------|:-------------|
| `anchorable.AddToLayout(dockManager, strategy)` | Adding a **newly created** `LayoutAnchorable` that is not yet part of any layout tree (`Parent == null`). | `!anchorable.IsVisible && !anchorable.IsHidden` *(throws `InvalidOperationException` if already visible or hidden)*. |
| `anchorable.Show()` | Restoring an anchorable that is currently **hidden** in `dockManager.Layout.Hidden` (`IsHidden == true`). | `anchorable.IsHidden` *(no-op if already `IsVisible`; throws `InvalidOperationException` if unparented)*. |

### Inserting a New Anchorable with `AnchorableShowStrategy`

`AnchorableShowStrategy` is a `[Flags]` enum (`Left`, `Right`, `Top`, `Bottom`, `Most`):

- Passing `AnchorableShowStrategy.Left`, `Right`, `Top`, or `Bottom` looks for an existing `LayoutAnchorablePane` on that side and adds the anchorable as a tab; if none exists, it creates a new pane at the outer edge.
- Combining `AnchorableShowStrategy.Most` (for example, `AnchorableShowStrategy.Bottom | AnchorableShowStrategy.Most`) always creates a new outer pane along that edge of `Layout.RootPanel` instead of joining an existing side pane.

```csharp
using System.Windows.Controls;
using AvalonDox;
using AvalonDox.Layout;

namespace MyApp;

// app-defined tool view
public sealed class DiagnosticsControl : UserControl { }

public static class AnchorablePlacementExamples
{
    public static LayoutAnchorable AddDiagnosticsTool(DockingManager dockManager)
    {
        var diagnostics = new LayoutAnchorable
        {
            Title = "Diagnostics",
            ContentId = "diagnostics",
            Content = new DiagnosticsControl()
        };

        // Insert a new unparented anchorable on the right side
        diagnostics.AddToLayout(dockManager, AnchorableShowStrategy.Right);
        diagnostics.IsActive = true;
        return diagnostics;
    }

    public static void HideRestoreAndRemove(LayoutAnchorable diagnostics)
    {
        // 1. Hide an open anchorable via DockingManager (raises AnchorableHiding / AnchorableHidden)
        diagnostics.Hide();

        // 2. Restore a hidden anchorable to its remembered pane & index
        //    (or to an existing/new docked pane if its previous pane no longer exists)
        if (diagnostics.IsHidden)
        {
            diagnostics.Show();
        }

        // 3. Remove from pane Children and LayoutRoot.Hidden without raising Closing/Hiding events
        //    or disturbing auto-hidden siblings (note: UpdateParentVisibility() leaves Parent set
        //    to PreviousContainer; assign diagnostics.Parent = null before calling AddToLayout again)
        diagnostics.RemoveFromLayout();
    }
}
```

### Hide, Park, Restore & Remove Methods Compared

| Method | Raises `DockingManager` Events? | Behavior |
|:-------|:--------------------------------|:---------|
| `anchorable.Hide()` | **Yes** (`AnchorableHiding` → `AnchorableHidden`, when attached to a `DockingManager`) | Reattaches if detached in a standalone window, honors `CloseInsteadOfHide` and `Cancel`, then delegates to `HideAnchorable(true)`. |
| `anchorable.HideAnchorable(bool cancelable)` | **No** (bypasses manager events) | Moves a visible anchorable into `LayoutRoot.Hidden`, raising `LayoutAnchorable.Hiding` only when `cancelable` is `true`; returns `bool`. |
| `anchorable.ParkInHidden()` | **No** (bypasses hide/close events; raises `LayoutAnchorable.IsVisibleChanged` if moved) | Fork addition for `UnresolvedContentHandling.Hide` on anchorables already in the tree: clears `IsDetached` and moves non-hidden items into `LayoutRoot.Hidden` without setting `IsSelected` / `IsActive` when already hidden. |
| `anchorable.Show()` | **No** (raises `LayoutAnchorable.IsVisibleChanged`) | Restores a hidden anchorable (`IsHidden == true`) via `ILayoutUpdateStrategy` or `PreviousContainer` (note: on `ToggleDockingManager`, restore hidden panels via the **Hidden Panels** menu instead; see [KQ-13](../api-reference/known-engine-quirks.md#kq-13)). |
| `anchorable.RemoveFromLayout()` | **No** (bypasses all close/hide events) | Removes the anchorable from both visible containers and `LayoutRoot.Hidden` without disturbing auto-hidden siblings. |

---

## Auto-Hide (`ToggleAutoHide` vs `ToggleSingleAutoHide`)

**Source:** `source/Components/AvalonDox/Layout/LayoutAnchorable.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorablePane.cs`, `source/Components/AvalonDox/Controls/AutoHideWindowManager.cs`

In classic `DockingManager`, unpinning a tool window moves it from its `LayoutAnchorablePane` into a `LayoutAnchorGroup` on the nearest `LayoutAnchorSide` (`LeftSide`, `RightSide`, `TopSide`, or `BottomSide`):

```xml
<UserControl x:Class="MyApp.Views.AutoHideSampleView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager>
        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel>
                <avalonDox:LayoutDocumentPane />
            </avalonDox:LayoutPanel>
            <avalonDox:LayoutRoot.BottomSide>
                <avalonDox:LayoutAnchorSide>
                    <avalonDox:LayoutAnchorGroup>
                        <avalonDox:LayoutAnchorable Title="Output" ContentId="output" AutoHideHeight="180" />
                        <avalonDox:LayoutAnchorable Title="Error List" ContentId="errorList" AutoHideHeight="180" />
                    </avalonDox:LayoutAnchorGroup>
                </avalonDox:LayoutAnchorSide>
            </avalonDox:LayoutRoot.BottomSide>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</UserControl>
```

AvalonDox provides two methods on `LayoutAnchorable` depending on whether sibling tabs should move together:

| Method | Behavior |
|:-------|:---------|
| `anchorable.ToggleAutoHide()` | Moves **every tab** in the parent `LayoutAnchorablePane` (or `LayoutAnchorGroup`) together—matching classic Visual Studio pin-button behavior. Uses `DockingManager.LayoutEngine` if the original pane was garbage-collected. |
| `anchorable.ToggleSingleAutoHide()` | Moves **only this single `LayoutAnchorable`** between docked and auto-hidden state, leaving sibling tabs untouched in their current pane or `LayoutAnchorGroup`. |

{: .note }
`ToggleDockingManager` sets `SupportsAutoHideFlyout = false` and replaces slide-out hover flyouts with persistent click-to-toggle sidebar buttons (`ToggleDockButtonBar`) across 6 `DockZone` positions. See the [ToggleDockingManager Guide](../guides/toggle-docking-manager.md).

---

## Lifecycle Events Summary

**Source:** `source/Components/AvalonDox/DockingManager.cs`, `source/Components/AvalonDox/Layout/LayoutContent.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorable.cs`

You can observe or cancel operations either centrally on `DockingManager` or per item on `LayoutDocument` / `LayoutAnchorable`:

| Operation | `DockingManager` Events | Model Events / Notifications (`LayoutContent` / `LayoutAnchorable`) |
|:----------|:------------------------|:--------------------------------------------------------------------|
| **Close document** | `DocumentClosing` *(cancellable)* → `DocumentClosed` | `Closing` (`CancelEventArgs`) → `Closed` |
| **Close anchorable** | `AnchorableClosing` *(cancellable)* → `AnchorableClosed` | `Closing` (`CancelEventArgs`) → `Closed` |
| **Hide anchorable** | `AnchorableHiding` *(cancellable + `CloseInsteadOfHide`)* → `AnchorableHidden` | `Hiding` (`CancelEventArgs`) → `IsVisibleChanged` |
| **Float / Re-dock** | `ContentFloating` *(cancellable; [KQ-04](../api-reference/known-engine-quirks.md#kq-04))* → `ContentFloated`; `ContentDocking` *(cancellable for UI commands & drag-drop only; [KQ-03](../api-reference/known-engine-quirks.md#kq-03))* → `ContentDocked` | `PropertyChanged(nameof(IsFloating))` *(plus `FloatingPropertiesUpdated` when an open `LayoutFloatingWindowControl` resizes, finishes moving, or updates `IsMaximized`)* |
| **Focus / Tab selection** | `ActiveContentChanged` | `IsActiveChanged`, `IsSelectedChanged` |

{: .note }
> - `ContentDocking` is **not** raised for direct `content.Dock()`, `content.DockAsDocument()`, or `dockManager.DockAllFloatingWindows()` calls in code—only interactive drag-and-drop and the UI **Dock** / **Dock as Tabbed Document** commands can be cancelled via `ContentDocking` ([KQ-03](../api-reference/known-engine-quirks.md#kq-03)).
> - In a **Caliburn.Micro `6.0.15-beta`+** shell (`Conductor<T>.Collection.OneActive`), cancel `DocumentClosing` synchronously (`args.Cancel = true`) and call `await conductor.CloseItemAsync(vm)` so `Screen.CanCloseAsync` (`IGuardClose`) runs asynchronously before the ViewModel leaves the conductor; see [Caliburn.Micro Integration](../guides/caliburn-micro.md).

See the [Events API Reference](../api-reference/events.md) for complete `EventArgs` signatures and async save-on-close patterns.
