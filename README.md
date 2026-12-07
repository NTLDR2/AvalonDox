# AvalonDox

[![NuGet](https://badgen.net/nuget/v/AvalonDox)](https://www.nuget.org/packages/AvalonDox) [![Downloads](https://badgen.net/nuget/dt/AvalonDox)](https://www.nuget.org/packages?q=AvalonDox) ![Net48](https://badgen.net/badge/Target/.NET%20Framework%204.8/0078D4) ![WPF](https://badgen.net/badge/UI/WPF/512BD4) ![ZeroSTJ](https://badgen.net/badge/System.Text.Json/Zero%20Dependencies/2EA043) ![NetStd20](https://badgen.net/badge/Core/.NET%20Standard%202.0/blue) [![License: Ms-PL](https://badgen.net/badge/License/Ms-PL/green)](LICENSE)

AvalonDox is a WPF Document and Tool Window docking layout container used to arrange tabbed documents, split panes, floating windows, and auto-hidden or sidebar-toggled tool windows—powering IDE-style workspaces similar to Visual Studio, JetBrains Rider, Eclipse, and VS Code.

> [!NOTE]
> **Upstream Attribution & Contributors:** **AvalonDox** ([NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox)) is a specialized `.NET Framework 4.8` WPF fork of **[Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock)** (`v5.1.0`), created and maintained upstream by **Dirk Bahle (`Dirkster99`)**, building on foundational work by original creator **Adolfo Marinucci**, **Xceed Software Inc.** (`Xceed.Wpf.AvalonDock`), and major upstream contributors **Stefan Kneidl (`sharpSteff`)**, **Lex Li (`lextm`)**, **Liu Xiaoqing (`LyonJack`)**, **Noisrev**, **Dmitry Vodich**, **Marco Konijnenburg**, **Benny Bürger**, **Benjamin Buchfink (`Khaos`)**, and **Andrey Makoldin**. See [ATTRIBUTION.md](ATTRIBUTION.md) for complete lineage and contributor credits.

Across the broader ecosystem, upstream `Dirkster99/AvalonDock` powers [many open-source and commercial applications](https://github.com/search?p=4&q=%22dirkster.avalondock%22&type=Code), including [Stride](https://github.com/stride3d/stride), [Optick](https://github.com/bombomby/optick), [RoslynPad](https://github.com/roslynpad/roslynpad), [WpfDesigner](https://github.com/icsharpcode/WpfDesigner), [DaxStudio](https://github.com/DaxStudio/DaxStudio), [Macad3D](https://github.com/Macad3D/Macad3D), [Edi](https://dirkster99.github.io/Edi/), and Microsoft's [Profile Explorer](https://github.com/microsoft/profile-explorer).

---

## Fork Philosophy, Mission & Goals

This fork ([NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox)) refines [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock) for long-lived Windows desktop applications that require deterministic assembly loading, zero transitive binding-redirect surprises, and crystal-clear architectural documentation.

**Vision:** Deliver a rock-solid, zero-drama WPF docking engine that compiles cleanly from source, runs reliably from Windows 7 SP1 64-bit through Windows 11, and gives both human developers and AI coding agents complete visibility into every engine invariant.

**Mission & Core Goals:**

- **Eliminate `System.Text.Json` DLL Hell:** Never reference or transitively import `System.Text.Json`. On `.NET Framework 4.8`, `System.Text.Json` drags in out-of-band `System.Memory`, `System.Buffers`, `System.Runtime.CompilerServices.Unsafe`, and `Microsoft.Bcl.AsyncInterfaces` packages—a notorious source of runtime `FileLoadException` binding-redirect conflicts in complex desktop hosts. `Serializer.Json` has been omitted in favor of inbox XML DTO persistence, and `Themes.Type3New` (`VsJsonThemeParser`) + `Themes.Type2Hybrid` have been refactored to pure zero-dependency C#.
- **Target `.NET Framework 4.8` & WPF Strictly:** Target `net48` exclusively across all WPF controls, themes, samples, and automated test suites—never treating `.NET Framework 4.8` as an afterthought—paired with `netstandard2.0` UI-agnostic contracts (`Core`, `Mvvm`, `DependencyInjection`, `Serializer.Xml`) and **zero** Microsoft out-of-band BCL packages (`System.Memory`, `Buffers`, `Unsafe`, `AsyncInterfaces`).
- **Vendored Docking Dependency for SomaFrameQD:** Maintain a self-contained, warning-free (`--warnaserror`) component tree engineered to serve as the vendored docking engine inside [NTLDR2/SomaFrameQD](https://github.com/NTLDR2/SomaFrameQD).
- **Caliburn.Micro First-Class MVVM Framework:** Unlike thin property/command libraries, **Caliburn.Micro (`6.0.15-beta`)** is a full, opinionated MVVM application framework (`Screen`/`Conductor<T>` lifecycles, async `CanCloseAsync`, conventions, `IEventAggregator`, `SimpleContainer`). All modern IDE/workbench samples in this fork—[ExperimentalTestApp](source/ExperimentalTestApp/README.md), [CaliburnDockTestApp](source/CaliburnDockTestApp/README.md), `source/AvalonDoxCodeApp` (`ToggleDockingManager`), and the standalone [ThemeSuperTestApp (`AvalonDox.Diagnostics`)](https://github.com/NTLDR2/AvalonDox.Diagnostics) (classic `DockingManager`)—run on `Caliburn.Micro 6.0.15-beta` using lightweight application-owned glue over `AvalonDox.Core` and `AvalonDox.Mvvm` (documented in [Caliburn.Micro Integration](documentation/guides/caliburn-micro.md); no separate Caliburn.Micro BCIL library ships in the upcoming release—see [ROADMAP.md](ROADMAP.md)).
- **Inside-Out Documentation for AI Agents & Engineers:** Ship a complete **43-page** v5 documentation suite ([documentation/](documentation/index.md), including [Known Engine Quirks](documentation/api-reference/known-engine-quirks.md), [Source Code Map](documentation/concepts/source-code-map.md), and [Fork Differences](documentation/fork-differences.md), gated in CI by [.github/scripts/Test-Docs.ps1](.github/scripts/Test-Docs.ps1) `-Strict`), always-loaded agent guardrails ([AGENTS.md](AGENTS.md)), and four specialized Antigravity workspace skills ([avalondox-internals](.agents/skills/avalondox-internals/SKILL.md), [caliburn-micro-internals](.agents/skills/caliburn-micro-internals/SKILL.md), [somaframe-reference](.agents/skills/somaframe-reference/SKILL.md), and [theme-super-test-bridge](.agents/skills/theme-super-test-bridge/SKILL.md)) so AI coding agents produce accurate v5 + Caliburn.Micro code without legacy v4 or thin-library hallucinations.

---

## Quick Start & Technical Differences from Upstream

### How This Fork Differs from `Dirkster99/AvalonDock`

Before installing or migrating code from upstream tutorials, note the deliberate architectural differences in `NTLDR2/AvalonDox`:

| Area | Upstream (`Dirkster99/AvalonDock`) | This Fork (`NTLDR2/AvalonDox`) |
|:-----|:-----------------------------------|:--------------------------------|
| **Shipped Libraries** | 14 packages | **8 packages** — `AvalonDox.Mvvm.CommunityToolkit` *(thin-library wrapper rejected in favor of full-framework **Caliburn.Micro**)*, `Serializer.Json`, and `Themes.Arc` are **permanently omitted**; `AvalonDox.DependencyInjection` locks `Microsoft.Extensions.DependencyInjection*` at `[2.1.1]` (zero OOB BCL packages on `net48`); the remaining themes are consolidated into 3 zero-`System.Text.Json` category assemblies (`Type1Legacy`, `Type2Hybrid`, `Type3New`) |
| **`System.Text.Json` Policy** | Used by JSON serializer and VS2026 JSON theme parser | **Zero `System.Text.Json` anywhere** across all library, sample, and test projects to prevent `net48` DLL hell |
| **Layout Persistence** | XML (`Serializer.Xml`) + JSON (`Serializer.Json`) | **XML DTO persistence (`AvalonDox.Serializer.Xml`)** using inbox `System.Xml.Serialization` (backward-compatible with v4 XML) + `LayoutSerializerBase` for custom formats |
| **XAML Namespace URI** | `https://github.com/Dirkster99/AvalonDock` (+ default WPF presentation `xmlns`) | **Exclusive `https://github.com/NTLDR2/AvalonDox`** (`avalonDox:`) across core `AvalonDox` and all 18 built-in themes (default WPF presentation `xmlns` mappings omitted for 100% side-by-side `AppDomain` isolation) |
| **Available Themes** | `Arc`, `VS` (2015/2022/2026), `VS2013`, `VS2010`, `Expression`, `Metro`, `Aero`, `Generic` | **3 theme category packages (`Type1Legacy` [Aero, Expression, Metro, VisualStudio2010-Blue], `Type2Hybrid` [VS2013], `Type3New` [VS 2015/2022/2026 + `VsTheme`]) + `GenericTheme`** (18 built-in themes, all zero-dependency on `net48`) |
| **Primary Runtime Focus** | Modern `.NET` + `net48` published via `nuget.org` | **Strict `.NET Framework 4.8` (`net48`) + WPF** (plus `netstandard2.0` UI-agnostic packages), published on `nuget.org` (`AvalonDox*` `5.1.1`) and engineered for direct vendored integration (targeting [SomaFrameQD](https://github.com/NTLDR2/SomaFrameQD)) |
| **Package & Brand Identity** | `Dirkster.AvalonDock*` on `nuget.org` (RSA-1024 `3e4669d2f30244f4`) | **Top-level `AvalonDox*` (`5.1.1`)** `<PackageId>`s on `nuget.org`, `<AssemblyName>`s, and `AvalonDox.*` namespaces signed with a dedicated RSA-2048 strong-name key (`PublicKeyToken=8450d0a5e6bfe430`, 32/64-bit `ngen.exe` verified) |
| **Documentation & AI Tooling** | Docs site & GitHub Wiki | **43-page [documentation/](documentation/index.md) site** (`Test-Docs.ps1 -Strict`) + **[AGENTS.md](AGENTS.md)** + **4 `.agents/skills/*` skills** (`avalondox-internals`, `caliburn-micro-internals`, `somaframe-reference`, `theme-super-test-bridge`) + **[ROADMAP.md](ROADMAP.md)** |

### Step 1: Install from NuGet.org (or Consume from Vendored Source)

Install the `AvalonDox*` (`5.1.1`) packages directly from **`nuget.org`** (never install `Dirkster.AvalonDock*`, which resolves the upstream library):

```powershell
dotnet add package AvalonDox --version 5.1.1
dotnet add package AvalonDox.Themes.Type3New --version 5.1.1
dotnet add package AvalonDox.Mvvm --version 5.1.1
dotnet add package AvalonDox.Serializer.Xml --version 5.1.1
```

Or consume directly from source by referencing the projects under `source/Components/` (submodule, subtree, or vendored folder):

```powershell
# Clone this fork (or add as a submodule in your host repository)
git clone https://github.com/NTLDR2/AvalonDox.git
cd AvalonDox

# Build all 8 component libraries + samples & tests (net48 + netstandard2.0)
dotnet restore source/AvalonDox.sln
dotnet build source/AvalonDox.sln --configuration Release --no-restore --warnaserror

# Optional: pack local AvalonDox*.5.1.1.nupkg + .snupkg packages (8 component libraries)
dotnet pack source/AvalonDox.Components.slnf --configuration Release --no-build --output ./artifacts/nupkgs
```

In a `.NET Framework 4.8` (`net48`) WPF host project, reference only the modules your app needs (`PackageReference` from `nuget.org` or vendored `ProjectReference`):

```xml
<!-- Option A: NuGet.org PackageReference (net48 WPF + netstandard2.0 core/MVVM/XML) -->
<ItemGroup>
  <PackageReference Include="AvalonDox" Version="5.1.1" />
  <PackageReference Include="AvalonDox.Mvvm" Version="5.1.1" />
  <PackageReference Include="AvalonDox.Serializer.Xml" Version="5.1.1" />
  <PackageReference Include="AvalonDox.Themes.Type3New" Version="5.1.1" />
</ItemGroup>

<!-- Option B: Direct vendored ProjectReference -->
<ItemGroup>
  <ProjectReference Include="..\vendor\AvalonDox\source\Components\AvalonDox\AvalonDox.csproj" />
  <ProjectReference Include="..\vendor\AvalonDox\source\Components\AvalonDox.Core\AvalonDox.Core.csproj" />
  <ProjectReference Include="..\vendor\AvalonDox\source\Components\AvalonDox.Mvvm\AvalonDox.Mvvm.csproj" />
  <ProjectReference Include="..\vendor\AvalonDox\source\Components\AvalonDox.Serializer.Xml\AvalonDox.Serializer.Xml.csproj" />
  <ProjectReference Include="..\vendor\AvalonDox\source\Components\AvalonDox.Themes.Type3New\AvalonDox.Themes.Type3New.csproj" />
</ItemGroup>
```

*(The 8 `nuget.org` package IDs are `AvalonDox`, `AvalonDox.Core`, `AvalonDox.Mvvm`, `AvalonDox.DependencyInjection`, `AvalonDox.Serializer.Xml`, and `AvalonDox.Themes.{Type1Legacy,Type2Hybrid,Type3New}`.)*

### Step 2: Declare a Docking Layout in XAML

Use the fork's unified XAML namespace URI (`https://github.com/NTLDR2/AvalonDox`), which resolves `DockingManager`, `ToggleDockingManager`, and all 18 built-in themes without separate `clr-namespace:` declarations:

```xml
<Window x:Class="MyDockingApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        Title="My WPF Docking Workspace" Height="600" Width="960">

    <avalonDox:DockingManager x:Name="dockManager">
        <avalonDox:DockingManager.Theme>
            <avalonDox:VS2026DarkTheme />
        </avalonDox:DockingManager.Theme>

        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel Orientation="Horizontal">
                <!-- Left Docked Tool Window -->
                <avalonDox:LayoutAnchorablePane DockWidth="240">
                    <avalonDox:LayoutAnchorable Title="Explorer"
                                                  ContentId="explorer"
                                                  CanClose="False">
                        <TextBlock Text="Solution Explorer" Margin="8" />
                    </avalonDox:LayoutAnchorable>
                </avalonDox:LayoutAnchorablePane>

                <!-- Center Tabbed Document Area -->
                <avalonDox:LayoutDocumentPane>
                    <avalonDox:LayoutDocument Title="Welcome.md" ContentId="welcome">
                        <TextBox AcceptsReturn="True"
                                 FontFamily="Consolas"
                                 Text="Ready on .NET Framework 4.8!" />
                    </avalonDox:LayoutDocument>
                </avalonDox:LayoutDocumentPane>
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</Window>
```

### Step 3: Save & Restore Layouts via XML (Zero External Dependencies)

In v5, layout persistence lives in `AvalonDox.Serializer.Xml` (`using AvalonDox.Serializer.Xml;`) and maps `LayoutRoot` through plain DTOs (`AvalonDox.Core.Serialization.Dto`), maintaining backward compatibility with v4 XML layout files:

```csharp
using System.IO;
using AvalonDox.Serializer.Xml;

// Save layout
new XmlLayoutSerializer(dockManager).Serialize("layout.xml");

// Restore layout
if (File.Exists("layout.xml"))
{
    var serializer = new XmlLayoutSerializer(dockManager);
    serializer.LayoutSerializationCallback += (_, args) =>
    {
        // args.Model is UI-agnostic ISerializableLayoutContent; unresolved items are removed by default
        if (args.Model.ContentId == "explorer")
        {
            args.Content = myExplorerViewOrViewModel;
        }
    };
    serializer.Deserialize("layout.xml");
}
```

For the full walkthrough, see [Quick Start](documentation/getting-started/quick-start.md) and [Layout Serialization](documentation/guides/serialization.md).

---

## Modular Component Packages (8 Libraries)

All 8 libraries ship with embedded XML IntelliSense documentation (`CS1591` enforced under `--warnaserror`) and strong-name assembly signing.

### Core, MVVM & Dependency Injection

| Project / Package ID | NuGet | Target Frameworks | Description |
|:---------------------|:------|:------------------|:------------|
| [`AvalonDox`](https://www.nuget.org/packages/AvalonDox) | [![NuGet](https://badgen.net/nuget/v/AvalonDox)](https://www.nuget.org/packages/AvalonDox) | `net48` | Core WPF docking controls (`DockingManager`, `ToggleDockingManager`, layout model, floating & detached windows, `GenericTheme`) |
| [`AvalonDox.Core`](https://www.nuget.org/packages/AvalonDox.Core) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.Core)](https://www.nuget.org/packages/AvalonDox.Core) | `netstandard2.0` | UI-agnostic interfaces (`IDockable`, `IRootDock`, `IToolbox`, `IDockLayoutService`), enums, and 17 serialization DTOs — zero WPF or external dependencies |
| [`AvalonDox.Mvvm`](https://www.nuget.org/packages/AvalonDox.Mvvm) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.Mvvm)](https://www.nuget.org/packages/AvalonDox.Mvvm) | `netstandard2.0` | Ready-to-use MVVM base classes (`DockableBase`, `ToolboxBase`, `Document`, `Tool`, `DockLayoutService`, `SideToggleManager`) — **zero external dependencies** |
| [`AvalonDox.DependencyInjection`](https://www.nuget.org/packages/AvalonDox.DependencyInjection) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.DependencyInjection)](https://www.nuget.org/packages/AvalonDox.DependencyInjection) | `netstandard2.0` | Secondary `IServiceCollection` registration extensions (`AddDockLayoutService`, `DockLayoutBuilder`, `DockingOptions`, `ToggleDockOptions`) pinned to exact `[2.1.1]` on `Microsoft.Extensions.DependencyInjection` and `.Abstractions` (zero OOB BCL packages on `net48`) |

> [!TIP]
> **Using Caliburn.Micro?** Both `source/AvalonDoxCodeApp` (`ToggleDockingManager`) and [ExperimentalTestApp](source/ExperimentalTestApp/README.md) (classic `DockingManager`) demonstrate `Caliburn.Micro 6.0.15-beta` (`SimpleContainer` + `IDockLayoutService`), and [CaliburnDockTestApp](source/CaliburnDockTestApp/README.md) demonstrates `DocumentsSource`; see [Caliburn.Micro Integration](documentation/guides/caliburn-micro.md) (note: no separate Caliburn.Micro BCIL package ships—Phase 3 in [ROADMAP.md](ROADMAP.md) is cancelled).

### Layout Serializer

| Project / Package ID | NuGet | Target Frameworks | Description |
|:---------------------|:------|:------------------|:------------|
| [`AvalonDox.Serializer.Xml`](https://www.nuget.org/packages/AvalonDox.Serializer.Xml) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.Serializer.Xml)](https://www.nuget.org/packages/AvalonDox.Serializer.Xml) | `netstandard2.0` | XML layout serializer (`XmlLayoutSerializer`) backed by inbox `System.Xml.Serialization` with v4 XML layout compatibility — **zero external dependencies** |

### Theme Category Packages (`net48`, Zero External Dependencies)

| Project / Package ID | NuGet | CLR Namespace & Direct Base | Variants & Style |
|:---------------------|:------|:----------------------------|:-----------------|
| [`AvalonDox.Themes.Type1Legacy`](https://www.nuget.org/packages/AvalonDox.Themes.Type1Legacy) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.Themes.Type1Legacy)](https://www.nuget.org/packages/AvalonDox.Themes.Type1Legacy) | `AvalonDox.Themes.Type1Legacy` (`Theme` URI) | `AeroTheme`, `ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, `VisualStudio2010BlueTheme` *(paired with core `GenericTheme`)* |
| [`AvalonDox.Themes.Type2Hybrid`](https://www.nuget.org/packages/AvalonDox.Themes.Type2Hybrid) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.Themes.Type2Hybrid)](https://www.nuget.org/packages/AvalonDox.Themes.Type2Hybrid) | `AvalonDox.Themes.Type2Hybrid` (`DictionaryTheme`) | `Vs2013DarkTheme`, `Vs2013LightTheme`, `Vs2013BlueTheme` — flat Visual Studio 2013 themes from embedded `.vstheme.gz` |
| [`AvalonDox.Themes.Type3New`](https://www.nuget.org/packages/AvalonDox.Themes.Type3New) | [![NuGet](https://badgen.net/nuget/v/AvalonDox.Themes.Type3New)](https://www.nuget.org/packages/AvalonDox.Themes.Type3New) | `AvalonDox.Themes.Type3New` (`VsTheme : DictionaryTheme`) | `VS2026{Dark,Light,Blue}Theme`, `VS2022{Dark,Light,Blue}Theme`, `VS2015{Dark,Light,Blue}Theme`, plus `VsTheme` (`.vstheme` / `.vstheme.gz` / pure-C# VS2026 JSON) |

---

## Root Controls: `DockingManager` & `ToggleDockingManager`

AvalonDox v5 provides two root WPF docking controls:

### 1. Classic `DockingManager`
`DockingManager` delivers the traditional Visual Studio docking experience: 4-edge auto-hide flyout pins, nested horizontal/vertical proportional splitters, tabbed document groups, tear-off owned floating windows (`AllowFloatingWindows`), and standalone top-level OS tool windows with taskbar entries (`AllowDetachedWindows`).

<img src="https://raw.githubusercontent.com/Dirkster99/Docu/master/AvalonDock/VS2013/AD_MLib/Light/Document.png" alt="Classic DockingManager" width="800">

### 2. `ToggleDockingManager` (6-Zone IDE Sidebars)
`ToggleDockingManager` subclasses `DockingManager` and adds left and right vertical sidebar rails segmented into **6 `DockZone` button bars** (`LeftTop`, `LeftBottom`, `RightTop`, `RightBottom`, `BottomLeft`, `BottomRight`) modeled after VS Code and JetBrains Rider—complete with click-to-toggle panels, keyboard shortcut bindings (`IToolbox.Shortcut`), and a 6-zone drag-and-drop overlay.

<img src="documentation/images/AvalonDoxCodeApp_Dark_Welcome.png" alt="ToggleDockingManager Dark Workspace" width="800">

---

## Dependency Injection *(Secondary `IServiceCollection` Path)*

*(For the primary **Caliburn.Micro `6.0.15-beta`+** `SimpleContainer` composition root, see [Caliburn.Micro Integration](documentation/guides/caliburn-micro.md).)*

`AvalonDox.DependencyInjection` wires `IDockLayoutService`, `SideToggleManager`, window policies, and `IToolbox` singletons through `Microsoft.Extensions.DependencyInjection` (`[2.1.1]`):

### `IServiceCollection` & `DockLayoutBuilder` Reference

| Method | Purpose |
|:-------|:--------|
| `AddDockLayoutService(configure)` | Registers `IDockLayoutService` (`DockLayoutService`), `SideToggleManager`, `DockingOptions`, and `ToggleDockOptions` via `DockLayoutBuilder` |
| `AddDockLayoutService()` / `AddDockLayoutService<T>()` | Registers default or custom `IDockLayoutService` without inline builder configuration |
| `dock.ConfigureDocking(configure)` | *(Builder)* Configures window policies (`AllowFloatingWindows`, `AllowDetachedWindows`) on `IRootDock` |
| `dock.ConfigureToggleDock(configure)` | *(Builder)* Configures sidebar button size, default dock dimensions, header buttons, and `LayoutPriority` |
| `dock.AddToolbox<T>()` / `dock.AddToolbox<T>(factory)` | *(Builder)* Registers an `IToolbox` ViewModel singleton in sidebar registration order |
| `AddAvalonDox<TFactory>()` | Registers a custom `IFactory` implementation |
| `AddAvalonDoxSerializer<T>()` | Registers an `ILayoutSerializer` singleton (such as `XmlLayoutSerializer`) |
| `AddAvalonDoxThemeManager<T>()` | Registers an `IThemeManager` singleton |
| `AddDockingManager(factory)` | Registers an `IDockingManager` wrapper |
| `AddAutoHideManager<T>()` / `AddFloatingWindowService<T>()` / `AddDragDropHandler<T>()` | Registers pluggable auto-hide, floating-window, or drag-and-drop services |

### Composition Root Example

```csharp
using AvalonDox;
using AvalonDox.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        services.AddDockLayoutService(dock =>
        {
            // Note: AddDockLayoutService auto-applies AllowFloatingWindows/AllowDetachedWindows onto IRootDock;
            // apply visual ToggleDockOptions (ButtonSize, DefaultDockWidth/Height, LayoutPriority) onto ToggleDockingManager in MainWindow.
            dock.ConfigureToggleDock(opts =>
            {
                opts.ButtonSize = 28;
                opts.DefaultDockWidth = 280;
                opts.DefaultDockHeight = 220;
                opts.LayoutPriority = nameof(DockLayoutPriority.BottomFullWidth);
                opts.AllowFloatingWindows = true;
                opts.AllowDetachedWindows = true;
            });

            dock.AddToolbox<ExplorerToolbox>();
            dock.AddToolbox<SearchToolbox>();
            dock.AddToolbox<TerminalToolbox>();
        });

        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();

        _serviceProvider = services.BuildServiceProvider();
        _serviceProvider.GetRequiredService<MainWindow>().Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}
```

### Layout Priority Modes (`ToggleDockingManager`)

| Priority | Panel Arrangement | IDE Equivalent |
|:---------|:------------------|:---------------|
| `BottomFullWidth` | Bottom panel spans the full window width; left/right panels sit above it | JetBrains Rider |
| `SidesFullHeight` | Left and right sidebars span the full window height; bottom panel sits between them | VS Code |
| `Default` | Preserves standard split tree order without automatic restructuring | Classic AvalonDox |

See the [Dependency Injection Guide](documentation/guides/dependency-injection.md) and [Dependency Injection App Tutorial](documentation/tutorials/dependency-injection-app.md) for complete examples.

---

## MVVM Integration

`AvalonDox.Mvvm` (zero external dependencies) implements the `AvalonDox.Core` contracts (`IDockable`, `IToolbox`, `IDock`) on `netstandard2.0` so ViewModel assemblies never reference WPF, and `DockLayoutService` mixes freely with **Caliburn.Micro** `Screen` implementations (`IDockable` / `IToolbox`):

| Role | `AvalonDox.Mvvm` *(zero external deps)* | Caliburn.Micro Pattern *(`AvalonDoxCodeApp` / `ExperimentalTestApp`)* | Core Contract |
|:-----|:-----------------------------------------|:-----------------------------------------------------------------------|:--------------|
| Abstract dockable base | `DockableBase` | `DockableScreen : Screen, IDockable` | `IDockable` |
| Abstract toolbox base | `ToolboxBase` | `ToolboxScreen : DockableScreen, IToolbox` | `IToolbox` |
| Abstract dock container | `DockBase` | `DockLayoutConductor<T> : Conductor<T>.Collection.OneActive` | `IDock` |
| Leaf document / tool | `Document` / `Tool` | `DocumentScreen : DockableScreen` | `IDockable` |
| Layout container VMs | `RootDock`, `DocumentDock`, `ToolDock` | *(managed by `DockLayoutService` via `AvalonDox.Mvvm`)* | `IRootDock`, `IDocumentDock`, `IToolDock` |

### Defining a Toolbox ViewModel

Zero-dependency (`AvalonDox.Mvvm`):

```csharp
using AvalonDox.Core;
using AvalonDox.Mvvm;

public class ExplorerToolbox : ToolboxBase
{
    public ExplorerToolbox()
    {
        Id = "Explorer";
        Title = "Explorer";
        Zone = DockZone.LeftTop;
        Shortcut = "Ctrl+Shift+E";
        IsOpenByDefault = true;
        ToolTipText = "Solution Explorer";
    }
}
```

With **Caliburn.Micro** (`Screen` + `Set(ref ...)`):

```csharp
using AvalonDox.Core;
using Caliburn.Micro;

public class ExplorerViewModel : ToolboxScreen
{
    private string _searchFilter = string.Empty;

    public ExplorerViewModel()
    {
        Id = "Explorer";
        Title = "Explorer";
        Zone = DockZone.LeftTop;
        Shortcut = "Ctrl+Shift+E";
        IsOpenByDefault = true;
        ToolTipText = "Solution Explorer";
    }

    public string SearchFilter
    {
        get => _searchFilter;
        set => Set(ref _searchFilter, value);
    }
}
```

### Sidebar `DockZone` Placement

| `DockZone` | Sidebar Rail & Group |
|:-----------|:---------------------|
| `LeftTop` / `LeftBottom` | Left sidebar (upper / lower group) |
| `RightTop` / `RightBottom` | Right sidebar (upper / lower group) |
| `BottomLeft` / `BottomRight` | Bottom panel toggles (docked on left / right rail bottom) |

### Driving Layouts with `IDockLayoutService`

```csharp
using System.Collections.Generic;
using System.IO;
using AvalonDox.Core;

public class MainViewModel
{
    private readonly IDockLayoutService _dockService;

    public MainViewModel(IDockLayoutService dockService)
    {
        _dockService = dockService;
    }

    public void OpenFile(string filePath)
    {
        _dockService.OpenOrActivateDocument(
            existing => existing.Id == filePath,
            () => new EditorTabViewModel { Id = filePath, Title = Path.GetFileName(filePath) });
    }

    public void CloseFile(IDockable document) => _dockService.CloseDocument(document);

    public ExplorerToolbox? Explorer => _dockService.GetAnchorable<ExplorerToolbox>();

    public IEnumerable<IDockable> Documents => _dockService.Documents;

    // Bind to ToggleDockingManager.DockLayout or DockingManager.DockLayout
    public IRootDock DockLayout => _dockService.Layout;
}
```

### Binding `DockLayout` in XAML

Both `ToggleDockingManager` and classic `DockingManager` bind `IRootDock` via the **`DockLayout`** dependency property (whereas `Layout` holds the WPF `LayoutRoot` visual model). Map `LayoutItem.ContentId` to `Model.Id` in `LayoutItemContainerStyle`:

```xml
<!-- VS Code / Rider-style ToggleDockingManager -->
<avalonDox:ToggleDockingManager x:Name="dockManager"
    DockLayout="{Binding DockLayout}"
    LayoutItemContainerStyleSelector="{StaticResource PanesStyleSelector}" />

<!-- Classic Visual Studio-style DockingManager -->
<avalonDox:DockingManager x:Name="dockManager"
    DockLayout="{Binding DockLayout}"
    LayoutItemContainerStyleSelector="{StaticResource PanesStyleSelector}" />
```

See the [MVVM Integration Guide](documentation/guides/mvvm.md) and [MVVM IDE Tutorial](documentation/tutorials/mvvm-ide.md) for complete style selector and template examples.

---

## Architecture & Supported Frameworks

```text
AvalonDox.Core                       UI-agnostic contracts & 17 serialization DTOs (netstandard2.0)
├── AvalonDox.Mvvm                   Zero-dependency MVVM base classes & DockLayoutService (netstandard2.0)
│   └── AvalonDox.DependencyInjection  IServiceCollection & DockLayoutBuilder extensions (netstandard2.0, M.E.DI 2.1.1)
├── AvalonDox.Serializer.Xml         Inbox XML DTO layout persistence (netstandard2.0, zero external deps)
└── AvalonDox                        WPF DockingManager, ToggleDockingManager, Layout*, Controls*
    │                                 (net48)
    └── AvalonDox.Themes.*           Type1Legacy, Type2Hybrid, Type3New WPF theme category libraries
```

| Target Framework | Role in This Fork | OS Support |
|:-----------------|:------------------|:-----------|
| **`.NET Framework 4.8` (`net48`)** | **Exclusive desktop target** (WPF controls, themes, samples, and all test suites) | Windows 7 SP1 64-bit – Windows 11 |
| **`.NET Standard 2.0` (`netstandard2.0`)** | UI-agnostic `Core`, `Mvvm`, `DependencyInjection`, and `Serializer.Xml` | Shared across `net48` and `.NET Standard 2.0`-compatible runtimes |

---

## Theming

Switch themes in XAML or live at runtime in C#:

```csharp
using AvalonDox.Themes.Type1Legacy;
using AvalonDox.Themes.Type2Hybrid;
using AvalonDox.Themes.Type3New;

dockManager.Theme = new VS2026DarkTheme();      // Visual Studio 2026 dark theme (Type3New)
dockManager.Theme = new VS2022LightTheme();     // Visual Studio 2022 light theme (Type3New)
dockManager.Theme = new Vs2013DarkTheme();      // Flat Visual Studio 2013 dark theme (Type2Hybrid)
dockManager.Theme = new VisualStudio2010BlueTheme();          // Classic Visual Studio 2010 style (Type1Legacy)
dockManager.Theme = new ExpressionDarkTheme();  // Expression Blend dark style (Type1Legacy)
dockManager.Theme = new MetroTheme();           // Flat Metro style (Type1Legacy)
dockManager.Theme = new AeroTheme();            // Classic Windows Aero style (Type1Legacy)
dockManager.Theme = new GenericTheme();         // Built-in core system fallback (Type1Legacy)
```

For custom XAML brush overrides (`AvalonDox.Themes.Type3New.Themes.ResourceKeys`) or `DictionaryTheme` subclasses, see [Theming](documentation/guides/theming.md), [Custom Themes](documentation/guides/custom-themes.md), and [THEMES-ANALYSIS-AND-BEST-PRACTICES.md](source/Components/THEMES-ANALYSIS-AND-BEST-PRACTICES.md). To inspect, profile, audit, or live-capture all 18 themes on `net48` (with multimodal Antigravity XML `AgentBridge` support), launch [ThemeSuperTestApp (`AvalonDox.Diagnostics`)](https://github.com/NTLDR2/AvalonDox.Diagnostics).

---

## Migrating from v4.x (Upstream v5.0.0 vs. NTLDR2 Fork v5.1.0)

This repository tracks a **fork-specific `v5.1.0` baseline** built upon Dirkster99's upstream `v5.0.0`–`v5.1.0` architecture, with additional surgical package removals to guarantee zero `System.Text.Json` dependencies on `.NET Framework 4.8`:

| Change | Origin / Scope | Impact | Required Action |
|:-------|:---------------|:-------|:----------------|
| XML serializer extracted to `AvalonDox.Serializer.Xml` | **Upstream `v5.0.0`** | High | Reference `AvalonDox.Serializer.Xml`; update `using AvalonDock.Layout.Serialization;` → `using AvalonDox.Serializer.Xml;` + `using AvalonDox.Core;` |
| `IXmlSerializable` removed from layout classes | **Upstream `v5.0.0`** | Medium | Subclass `AvalonDox.Core.LayoutSerializerBase` over `LayoutRootDto` for custom formats |
| Unresolved deserialized anchorables removed by default | **Upstream `v5.0.0`** | Medium | Opt into `UnresolvedContentHandling.Hide` if lazy-loading plugin panes after layout restore |
| Frameworks `< net48` & `.NET Core 3.x / 5` dropped; `.NET 8`–`11` added upstream | **Upstream `v5.0.0`–`v5.1.0`** | High | Target `net48` in `NTLDR2 Fork v5.1.0` (`Upstream v5.0.2+` also ships `net8.0-windows`–`net11.0-windows`) |
| Rebranded to `AvalonDox*` (`AvalonDox.*` namespaces, RSA-2048 strong-name key, exclusive `https://github.com/NTLDR2/AvalonDox` XAML URI with no default WPF `presentation` mapping); `Mvvm.CommunityToolkit`, `Serializer.Json`, & `Themes.Arc` omitted; `DependencyInjection` pinned to `[2.1.1]`; themes consolidated into `Themes.{Type1Legacy,Type2Hybrid,Type3New}` (`8` libraries) | **`NTLDR2 Fork v5.1.0`** | High | Update `using AvalonDock*` → `using AvalonDox*`, `xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"`, and reference `AvalonDox*` (`XmlLayoutSerializer` loads legacy `<LayoutRoot>` XML unchanged) |

Read the complete [Migration Guide](documentation/migration/index.md) and [Breaking Changes Reference](documentation/migration/breaking-changes.md).

---

## Building & Testing from Source

Prerequisites: **Windows** (`UseWPF=true`), the **.NET 8.0 SDK** (the only SDK required), and the **.NET Framework 4.8 Developer Pack**. `TreatWarningsAsErrors` is enabled globally across the solution.

```powershell
# Restore & compile with zero-warnings enforcement
dotnet restore source/AvalonDox.sln
dotnet build source/AvalonDox.sln --configuration Release --no-restore --warnaserror

# Fast unit, XML DTO round-trip, MVVM, DI, and STA layout regression tests (always pass -m:1)
dotnet test source/AvalonDox.sln --configuration Release --no-restore --filter "Category!=FlaUI" -m:1

# FlaUI desktop UI automation tests
dotnet test source/AvalonDox.sln --configuration Release --no-restore --filter "Category=FlaUI" --framework net48 -m:1
```

See [Building from Source](documentation/getting-started/building-from-source.md) and [CONTRIBUTING.md](CONTRIBUTING.md) for analyzer rules and STA testing guidelines.

---

## Screenshots

### `ToggleDockingManager` (Dark & Light)
<table width="100%">
   <tr>
      <td><strong>View</strong></td>
      <td><strong>Dark</strong></td>
      <td><strong>Light</strong></td>
   </tr>
   <tr>
      <td>Dock Document</td>
      <td><img src="documentation/images/AvalonDoxCodeApp_Dark_Drag_Document.png" alt="Dark Drag Document" width="400"></td>
      <td><img src="documentation/images/AvalonDoxCodeApp_Light_Drag_Document.png" alt="Light Drag Document" width="400"></td>
   </tr>
   <tr>
      <td>Dock Tool Window (6-Zone Overlay)</td>
      <td><img src="documentation/images/AvalonDoxCodeApp_Dark_Drag.png" alt="Dark Drag Tool Window" width="400"></td>
      <td><img src="documentation/images/AvalonDoxCodeApp_Light_Drag.png" alt="Light Drag Tool Window" width="400"></td>
   </tr>
   <tr>
      <td>Document Workspace</td>
      <td><img src="documentation/images/AvalonDoxCodeApp_Dark_Welcome.png" alt="Dark Welcome Document" width="400"></td>
      <td><img src="documentation/images/AvalonDoxCodeApp_Light_Welcome.png" alt="Light Welcome Document" width="400"></td>
   </tr>
   <tr>
      <td>Sidebar Toolbox</td>
      <td><img src="documentation/images/AvalonDoxCodeApp_Dark_Toolbox.png" alt="Dark Toolbox" width="400"></td>
      <td><img src="documentation/images/AvalonDoxCodeApp_Light_Toolbox.png" alt="Light Toolbox" width="400"></td>
   </tr>
</table>

### Classic `DockingManager`
<table width="100%">
   <tr>
      <td><strong>View</strong></td>
      <td><strong>Dark</strong></td>
      <td><strong>Light</strong></td>
   </tr>
   <tr>
      <td>Dock Document</td>
      <td><img src="https://raw.githubusercontent.com/Dirkster99/Docu/master/AvalonDock/VS2013/AD_MLib/Dark/DockDocument.png" alt="Classic Dark Dock Document" width="400"></td>
      <td><img src="https://raw.githubusercontent.com/Dirkster99/Docu/master/AvalonDock/VS2013/AD_MLib/Light/DockDocument.png" alt="Classic Light Dock Document" width="400"></td>
   </tr>
   <tr>
      <td>Dock Tool Window</td>
      <td><img src="https://raw.githubusercontent.com/Dirkster99/Docu/master/AvalonDock/VS2013/AD_MLib/Dark/DockToolWindow.png" alt="Classic Dark Dock Tool Window" width="400"></td>
      <td><img src="https://raw.githubusercontent.com/Dirkster99/Docu/master/AvalonDock/VS2013/AD_MLib/Light/DockToolWindow.png" alt="Classic Light Dock Tool Window" width="400"></td>
   </tr>
   <tr>
      <td>Document Workspace</td>
      <td><img src="https://raw.githubusercontent.com/Dirkster99/Docu/master/AvalonDock/VS2013/AD_MLib/Dark/Document.png" alt="Classic Dark Document" width="400"></td>
      <td><img src="https://raw.githubusercontent.com/Dirkster99/Docu/master/AvalonDock/VS2013/AD_MLib/Light/Document.png" alt="Classic Light Document" width="400"></td>
   </tr>
   <tr>
      <td>Tool Window</td>
      <td><img src="https://raw.githubusercontent.com/Dirkster99/Docu/master/AvalonDock/VS2013/AD_MLib/Dark/ToolWindow.png" alt="Classic Dark Tool Window" width="400"></td>
      <td><img src="https://raw.githubusercontent.com/Dirkster99/Docu/master/AvalonDock/VS2013/AD_MLib/Light/ToolWindow.png" alt="Classic Light Tool Window" width="400"></td>
   </tr>
</table>

---

## Documentation, Internals & Roadmap

- **[v5 Documentation Suite (`documentation/`)](documentation/index.md)** — **43-page** user guide, Caliburn.Micro integration reference, tutorials, theme gallery, [Known Engine Quirks](documentation/api-reference/known-engine-quirks.md), [Source Code Map](documentation/concepts/source-code-map.md), [Fork Differences](documentation/fork-differences.md), migration checklist, and API reference
- **[Fork Roadmap (`ROADMAP.md`)](ROADMAP.md)** — `net48` dependency hardening, sample modernization, cancelled Phase 3 BCIL decision, completed **`AvalonDox`** identity cutover, and release-time [SomaFrameQD](https://github.com/NTLDR2/SomaFrameQD) vendoring
- **[Caliburn.Micro AI-Ready Internals (`NTLDR2/Caliburn.Micro`)](https://github.com/NTLDR2/Caliburn.Micro)** — Companion AI-friendly repository documenting Caliburn.Micro `6.0-beta` internals inside-out for Caliburn.Micro + AvalonDox v5 applications
- **[AI Agent Orientation (`AGENTS.md`)](AGENTS.md)** — Guardrails, build/test commands, v4 → v5 anti-hallucination rules, and documentation lookup map
- **[Engine Internals Deep Dive (`SKILL.md`)](.agents/skills/avalondox-internals/SKILL.md)** — Inside-out explanation of the 3 parallel trees, `LayoutItem` depth ordering, `LayoutSyncBridge`, 6-zone sidebars, windowing/airspace, and DTO fixup
- **[WPF Theme Architecture & Best Practices (`THEMES-ANALYSIS-AND-BEST-PRACTICES.md`)](source/Components/THEMES-ANALYSIS-AND-BEST-PRACTICES.md)** — Complete 3-tier theme analysis, [Themes Overview](documentation/themes/index.md), and the standalone 6-tool [ThemeSuperTestApp (`AvalonDox.Diagnostics`)](https://github.com/NTLDR2/AvalonDox.Diagnostics) (`F12` dual-mode screenshots + Antigravity XML `AgentBridge`)
- **[Repository Map (`REPO_MAP.md`)](REPO_MAP.md)** & **[SLOC Report (`SLOC_Report.md`)](SLOC_Report.md)** — Complete directory map and source metrics
- **[Attribution & Credits (`ATTRIBUTION.md`)](ATTRIBUTION.md)**, **[Contributing Guidelines (`CONTRIBUTING.md`)](CONTRIBUTING.md)** & **[License — Ms-PL (`LICENSE`)](LICENSE)**
- **Upstream Creator Repository:** [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock) | [Upstream Releases](https://github.com/Dirkster99/AvalonDock/releases)
