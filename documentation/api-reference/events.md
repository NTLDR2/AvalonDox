---
title: Events
layout: default
parent: API Reference
nav_order: 5
description: "Complete reference for DockingManager, IDockingManager, LayoutRoot, LayoutContent, and LayoutAnchorable events in AvalonDox v5."
---

# Events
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

AvalonDox raises pre-operation cancellable events (`*Closing`, `*Hiding`, `ContentFloating`, `ContentDocking`) paired with post-operation notifications (`*Closed`, `*Hidden`, `ContentFloated`, `ContentDocked`), both on the WPF `DockingManager` and through the UI-agnostic `AvalonDox.Core.IDockingManager` interface. Not every entry point raises both halves of a pair: see [Float and Dock Events by Entry Point](#float-and-dock-events-by-entry-point).
{: .fs-6 .fw-300 }

## Table of Contents
{: .no_toc .text-delta }

1. TOC
{:toc}

---

## `DockingManager` Events

**Source:** `source/Components/AvalonDox/DockingManager.cs`

### Document Lifecycle

| Event | EventArgs Type | Cancellable | Description |
|:------|:---------------|:------------|:------------|
| `DocumentClosing` | `DocumentClosingEventArgs` | Yes (`Cancel = true`) | Raised before a `LayoutDocument` closes through the **Close** / **Close All** / **Close All But This** commands or `LayoutDocument.Close()`. Setting `args.Cancel = true` aborts the close. Not raised when a document's tab is removed because its item left `DocumentsSource` (or the `DockLayout` documents), or when `Close()` runs on a document that is not attached to a manager. |
| `DocumentClosed` | `DocumentClosedEventArgs` | No | Raised after a `LayoutDocument` is removed from its pane (before `document.Content` is cleared to `null`). |

### Anchorable Lifecycle

| Event | EventArgs Type | Cancellable | Description |
|:------|:---------------|:------------|:------------|
| `AnchorableClosing` | `AnchorableClosingEventArgs` | Yes (`Cancel = true`) | Raised before a `LayoutAnchorable` is permanently closed: by the **Close** command (enabled only when `CanClose = true`), by `LayoutAnchorable.Close()` (which does not check `CanClose`), or by an `AnchorableHiding` handler that sets `CloseInsteadOfHide`. |
| `AnchorableClosed` | `AnchorableClosedEventArgs` | No | Raised after the `LayoutAnchorable` is closed and removed from the layout. |
| `AnchorableHiding` | `AnchorableHidingEventArgs` | Yes (`Cancel = true`) | Raised before a `LayoutAnchorable` is hidden into `LayoutRoot.Hidden` (**Hide** command, `LayoutAnchorable.Hide()`, or `IsVisible = false`). Also exposes **`CloseInsteadOfHide`** (`bool`) to redirect the hide into a full close (`AnchorableClosing` → `AnchorableClosed`). `CloseInsteadOfHide` is checked before `Cancel`, so it wins when both are set. |
| `AnchorableHidden` | `AnchorableHiddenEventArgs` | No | Raised after the `LayoutAnchorable` moves into `LayoutRoot.Hidden`. |

### Floating, Re-Docking & Floating Window Controls

| Event | EventArgs Type | Cancellable | Description |
|:------|:---------------|:------------|:------------|
| `ContentFloating` | `ContentFloatingEventArgs` | Yes (`Cancel = true`) | Raised before a docked `LayoutContent` is torn off into a floating window. For a `LayoutAnchorablePane` title-bar drag, `args.Content` is the pane's first child. The **Float** command raises it twice ([KQ-04](known-engine-quirks.md#kq-04)). |
| `ContentFloated` | `ContentFloatedEventArgs` | No | Raised after the floating window has been created for the floated content (if the host window is not shown yet, the floating window appears once it is). The **Float** command raises it twice ([KQ-04](known-engine-quirks.md#kq-04)). |
| `ContentDocking` | `ContentDockingEventArgs` | Yes (`Cancel = true`) | Raised **before** content is docked, for interactive **drag-and-drop onto a drop target** (once per content in the dragged floating window) and for the **Dock** / **Dock as Tabbed Document** commands. Cancelling aborts the operation before the layout changes. Direct `LayoutContent.Dock()`, `LayoutContent.DockAsDocument()`, and `DockingManager.DockAllFloatingWindows()` calls do **not** raise it ([KQ-03](known-engine-quirks.md#kq-03)). |
| `ContentDocked` | `ContentDockedEventArgs` | No | Raised after previously floating content has settled into its docked destination pane (via drag-and-drop, the Dock commands, `Dock()`, `DockAsDocument()`, or `DockAllFloatingWindows()`). Not raised when the content was not floating before the operation. |
| `LayoutFloatingWindowControlCreated` | `LayoutFloatingWindowControlCreatedEventArgs` | No | Raised when a new `LayoutFloatingWindowControl` is created by a drag tear-off or by the **Float** command / `LayoutContent.Float()`. **Not** raised for floating windows created while a layout loads, or by `DockingManager.CreateFloatingWindow(...)` ([KQ-05](known-engine-quirks.md#kq-05)). |
| `LayoutFloatingWindowControlClosed` | `LayoutFloatingWindowControlClosedEventArgs` | No | Raised when a `LayoutFloatingWindowControl` is closed and removed from `DockingManager.FloatingWindows`. |

### Layout & Focus Changes

| Event | EventArgs Type | Description |
|:------|:---------------|:------------|
| `ActiveContentChanged` | `EventArgs` | Raised when `DockingManager.ActiveContent` changes. |
| `LayoutChanging` | `EventArgs` | Raised during coercion just before `DockingManager.Layout` is replaced with a new `LayoutRoot`. |
| `LayoutChanged` | `EventArgs` | Raised after `DockingManager.Layout` has been replaced and visual panels have been attached. |

### Float and Dock Events by Entry Point

| Entry point | Pre-event | Post-event(s) |
|:------------|:----------|:--------------|
| Drag a tab or pane title bar out of the layout | `ContentFloating` | `LayoutFloatingWindowControlCreated` (when a new window is created), `ContentFloated` |
| **Float** command (context menu) | `ContentFloating` ×2 ([KQ-04](known-engine-quirks.md#kq-04)) | `LayoutFloatingWindowControlCreated` (new window), `ContentFloated` ×2 |
| `LayoutContent.Float()` | `ContentFloating` | `LayoutFloatingWindowControlCreated` (new window), `ContentFloated` |
| Drop a floating window onto a drop target | `ContentDocking` (per content) | `ContentDocked` (per content) |
| **Dock** / **Dock as Tabbed Document** command | `ContentDocking` | `ContentDocked` (only if the content was floating) |
| `LayoutContent.Dock()` / `DockAsDocument()` | None ([KQ-03](known-engine-quirks.md#kq-03)) | `ContentDocked` (only if the content was floating) |
| `DockingManager.DockAllFloatingWindows()` | None ([KQ-03](known-engine-quirks.md#kq-03)) | `ContentDocked` (per content) |

`Float()` raises no float events when the content moves back into the floating pane it came from. On `ToggleDockingManager`, dragging an **anchorable** tab or title bar starts the 6-zone drag overlay instead of a tear-off, and raises none of the float events (document drags and `Float()` behave as above). Each WPF event is followed by its `IDockingManager` counterpart (see below).

### Close and Hide Event Order

The manager events wrap the per-item [layout model events](#layoutcontent--layoutanchorable-events):

| Operation | Order |
|:----------|:------|
| Close a document | `DocumentClosing` → `IDockingManager.DocumentClosing` → `LayoutContent.Closing` → *(removed from its pane)* → `LayoutContent.Closed` → `DocumentClosed` → `IDockingManager.DocumentClosed` → *(`Content` set to `null`, next document activated)* |
| Close an anchorable | `AnchorableClosing` → `IDockingManager.AnchorableClosing` → `LayoutContent.Closing` → *(removed)* → `LayoutContent.Closed` → `AnchorableClosed` → `IDockingManager.AnchorableClosed` |
| Hide an anchorable | `AnchorableHiding` → `IDockingManager.AnchorableHiding` → `LayoutAnchorable.Hiding` → *(moved to `LayoutRoot.Hidden`)* → `LayoutAnchorable.IsVisibleChanged` → `AnchorableHidden` → `IDockingManager.AnchorableHidden` |

A cancel at any step stops the chain. When `Close()` or `Hide()` runs on an element that is not attached to a manager, only the per-item `LayoutContent` / `LayoutAnchorable` events are raised.

---

## UI-Agnostic `IDockingManager` Events (`AvalonDox.Core`)

**Source:** `source/Components/AvalonDox.Core/Interfaces/IDockingManager.cs`, `source/Components/AvalonDox.Core/Events/DockEventArgs.cs`

When consuming `IDockingManager` from a UI-agnostic service or ViewModel layer (`AvalonDox.Core`), use the events below. Their argument types live in `AvalonDox.Core.Events`, and the `Document` / `Anchorable` / `Content` properties are typed with the `AvalonDox.Core.Serialization` interfaces: they carry the **layout model** (`LayoutDocument`, `LayoutAnchorable`, `LayoutContent`), not your view model (use `.Content` for that).

| `IDockingManager` Event | EventArgs Type | Key Properties |
|:------------------------|:---------------|:---------------|
| `DocumentClosing` | `DocumentCancelEventArgs` | `Document` (`ISerializableLayoutDocument`), `Cancel` (`bool`) |
| `DocumentClosed` | `DocumentEventArgs` | `Document` (`ISerializableLayoutDocument`) |
| `AnchorableClosing` | `AnchorableCancelEventArgs` | `Anchorable` (`ISerializableLayoutAnchorable`), `Cancel` (`bool`). The shared `CloseInsteadOfHide` property has no effect here. |
| `AnchorableClosed` | `AnchorableEventArgs` | `Anchorable` (`ISerializableLayoutAnchorable`) |
| `AnchorableHiding` | `AnchorableCancelEventArgs` | `Anchorable` (`ISerializableLayoutAnchorable`), `Cancel` (`bool`), `CloseInsteadOfHide` (`bool`) |
| `AnchorableHidden` | `AnchorableEventArgs` | `Anchorable` (`ISerializableLayoutAnchorable`) |
| `ContentFloating` | `ContentCancelEventArgs` | `Content` (`ISerializableLayoutContent`), `Cancel` (`bool`) |
| `ContentFloated` | `ContentEventArgs` | `Content` (`ISerializableLayoutContent`) |
| `ContentDocking` | `ContentCancelEventArgs` | `Content` (`ISerializableLayoutContent`), `Cancel` (`bool`) |
| `ContentDocked` | `ContentEventArgs` | `Content` (`ISerializableLayoutContent`) |
| `ActiveContentChanged` | `EventArgs` | Same event as `DockingManager.ActiveContentChanged` |
| `LayoutChanging` | `EventArgs` | Same event as `DockingManager.LayoutChanging` |
| `LayoutChanged` | `EventArgs` | Same event as `DockingManager.LayoutChanged` |

How `DockingManager` raises them:

- The ten lifecycle and float/dock events are **explicit interface implementations**, separate from the WPF events of the same name. Subscribe through an `IDockingManager` reference, for example `((IDockingManager)dockManager).DocumentClosing += ...`.
- Each one is raised right **after** the matching WPF event, and only if no WPF handler cancelled it. Either handler can veto: a Core `Cancel = true` (or `CloseInsteadOfHide = true` on `AnchorableHiding`) is honored too.
- The Core events follow the same entry-point rules as the WPF events ([KQ-03](known-engine-quirks.md#kq-03), [KQ-04](known-engine-quirks.md#kq-04)).

```csharp
using System;
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.Core.Serialization;

// dockManager: your DockingManager instance
IDockingManager core = dockManager; // explicit interface implementation: subscribe through IDockingManager

core.DocumentClosing += (_, args) =>
{
    // args.Document is the layout model (a LayoutDocument), not your view model.
    ISerializableLayoutDocument document = args.Document;
    if (document.ContentId == "startPage")
    {
        args.Cancel = true;
    }
};

core.ContentDocked += (_, args) => Console.WriteLine($"Docked: {args.Content.Title}");
```

---

## Layout Model Events (`AvalonDox.Layout`)

**Source:** `source/Components/AvalonDox/Layout/LayoutRoot.cs`, `source/Components/AvalonDox/Layout/LayoutContent.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorable.cs`

### `LayoutRoot` Events

| Event | EventArgs Type | Description |
|:------|:---------------|:------------|
| `ElementAdded` | `LayoutElementEventArgs` | Raised when a `LayoutElement` joins this `LayoutRoot` (`args.Element`). |
| `ElementRemoved` | `LayoutElementEventArgs` | Raised when a `LayoutElement` leaves this `LayoutRoot` (`args.Element`). |
| `Updated` | `EventArgs` | Raised when an element's parent changes while the element is (still) inside this layout. Not raised when an element is detached ([KQ-15](known-engine-quirks.md#kq-15)); use `ElementRemoved` for removals. |
| `PropertyChanging` / `PropertyChanged` | `PropertyChangingEventArgs` / `PropertyChangedEventArgs` | Raised for `RootPanel`, `ActiveContent`, `LastFocusedDocument`, `Manager`, `Children`, `ChildrenCount`, and side properties. |

### `LayoutContent` & `LayoutAnchorable` Events

| Owner | Event | EventArgs Type | Description |
|:------|:------|:---------------|:------------|
| `LayoutContent` | `Closing` | `CancelEventArgs` | Per-item cancellable close notification, raised after the manager's `DocumentClosing` / `AnchorableClosing` (see [Close and Hide Event Order](#close-and-hide-event-order)). |
| `LayoutContent` | `Closed` | `EventArgs` | Per-item post-close notification, raised before the manager's `DocumentClosed` / `AnchorableClosed`. |
| `LayoutContent` | `IsActiveChanged` | `EventArgs` | Raised when `IsActive` changes. |
| `LayoutContent` | `IsSelectedChanged` | `EventArgs` | Raised when `IsSelected` changes within its parent pane. |
| `LayoutContent` | `FloatingPropertiesUpdated` | `EventArgs` | Raised on every descendant `LayoutContent` of a `LayoutFloatingWindowControl` when the floating window resizes, finishes moving (`WM_EXITSIZEMOVE`), or updates `IsMaximized` (not raised by initial monitor-bounds clamping on `RootPanel` or by `DetachedAnchorableWindow`). |
| `LayoutAnchorable` | `Hiding` | `CancelEventArgs` | Per-anchorable cancellable hide notification (raised when `HideAnchorable(cancelable: true)` runs, which the **Hide** command and `Hide()` do after the manager's `AnchorableHiding`). Not raised if the anchorable is already hidden. |
| `LayoutAnchorable` | `IsVisibleChanged` | `EventArgs` | Raised on **every** parent change (for example when the anchorable moves between panes, even if `IsVisible` stays the same) and again when it is hidden, so one operation can raise it more than once. Re-read `IsVisible` in the handler. |

### `LayoutGroupBase` & Floating Window Model Events

| Owner | Event | EventArgs Type | Description |
|:------|:------|:---------------|:------------|
| `LayoutGroupBase` | `ChildrenCollectionChanged` | `EventArgs` | Raised on every change of the group's direct `Children` collection (add, remove, replace, move, reset). |
| `LayoutGroupBase` | `ChildrenTreeChanged` | `ChildrenTreeChangedEventArgs` | Carries `Change` (`ChildrenTreeChange.DirectChildrenChanged` or `ChildrenTreeChange.TreeChanged`). |
| `LayoutPositionableGroup<T>` | `FloatingPropertiesUpdated` | `EventArgs` | Raised both when `KeepInsideNearestMonitor` clamps off-screen `RootPanel` bounds on floating-window creation **and** when `LayoutFloatingWindowControl` updates `FloatingLeft`/`Top`/`Width`/`Height` or `IsMaximized` on resize, move completion (`WM_EXITSIZEMOVE`), or `IsMaximized` changes. |
| `LayoutDocumentFloatingWindow` / `LayoutAnchorableFloatingWindow` | `IsVisibleChanged` | `EventArgs` | Raised when the floating window model's computed `IsVisible` state changes. |

---

## WPF `EventArgs` Class Reference (`AvalonDox`)

**Source:** `source/Components/AvalonDox/DocumentClosingEventArgs.cs`, `source/Components/AvalonDox/DocumentClosedEventArgs.cs`, `source/Components/AvalonDox/AnchorableHidingEventArgs.cs`, `source/Components/AvalonDox/ContentDockedEventArgs.cs`, `source/Components/AvalonDox/ContentFloatingEventArgs.cs`

| Class | Base Class | Properties |
|:------|:-----------|:-----------|
| `DocumentClosingEventArgs` | `CancelEventArgs` | `LayoutDocument Document { get; }`, `bool Cancel { get; set; }` |
| `DocumentClosedEventArgs` | `EventArgs` | `LayoutDocument Document { get; }` |
| `AnchorableClosingEventArgs` | `CancelEventArgs` | `LayoutAnchorable Anchorable { get; }`, `bool Cancel { get; set; }` |
| `AnchorableClosedEventArgs` | `EventArgs` | `LayoutAnchorable Anchorable { get; }` |
| `AnchorableHidingEventArgs` | `CancelEventArgs` | `LayoutAnchorable Anchorable { get; }`, `bool Cancel { get; set; }`, `bool CloseInsteadOfHide { get; set; }` |
| `AnchorableHiddenEventArgs` | `EventArgs` | `LayoutAnchorable Anchorable { get; }` |
| `ContentFloatingEventArgs` | `CancelEventArgs` | `LayoutContent Content { get; }`, `bool Cancel { get; set; }` |
| `ContentFloatedEventArgs` | `EventArgs` | `LayoutContent Content { get; }` |
| `ContentDockingEventArgs` | `CancelEventArgs` | `LayoutContent Content { get; }`, `bool Cancel { get; set; }` |
| `ContentDockedEventArgs` | `EventArgs` | `LayoutContent Content { get; }` |
| `LayoutFloatingWindowControlCreatedEventArgs` | `EventArgs` *(sealed)* | `LayoutFloatingWindowControl LayoutFloatingWindowControl { get; }` |
| `LayoutFloatingWindowControlClosedEventArgs` | `EventArgs` *(sealed)* | `LayoutFloatingWindowControl LayoutFloatingWindowControl { get; }` |
| `LayoutElementEventArgs` (`AvalonDox.Layout`) | `EventArgs` | `LayoutElement Element { get; }` |
| `ChildrenTreeChangedEventArgs` (`AvalonDox.Layout`) | `EventArgs` | `ChildrenTreeChange Change { get; }` |

---

## Common Event Patterns

### Async Save-on-Close Prompt

{: .note }
> In a Caliburn.Micro app, do not prompt from a code-behind handler. Cancel in `DocumentClosing`, route the close to `IConductor.CloseItemAsync(viewModel)`, and let the document's `Screen.CanCloseAsync` (`IGuardClose`) show the prompt. See [Routing AvalonDox closes through Caliburn.Micro](../guides/caliburn-micro.md#6-seam-3-routing-synchronous-documentclosing-to-async-cancloseasync). The code-behind version below is the secondary path for apps without Caliburn.Micro.

Because WPF raises `DocumentClosing` synchronously, cancel the initial close before `await`-ing an async dialog, then call `args.Document.Close()` once the document's `IsDirty` flag is cleared. The handler is `async void`, so catch exceptions from `SaveAsync()` yourself in production code:

```csharp
using System.Threading.Tasks;
using System.Windows;
using AvalonDox;

namespace MyApp.Events;

// app-defined: implemented by your document view models
public interface IEditableDocument
{
    string Title { get; }

    bool IsDirty { get; }

    Task SaveAsync();      // clears IsDirty

    void DiscardChanges(); // clears IsDirty
}

public enum SaveDecision
{
    Save,
    Discard,
    Cancel,
}

public static class SaveOnClosePrompt
{
    public static void Attach(DockingManager dockManager)
    {
        dockManager.DocumentClosing += async (_, args) =>
        {
            if (args.Document.Content is not IEditableDocument doc || !doc.IsDirty)
            {
                return;
            }

            // Cancel synchronously, before the first await
            args.Cancel = true;

            var decision = await PromptSaveChangesAsync(doc);
            if (decision == SaveDecision.Cancel)
            {
                return;
            }

            if (decision == SaveDecision.Save)
            {
                await doc.SaveAsync();
            }
            else
            {
                doc.DiscardChanges();
            }

            // Raises DocumentClosing again; IsDirty is now false, so this time the close proceeds.
            args.Document.Close();
        };
    }

    // app-defined: replace with your own async dialog service.
    private static Task<SaveDecision> PromptSaveChangesAsync(IEditableDocument doc)
    {
        var result = MessageBox.Show(
            $"Save changes to {doc.Title}?", "Unsaved changes", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);

        return Task.FromResult(result switch
        {
            MessageBoxResult.Yes => SaveDecision.Save,
            MessageBoxResult.No => SaveDecision.Discard,
            _ => SaveDecision.Cancel,
        });
    }
}
```

### Close Transient Tool Windows Instead of Hiding Them

Set `args.CloseInsteadOfHide = true` in `AnchorableHiding` to permanently close transient search-result or build-run panels when the user clicks **×**, while keeping singleton panels (`Solution Explorer`, `Properties`) hideable:

```csharp
using System;
using AvalonDox;

// dockManager: your DockingManager instance
dockManager.AnchorableHiding += (_, args) =>
{
    if (args.Anchorable.ContentId?.StartsWith("searchResult:", StringComparison.Ordinal) == true)
    {
        args.CloseInsteadOfHide = true;
    }
};
```

### Customize Floating Window Chrome or Block Re-Docking

`LayoutFloatingWindowControlCreated` covers only windows created by a drag tear-off or the Float command ([KQ-05](known-engine-quirks.md#kq-05)). To customize every floating window—including those restored from a saved layout—enumerate `DockingManager.FloatingWindows` in both `Loaded` and `LayoutChanged`, or override the implicit `LayoutAnchorableFloatingWindowControl` / `LayoutDocumentFloatingWindowControl` styles inside a custom `Theme` dictionary (`App.xaml` implicit styles apply only when `DockingManager.Theme` is `null`, because each floating window merges the active theme into its own `Resources`). A `ContentDocking` veto stops user-initiated docking only ([KQ-03](known-engine-quirks.md#kq-03)).

```csharp
using AvalonDox;

// dockManager: your DockingManager instance

// Customize newly torn-off floating windows (e.g. decouple ownership from main window minimize)
dockManager.LayoutFloatingWindowControlCreated += (_, args) =>
{
    args.LayoutFloatingWindowControl.OwnedByDockingManagerWindow = false;
};

// Prevent a dedicated monitor tear-off panel from being re-docked by the user
dockManager.ContentDocking += (_, args) =>
{
    if (args.Content.ContentId == "livePreviewMonitor")
    {
        args.Cancel = true;
    }
};
```
