---
title: Layout Serialization
layout: default
parent: Guides
nav_order: 4
description: "Save and restore AvalonDox v5 docking layouts using XmlLayoutSerializer or custom DTO serializers with Caliburn.Micro 6.0.15-beta+ and AvalonDox.Mvvm."
---

# Layout Serialization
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

AvalonDox v5 persists and restores complete docking layouts—including split orientations, proportional and pixel pane sizes, tab order, auto-hide groups, floating windows, standalone detached windows, and `ToggleDockingManager` sidebar sides—through a UI-agnostic DTO pipeline with zero third-party serializer dependencies.
{: .fs-6 .fw-300 }

## Table of Contents
{: .no_toc .text-delta }

1. TOC
{:toc}

---

## Reference the XML Serializer

`AvalonDox.Serializer.Xml` targets `netstandard2.0`, depends only on `AvalonDox.Core` (`System.Xml.Serialization` is inbox on `.NET Framework 4.8`), and implements `AvalonDox.Core.ILayoutSerializer` via `LayoutSerializerBase`:

| Format | Library (`source/Components/…`) | Class & Namespace | Best For |
|:-------|:--------------------------------|:------------------|:---------|
| **XML** | `AvalonDox.Serializer.Xml` | `AvalonDox.Serializer.Xml.XmlLayoutSerializer` | Human-readable configs, zero external dependencies, migrating legacy AvalonDock v4 XML layouts |
| **Custom** | `AvalonDox.Core` | Subclass `AvalonDox.Core.LayoutSerializerBase` | Custom binary, YAML, SQLite, or app-specific DTO persistence |

Reference the project from source (see [Installation](../getting-started/installation.md); never install from nuget.org):

```xml
<ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Serializer.Xml\AvalonDox.Serializer.Xml.csproj" />
```

{: .note }
> **Fork Scope (`NTLDR2 Fork v5.1.0` vs. Upstream `v5.0.0`):** Upstream `Dirkster99/AvalonDock v5.0.0` also introduced `Dirkster.AvalonDock.Serializer.Json`. In **`NTLDR2/AvalonDox` (`v5.1.0` fork)**, `Serializer.Json` is omitted to guarantee zero `System.Text.Json` assembly conflicts on `.NET Framework 4.8`. Applications requiring custom wire formats can subclass `AvalonDox.Core.LayoutSerializerBase` directly against `LayoutRootDto`.

---

## Serialize and Deserialize Overloads

**Source:** `source/Components/AvalonDox.Core/Interfaces/ILayoutSerializer.cs`, `source/Components/AvalonDox.Core/Serialization/LayoutSerializerBase.cs`, `source/Components/AvalonDox.Core/Serialization/LayoutSerializerExtensions.cs`

`ILayoutSerializer`, `LayoutSerializerBase`, and `LayoutSerializerExtensions` provide overloads for file paths, streams, and text readers/writers (snippets below assume the [Canonical Consumer Project](../getting-started/installation.md#canonical-consumer-project) with `<LangVersion>12</LangVersion>` and `<Nullable>enable</Nullable>`):

| Save Overload | Load Overload | Defined On | Typical Use Case |
|:--------------|:--------------|:-----------|:-----------------|
| `Serialize(string filepath)` | `Deserialize(string filepath)` | `ILayoutSerializer`, `LayoutSerializerBase` | Direct file save/load |
| `Serialize(Stream stream)` | `Deserialize(Stream stream)` | `ILayoutSerializer`, `LayoutSerializerBase` | `MemoryStream` snapshots, embedded resources, database blobs |
| `Serialize(TextWriter writer)` | `Deserialize(TextReader reader)` | `LayoutSerializerBase`, `LayoutSerializerExtensions` | `StringWriter` / `StringReader` in-memory text inspection |
| `Serialize(StreamWriter writer)` | `Deserialize(StreamReader reader)` | `LayoutSerializerBase` | Custom `StreamWriter` / `StreamReader` encodings |

### Save and Restore a Layout

```csharp
using System;
using System.IO;
using System.Windows.Controls;
using AvalonDox;
using AvalonDox.Serializer.Xml;

namespace MySerializationSamples
{
    public static class BasicLayoutSample
    {
        public static void SaveToAppData(DockingManager dockManager)
        {
            string layoutPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MyApp",
                "layout.xml");

            if (Path.GetDirectoryName(layoutPath) is { Length: > 0 } dir)
            {
                Directory.CreateDirectory(dir);
            }

            new XmlLayoutSerializer(dockManager).Serialize(layoutPath);
        }

        public static byte[] SaveToMemorySnapshot(DockingManager dockManager)
        {
            using var buffer = new MemoryStream();
            new XmlLayoutSerializer(dockManager).Serialize(buffer);
            return buffer.ToArray();
        }

        public static void RestoreWithCallback(DockingManager dockManager, string layoutPath)
        {
            if (!File.Exists(layoutPath))
            {
                return;
            }

            var serializer = new XmlLayoutSerializer(dockManager);
            serializer.LayoutSerializationCallback += (_, args) =>
            {
                if (args.Content != null)
                {
                    return; // Already matched from pre-load layout
                }

                args.Content = args.Model.ContentId switch
                {
                    "explorer"   => new TreeView(),
                    "properties" => new TextBlock { Text = "Properties" },
                    "output"     => new TextBox { IsReadOnly = true },
                    _            => null // Unresolved items are dropped by default
                };
            };

            serializer.Deserialize(layoutPath);
        }
    }
}
```

---

## Legacy v4 XML Compatibility

**Source:** `source/Components/AvalonDox.Serializer.Xml/XmlLayoutSerializer.cs`, `source/Components/AvalonDox/Serialization/LayoutDtoMapper.cs`

`XmlLayoutSerializer` and `LayoutDtoMapper` include built-in compatibility handling so XML layout files saved by AvalonDock v4.x load cleanly in v5 without manual migration scripts:

1. **Encoding & BOM Mismatch Tolerance:** `XmlLayoutSerializer.DeserializeCore` decodes incoming streams via `StreamReader(..., Encoding.UTF8, detectEncodingFromByteOrderMarks: true)` before passing the decoded string to `XmlSerializer`, tolerating legacy layouts with mismatched `encoding="utf-16"` prologs on UTF-8 bytes.
2. **Capitalized Boolean Normalization:** Normalizes v4 `"True"`/`"False"` to `"true"`/`"false"` across the 12 boolean layout attributes (`IsSelected`, `IsLastFocusedDocument`, `IsMaximized`, `CanClose`, `CanFloat`, `CanShowOnHover`, `CanHide`, `CanAutoHide`, `CanDockAsTabbedDocument`, `CanDock`, `CanMove`, and `ShowHeader`) without modifying user string attributes like `Title` or `ContentId`.
3. **Fault-Tolerant Attribute Parsing:** Falls back to `Orientation.Horizontal` for unrecognized orientation strings, ignores malformed `GridLength` values, and parses `LastActivationTimeStamp` across `InvariantCulture` and `CurrentCulture`.

---

## `LayoutSerializationCallback`, Pre-Seeding & Unresolved Content

**Source:** `source/Components/AvalonDox.Core/Serialization/LayoutSerializerBase.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorable.cs`

### Pre-Seeded `args.Content` & No-Callback Fallback

Before reconstructing the layout, `LayoutSerializerBase.CaptureCurrentState()` snapshots every `ISerializableLayoutAnchorable` and `ISerializableLayoutDocument` currently in `Manager.Layout`:

- **With `LayoutSerializationCallback` attached:** `args.Content` is **pre-populated** with the previous item's `Content` if one shared the same `ContentId` (`null` only when no existing item matched). Check `if (args.Content != null)` before re-creating items, and assign `args.Content = null` (or `args.Cancel = true`) explicitly if you want to discard a pre-existing item during a runtime reload.
- **With no `LayoutSerializationCallback` attached:** `FixupLayout` automatically reuses `Content`, `IconSource`, and (for anchorables) `Title` from the pre-load layout item with the same `ContentId`—so reloading an XML layout into an already-populated XAML `DockingManager` requires no callback at all.

### `LayoutSerializationCallbackEventArgs`

| Property | Type | Description |
|:---------|:-----|:------------|
| `Model` | `ISerializableLayoutContent` | The layout element being restored (`ISerializableLayoutAnchorable` or `ISerializableLayoutDocument`). Match items via `Model.ContentId`. |
| `Content` | `object` | Pre-populated with matching pre-load `Content` (if any); assign your ViewModel or UI control here. |
| `Cancel` | `bool` | Set to `true` to discard this item immediately (`RemoveFromLayout()` for anchorables, `Close()` for documents). |
| `UnresolvedContentHandling` | `UnresolvedContentHandling` | Initialized from `serializer.UnresolvedContentHandling` **for anchorables only** *(ignored for documents, which are always `Close()`d)*. |

### `UnresolvedContentHandling` (`Remove` vs. `Hide`)

| Mode | Behavior for Anchorables | Behavior for Documents |
|:-----|:-------------------------|:-----------------------|
| `UnresolvedContentHandling.Remove` *(default)* | Calls `RemoveFromLayout()`, detaching the item with no empty pane, no ghost entry in `LayoutRoot.Hidden`, and without disturbing sibling auto-hidden panels. | Calls `Close()`, removing the document tab. |
| `UnresolvedContentHandling.Hide` | Calls `ParkInHidden()` *(Fork-only API on `ISerializableLayoutAnchorable`)*, clearing `IsDetached` and parking the item in `LayoutRoot.Hidden` alongside `PreviousContainerId` and `PreviousContainerIndex` without altering `IsSelected` or `IsActive`. | Always removed (`Close()`); documents have no hidden state, and empty `LayoutDocumentFloatingWindow` containers are pruned automatically. |

```csharp
using System;
using System.Linq;
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.Serializer.Xml;

namespace MySerializationSamples
{
    public static class DeferredPluginParkingSample
    {
        public static void ConfigurePluginParking(
            XmlLayoutSerializer serializer,
            Func<string?, object?> resolveBuiltIn)
        {
            serializer.UnresolvedContentHandling = UnresolvedContentHandling.Remove;

            serializer.LayoutSerializationCallback += (_, args) =>
            {
                if (args.Content != null)
                {
                    return;
                }

                var builtIn = resolveBuiltIn(args.Model.ContentId);
                if (builtIn != null)
                {
                    args.Content = builtIn;
                }
                else if (args.Model.ContentId?.StartsWith("plugin:", StringComparison.Ordinal) == true)
                {
                    // Park known deferred plugin tool windows in LayoutRoot.Hidden:
                    args.UnresolvedContentHandling = UnresolvedContentHandling.Hide;
                }
            };
        }

        public static void ActivateParkedPlugin(DockingManager dockManager, object pluginViewModel)
        {
            var parked = dockManager.Layout.Hidden.FirstOrDefault(a => a.ContentId == "plugin:profiler");
            if (parked != null)
            {
                parked.Content = pluginViewModel;
                parked.Show();
            }
        }
    }
}
```

{: .note }
> `ActivateParkedPlugin` applies to classic `DockingManager` setups that assign `Title`, `CanClose`, etc. directly on `parked` rather than relying on `{Binding Model.*}` setters in `LayoutItemContainerStyle` (`LayoutItem.Model` is captured when the layout item is attached at deserialization, while `parked.Content` is still `null`). On `ToggleDockingManager`, `Show()` alone does not create a sidebar `ToggleDockButton` for an anchorable restored from `LayoutRoot.Hidden` (see [KQ-13](../api-reference/known-engine-quirks.md#kq-13)).

---

## MVVM Serialization (`Caliburn.Micro` & `AvalonDox.Mvvm`)

{: .warning }
> **Mandatory `ContentId="{Binding Model.Id}"` in Container Styles:**
> - `LayoutSyncBridge` (`DockLayout`) **never** copies `IDockable.Id` to `LayoutContent.ContentId`. Only `ToggleDockingManager`'s `ToggleLayoutStrategy` copies `IToolbox.Id`—and **only** for `IToolbox` anchorables!
> - Without `<Setter Property="ContentId" Value="{Binding Model.Id}" />` on `LayoutDocumentItem` (and on `LayoutAnchorableItem` for classic `DockingManager`), serialized documents have **no `ContentId`**. On restore, `FixupLayout` closes them, and `DockingManager.AttachDocumentsSource` re-inserts open ViewModels at default positions—silently discarding their saved splits and tab order!

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <Style x:Key="ToolItemStyle" TargetType="{x:Type avalonDox:LayoutAnchorableItem}">
        <Setter Property="Title" Value="{Binding Model.Title}" />
        <Setter Property="ContentId" Value="{Binding Model.Id}" />
        <Setter Property="CanClose" Value="{Binding Model.CanClose}" />
    </Style>

    <Style x:Key="DocumentItemStyle" TargetType="{x:Type avalonDox:LayoutDocumentItem}">
        <Setter Property="Title" Value="{Binding Model.Title}" />
        <Setter Property="ContentId" Value="{Binding Model.Id}" />
        <Setter Property="CanClose" Value="{Binding Model.CanClose}" />
    </Style>
</ResourceDictionary>
```

### 1. Primary Path: Caliburn.Micro `6.0.15-beta`+ Conducted Shell

In a conducted Caliburn.Micro shell (`DockLayoutConductor<TDocument>`; see [Caliburn.Micro Integration, Sections 5 & 9](caliburn-micro.md#9-layout-persistence-and-ieventaggregator-lifecycle)):

1. **Adopt re-created documents without activating:** In `LayoutSerializationCallback`, call `shell.AdoptDocument(recreated)` (`Items.Add(recreated)`) so `IChild.Parent` points to the conductor (`CanCloseAsync` works!) and `IDocumentDock.VisibleDockables` stays synchronized. When `DockingManager` re-attaches `DocumentsSource` after the layout swap, items whose `Content` is already in `Layout` are skipped without creating duplicates.
2. **Save in `OnDeactivateAsync(close: true, ct)` *before* `base.OnDeactivateAsync`:** Deactivating a `Conductor` with `close: true` closes and removes every conducted document from `Items`—so serialize the layout **first**!

### 2. `ToggleDockingManager` + `IDockLayoutService` (`AvalonDox.Mvvm`)

```csharp
using System.IO;
using System.Linq;
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.Serializer.Xml;

namespace MySerializationSamples
{
    public static class MvvmLayoutRestoreSample
    {
        public static void LoadLayout(
            DockingManager dockManager,
            string path,
            IDockLayoutService layoutService)
        {
            if (!File.Exists(path))
            {
                return;
            }

            var serializer = new XmlLayoutSerializer(dockManager);
            serializer.LayoutSerializationCallback += (_, args) =>
            {
                if (args.Content != null)
                {
                    return;
                }

                var toolbox = layoutService.Anchorables
                    .OfType<IToolbox>()
                    .FirstOrDefault(t => t.Id == args.Model.ContentId);

                if (toolbox != null)
                {
                    args.Content = toolbox;
                    return;
                }

                var document = layoutService.Documents
                    .FirstOrDefault(d => d.Id == args.Model.ContentId);

                if (document != null)
                {
                    args.Content = document;
                }
            };

            serializer.Deserialize(path);
        }
    }
}
```

When `serializer.Deserialize(path)` runs **after `ToggleDockingManager` has loaded** (`IsLoaded == true`), `ToggleDockingManager.OnLayoutChanged` rebuilds all 6 `ToggleDockButtonBar` rails and re-opens every `LayoutAnchorable` that was docked in the saved XML (ignoring `IToolbox.IsOpenByDefault`).

{: .note }
> - **Sub-zone persistence ([KQ-12](../api-reference/known-engine-quirks.md#kq-12)):** Layout XML persists the anchor **side** (`LeftSide`, `RightSide`, `BottomSide`). Which sub-zone (`LeftTop` vs. `LeftBottom`, etc.) a toolbox occupies on bar rebuilds is read from `IToolbox.Zone`; persist `IToolbox.Zone` in app state if users relocate toolboxes between sub-zones on the same side.
> - **Source-binding suspension:** Every `Deserialize` call (both `DockLayout` and direct `DocumentsSource` / `AnchorablesSource` modes) sets `SuspendDocumentsSourceBinding = true` and `SuspendAnchorablesSourceBinding = true` and unconditionally resets **both** properties to `false` in `finally`.

---

## What Gets Serialized

### Preserved Layout State

- **Panel hierarchy & splits:** `LayoutPanel` orientations (`Horizontal` / `Vertical`), `CanDock`, nested pane groups, `LayoutRoot.Hidden`, and tab order within panes.
- **Dimensions:** `DockWidth`, `DockHeight`, `DockMinWidth`, `DockMinHeight`, `AutoHideWidth`, `AutoHideHeight`, `AutoHideMinWidth`, and `AutoHideMinHeight`.
- **Auto-hide state:** Side placement (`TopSide`, `RightSide`, `LeftSide`, `BottomSide`) and `LayoutAnchorGroup.PreviousContainerId`.
- **Floating & standalone detached windows:** `LayoutDocumentFloatingWindow` and `LayoutAnchorableFloatingWindow` trees, `FloatingLeft`/`Top`/`Width`/`Height`, `IsMaximized`, and `LayoutAnchorable.IsDetached` (clamped onto an active display if a secondary monitor was unplugged, or docked/cleared when `AllowFloatingWindows` / `AllowDetachedWindows` is `false`).
- **Selection & metadata:** `ContentId`, `Title`, `Description` (documents), `IsSelected`, `IsLastFocusedDocument`, `LastActivationTimeStamp`, `CanClose`, `CanFloat`, `CanHide` / `CanAutoHide` (anchorables), `CanDockAsTabbedDocument`, `CanMove`, `CanShowOnHover`, and `ShowHeader`.

### Not Preserved (Application State)

- **Live UI controls & ViewModels:** Reconnected via `LayoutSerializationCallback` (or reused from the pre-load layout).
- **Internal ViewModel state:** Unsaved editor text, scroll offsets, filter strings, or runtime `IToolbox.Zone` changes.
- **`IconSource` & `ToolTip`:** Supplied by your `LayoutItemContainerStyleSelector` or `DataTemplate` when the view attaches.

---

## Architecture: DTO-Based Serialization & Extension Points

**Source:** `source/Components/AvalonDox.Core/Serialization/LayoutSerializerBase.cs`, `source/Components/AvalonDox/Serialization/LayoutDtoMapper.cs`, `source/Components/AvalonDox.Core/Serialization/Dto/LayoutRootDto.cs`

```text
Save:  LayoutRoot ──► LayoutDtoMapper.ToDto() ──► LayoutRootDto ──► Serializer.SerializeCore() ──► Stream / File
Load:  Stream / File ──► Serializer.DeserializeCore() ──► LayoutRootDto ──► LayoutDtoMapper.FromDto() ──► FixupLayout() ──► LayoutRoot
```

Key extension points on `AvalonDox.Core.LayoutSerializerBase`:
- **`public IDockingManager Manager { get; }`** — target docking manager passed at construction.
- **`protected abstract void SerializeCore(Stream, LayoutRootDto)` / `protected abstract LayoutRootDto DeserializeCore(Stream)`** — override in custom binary/YAML/SQLite serializers.
- **`protected virtual void FixupLayout(ISerializableLayoutRoot layout)`** — virtual post-DTO fixup hook (relinks `PreviousContainer`, runs `LayoutSerializationCallback`, applies `UnresolvedContentHandling`, and calls `CollectGarbage()`).
- **`ILayoutDtoMapper`** — implemented in WPF by `AvalonDox.Serialization.LayoutDtoMapper` and exposed explicitly via `ISerializableDockingManager.DtoMapper` (built-in, not replaceable via DI).

### Complete DTO Class Hierarchy (`AvalonDox.Core.Serialization.Dto`)

All 17 DTO classes live in `AvalonDox.Core.Serialization.Dto` (`AvalonDox.Core`):

| DTO Class | Kind | Base Class | XML Element | Maps To / Purpose |
|:----------|:-----|:-----------|:------------|:------------------|
| `LayoutElementDto` | `abstract` | `object` | — | Root base class for all serialization DTOs |
| `LayoutGroupDto` | `abstract` | `LayoutElementDto` | — | Base class for layout container groups |
| `LayoutPositionableGroupDto` | `abstract` | `LayoutGroupDto` | *(polymorphic base)* | Base carrying `DockWidth`, `DockHeight`, `DockMin*`, `Floating*`, and `IsMaximized` |
| `LayoutContentDto` | `abstract` | `LayoutElementDto` | *(polymorphic base)* | Base carrying `ContentId`, `Title`, `IsSelected`, `Floating*`, `Can*`, and `PreviousContainer*` |
| `LayoutFloatingWindowDto` | `abstract` | `LayoutElementDto` | *(polymorphic base)* | Base class for document and anchorable floating window DTOs |
| `LayoutRootDto` | `class` | `LayoutElementDto` | `<LayoutRoot>` | Root container (`RootPanel`, `TopSide`, `RightSide`, `LeftSide`, `BottomSide`, `FloatingWindows`, `Hidden`) |
| `LayoutPanelDto` | `class` | `LayoutPositionableGroupDto` | `<LayoutPanel>` | Split container (`Orientation`, `CanDock`, `Children`) |
| `LayoutDocumentPaneGroupDto` | `class` | `LayoutPositionableGroupDto` | `<LayoutDocumentPaneGroup>` | Splitter group of document panes (`Orientation`, `Children`) |
| `LayoutDocumentPaneDto` | `class` | `LayoutPositionableGroupDto` | `<LayoutDocumentPane>` | Tabbed document pane (`Id`, `ShowHeader`, `Children` of `LayoutContentDto`) |
| `LayoutAnchorablePaneGroupDto` | `class` | `LayoutPositionableGroupDto` | `<LayoutAnchorablePaneGroup>` | Splitter group of anchorable panes (`Orientation`, `Children`) |
| `LayoutAnchorablePaneDto` | `class` | `LayoutPositionableGroupDto` | `<LayoutAnchorablePane>` | Tool window pane (`Id`, `Name`, `Children` of `LayoutAnchorableDto`) |
| `LayoutDocumentDto` | `class` | `LayoutContentDto` | `<LayoutDocument>` | Individual document (`Description`, `CanMove`; `CanClose` defaults to `true`) |
| `LayoutAnchorableDto` | `class` | `LayoutContentDto` | `<LayoutAnchorable>` | Individual tool window (`CanHide`, `CanAutoHide`, `AutoHide*`, `CanDockAsTabbedDocument`, `CanMove`, `IsDetached`; `CanClose` defaults to `false`) |
| `LayoutDocumentFloatingWindowDto` | `class` | `LayoutFloatingWindowDto` | `<LayoutDocumentFloatingWindow>` | Floating window hosting a `LayoutDocumentPaneGroupDto` (`RootPanel`) |
| `LayoutAnchorableFloatingWindowDto` | `class` | `LayoutFloatingWindowDto` | `<LayoutAnchorableFloatingWindow>` | Floating window hosting a `LayoutAnchorablePaneGroupDto` (`RootPanel`) |
| `LayoutAnchorSideDto` | `class` | `LayoutGroupDto` | `<TopSide>` / `<RightSide>` / `<LeftSide>` / `<BottomSide>` | Auto-hide border side containing `LayoutAnchorGroupDto` children |
| `LayoutAnchorGroupDto` | `class` | `LayoutGroupDto` | `<LayoutAnchorGroup>` | Auto-hide tab group (`Id`, `PreviousContainerId`, `Children` of `LayoutAnchorableDto`) |

### Implementing a Custom Serializer

```csharp
using System.IO;
using AvalonDox.Core;
using AvalonDox.Core.Serialization.Dto;

namespace MySerializationSamples
{
    public sealed class CustomDtoLayoutSerializer : LayoutSerializerBase
    {
        public CustomDtoLayoutSerializer(IDockingManager manager)
            : base(manager)
        {
        }

        protected override void SerializeCore(Stream stream, LayoutRootDto dto)
        {
            // Write LayoutRootDto to stream in your target format
        }

        protected override LayoutRootDto DeserializeCore(Stream stream)
        {
            // Parse LayoutRootDto from stream
            return new LayoutRootDto();
        }
    }
}
```

---

## Atomic Auto-Save on Exit & Defensive Restore on Startup

Because `Serialize(string filepath)` opens the destination with `File.Create` (truncating any existing file), write to a `.tmp` sibling first and swap atomically inside a `try`/`catch` block so disk errors never corrupt the saved layout or escape `OnClosing`:

```csharp
using System;
using System.IO;
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.Serializer.Xml;

namespace MySerializationSamples
{
    public static class SafeLayoutPersistence
    {
        public static string LayoutFilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MyApp",
            "layout.xml");

        public static void SaveAtomically(DockingManager dockManager)
        {
            try
            {
                if (Path.GetDirectoryName(LayoutFilePath) is { Length: > 0 } dir)
                {
                    Directory.CreateDirectory(dir);
                }

                string tempPath = LayoutFilePath + ".tmp";
                new XmlLayoutSerializer(dockManager).Serialize(tempPath);
                File.Copy(tempPath, LayoutFilePath, overwrite: true);
                File.Delete(tempPath);
            }
            catch (Exception)
            {
                // Never let layout I/O prevent application exit
            }
        }

        public static void RestoreSafely(
            DockingManager dockManager,
            EventHandler<LayoutSerializationCallbackEventArgs>? callback = null)
        {
            if (!File.Exists(LayoutFilePath))
            {
                return;
            }

            try
            {
                var serializer = new XmlLayoutSerializer(dockManager);
                if (callback != null)
                {
                    serializer.LayoutSerializationCallback += callback;
                }

                serializer.Deserialize(LayoutFilePath);
            }
            catch (Exception)
            {
                // Corrupt layout file — fall back to default layout
                try { File.Delete(LayoutFilePath); } catch { /* ignore cleanup failure */ }
            }
        }
    }
}
```

---

## Related Documentation

- [Caliburn.Micro Integration](caliburn-micro.md#9-layout-persistence-and-ieventaggregator-lifecycle) — `AdoptDocument` and `OnDeactivateAsync(close: true, ct)` layout persistence.
- [Tutorial: Layout Persistence](../tutorials/layout-persistence.md) — Step-by-step walkthrough covering Caliburn.Micro + `ToggleDockingManager`, code-behind, classic MVVM, and reset snapshots.
- [ToggleDockingManager Guide](toggle-docking-manager.md) and [MVVM Guide](mvvm.md).
- [Core & MVVM API Reference](../api-reference/core-and-mvvm.md) and [Breaking Changes](../migration/breaking-changes.md).
