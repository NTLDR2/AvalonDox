---
title: "Tutorial: MVVM IDE Application"
layout: default
parent: Tutorials
nav_order: 1
description: "Build a VS Code / Rider-style multi-document IDE using AvalonDox v5 ToggleDockingManager, AvalonDox.Mvvm, and modern async Caliburn.Micro 6.0.15-beta."
---

# Tutorial: Build an MVVM IDE Application (v5)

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

In this tutorial you will build a Visual Studio Code / JetBrains Rider-style multi-document IDE from scratch on `.NET Framework 4.8` (`net48`) using AvalonDox v5's `ToggleDockingManager`, `AvalonDox.Mvvm` (`IDockLayoutService` + `SideToggleManager`), and **Caliburn.Micro `6.0.15-beta`** (`BootstrapperBase`, `SimpleContainer`, `Conductor<T>.Collection.OneActive`, `OnInitializedAsync`, `CanCloseAsync`, and action conventions—zero `ICommand` boilerplate and zero Microsoft OOB BCL dependencies).

![MVVM IDE Application Preview](../images/AvalonDoxCodeApp_Dark_Welcome.png)

{: .tip }
> Prefer the secondary `Microsoft.Extensions.DependencyInjection` (`AddDockLayoutService`) container path with pure `AvalonDox.Mvvm` base classes? See [Tutorial: Dependency Injection App](dependency-injection-app.md).

---

## What You'll Build

- **6-zone sidebar toggle bars** with keyboard shortcuts (`Ctrl+Shift+E`, `Ctrl+Shift+F`, `Ctrl+Shift+U`)
- **Conducted editor tabs** (`DockLayoutConductor<EditorTabViewModel>`) with `OnInitializedAsync`, dirty `*` title indicator, `Ctrl+S` save shortcut, and async **`CanCloseAsync`** prompts routed through `DocumentCloseBehavior`
- **Explorer (`LeftTop`), Search (`LeftTop`), and Output (`BottomLeft`) toolboxes** sharing zones exclusively per bar and simultaneously across bars
- **Workspace sidebar toggles** — top-right toolbar buttons and `_View` menu items wired via `cal:Message.Attach` and `SideToggleManager`
- **Single-instance view hosting** — one implicit `<ContentControl cal:View.Model="{Binding}" IsTabStop="False" />` `DataTemplate` in `App.xaml` supporting docked panes, tear-off floating windows, and standalone `DetachedAnchorableWindow`s
- **XML layout save & restore** — preserves panel sides, sizes, open toolboxes, and conducted documents across sessions *(see [KQ-12](../api-reference/known-engine-quirks.md#kq-12) for persisting runtime sub-zone moves)*

---

## Prerequisites

- Windows with the **.NET 8.0 SDK** and the **.NET Framework 4.8 Developer Pack**

Use the same folder layout as the [Quick Start](../getting-started/quick-start.md): the repository vendored under `vendor/AvalonDox` and the app under `src/`, so the canonical `AvalonDoxComponents` path (`..\..\vendor\AvalonDox\source\Components\`) resolves.

```powershell
mkdir MvvmIdeSolution
cd MvvmIdeSolution
git init
git submodule add https://github.com/NTLDR2/AvalonDox.git vendor/AvalonDox
dotnet new wpf -n MvvmIdeApp -o src/MvvmIdeApp
```

Replace the generated `src/MvvmIdeApp/MvvmIdeApp.csproj` with the [Canonical Consumer Project](../getting-started/installation.md#canonical-consumer-project) (`net48`, `LangVersion` 12, `Nullable` enabled; keep `<RootNamespace>` and `<AssemblyName>` at `MvvmIdeApp` so Caliburn.Micro's `ViewModels` ↔ `Views` conventions match), enforcing `CS0612`/`CS0618`/`CS0672` as errors:

```xml
<PropertyGroup>
  <WarningsAsErrors>$(WarningsAsErrors);CS0612;CS0618;CS0672</WarningsAsErrors>
</PropertyGroup>

<ItemGroup>
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox\AvalonDox.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Mvvm\AvalonDox.Mvvm.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Serializer.Xml\AvalonDox.Serializer.Xml.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type3New\AvalonDox.Themes.Type3New.csproj" />
  <PackageReference Include="Caliburn.Micro" Version="6.0.15-beta" />
</ItemGroup>
```

*(Delete the template's `MainWindow.xaml` and `MainWindow.xaml.cs`—Caliburn.Micro launches `Views/ShellView.xaml` via `DisplayRootViewForAsync<ShellViewModel>()`.)*

---

## How the Pieces Fit Together

```text
App.xaml (Application.Resources)
├── Bootstrapper                            ← SimpleContainer + DisplayRootViewForAsync<ShellViewModel>()
└── Implicit DataTemplate (DockableScreen)  ← resolves Views/*View via cal:View.Model="{Binding}" in all hosts

Bootstrapper.cs
├── RegisterToolbox<ExplorerViewModel>()    ← singleton under both T and IToolbox
├── RegisterToolbox<SearchViewModel>()
├── RegisterToolbox<OutputViewModel>()
├── new DockLayoutService(toolboxes)        ← builds IRootDock tree & registers IDockLayoutService
└── new SideToggleManager(layoutService)    ← registers SideToggleManager

ShellViewModel (: DockLayoutConductor<EditorTabViewModel>)
├── OnInitializedAsync(ct)                  ← opens README.md on first activation
├── OpenFileAsync(filePath)                 ← ActivateItemAsync(existing ?? newTab)
├── SaveActiveDocument / CanSaveActiveDocument
└── TogglePrimarySideBar / ToggleBottomPanel← wired via cal:Message.Attach (0 ICommand code)

Views/ShellView.xaml (ToggleDockingManager)
├── DockLayout="{Binding DockLayout}"       ← synchronizes IRootDock ↔ WPF layout
├── DocumentCloseBehavior                   ← cancels sync DocumentClosing & queues CloseItemAsync -> CanCloseAsync
└── PanesStyleSelector                      ← switches on container type; binds ContentId <- Model.Id
```

---

## Step 1: Add the Caliburn.Micro ↔ AvalonDox Seam Classes

Add the base `Screen` ↔ `IDockable` classes (`DockableScreen`, `ToolboxScreen`, `DocumentScreen`), the conductor (`DockLayoutConductor<TDocument>`), and the async close bridge (`DocumentCloseBehavior`). For architectural rationale on each class, see [Caliburn.Micro Integration](../guides/caliburn-micro.md).

**File: `Boilerplate/DockableScreen.cs`**

```csharp
using AvalonDox.Core;
using Caliburn.Micro;

namespace MvvmIdeApp.Boilerplate;

public abstract class DockableScreen : Screen, IDockable
{
    private string _id = string.Empty;
    private string _title = string.Empty;
    private object? _context;
    private IDockable? _owner;
    private IFactory? _factory;
    private bool _canClose = true;
    private bool _canPin = true;
    private bool _canFloat = true;
    private bool _canDrag = true;
    private bool _canDrop = true;
    private bool _isModified;
    private bool _isDockActive;
    private DockState _dockState = DockState.Docked;

    public string Id
    {
        get => _id;
        set => Set(ref _id, value ?? string.Empty);
    }

    public override string DisplayName
    {
        get => _title;
        set
        {
            if (Set(ref _title, value ?? string.Empty))
                NotifyOfPropertyChange(nameof(Title));
        }
    }

    public string Title
    {
        get => DisplayName;
        set => DisplayName = value;
    }

    public object? Context { get => _context; set => Set(ref _context, value); }
    public IDockable? Owner { get => _owner; set => Set(ref _owner, value); }
    public IFactory? Factory { get => _factory; set => Set(ref _factory, value); }
    public bool CanClose { get => _canClose; set => Set(ref _canClose, value); }
    public bool CanPin { get => _canPin; set => Set(ref _canPin, value); }
    public bool CanFloat { get => _canFloat; set => Set(ref _canFloat, value); }
    public bool CanDrag { get => _canDrag; set => Set(ref _canDrag, value); }
    public bool CanDrop { get => _canDrop; set => Set(ref _canDrop, value); }
    public bool IsModified { get => _isModified; set => Set(ref _isModified, value); }
    public DockState DockState { get => _dockState; set => Set(ref _dockState, value); }

    public bool IsDockActive
    {
        get => _isDockActive;
        private set => Set(ref _isDockActive, value);
    }

    bool IDockable.IsActive
    {
        get => _isDockActive;
        set => IsDockActive = value;
    }

    public virtual bool OnClose() => CanClose;
    public virtual void OnSelected() { }
}
```

**File: `Boilerplate/ToolboxScreen.cs` & `Boilerplate/DocumentScreen.cs`**

```csharp
using AvalonDox.Core;

namespace MvvmIdeApp.Boilerplate;

public abstract class ToolboxScreen : DockableScreen, IToolbox
{
    private string? _toolTipText;
    private DockZone _zone = DockZone.LeftTop;
    private string? _shortcut;
    private bool _isOpenByDefault;
    private bool _isOpen;
    private object? _icon;

    protected ToolboxScreen()
    {
        CanClose = false;
    }

    public string? ToolTipText { get => _toolTipText; set => Set(ref _toolTipText, value); }
    public DockZone Zone { get => _zone; set => Set(ref _zone, value); }
    public string? Shortcut { get => _shortcut; set => Set(ref _shortcut, value); }
    public bool IsOpenByDefault { get => _isOpenByDefault; set => Set(ref _isOpenByDefault, value); }
    public bool IsOpen { get => _isOpen; set => Set(ref _isOpen, value); }
    public object? Icon { get => _icon; set => Set(ref _icon, value); }
}

public abstract class DocumentScreen : DockableScreen
{
    private string _toolTip = string.Empty;

    public string ToolTip
    {
        get => _toolTip;
        set => Set(ref _toolTip, value ?? string.Empty);
    }
}
```

**File: `Boilerplate/DockLayoutConductor.cs`**

```csharp
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AvalonDox.Core;
using Caliburn.Micro;

namespace MvvmIdeApp.Boilerplate;

public abstract class DockLayoutConductor<TDocument> : Conductor<TDocument>.Collection.OneActive
    where TDocument : class, IDockable
{
    private readonly IList<IDockable> _documentDockables;
    private IDockable? _focusedDockable;
    private bool _syncingActive;

    protected DockLayoutConductor(IDockLayoutService dockService)
    {
        DockService = dockService ?? throw new ArgumentNullException(nameof(dockService));

        var docDock = DockService.Layout.VisibleDockables?
            .OfType<IDocumentDock>()
            .FirstOrDefault()
            ?? throw new InvalidOperationException("IDockLayoutService.Layout contains no IDocumentDock.");

        _documentDockables = docDock.VisibleDockables
            ?? throw new InvalidOperationException("IDocumentDock.VisibleDockables is null.");

        Items.CollectionChanged += OnItemsCollectionChanged;

        if (DockService.Layout is INotifyPropertyChanged rootNpc)
            rootNpc.PropertyChanged += OnRootDockPropertyChanged;
    }

    public IDockLayoutService LayoutService => DockService;
    protected IDockLayoutService DockService { get; }
    public IRootDock DockLayout => DockService.Layout;

    public void AdoptDocument(TDocument document)
    {
        if (document != null && !Items.Contains(document))
            Items.Add(document);
    }

    public override async Task ActivateItemAsync(TDocument item, CancellationToken cancellationToken = default)
    {
        await base.ActivateItemAsync(item, cancellationToken);

        if (!_syncingActive && item != null && !ReferenceEquals(DockService.ActiveDockable, item))
        {
            _syncingActive = true;
            try { DockService.ActiveDockable = item; }
            finally { _syncingActive = false; }
        }
    }

    protected override async Task ChangeActiveItemAsync(
        TDocument newItem,
        bool closePrevious,
        CancellationToken cancellationToken)
    {
        await base.ChangeActiveItemAsync(newItem, closePrevious, cancellationToken);

        if (!_syncingActive && newItem != null)
        {
            _syncingActive = true;
            try { DockService.ActiveDockable = newItem; }
            finally { _syncingActive = false; }
        }
    }

    private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add when e.NewItems != null:
                foreach (TDocument doc in e.NewItems)
                {
                    if (!_documentDockables.Contains(doc))
                        _documentDockables.Add(doc);
                }
                break;

            case NotifyCollectionChangedAction.Remove when e.OldItems != null:
                foreach (TDocument doc in e.OldItems)
                    _documentDockables.Remove(doc);
                break;

            case NotifyCollectionChangedAction.Replace:
                if (e.OldItems != null)
                {
                    foreach (TDocument doc in e.OldItems)
                        _documentDockables.Remove(doc);
                }
                if (e.NewItems != null)
                {
                    foreach (TDocument doc in e.NewItems)
                    {
                        if (!_documentDockables.Contains(doc))
                            _documentDockables.Add(doc);
                    }
                }
                break;

            case NotifyCollectionChangedAction.Reset:
                _documentDockables.Clear();
                foreach (var doc in Items)
                    _documentDockables.Add(doc);
                break;
        }
    }

    private async void OnRootDockPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(IRootDock.ActiveDockable))
            return;

        var active = DockService.ActiveDockable;
        if (!ReferenceEquals(_focusedDockable, active))
        {
            if (_focusedDockable != null)
                _focusedDockable.IsActive = false;

            _focusedDockable = active;

            if (active != null)
            {
                active.IsActive = true;
                active.OnSelected();
            }
        }

        if (!_syncingActive && active is TDocument doc && Items.Contains(doc) && !ReferenceEquals(ActiveItem, doc))
        {
            _syncingActive = true;
            try { await ActivateItemAsync(doc, CancellationToken.None); }
            finally { _syncingActive = false; }
        }
    }
}
```

**File: `Docking/DocumentCloseBehavior.cs`**

```csharp
using System.Threading;
using System.Threading.Tasks;
using AvalonDox;
using Caliburn.Micro;
using Microsoft.Xaml.Behaviors;

namespace MvvmIdeApp.Docking;

public sealed class DocumentCloseBehavior : Behavior<DockingManager>
{
    private Task _pendingCloseQueue = Task.CompletedTask;

    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.DocumentClosing += OnDocumentClosing;
    }

    protected override void OnDetaching()
    {
        AssociatedObject.DocumentClosing -= OnDocumentClosing;
        base.OnDetaching();
    }

    private void OnDocumentClosing(object? sender, DocumentClosingEventArgs e)
    {
        if (e.Document?.Content is not IChild { Parent: IConductor conductor } child)
            return;

        e.Cancel = true;
        _pendingCloseQueue = EnqueueCloseAsync(_pendingCloseQueue, conductor, child);
    }

    private static async Task EnqueueCloseAsync(Task previous, IConductor conductor, IChild child)
    {
        try { await previous; }
        catch { /* keep queue alive */ }

        await conductor.CloseItemAsync(child, CancellationToken.None);
    }
}
```

---

## Step 2: Create Toolbox & Document ViewModels

{: .note }
> Keep ViewModel and View class names aligned (`ViewModels.ExplorerViewModel` ↔ `Views.ExplorerView`) so Caliburn.Micro's `ViewLocator` resolves views automatically.

**File: `ViewModels/ExplorerViewModel.cs`**

```csharp
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using AvalonDox.Core;
using MvvmIdeApp.Boilerplate;

namespace MvvmIdeApp.ViewModels;

public sealed class ExplorerViewModel : ToolboxScreen
{
    private Func<string, Task> _openFileCallback = _ => Task.CompletedTask;
    private string? _selectedFile;

    public ObservableCollection<string> Files { get; } = new()
    {
        "Program.cs",
        "ShellView.xaml",
        "Bootstrapper.cs",
        "README.md"
    };

    public string? SelectedFile
    {
        get => _selectedFile;
        set
        {
            if (Set(ref _selectedFile, value))
                NotifyOfPropertyChange(nameof(CanOpenSelectedFile));
        }
    }

    public bool CanOpenSelectedFile => !string.IsNullOrEmpty(SelectedFile);

    public ExplorerViewModel()
    {
        Id = "Explorer";
        Title = "Explorer";
        ToolTipText = "Solution Explorer";
        Shortcut = "Ctrl+Shift+E";
        Zone = DockZone.LeftTop;
        IsOpenByDefault = true;
    }

    public void SetOpenFileCallback(Func<string, Task> callback) => _openFileCallback = callback;

    public Task OpenSelectedFile()
        => !string.IsNullOrEmpty(SelectedFile) ? _openFileCallback(SelectedFile!) : Task.CompletedTask;
}
```

**File: `ViewModels/SearchViewModel.cs` & `ViewModels/OutputViewModel.cs`**

```csharp
using AvalonDox.Core;
using MvvmIdeApp.Boilerplate;

namespace MvvmIdeApp.ViewModels;

public sealed class SearchViewModel : ToolboxScreen
{
    private string _searchText = string.Empty;

    public SearchViewModel()
    {
        Id = "Search";
        Title = "Search";
        ToolTipText = "Search in Files";
        Shortcut = "Ctrl+Shift+F";
        Zone = DockZone.LeftTop;
    }

    public string SearchText
    {
        get => _searchText;
        set => Set(ref _searchText, value);
    }
}

public sealed class OutputViewModel : ToolboxScreen
{
    private string _outputText = "Ready.\n";

    public OutputViewModel()
    {
        Id = "Output";
        Title = "Output";
        ToolTipText = "Output Log";
        Shortcut = "Ctrl+Shift+U";
        Zone = DockZone.BottomLeft;
        IsOpenByDefault = true;
    }

    public string OutputText
    {
        get => _outputText;
        set => Set(ref _outputText, value);
    }

    public void AppendLine(string text) => OutputText += text + "\n";
}
```

**File: `ViewModels/EditorTabViewModel.cs`**

`EditorTabViewModel` tracks dirty edits (`*` suffix on `Title`) and overrides `CanCloseAsync(CancellationToken)` so closing a modified tab prompts **Save / Don't Save / Cancel**:

```csharp
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using MvvmIdeApp.Boilerplate;

namespace MvvmIdeApp.ViewModels;

public sealed class EditorTabViewModel : DocumentScreen
{
    private string _baseName = string.Empty;
    private string _filePath = string.Empty;
    private string _content = string.Empty;
    private bool _suppressDirtyTracking;

    public string FilePath
    {
        get => _filePath;
        private set => Set(ref _filePath, value);
    }

    public string Content
    {
        get => _content;
        set
        {
            if (Set(ref _content, value) && !_suppressDirtyTracking && !IsModified)
            {
                IsModified = true;
                Title = _baseName + "*";
            }
        }
    }

    public void LoadFile(string path)
    {
        _suppressDirtyTracking = true;
        try
        {
            FilePath = path;
            _baseName = Path.GetFileName(path);
            Id = path;
            Title = _baseName;
            ToolTip = path;
            Content = File.Exists(path)
                ? File.ReadAllText(path)
                : $"// Sample content for {_baseName}\nnamespace MvvmIdeApp;\n";
            IsModified = false;
        }
        finally
        {
            _suppressDirtyTracking = false;
        }
    }

    public void Save()
    {
        if (!IsModified)
            return;

        // In a real editor, write Content to FilePath here.
        IsModified = false;
        Title = _baseName;
    }

    public override async Task<bool> CanCloseAsync(CancellationToken cancellationToken = default)
    {
        if (!IsModified)
            return true;

        await Task.Yield();
        var result = MessageBox.Show(
            $"Save changes to '{_baseName}' before closing?",
            "Unsaved Changes",
            MessageBoxButton.YesNoCancel,
            MessageBoxImage.Warning);

        if (result == MessageBoxResult.Yes)
        {
            Save();
            return true;
        }

        return result == MessageBoxResult.No;
    }
}
```

---

## Step 3: Create `ShellViewModel` (`DockLayoutConductor`)

`ShellViewModel` conducts `EditorTabViewModel` tabs, opens `README.md` inside `OnInitializedAsync(CancellationToken)` (never the obsolete `OnInitializeAsync`), tracks `CanSaveActiveDocument`, and exposes sidebar toggle actions:

**File: `ViewModels/ShellViewModel.cs`**

```csharp
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AvalonDox.Core;
using AvalonDox.Mvvm;
using MvvmIdeApp.Boilerplate;

namespace MvvmIdeApp.ViewModels;

public partial class ShellViewModel : DockLayoutConductor<EditorTabViewModel>
{
    private readonly SideToggleManager _sideToggle;
    private EditorTabViewModel? _watchedActiveItem;

    public ExplorerViewModel? Explorer => DockService.GetAnchorable<ExplorerViewModel>();
    public OutputViewModel? Output => DockService.GetAnchorable<OutputViewModel>();

    public bool CanSaveActiveDocument => ActiveItem is { IsModified: true };

    public ShellViewModel(IDockLayoutService dockService, SideToggleManager sideToggle)
        : base(dockService)
    {
        _sideToggle = sideToggle;
        DisplayName = "MVVM IDE — AvalonDox v5";

        Explorer?.SetOpenFileCallback(OpenFileAsync);
        Output?.AppendLine("IDE initialized via Caliburn.Micro SimpleContainer.");
    }

    protected override async Task OnInitializedAsync(CancellationToken cancellationToken)
    {
        await base.OnInitializedAsync(cancellationToken);
        await OpenFileAsync("README.md");
    }

    protected override async Task ChangeActiveItemAsync(
        EditorTabViewModel newItem,
        bool closePrevious,
        CancellationToken cancellationToken)
    {
        if (_watchedActiveItem != null)
            _watchedActiveItem.PropertyChanged -= OnActiveDocumentPropertyChanged;

        await base.ChangeActiveItemAsync(newItem, closePrevious, cancellationToken);

        _watchedActiveItem = ActiveItem;
        if (_watchedActiveItem != null)
            _watchedActiveItem.PropertyChanged += OnActiveDocumentPropertyChanged;

        NotifyOfPropertyChange(nameof(CanSaveActiveDocument));
    }

    public async Task OpenFileAsync(string filePath)
    {
        var existing = Items.FirstOrDefault(d => d.FilePath == filePath);
        if (existing != null)
        {
            await ActivateItemAsync(existing);
            return;
        }

        var tab = new EditorTabViewModel();
        tab.LoadFile(filePath);
        await ActivateItemAsync(tab);
        Output?.AppendLine($"Opened: {filePath}");
    }

    public void SaveActiveDocument()
    {
        if (ActiveItem is not { IsModified: true } doc)
            return;

        doc.Save();
        Output?.AppendLine($"Saved: {doc.FilePath}");
        NotifyOfPropertyChange(nameof(CanSaveActiveDocument));
    }

    public void TogglePrimarySideBar() => _sideToggle.Toggle(ToolboxSide.Left);

    public void ToggleBottomPanel() => _sideToggle.Toggle(ToolboxSide.Bottom);

    private void OnActiveDocumentPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EditorTabViewModel.IsModified))
            NotifyOfPropertyChange(nameof(CanSaveActiveDocument));
    }
}
```

---

## Step 4: Configure `Bootstrapper.cs` & `App.xaml`

{: .important }
> Remove `StartupUri` from `App.xaml`, place the implicit `DockableScreen` `DataTemplate` in `Application.Resources` (so top-level floating windows and `DetachedAnchorableWindow`s also resolve it), register `ShellView` as `.Singleton<ShellView>()` (never `PerRequest`), and forward `IToolbox` registrations via `RegisterHandler` so concrete lookups and `GetAllInstances(typeof(IToolbox))` share the same singleton instance.

**File: `App.xaml`**

```xml
<Application x:Class="MvvmIdeApp.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:boilerplate="clr-namespace:MvvmIdeApp.Boilerplate"
             xmlns:cal="http://caliburnmicro.com"
             xmlns:local="clr-namespace:MvvmIdeApp"
             ShutdownMode="OnMainWindowClose">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ResourceDictionary>
                    <local:Bootstrapper x:Key="Bootstrapper" />

                    <DataTemplate DataType="{x:Type boilerplate:DockableScreen}">
                        <ContentControl cal:View.Model="{Binding}" IsTabStop="False" />
                    </DataTemplate>
                </ResourceDictionary>
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

**File: `Bootstrapper.cs`**

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using AvalonDox.Core;
using AvalonDox.Mvvm;
using Caliburn.Micro;
using MvvmIdeApp.ViewModels;
using MvvmIdeApp.Views;

namespace MvvmIdeApp;

public sealed class Bootstrapper : BootstrapperBase
{
    private readonly SimpleContainer _container = new();

    public Bootstrapper() => Initialize();

    protected override void Configure()
    {
        _container.Instance(_container);
        _container
            .Singleton<IWindowManager, WindowManager>()
            .Singleton<IEventAggregator, EventAggregator>()
            .Singleton<ShellViewModel>()
            .Singleton<ShellView>();

        RegisterToolbox<ExplorerViewModel>();
        RegisterToolbox<SearchViewModel>();
        RegisterToolbox<OutputViewModel>();

        var toolboxes = _container.GetAllInstances(typeof(IToolbox)).Cast<IToolbox>().ToList();
        var layoutService = new DockLayoutService(toolboxes);
        _container.Instance<IDockLayoutService>(layoutService);
        _container.Instance(new SideToggleManager(layoutService));
    }

    protected override object GetInstance(Type service, string key) => _container.GetInstance(service, key);
    protected override IEnumerable<object> GetAllInstances(Type service) => _container.GetAllInstances(service);
    protected override void BuildUp(object instance) => _container.BuildUp(instance);

    protected override async void OnStartup(object sender, StartupEventArgs e)
        => await DisplayRootViewForAsync<ShellViewModel>();

    protected override void OnExit(object sender, EventArgs e)
    {
        foreach (var disposable in _container.GetAllInstances(typeof(IToolbox)).OfType<IDisposable>())
            disposable.Dispose();

        base.OnExit(sender, e);
    }

    private void RegisterToolbox<TToolbox>()
        where TToolbox : class, IToolbox
    {
        _container.Singleton<TToolbox>();
        _container.RegisterHandler(typeof(IToolbox), null, c => c.GetInstance(typeof(TToolbox), null));
    }
}
```

---

## Step 5: Create Child Views & `PanesStyleSelector`

Create `UserControl` views under `Views/` matching each ViewModel name (`Views/ExplorerView.xaml`, `Views/SearchView.xaml`, `Views/OutputView.xaml`, and `Views/EditorTabView.xaml`, each with its standard `InitializeComponent()` `.xaml.cs` code-behind):

**File: `Views/ExplorerView.xaml`**

```xml
<UserControl x:Class="MvvmIdeApp.Views.ExplorerView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <DockPanel Background="#252526" Margin="4">
        <Button x:Name="OpenSelectedFile"
                DockPanel.Dock="Bottom"
                Content="Open Selected File"
                Margin="4" Padding="6,4" />
        <ListBox x:Name="Files"
                 Background="#252526"
                 Foreground="#CCCCCC"
                 BorderThickness="0" />
    </DockPanel>
</UserControl>
```

**File: `Views/SearchView.xaml`, `Views/OutputView.xaml`, & `Views/EditorTabView.xaml`**

```xml
<!-- Views/SearchView.xaml -->
<UserControl x:Class="MvvmIdeApp.Views.SearchView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <StackPanel Background="#252526" Margin="8">
        <TextBlock Text="Find in Workspace:" Foreground="#CCCCCC" Margin="0,0,0,4" />
        <TextBox x:Name="SearchText" />
    </StackPanel>
</UserControl>
```

```xml
<!-- Views/OutputView.xaml -->
<UserControl x:Class="MvvmIdeApp.Views.OutputView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <TextBox x:Name="OutputText" IsReadOnly="True" AcceptsReturn="True"
             Background="#1E1E1E" Foreground="#CCCCCC" BorderThickness="0"
             FontFamily="Consolas" VerticalScrollBarVisibility="Auto" />
</UserControl>
```

```xml
<!-- Views/EditorTabView.xaml -->
<UserControl x:Class="MvvmIdeApp.Views.EditorTabView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <TextBox Text="{Binding Content, UpdateSourceTrigger=PropertyChanged}"
             AcceptsReturn="True" AcceptsTab="True"
             Background="#1E1E1E" Foreground="#D4D4D4" BorderThickness="0"
             FontFamily="Consolas" FontSize="13"
             VerticalScrollBarVisibility="Auto" HorizontalScrollBarVisibility="Auto" />
</UserControl>
```

And define `Views/PanesStyleSelector.cs` switching on the WPF container type (`LayoutAnchorableItem` vs. `LayoutDocumentItem`):

```csharp
using System.Windows;
using System.Windows.Controls;
using AvalonDox.Controls;

namespace MvvmIdeApp.Views;

public sealed class PanesStyleSelector : StyleSelector
{
    public Style? ToolboxStyle { get; set; }
    public Style? DocumentStyle { get; set; }

    public override Style? SelectStyle(object item, DependencyObject container)
    {
        return container switch
        {
            LayoutAnchorableItem => ToolboxStyle,
            LayoutDocumentItem => DocumentStyle,
            _ => base.SelectStyle(item, container)
        };
    }
}
```

---

## Step 6: Build `Views/ShellView.xaml` & `Views/ShellView.xaml.cs`

`ShellView.xaml` reuses the implicit `DockableScreen` `DataTemplate` registered in `App.xaml` (leaving `LayoutItemTemplate` unset), attaches `DocumentCloseBehavior` to `ToggleDockingManager`, places `Ctrl+S` on a zero-size leaf `FrameworkElement` (so `CanSaveActiveDocument == false` never disables `ShellView`), and includes top-right sidebar toggle buttons:

**File: `Views/ShellView.xaml`**

```xml
<Window x:Class="MvvmIdeApp.Views.ShellView"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        xmlns:cal="http://caliburnmicro.com"
        xmlns:docking="clr-namespace:MvvmIdeApp.Docking"
        xmlns:i="http://schemas.microsoft.com/xaml/behaviors"
        xmlns:views="clr-namespace:MvvmIdeApp.Views"
        Width="1050" Height="700"
        Background="#252729">

    <Window.Resources>
        <views:PanesStyleSelector x:Key="PanesStyleSelector">
            <views:PanesStyleSelector.ToolboxStyle>
                <Style TargetType="{x:Type avalonDox:LayoutAnchorableItem}">
                    <Setter Property="Title" Value="{Binding Model.Title}" />
                    <Setter Property="ContentId" Value="{Binding Model.Id}" />
                </Style>
            </views:PanesStyleSelector.ToolboxStyle>
            <views:PanesStyleSelector.DocumentStyle>
                <Style TargetType="{x:Type avalonDox:LayoutDocumentItem}">
                    <Setter Property="Title" Value="{Binding Model.Title}" />
                    <Setter Property="ToolTip" Value="{Binding Model.ToolTip}" />
                    <Setter Property="ContentId" Value="{Binding Model.Id}" />
                    <Setter Property="CanClose" Value="{Binding Model.CanClose}" />
                </Style>
            </views:PanesStyleSelector.DocumentStyle>
        </views:PanesStyleSelector>
    </Window.Resources>

    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto" />
            <RowDefinition Height="*" />
        </Grid.RowDefinitions>

        <!-- Zero-size leaf element so CanSaveActiveDocument never sets Window.IsEnabled = false -->
        <FrameworkElement Width="0" Height="0" Focusable="False" IsHitTestVisible="False">
            <i:Interaction.Triggers>
                <i:KeyTrigger Key="S" Modifiers="Control">
                    <cal:ActionMessage MethodName="SaveActiveDocument" />
                </i:KeyTrigger>
            </i:Interaction.Triggers>
        </FrameworkElement>

        <DockPanel Grid.Row="0" Background="#252729" LastChildFill="False">
            <Menu DockPanel.Dock="Left" Background="#252729" Foreground="#CCCCCC" Padding="4">
                <MenuItem Header="_File" Foreground="#CCCCCC">
                    <MenuItem Header="_Save" cal:Message.Attach="SaveActiveDocument" Foreground="Black" />
                    <Separator />
                    <MenuItem Header="E_xit" Click="OnExit" Foreground="Black" />
                </MenuItem>
                <MenuItem Header="_View" Foreground="#CCCCCC">
                    <MenuItem Header="Toggle Left Sidebar"
                              cal:Message.Attach="TogglePrimarySideBar"
                              Foreground="Black" />
                    <MenuItem Header="Toggle Bottom Panel"
                              cal:Message.Attach="ToggleBottomPanel"
                              Foreground="Black" />
                </MenuItem>
                <MenuItem Header="_Layout" Foreground="#CCCCCC">
                    <MenuItem Header="Save Layout" Click="OnSaveLayout" Foreground="Black" />
                    <MenuItem Header="Load Layout" Click="OnLoadLayout" Foreground="Black" />
                </MenuItem>
            </Menu>

            <!-- Top-right workspace sidebar toggle buttons -->
            <StackPanel DockPanel.Dock="Right" Orientation="Horizontal" Margin="4,2">
                <Button Content="Left Sidebar" Padding="8,2" Margin="2,0"
                        cal:Message.Attach="TogglePrimarySideBar" />
                <Button Content="Bottom Panel" Padding="8,2" Margin="2,0"
                        cal:Message.Attach="ToggleBottomPanel" />
            </StackPanel>
        </DockPanel>

        <avalonDox:ToggleDockingManager x:Name="dockManager" Grid.Row="1"
            Background="#252729"
            ButtonSize="28"
            DefaultDockWidth="260"
            DockLayout="{Binding DockLayout}"
            LayoutItemContainerStyleSelector="{StaticResource PanesStyleSelector}">

            <i:Interaction.Behaviors>
                <docking:DocumentCloseBehavior />
            </i:Interaction.Behaviors>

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
    </Grid>
</Window>
```

**File: `Views/ShellView.xaml.cs`**

```csharp
using System;
using System.IO;
using System.Linq;
using System.Windows;
using AvalonDox.Core;
using AvalonDox.Core.Serialization;
using AvalonDox.Serializer.Xml;
using MvvmIdeApp.ViewModels;

namespace MvvmIdeApp.Views;

public partial class ShellView : Window
{
    private static string LayoutFilePath =>
        Path.Combine(AppContext.BaseDirectory, "MvvmIdeLayout.xml");

    public ShellView()
    {
        InitializeComponent();
    }

    private void OnSaveLayout(object sender, RoutedEventArgs e)
        => new XmlLayoutSerializer(dockManager).Serialize(LayoutFilePath);

    private void OnLoadLayout(object sender, RoutedEventArgs e)
    {
        if (!File.Exists(LayoutFilePath) || DataContext is not ShellViewModel vm)
            return;

        var serializer = new XmlLayoutSerializer(dockManager);
        serializer.LayoutSerializationCallback += (_, args) =>
        {
            if (args.Content != null || string.IsNullOrEmpty(args.Model.ContentId))
                return;

            var toolbox = vm.LayoutService.Anchorables
                .OfType<IToolbox>()
                .FirstOrDefault(t => t.Id == args.Model.ContentId);

            if (toolbox != null)
            {
                args.Content = toolbox;
                return;
            }

            var existingDoc = vm.Items.FirstOrDefault(d => d.Id == args.Model.ContentId);
            if (existingDoc != null)
            {
                args.Content = existingDoc;
                return;
            }

            if (args.Model is not ISerializableLayoutDocument)
                return;

            var reopened = new EditorTabViewModel();
            reopened.LoadFile(args.Model.ContentId);
            vm.AdoptDocument(reopened);
            args.Content = reopened;
        };

        serializer.Deserialize(LayoutFilePath);
    }

    private void OnExit(object sender, RoutedEventArgs e) => Close();
}
```

Run your IDE:

```powershell
dotnet run --project src/MvvmIdeApp
```

---

## Adding Another Tool Panel in 3 Steps

1. **Define the ViewModel (`ViewModels/ProblemsViewModel.cs`):**
   ```csharp
   using AvalonDox.Core;
   using MvvmIdeApp.Boilerplate;

   namespace MvvmIdeApp.ViewModels;

   public sealed class ProblemsViewModel : ToolboxScreen
   {
       public ProblemsViewModel()
       {
           Id = "Problems";
           Title = "Problems";
           Shortcut = "Ctrl+Shift+M";
           Zone = DockZone.BottomRight;
       }
   }
   ```
2. **Register in `Bootstrapper.Configure()`:** Call `RegisterToolbox<ProblemsViewModel>();`.
3. **Add `Views/ProblemsView.xaml`:** Caliburn.Micro's `ViewLocator` automatically binds it via the implicit `DockableScreen` `DataTemplate` in `App.xaml`.

---

## Next Steps

- Deepen your understanding of async conductors, `IWindowManager` dialogs, and `IEventAggregator` in [Caliburn.Micro Integration](../guides/caliburn-micro.md).
- Add automatic startup restore, `OnDeactivateAsync` save, and **Reset Layout** snapshots in [Tutorial: Layout Persistence](layout-persistence.md).
- Add runtime theme switching across all 18 built-in themes in [Tutorial: Styling & Theming](styling-and-theming.md).
- Explore the secondary `IServiceCollection` path in [Tutorial: Dependency Injection App](dependency-injection-app.md).
- Companion repository sample *(optional)*: `source/AvalonDoxCodeApp`.
