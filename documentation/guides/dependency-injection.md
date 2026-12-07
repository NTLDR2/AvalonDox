---
title: Dependency Injection
layout: default
parent: Guides
nav_order: 7
description: "Configure AvalonDox v5 services with Caliburn.Micro SimpleContainer (primary) or Microsoft.Extensions.DependencyInjection [2.1.1] (secondary)."
---

# Dependency Injection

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

This fork supports two zero-OOB Dependency Injection containers on `.NET Framework 4.8`:

1. **Primary Path — Caliburn.Micro `SimpleContainer` (`Caliburn.Micro 6.0.15-beta`+):** Recommended for standard Caliburn.Micro applications (`BootstrapperBase`, `ViewLocator`, `DisplayRootViewForAsync<TShell>()`). Requires only `AvalonDox.Mvvm`—no `Microsoft.Extensions.DependencyInjection` reference needed.
2. **Secondary Path — `AvalonDox.DependencyInjection` (`Microsoft.Extensions.DependencyInjection` `[2.1.1]`):** Provided for applications standardized on `IServiceCollection` without Caliburn.Micro (walkthrough in [Tutorial: Dependency Injection App](../tutorials/dependency-injection-app.md)).

---

## Primary Path: Caliburn.Micro `SimpleContainer`

In a Caliburn.Micro `BootstrapperBase`, `ViewLocator` resolves Views through `IoC` (never constructor-injecting `MainWindow` directly in `App.OnStartup`), and `ApplyDockingOptions` is private to `AvalonDox.DependencyInjection`. Register each `IToolbox` singleton under both its concrete type and `IToolbox`, construct `DockLayoutService` and `SideToggleManager`, and set window-policy flags directly on `layoutService.Layout`:

```csharp
using System.Linq;
using AvalonDox.Core;
using AvalonDox.Mvvm;
using Caliburn.Micro;

namespace MyDiGuideApp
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
        }
    }

    public static class SimpleContainerDockRegistration
    {
        public static void ConfigureDocking(SimpleContainer container)
        {
            // Register each toolbox under both T and IToolbox so GetAnchorable<T>() and GetAllInstances(typeof(IToolbox)) share one instance:
            RegisterToolbox<ExplorerToolbox>(container);

            var toolboxes = container.GetAllInstances(typeof(IToolbox)).Cast<IToolbox>().ToList();
            var layoutService = new DockLayoutService(toolboxes);

            // Configure non-default window policy directly on IRootDock (both default to true):
            layoutService.Layout.AllowFloatingWindows = true;
            layoutService.Layout.AllowDetachedWindows = true;

            container.Instance<IDockLayoutService>(layoutService);
            container.Instance(new SideToggleManager(layoutService));
        }

        private static void RegisterToolbox<TToolbox>(SimpleContainer container)
            where TToolbox : class, IToolbox
        {
            container.Singleton<TToolbox>();
            container.RegisterHandler(typeof(IToolbox), null, c => c.GetInstance(typeof(TToolbox), null));
        }
    }
}
```

For the complete `BootstrapperBase`, `ShellView` singleton rule, and `DisplayRootViewForAsync<ShellViewModel>()` lifecycle, see [Caliburn.Micro Integration](caliburn-micro.md#3-bootstrapper-and-simplecontainer-composition-root).

---

## Secondary Path: `AvalonDox.DependencyInjection` (`IServiceCollection`)

**Source:** `source/Components/AvalonDox.DependencyInjection/ServiceCollectionExtensions.cs`, `source/Components/AvalonDox.DependencyInjection/DockLayoutBuilder.cs`, `source/Components/AvalonDox.DependencyInjection/DockingOptions.cs`, `source/Components/AvalonDox.DependencyInjection/ToggleDockOptions.cs`

### Reference

Install `AvalonDox.DependencyInjection` (`5.1.1`) from `nuget.org` or reference it from vendored source (see [Installation](../getting-started/installation.md); never install upstream `Dirkster.AvalonDock.DependencyInjection`):

```xml
<!-- NuGet.org PackageReference (or use ProjectReference when vendored) -->
<PackageReference Include="AvalonDox.DependencyInjection" Version="5.1.1" />
```

{: .note }
> `AvalonDox.DependencyInjection` references `AvalonDox.Core` and `AvalonDox.Mvvm` and pins **both** `Microsoft.Extensions.DependencyInjection` and `Microsoft.Extensions.DependencyInjection.Abstractions` to **`[2.1.1]`**. When installing from `nuget.org`, NuGet restores `[2.1.1]` automatically; when consuming from vendored source (`ProjectReference`), map those two IDs to the vendored `source/vendor/nuget` feed in your `NuGet.Config` (see [Installation, Step 3](../getting-started/installation.md#step-3-restore-and-build)) so your host restores them from disk. Do not add a newer `Microsoft.Extensions.DependencyInjection*` reference: `2.1.1` is the newest non-deprecated release with zero Microsoft OOB BCL dependencies and zero `.exe.config` binding redirects on `net48`, and any newer version breaks the exact range (`NU1608`).

---

### Extension Methods Reference (`ServiceCollectionExtensions`)

All registration extensions live on `IServiceCollection` in the `AvalonDox.DependencyInjection` namespace:

#### Layout Service Registration Overloads

| Extension Method | Registered Services & Exact Behavior |
|:-----------------|:-------------------------------------|
| `AddDockLayoutService(Action<DockLayoutBuilder> configure)` | **Recommended `IServiceCollection` overload:** runs `configure`, registers singletons for `ToggleDockOptions`, `DockingOptions`, `IDockLayoutService` (`DockLayoutService`), and `SideToggleManager`, and copies `DockingOptions` (`AllowFloatingWindows`, `AllowDetachedWindows`) onto `IDockLayoutService.Layout`. |
| `AddDockLayoutService()` | Registers `IDockLayoutService` (`DockLayoutService`, applying any already-registered `DockingOptions`) and `SideToggleManager`. Does **not** register `DockingOptions` or `ToggleDockOptions` unless you registered them yourself. |
| `AddDockLayoutService<TService>()` | Registers **only** `IDockLayoutService` (`TService : class, IDockLayoutService`). Does **not** register `SideToggleManager`, does **not** register options, and does **not** apply `DockingOptions`—register `services.AddSingleton<SideToggleManager>()` and configure `Layout.Allow*` yourself when using this overload. |

#### `DockLayoutBuilder` Methods

Used inside `services.AddDockLayoutService(dock => { ... })`:

| Builder Method | Purpose |
|:---------------|:--------|
| `ConfigureDocking(Action<DockingOptions>? configure = null)` | Configures manager-wide window policy (`AllowFloatingWindows`, `AllowDetachedWindows`), copied automatically onto `IDockLayoutService.Layout`. |
| `ConfigureToggleDock(Action<ToggleDockOptions>? configure = null)` | Configures `ToggleDockingManager` settings (`ButtonSize`, `DefaultDockWidth`, `DefaultDockHeight`, `LayoutPriority`, `ShowHeader*`, plus inherited `DockingOptions`). Visual `ToggleDockOptions` properties must be applied to `ToggleDockingManager` by your view. |
| `AddToolbox<T>()` | Registers `T : class, IToolbox` as a singleton under both `T` and `IToolbox`. |
| `AddToolbox<T>(Func<IServiceProvider, T> factory)` | Registers `T : class, IToolbox` via a factory delegate as a singleton under both `T` and `IToolbox`. |

#### Service Abstraction Extensions

| Extension Method | Constraint | Registers & Engine Notes |
|:-----------------|:-----------|:-------------------------|
| `AddAvalonDox<TFactory>(ServiceLifetime lifetime = Singleton)` | `TFactory : class, IFactory` | `TFactory` and `IFactory` (resolved from `TFactory`) |
| `AddAvalonDoxThemeManager<TThemeManager>()` | `TThemeManager : class, IThemeManager` | `TThemeManager` and `IThemeManager` singletons (for example `AddAvalonDoxThemeManager<ThemeManager>()`) |
| `AddDockingManager(Func<IServiceProvider, IDockingManager> factory)` | — | `IDockingManager` singleton via factory |
| `AddAvalonDoxSerializer<TSerializer>()` | `TSerializer : class, ILayoutSerializer` | `ILayoutSerializer` singleton *(note: `XmlLayoutSerializer`'s constructor requires `IDockingManager`, so register `AddDockingManager(...)` as well)* |
| `AddAvalonDoxState<TState>()` | `TState : class, IDockState` | Application-level `IDockState` singleton *(contract-only; not consumed by shipped AvalonDox controls)* |
| `AddAutoHideManager<TAutoHide>()` | `TAutoHide : class, IAutoHideManager` | Application-level `IAutoHideManager` singleton *(contract-only; not consumed by shipped AvalonDox controls)* |
| `AddFloatingWindowService<TFloating>()` | `TFloating : class, IFloatingWindowService` | Application-level `IFloatingWindowService` singleton *(contract-only; not consumed by shipped AvalonDox controls)* |
| `AddDragDropHandler<TDragDrop>()` | `TDragDrop : class, IDragDropHandler` | Application-level `IDragDropHandler` singleton *(contract-only; not consumed by shipped AvalonDox controls)* |

---

### Builder Setup, Options & Lifecycle (`IServiceCollection`)

`DockLayoutBuilder` shares one `ToggleDockOptions` instance (deriving from `DockingOptions`) across both `ConfigureDocking` and `ConfigureToggleDock`:

| Property | Defined On | Type & Default | Applied Automatically? |
|:---------|:-----------|:---------------|:-----------------------|
| `AllowFloatingWindows` | `DockingOptions` | `bool` (`true`) | **Yes** — copied onto `IDockLayoutService.Layout` (`IRootDock`) |
| `AllowDetachedWindows` | `DockingOptions` | `bool` (`true`) | **Yes** — copied onto `IDockLayoutService.Layout` (`IRootDock`) |
| `ButtonSize` | `ToggleDockOptions` | `double` (`25`) | **No** — copy onto `ToggleDockingManager` in view |
| `DefaultDockWidth` | `ToggleDockOptions` | `double` (`250`) | **No** — copy onto `ToggleDockingManager` in view |
| `DefaultDockHeight` | `ToggleDockOptions` | `double` (`200`) | **No** — copy onto `ToggleDockingManager` in view |
| `LayoutPriority` | `ToggleDockOptions` | `string` (`"BottomFullWidth"`) | **No** — parse to `DockLayoutPriority` enum in view |
| `ShowHeaderMinimizeButton` | `ToggleDockOptions` | `bool` (`true`) | **No** — copy onto `ToggleDockingManager` in view |
| `ShowHeaderOptionsButton` | `ToggleDockOptions` | `bool` (`true`) | **No** — copy onto `ToggleDockingManager` in view |

{: .warning }
> **Make `IDisposable` toolboxes idempotent ([KQ-16](../api-reference/known-engine-quirks.md#kq-16)):** `AddToolbox<T>()` registers `T` and forwards `IToolbox => sp.GetRequiredService<T>()`. `Microsoft.Extensions.DependencyInjection` tracks the singleton under both descriptors, so `ServiceProvider.Dispose()` calls `Dispose()` **twice** on the same toolbox instance. Guard `Dispose()` with a `bool _disposed` flag.

```csharp
using System;
using System.Windows;
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.DependencyInjection;
using AvalonDox.Mvvm;
using Microsoft.Extensions.DependencyInjection;

namespace MyDiGuideApp
{
    public sealed class OutputToolbox : ToolboxBase, IDisposable
    {
        private bool _disposed;

        public OutputToolbox()
        {
            Id = "Output";
            Title = "Output";
            Zone = DockZone.BottomLeft;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
        }
    }

    public sealed class MainViewModel
    {
        private readonly IDockLayoutService _dockService;
        private readonly SideToggleManager _sideToggle;

        public MainViewModel(IDockLayoutService dockService, SideToggleManager sideToggle)
        {
            _dockService = dockService;
            _sideToggle = sideToggle;
        }

        public IRootDock DockLayout => _dockService.Layout;
        public ExplorerToolbox? Explorer => _dockService.GetAnchorable<ExplorerToolbox>();
        public void ToggleLeftSidebar() => _sideToggle.Toggle(ToolboxSide.Left);
    }

    public static class ServiceCollectionSetupSample
    {
        public static ServiceProvider BuildProvider()
        {
            var services = new ServiceCollection();

            services.AddDockLayoutService(dock =>
            {
                dock.ConfigureToggleDock(opts =>
                {
                    opts.AllowFloatingWindows = true;
                    opts.AllowDetachedWindows = false;
                    opts.ButtonSize = 28;
                    opts.DefaultDockWidth = 280;
                    opts.DefaultDockHeight = 220;
                    opts.LayoutPriority = nameof(DockLayoutPriority.BottomFullWidth);
                });

                // Registration order determines initial sidebar button order per DockZone:
                dock.AddToolbox<ExplorerToolbox>();
                dock.AddToolbox<OutputToolbox>(_ => new OutputToolbox());
            });

            services.AddSingleton<MainViewModel>();
            return services.BuildServiceProvider();
        }

        public static void ApplyToggleOptions(ToggleDockingManager dockManager, ToggleDockOptions? dockOptions)
        {
            if (dockOptions == null) return;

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

## See Also

- [Caliburn.Micro Integration](caliburn-micro.md) — Primary `SimpleContainer` + `BootstrapperBase` composition root.
- [Tutorial: Dependency Injection App](../tutorials/dependency-injection-app.md) — Complete secondary-path `IServiceCollection` application and headless NUnit testing.
- [Core, MVVM & DI Reference](../api-reference/core-and-mvvm.md).
