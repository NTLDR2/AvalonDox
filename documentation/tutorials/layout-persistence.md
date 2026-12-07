---
title: "Tutorial: Layout Persistence"
layout: default
parent: Tutorials
nav_order: 2
description: "Save and restore AvalonDox v5 layouts with XmlLayoutSerializer across Caliburn.Micro 6.0.15-beta + ToggleDockingManager, code-behind, and classic MVVM."
---

# Tutorial: Layout Persistence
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

In this tutorial you will add reliable XML layout persistence to an AvalonDox v5 application so panel sizes, splits, floating windows, standalone detached windows, and sidebar states are saved on exit and restored on startup.
{: .fs-6 .fw-300 }

## Table of Contents
{: .no_toc .text-delta }

1. TOC
{:toc}

---

## What You'll Build

- **Part 1:** Basic code-behind persistence for XAML-defined `DockingManager` layouts (with and without `LayoutSerializationCallback`)
- **Part 2A:** Modern v5 Caliburn.Micro `6.0.15-beta` persistence for `ToggleDockingManager` + `DockLayoutConductor` (continuing directly from [Tutorial: Build an MVVM IDE](mvvm-ide.md))
- **Part 2B:** Classic MVVM persistence (`DocumentsSource` + `AnchorablesSource`) with Caliburn.Micro actions
- **Part 3–5:** Detached/floating window behavior, runtime **Reset Layout** snapshots, and atomic error recovery

---

## Prerequisites

Start from the [Canonical Consumer Project](../getting-started/installation.md#canonical-consumer-project) (`<TargetFramework>net48</TargetFramework>`, `<UseWPF>true</UseWPF>`, `<LangVersion>12</LangVersion>`, `<Nullable>enable</Nullable>`, `<ImplicitUsings>disable</ImplicitUsings>`; never install `Dirkster.AvalonDock*` from nuget.org):

- **Part 1 (Code-Behind):** `AvalonDox` + `AvalonDox.Serializer.Xml` (`AvalonDox.Core` flows transitively)
- **Part 2A & Part 2B (Caliburn.Micro + MVVM):** also add `AvalonDox.Mvvm` and `Caliburn.Micro` `6.0.15-beta`

```xml
<PropertyGroup>
  <WarningsAsErrors>$(WarningsAsErrors);CS0612;CS0618;CS0672</WarningsAsErrors>
</PropertyGroup>

<ItemGroup>
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox\AvalonDox.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Serializer.Xml\AvalonDox.Serializer.Xml.csproj" />
  <!-- Parts 2A and 2B -->
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Mvvm\AvalonDox.Mvvm.csproj" />
  <PackageReference Include="Caliburn.Micro" Version="6.0.15-beta" />
</ItemGroup>
```

---

## Part 1: Basic Layout Persistence (Code-Behind)

When panels are declared directly in XAML with `ContentId` attributes (or named child `FrameworkElement`s, whose `Name` seeds `ContentId`), `LayoutSerializerBase.FixupLayout` automatically reuses existing `Content`, `IconSource`, and anchorable `Title` from the pre-load layout—**even with no `LayoutSerializationCallback` attached**. Attach `LayoutSerializationCallback` only when you need to instantiate dynamic controls on demand or opt deferred plugin panels into `UnresolvedContentHandling.Hide`.

### Complete Code-Behind Window (`Part1Window.xaml` & `Part1Window.xaml.cs`)

```xml
<Window x:Class="LayoutPersistenceDemo.Part1Window"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        Title="Part 1 — Code-Behind Persistence" Width="900" Height="600">

    <avalonDox:DockingManager x:Name="dockManager" Loaded="OnDockManagerLoaded">
        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel Orientation="Horizontal">
                <avalonDox:LayoutAnchorablePane DockWidth="220">
                    <avalonDox:LayoutAnchorable Title="Explorer" ContentId="explorer">
                        <TreeView />
                    </avalonDox:LayoutAnchorable>
                </avalonDox:LayoutAnchorablePane>
                <avalonDox:LayoutDocumentPane>
                    <avalonDox:LayoutDocument Title="Welcome" ContentId="welcome">
                        <TextBox Text="Drag or split panels, then close and reopen!" />
                    </avalonDox:LayoutDocument>
                </avalonDox:LayoutDocumentPane>
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</Window>
```

```csharp
using System;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using AvalonDox.Core;
using AvalonDox.Serializer.Xml;

namespace LayoutPersistenceDemo;

public partial class Part1Window : Window
{
    private static string LayoutFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "LayoutPersistenceDemo",
        "part1-layout.xml");

    public Part1Window()
    {
        InitializeComponent();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        SaveAtomically(LayoutFilePath);
        base.OnClosing(e);
    }

    private void OnDockManagerLoaded(object sender, RoutedEventArgs e)
    {
        if (!File.Exists(LayoutFilePath))
        {
            return;
        }

        var serializer = new XmlLayoutSerializer(dockManager);
        serializer.LayoutSerializationCallback += (_, args) =>
        {
            // args.Content is pre-seeded from any matching ContentId already in dockManager.Layout:
            if (args.Content != null)
            {
                return;
            }

            args.Content = ResolveDynamicControl(args.Model.ContentId);
        };

        serializer.Deserialize(LayoutFilePath);
    }

    private void SaveAtomically(string filePath)
    {
        if (Path.GetDirectoryName(filePath) is { Length: > 0 } directory)
        {
            Directory.CreateDirectory(directory);
        }

        string tempPath = filePath + ".tmp";
        new XmlLayoutSerializer(dockManager).Serialize(tempPath);
        File.Copy(tempPath, filePath, overwrite: true);
        File.Delete(tempPath);
    }

    private static object? ResolveDynamicControl(string? contentId) => contentId switch
    {
        "dynamic-output" => new TextBox { IsReadOnly = true, Text = "Restored dynamic panel" },
        _ => null // Unresolved items are dropped cleanly
    };
}
```

{: .important }
> **Pre-seeding & `UnresolvedContentHandling`:**
> - `args.Content` starts pre-populated with any matching item's `Content` from the current layout (not `null`).
> - When `args.Content` and `args.Model.Content` remain `null`, `UnresolvedContentHandling.Remove` (default) calls `RemoveFromLayout()` on anchorables and `Close()` on documents. Setting `UnresolvedContentHandling.Hide` parks unresolved **anchorables** in `dockManager.Layout.Hidden` (`ParkInHidden()`); unresolved **documents** are always closed (`Close()`), and per-item `Hide` is ignored for documents.

---

## Part 2A: Modern v5 MVVM (`ToggleDockingManager` + Caliburn.Micro `6.0.15-beta`)

Continuing directly from **`MvvmIdeApp`** in [Tutorial: Build an MVVM IDE](mvvm-ide.md) (`ShellView`, `ShellViewModel : DockLayoutConductor<EditorTabViewModel>`, and `EditorTabViewModel`), let's add automatic startup restore, pre-deactivation auto-save, and an instant in-memory **Reset Layout** command.

### Step 1: Make `ContentId="{Binding Model.Id}"` Mandatory in `PanesStyleSelector`

{: .warning }
> **`LayoutSyncBridge` does NOT copy `IDockable.Id` to `ContentId`:** Only `ToggleDockingManager`'s `ToggleLayoutStrategy.BeforeInsertAnchorable` copies `IToolbox.Id`—and **only** for `IToolbox` anchorables! Documents (and all items on classic `DockingManager`) serialize with an **empty `ContentId`** unless `<Setter Property="ContentId" Value="{Binding Model.Id}" />` is present in `PanesStyleSelector`. Without that setter, `FixupLayout` closes every document on restore!

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <Style x:Key="ToolboxItemStyle" TargetType="{x:Type avalonDox:LayoutAnchorableItem}">
        <Setter Property="Title" Value="{Binding Model.Title}" />
        <Setter Property="ContentId" Value="{Binding Model.Id}" />
        <Setter Property="CanClose" Value="{Binding Model.CanClose}" />
        <Setter Property="CanFloat" Value="{Binding Model.CanFloat}" />
    </Style>

    <Style x:Key="DocumentItemStyle" TargetType="{x:Type avalonDox:LayoutDocumentItem}">
        <Setter Property="Title" Value="{Binding Model.Title}" />
        <Setter Property="ContentId" Value="{Binding Model.Id}" />
        <Setter Property="ToolTip" Value="{Binding Model.ToolTip}" />
        <Setter Property="CanClose" Value="{Binding Model.CanClose}" />
        <Setter Property="CanFloat" Value="{Binding Model.CanFloat}" />
    </Style>
</ResourceDictionary>
```

### Step 2: Save Before Conductor Deactivation & Restore After `Loaded`

In a conducted Caliburn.Micro shell, two ordering rules matter:
1. **Save *before* `base.OnDeactivateAsync(close: true, ct)`:** Deactivating a `Conductor` with `close: true` closes and removes every open `EditorTabViewModel` from `Items` (and therefore from `dockManager`!). Expose a `SavingLayout` hook on `ShellViewModel` inside `OnDeactivateAsync` before calling `await base.OnDeactivateAsync(close, cancellationToken)`.
2. **Subscribe to `dockManager.Loaded` (never `Window.Loaded`):** In WPF, `Window.Loaded` fires **before** child `ToggleDockingManager.Loaded` (`ToggleDockingManager_Loaded`), which runs `SetupToggleDockButtonBars()` and `ApplyInitialToolboxState()`. Subscribing to `dockManager.Loaded` ensures `ToggleDockingManager`'s constructor-registered `Loaded` handler runs first—so your in-memory reset snapshot captures default-open toolboxes (`IsOpenByDefault == true`) and `ApplyInitialToolboxState()` never runs afterwards to overwrite the user's restored saved layout!

Add the `SavingLayout` hook to `ShellViewModel` (for example in `ViewModels/ShellViewModel.Persistence.cs` alongside `MvvmIdeApp`'s `partial class ShellViewModel`):

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MvvmIdeApp.ViewModels;

public partial class ShellViewModel
{
    public event Action? SavingLayout;

    protected override async Task OnDeactivateAsync(
        bool close,
        CancellationToken cancellationToken)
    {
        if (close)
        {
            // Fires while conducted EditorTabViewModel tabs are still open in dockManager:
            SavingLayout?.Invoke();
        }

        await base.OnDeactivateAsync(close, cancellationToken);
    }
}
```

Then replace `Views/ShellView.xaml.cs` in `MvvmIdeApp` (optionally adding `<MenuItem Header="Reset Layout" Click="OnResetLayout" Foreground="Black" />` to the `_Layout` menu in `Views/ShellView.xaml`) to wire `dockManager.Loaded`, `SavingLayout`, and **Reset Layout**:

```csharp
using System;
using System.IO;
using System.Linq;
using System.Windows;
using AvalonDox.Core;
using AvalonDox.Serializer.Xml;
using MvvmIdeApp.ViewModels;

namespace MvvmIdeApp.Views;

public partial class ShellView : Window
{
    private MemoryStream? _defaultLayoutSnapshot;
    private bool _persistenceInitialized;

    private static string LayoutFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "MvvmIdeApp",
        "ToggleDockLayout.xml");

    public ShellView()
    {
        InitializeComponent();

        // Subscribe to dockManager.Loaded (NOT Window.Loaded) so ToggleDockingManager's own
        // constructor-registered Loaded handler (ApplyInitialToolboxState) runs first:
        dockManager.Loaded += OnDockManagerLoaded;
        Closed += (_, _) => _defaultLayoutSnapshot?.Dispose();
    }

    private void OnDockManagerLoaded(object sender, RoutedEventArgs e)
    {
        if (_persistenceInitialized || DataContext is not ShellViewModel vm)
        {
            return;
        }

        _persistenceInitialized = true;
        vm.SavingLayout += () => SaveLayoutAtomically(LayoutFilePath);

        // 1. Capture the post-ApplyInitialToolboxState layout in memory so "Reset Layout" works instantly:
        _defaultLayoutSnapshot = new MemoryStream();
        new XmlLayoutSerializer(dockManager).Serialize(_defaultLayoutSnapshot);

        // 2. Restore the user's saved layout (after ToggleDockingManager_Loaded has already run):
        LoadLayoutFromFile(LayoutFilePath, vm);
    }

    private void OnSaveLayout(object sender, RoutedEventArgs e)
        => SaveLayoutAtomically(LayoutFilePath);

    private void OnLoadLayout(object sender, RoutedEventArgs e)
    {
        if (DataContext is ShellViewModel vm)
        {
            LoadLayoutFromFile(LayoutFilePath, vm);
        }
    }

    public void OnResetLayout(object sender, RoutedEventArgs e)
    {
        if (_defaultLayoutSnapshot == null || DataContext is not ShellViewModel vm)
        {
            return;
        }

        _defaultLayoutSnapshot.Position = 0;
        CreateConfiguredSerializer(vm, reopenClosedFiles: false).Deserialize(_defaultLayoutSnapshot);

        if (File.Exists(LayoutFilePath))
        {
            File.Delete(LayoutFilePath);
        }
    }

    private void OnExit(object sender, RoutedEventArgs e) => Close();

    private void SaveLayoutAtomically(string path)
    {
        try
        {
            if (Path.GetDirectoryName(path) is { Length: > 0 } dir)
            {
                Directory.CreateDirectory(dir);
            }

            string tempPath = path + ".tmp";
            new XmlLayoutSerializer(dockManager).Serialize(tempPath);
            File.Copy(tempPath, path, overwrite: true);
            File.Delete(tempPath);
        }
        catch (Exception)
        {
            // Never block shutdown on layout I/O failure
        }
    }

    private void LoadLayoutFromFile(string path, ShellViewModel vm)
    {
        if (!File.Exists(path))
        {
            return;
        }

        try
        {
            CreateConfiguredSerializer(vm, reopenClosedFiles: true).Deserialize(path);
        }
        catch (Exception)
        {
            try { File.Delete(path); } catch { /* ignore */ }
        }
    }

    private XmlLayoutSerializer CreateConfiguredSerializer(ShellViewModel vm, bool reopenClosedFiles)
    {
        var serializer = new XmlLayoutSerializer(dockManager);

        serializer.LayoutSerializationCallback += (_, args) =>
        {
            var contentId = args.Model.ContentId;
            if (string.IsNullOrEmpty(contentId))
            {
                args.Content = null;
                return;
            }

            // 1. Registered IToolbox singletons:
            var toolbox = vm.LayoutService.Anchorables
                .OfType<IToolbox>()
                .FirstOrDefault(t => t.Id == contentId);
            if (toolbox != null)
            {
                args.Content = toolbox;
                return;
            }

            // 2. Conducted documents already open in ShellViewModel.Items:
            var openDoc = vm.Items.FirstOrDefault(d => d.Id == contentId);
            if (openDoc != null)
            {
                args.Content = openDoc;
                return;
            }

            // 3. Re-create file-backed or virtual sample EditorTabViewModel tabs and adopt into Conductor.Items:
            if (reopenClosedFiles
                && (File.Exists(contentId) || vm.Explorer?.Files.Contains(contentId) == true))
            {
                var reopened = new EditorTabViewModel();
                reopened.LoadFile(contentId);
                vm.AdoptDocument(reopened);
                args.Content = reopened;
                return;
            }

            // Clear any pre-seeded content explicitly so unmatched items are dropped:
            args.Content = null;
        };

        return serializer;
    }
}
```

### Source Re-Import Behavior After `Deserialize`

When `serializer.Deserialize(...)` replaces `dockManager.Layout`, `DockingManager.OnLayoutChanged` re-attaches `DocumentsSource` and `AnchorablesSource` (including the internal collections driven by `DockLayout`). Any ViewModel still present in `ShellViewModel.Items` or `LayoutService.Anchorables` that was **not** in the XML file is automatically re-inserted into the layout at its default position (while items already matched in the XML are skipped without duplication). Remove a ViewModel from `Items` before `Deserialize` if you do not want it re-imported.

---

## Part 2B: Classic MVVM (`DocumentsSource` + `AnchorablesSource`)

If your application binds `DocumentsSource` and `AnchorablesSource` directly on classic `DockingManager` without `DockLayout`, use Caliburn.Micro's `Screen` and `cal:Message.Attach` actions (no hand-written `ICommand` class required):

```csharp
using System;
using System.Collections.ObjectModel;
using System.IO;
using AvalonDox.Mvvm;
using Caliburn.Micro;

namespace ClassicMvvmPersistenceDemo
{
    public sealed class ClassicToolViewModel : Tool
    {
        public ClassicToolViewModel(string id, string title)
        {
            Id = id;
            Title = title;
            CanClose = false;
        }
    }

    public sealed class ClassicDocumentViewModel : Document
    {
        private string _text = string.Empty;

        public ClassicDocumentViewModel(string id, string title, string text = "")
        {
            Id = id;
            Title = title;
            _text = text;
        }

        public string Text
        {
            get => _text;
            set => SetProperty(ref _text, value);
        }
    }

    public sealed class WorkspaceViewModel : Screen
    {
        public static string LayoutFilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ClassicMvvmPersistenceDemo",
            "layout.xml");

        public ObservableCollection<ClassicToolViewModel> Tools { get; } =
        [
            new ClassicToolViewModel("explorer", "Solution Explorer"),
            new ClassicToolViewModel("properties", "Properties"),
            new ClassicToolViewModel("output", "Output")
        ];

        public ObservableCollection<ClassicDocumentViewModel> Documents { get; } =
        [
            new ClassicDocumentViewModel("welcome", "Welcome.md", "# Welcome")
        ];

        public Action<string>? SaveLayoutRequested { get; set; }
        public Action<string>? RestoreLayoutRequested { get; set; }

        // Wired in XAML via cal:Message.Attach="SaveLayout" and cal:Message.Attach="RestoreLayout":
        public void SaveLayout() => SaveLayoutRequested?.Invoke(LayoutFilePath);
        public void RestoreLayout() => RestoreLayoutRequested?.Invoke(LayoutFilePath);
    }
}
```

---

## Part 3: What Gets Serialized (Including Floating, Detached & Hidden State)

| Layout Feature | Persisted Details & Restore Behavior |
|:---------------|:-------------------------------------|
| **Docked panels & splits** | `LayoutPanel` orientations (`Horizontal` / `Vertical`), pane order, `DockWidth`, `DockHeight`, `DockMinWidth`, `DockMinHeight` |
| **Auto-hide rails & `Hidden`** | `TopSide`, `RightSide`, `LeftSide`, `BottomSide` groups, `LayoutRoot.Hidden` (used by `UnresolvedContentHandling.Hide`), `AutoHideWidth`/`Height`/`MinWidth`/`MinHeight`, and `PreviousContainerId` |
| **Floating windows** | `LayoutDocumentFloatingWindow` and `LayoutAnchorableFloatingWindow` hierarchies, `FloatingLeft`/`Top`/`Width`/`Height`, and `IsMaximized` (docked back via `DockAllFloatingWindows()` if `AllowFloatingWindows` is `false`). |
| **Standalone detached windows** | `LayoutAnchorable.IsDetached`, `FloatingLeft`/`Top`/`Width`/`Height` *(flushed onto the model when `DetachedAnchorableWindow` closes; copy live window bounds onto the model before `Serialize` if saving while still open)*, and `PreviousContainerId`/`Index` (reopened in `DetachedAnchorableWindow`—centered via `CenterScreen` if off-screen—when `AllowDetachedWindows` is `true`, or cleared when `false`). |
| **Selection & flags** | Shared: `ContentId`, `Title`, `IsSelected`, `IsLastFocusedDocument`, `LastActivationTimeStamp`, `CanClose`, `CanFloat`, `CanMove`, `CanShowOnHover`. Pane-level: `ShowHeader` *(on `LayoutDocumentPane`)*, `Name` *(on `LayoutAnchorablePane`)*. Anchorable-only: `CanHide`, `CanAutoHide`, `CanDockAsTabbedDocument`. Document-only: `Description`. |

---

## Part 4: Reset to Default Layout from an Embedded Resource

In addition to the in-memory startup `MemoryStream` snapshot shown in Part 2A, you can ship a curated `DefaultLayout.xml` as `<EmbeddedResource Include="Resources\DefaultLayout.xml" />`:

```csharp
using System.Reflection;
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.Serializer.Xml;

namespace LayoutPersistenceDemo
{
    public static class EmbeddedLayoutReset
    {
        public static void ResetFromEmbeddedResource(
            DockingManager dockManager,
            System.EventHandler<LayoutSerializationCallbackEventArgs> onLayoutCallback)
        {
            var assembly = Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream("LayoutPersistenceDemo.Resources.DefaultLayout.xml");
            if (stream == null)
            {
                return;
            }

            var serializer = new XmlLayoutSerializer(dockManager);
            serializer.LayoutSerializationCallback += onLayoutCallback;
            serializer.Deserialize(stream);
        }
    }
}
```

---

## Part 5: Defensive Error Handling & The `ContentId` Contract

Always wrap `Deserialize` in a `try`/`catch` block so truncated or user-edited XML files fall back cleanly to your default layout:

```csharp
using System;
using System.IO;
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.Serializer.Xml;

namespace LayoutPersistenceDemo
{
    public static class DefensiveRestoreHelper
    {
        public static void RestoreLayoutSafe(
            DockingManager dockManager,
            string path,
            EventHandler<LayoutSerializationCallbackEventArgs> onLayoutCallback)
        {
            if (!File.Exists(path))
            {
                return;
            }

            try
            {
                var serializer = new XmlLayoutSerializer(dockManager);
                serializer.LayoutSerializationCallback += onLayoutCallback;
                serializer.Deserialize(path);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Layout restore failed: {ex.Message}");
                try { File.Delete(path); } catch { /* ignore */ }
            }
        }
    }
}
```

### The `ContentId` / `IDockable.Id` Rules

1. **Unique identifiers:** Every dockable item must have a distinct `ContentId`.
2. **Stable tool IDs:** Use constant strings like `"Explorer"`, `"Search"`, or `"Output"`—never per-session `Guid.NewGuid()` values for singleton tools.
3. **Reopenable document IDs:** Use normalized file paths or document URIs so `LayoutSerializationCallback` can recreate closed documents and `AdoptDocument` them into `Conductor.Items`.
4. **Always bind `ContentId="{Binding Model.Id}"`:** Only `ToggleDockingManager`'s `ToggleLayoutStrategy` copies `IToolbox.Id` automatically; documents and classic `DockingManager` items require `<Setter Property="ContentId" Value="{Binding Model.Id}" />` in `PanesStyleSelector`.

---

## Next Steps

- Review the complete DTO hierarchy and `LayoutSerializerBase` hooks in [Layout Serialization Guide](../guides/serialization.md).
- Combine persistence with conducted documents and `CanCloseAsync` in [Caliburn.Micro Integration](../guides/caliburn-micro.md) and [Tutorial: Build an MVVM IDE](mvvm-ide.md).
- Add runtime theme switching in [Tutorial: Styling & Theming](styling-and-theming.md).
- Explore secondary `IServiceCollection` wiring in [Tutorial: Dependency Injection App](dependency-injection-app.md).
