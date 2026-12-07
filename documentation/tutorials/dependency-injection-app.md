---
title: "Tutorial: Dependency Injection App"
layout: default
parent: Tutorials
nav_order: 4
description: "Secondary container path: build and unit-test an AvalonDox v5 application with AddDockLayoutService and Microsoft.Extensions.DependencyInjection [2.1.1]."
---

# Tutorial: Secondary Path — `Microsoft.Extensions.DependencyInjection`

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

{: .important }
> **Primary vs. Secondary Container Path:** For standard **Caliburn.Micro `6.0.15-beta`+** applications in this fork, use `BootstrapperBase` + `SimpleContainer` (see [Tutorial: MVVM IDE Application](mvvm-ide.md) and [Caliburn.Micro Integration](../guides/caliburn-micro.md) — where `SimpleContainer` constructs `new DockLayoutService(toolboxes)` and sets `Layout.AllowFloatingWindows` / `AllowDetachedWindows` directly without referencing `Microsoft.Extensions.DependencyInjection`). Use this tutorial when your host application intentionally uses **`IServiceCollection`** (`AvalonDox.DependencyInjection`) with the zero-dependency `AvalonDox.Mvvm` base classes.

{: .tip }
> `AvalonDox.DependencyInjection` pins **both** `Microsoft.Extensions.DependencyInjection` and `Microsoft.Extensions.DependencyInjection.Abstractions` to **`[2.1.1]`**. When consuming from vendored source (`ProjectReference`), map those two IDs to the vendored `source/vendor/nuget` feed in your `NuGet.Config` (see [Installation, Step 3](../getting-started/installation.md#step-3-restore-and-build)) so your application restores them from disk (when installing `AvalonDox.DependencyInjection` `5.1.1` from `nuget.org`, NuGet restores `[2.1.1]` automatically) with **zero Microsoft OOB BCL DLLs** and **zero `.exe.config` binding redirects** on `net48`. Never reference a newer `Microsoft.Extensions.DependencyInjection*` version (`NU1608`).

---

## What You'll Learn

- How `AddDockLayoutService(dock => ...)` wires `IDockLayoutService`, `SideToggleManager`, `DockingOptions`, `ToggleDockOptions`, and `IToolbox` singletons in one call
- What each `AddDockLayoutService` overload registers (and omits)
- Registering container-constructed and factory-constructed toolboxes
- Writing idempotent `IDisposable` toolboxes ([KQ-16](../api-reference/known-engine-quirks.md#kq-16))
- Unit-testing `MainViewModel` and `DockLayoutService` headlessly without WPF

---

## Prerequisites

Start from the [Canonical Consumer Project](../getting-started/installation.md#canonical-consumer-project) (`<TargetFramework>net48</TargetFramework>`, `<UseWPF>true</UseWPF>`, `<LangVersion>12</LangVersion>`, `<Nullable>enable</Nullable>`, `<ImplicitUsings>disable</ImplicitUsings>`):

```xml
<ItemGroup>
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox\AvalonDox.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Mvvm\AvalonDox.Mvvm.csproj" />
  <!-- Brings Microsoft.Extensions.DependencyInjection + .Abstractions [2.1.1]; do not add them yourself. -->
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.DependencyInjection\AvalonDox.DependencyInjection.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type3New\AvalonDox.Themes.Type3New.csproj" />
</ItemGroup>
```

---

## Complete DI Surface Overview

### `IServiceCollection` Extension Methods

| Method | Exact Registration Behavior |
|:-------|:----------------------------|
| `AddDockLayoutService(Action<DockLayoutBuilder>)` | Primary `IServiceCollection` entry point: configures toolboxes + options, registers `ToggleDockOptions`, `DockingOptions`, `IDockLayoutService`, and `SideToggleManager`, and copies `DockingOptions` onto `IDockLayoutService.Layout`. |
| `AddDockLayoutService()` | Registers `IDockLayoutService` and `SideToggleManager` without a builder callback *(does not register `DockingOptions` or `ToggleDockOptions`)*. |
| `AddDockLayoutService<TService>()` | Registers **only** `IDockLayoutService` (`TService`) *(omits `SideToggleManager` and options; does not apply `DockingOptions`)*. |
| `AddAvalonDox<TFactory>(ServiceLifetime)` | Registers `TFactory` and `IFactory` (`Singleton` by default). |
| `AddAvalonDoxThemeManager<TThemeManager>()` | Registers `TThemeManager` and `IThemeManager` as one shared singleton. |
| `AddDockingManager(factory)` | Registers an `IDockingManager` singleton factory. |
| `AddAvalonDoxSerializer<TSerializer>()` | Registers an `ILayoutSerializer` singleton *(for `XmlLayoutSerializer`, also register `AddDockingManager(sp => ...)` because its constructor requires `IDockingManager`)*. |
| `AddAvalonDoxState<TState>()`, `AddAutoHideManager<TAutoHide>()`, `AddFloatingWindowService<TFloating>()`, `AddDragDropHandler<TDragDrop>()` | Contract-only application abstractions *(not consumed by shipped AvalonDox controls)*. |

---

## Step 1: Define Self-Contained Toolbox and Document ViewModels

Create `ViewModels/DockItems.cs` defining container-constructed toolboxes (`SearchToolbox`, `ProblemsToolbox`), a factory-constructed toolbox (`FolderExplorerToolbox`), an idempotent `IDisposable` toolbox (`TerminalToolbox`), and `EditorTabViewModel`:

```csharp
using System;
using System.Diagnostics;
using System.IO;
using AvalonDox.Core;
using AvalonDox.Mvvm;

namespace MyDiApp.ViewModels;

public sealed class FolderExplorerToolbox : ToolboxBase
{
    private Action<string> _openFile;

    // Factory-constructed: accepts an explicit callback delegate
    public FolderExplorerToolbox(Action<string> openFile)
    {
        _openFile = openFile;
        Id = "Explorer";
        Title = "Explorer";
        CanClose = false; // DockableBase defaults CanClose = true; toolboxes hide rather than close
        Zone = DockZone.LeftTop;
        Shortcut = "Ctrl+Shift+E";
        IsOpenByDefault = true;
    }

    public void SetOpenFileCallback(Action<string> callback) => _openFile = callback;
    public void Open(string filePath) => _openFile(filePath);
}

// Container-constructed: resolved via AddSingleton<T>() (any DI-resolvable constructor works)
public sealed class SearchToolbox : ToolboxBase
{
    public SearchToolbox()
    {
        Id = "Search";
        Title = "Search";
        CanClose = false;
        Zone = DockZone.LeftTop;
        Shortcut = "Ctrl+Shift+F";
    }
}

public sealed class ProblemsToolbox : ToolboxBase
{
    public ProblemsToolbox()
    {
        Id = "Problems";
        Title = "Problems";
        CanClose = false;
        Zone = DockZone.BottomRight;
        Shortcut = "Ctrl+Shift+M";
    }
}

public sealed class TerminalToolbox : ToolboxBase, IDisposable
{
    private Process? _shellProcess;
    private bool _disposed;

    public TerminalToolbox()
    {
        Id = "Terminal";
        Title = "Terminal";
        CanClose = false;
        Zone = DockZone.BottomLeft;
        IsOpenByDefault = true;
    }

    // KQ-16: AddToolbox<T>() registers both T and IToolbox -> GetRequiredService<T>(),
    // so ServiceProvider.Dispose() calls Dispose() twice. Always make Dispose() idempotent:
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        var proc = _shellProcess;
        _shellProcess = null;

        if (proc != null)
        {
            try
            {
                if (!proc.HasExited)
                {
                    proc.Kill();
                }
            }
            finally
            {
                proc.Dispose();
            }
        }
    }
}

public sealed class EditorTabViewModel : Document
{
    private string _filePath = string.Empty;
    private string _content = string.Empty;

    public string FilePath
    {
        get => _filePath;
        set => SetProperty(ref _filePath, value);
    }

    public string Content
    {
        get => _content;
        set => SetProperty(ref _content, value);
    }

    public void LoadFile(string path)
    {
        FilePath = path;
        Id = path;
        Title = Path.GetFileName(path);
        Content = File.Exists(path) ? File.ReadAllText(path) : $"// {Title}";
        IsModified = false;
    }
}
```

---

## Step 2: Inject `IDockLayoutService` & `SideToggleManager` into `MainViewModel`

Create `ViewModels/MainViewModel.cs`:

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;
using AvalonDox.Core;
using AvalonDox.Mvvm;

namespace MyDiApp.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly IDockLayoutService _dockService;
    private readonly SideToggleManager _sideToggle;

    public event PropertyChangedEventHandler? PropertyChanged;

    public IRootDock DockLayout => _dockService.Layout;

    public FolderExplorerToolbox? Explorer => _dockService.GetAnchorable<FolderExplorerToolbox>();

    public bool IsLeftSidebarOpen => _dockService.IsSideOpen(ToolboxSide.Left);

    public MainViewModel(IDockLayoutService dockService, SideToggleManager sideToggle)
    {
        _dockService = dockService;
        _sideToggle = sideToggle;

        Explorer?.SetOpenFileCallback(OpenFile);
        _dockService.AnchorableStateChanged += (_, _) => OnPropertyChanged(nameof(IsLeftSidebarOpen));
    }

    public void OpenFile(string filePath)
    {
        _dockService.OpenOrActivateDocument(
            existing => existing.FilePath == filePath,
            () =>
            {
                var tab = new EditorTabViewModel();
                tab.LoadFile(filePath);
                return tab;
            });
    }

    public void CloseFile(IDockable tab) => _dockService.CloseDocument(tab);

    public void ToggleLeftSidebar() => _sideToggle.Toggle(ToolboxSide.Left);

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
```

---

## Step 3: Build `MainWindow.xaml` & `MainWindow.xaml.cs`

Map `Model.Id` → `LayoutItem.ContentId` in `LayoutItemContainerStyle` and copy the visual `ToggleDockOptions` properties onto `dockManager` (`AllowFloatingWindows` and `AllowDetachedWindows` already flow automatically via `DockLayout`):

**File: `MainWindow.xaml`**

```xml
<Window x:Class="MyDiApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        xmlns:vm="clr-namespace:MyDiApp.ViewModels"
        Title="AvalonDox DI App" Width="1000" Height="680">

    <Window.Resources>
        <DataTemplate DataType="{x:Type vm:EditorTabViewModel}">
            <TextBox Text="{Binding Content, UpdateSourceTrigger=PropertyChanged}"
                     AcceptsReturn="True" FontFamily="Consolas" />
        </DataTemplate>
        <Style x:Key="DockItemStyle" TargetType="{x:Type avalonDox:LayoutItem}">
            <Setter Property="Title" Value="{Binding Model.Title}" />
            <Setter Property="ContentId" Value="{Binding Model.Id}" />
            <Setter Property="CanClose" Value="{Binding Model.CanClose}" />
        </Style>
    </Window.Resources>

    <avalonDox:ToggleDockingManager x:Name="dockManager"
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

**File: `MainWindow.xaml.cs`**

```csharp
using System;
using System.Windows;
using AvalonDox;
using AvalonDox.DependencyInjection;
using MyDiApp.ViewModels;

namespace MyDiApp;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel, ToggleDockOptions? dockOptions = null)
    {
        DataContext = viewModel;
        InitializeComponent();

        if (dockOptions != null)
        {
            dockManager.ButtonSize = dockOptions.ButtonSize;
            dockManager.DefaultDockWidth = dockOptions.DefaultDockWidth;
            dockManager.DefaultDockHeight = dockOptions.DefaultDockHeight;
            dockManager.ShowHeaderMinimizeButton = dockOptions.ShowHeaderMinimizeButton;
            dockManager.ShowHeaderOptionsButton = dockOptions.ShowHeaderOptionsButton;

            if (Enum.TryParse<DockLayoutPriority>(dockOptions.LayoutPriority, out var priority))
            {
                dockManager.LayoutPriority = priority;
            }
        }
    }
}
```

---

## Step 4: Build the Composition Root (`App.xaml.cs`)

Remove `StartupUri` from `App.xaml` and configure `ServiceCollection` in `App.xaml.cs`:

```csharp
using System;
using System.Windows;
using AvalonDox;
using AvalonDox.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using MyDiApp.ViewModels;

namespace MyDiApp;

public partial class App : Application
{
    private IServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    public static void ConfigureServices(IServiceCollection services)
    {
        services.AddDockLayoutService(dock =>
        {
            dock.ConfigureToggleDock(opts =>
            {
                opts.AllowFloatingWindows = true;
                opts.AllowDetachedWindows = true;
                opts.ButtonSize = 28;
                opts.DefaultDockWidth = 280;
                opts.DefaultDockHeight = 220;
                opts.LayoutPriority = nameof(DockLayoutPriority.BottomFullWidth);
            });

            // Registration order controls sidebar button order within each DockZone:
            dock.AddToolbox<FolderExplorerToolbox>(_ => new FolderExplorerToolbox(_ => { }));
            dock.AddToolbox<SearchToolbox>();
            dock.AddToolbox<ProblemsToolbox>();
            dock.AddToolbox<TerminalToolbox>();
        });

        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_serviceProvider is IDisposable disposable)
        {
            disposable.Dispose();
        }

        base.OnExit(e);
    }
}
```

---

## Step 5: Headless Verification Without WPF

Because `AvalonDox.Core`, `AvalonDox.Mvvm`, and `AvalonDox.DependencyInjection` target `netstandard2.0` with zero WPF coupling, you can verify `MainViewModel` and `DockLayoutService` in plain C# or NUnit tests with no STA thread or `Window` required:

```csharp
using System;
using AvalonDox.Core;
using AvalonDox.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using MyDiApp.ViewModels;

namespace MyDiApp.Verification;

public static class HeadlessDockVerification
{
    public static void VerifySingleTabAndPolicy()
    {
        var services = new ServiceCollection();
        services.AddDockLayoutService(dock =>
        {
            dock.ConfigureDocking(o => o.AllowDetachedWindows = false);
            dock.AddToolbox<SearchToolbox>();
            dock.AddToolbox<TerminalToolbox>();
        });
        services.AddSingleton<MainViewModel>();

        using var provider = services.BuildServiceProvider();
        var dockService = provider.GetRequiredService<IDockLayoutService>();
        var vm = provider.GetRequiredService<MainViewModel>();

        if (dockService.Layout.AllowDetachedWindows)
            throw new InvalidOperationException("AllowDetachedWindows should be false.");

        // Opening the same path twice creates one tab and keeps it active:
        vm.OpenFile("Program.cs");
        vm.OpenFile("Program.cs");

        var doc = dockService.FindDocument<EditorTabViewModel>(d => d.FilePath == "Program.cs");
        if (doc == null || !ReferenceEquals(dockService.ActiveDockable, doc))
            throw new InvalidOperationException("Expected single active EditorTabViewModel.");
    }
}
```

---

## Next Steps

- Build the primary Caliburn.Micro `6.0.15-beta` IDE in [Tutorial: MVVM IDE Application](mvvm-ide.md).
- Persist and restore your layout with `XmlLayoutSerializer` in [Tutorial: Layout Persistence](layout-persistence.md).
- Customize themes and branding in [Tutorial: Styling & Theming](styling-and-theming.md).
- Browse all interfaces, base classes, and builder types in [Core, MVVM & DI Reference](../api-reference/core-and-mvvm.md).
