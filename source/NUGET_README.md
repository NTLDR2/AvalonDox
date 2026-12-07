# AvalonDox

**AvalonDox** (`v5.1.1`) is a WPF Document and Tool Window docking layout system for **`.NET Framework 4.8` (`net48`)** and **`.NET Standard 2.0` (`netstandard2.0`)**—powering Visual Studio, JetBrains Rider, and VS Code-style workspaces with tabbed documents, proportional split panes, auto-hide flyouts, 6-zone toggle sidebars, owned floating windows, and standalone OS tool windows.

**Upstream Lineage & Credits:** AvalonDox ([NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox)) is an independent `.NET Framework 4.8` fork of [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock) (`v5.1.0`), created and maintained upstream by **Dirk Bahle (`Dirkster99`)**, building on foundational work by **Adolfo Marinucci**, **Xceed Software Inc.** (`Xceed.Wpf.AvalonDock`), **Stefan Kneidl**, and AvalonDock Contributors. Licensed under **Ms-PL** (see `LICENSE` and `ATTRIBUTION.md` included in this package).

---

## Why AvalonDox?

- **Zero `System.Text.Json` & Zero Out-of-Band BCL Bloat:** Engineered specifically for `.NET Framework 4.8` (`net48`) desktop hosts (Windows 7 SP1 x64 through Windows 11) with **zero** `System.Text.Json`, `System.Memory`, `System.Buffers`, `System.Runtime.CompilerServices.Unsafe`, or `Microsoft.Bcl.AsyncInterfaces` dependencies and **zero** `<bindingRedirect>` entries.
- **Side-by-Side Identity & NGEN Readiness:** Distinct top-level `AvalonDox*` package IDs, assembly names, `AvalonDox.*` namespaces, exclusive `https://github.com/NTLDR2/AvalonDox` XAML namespace URI, and RSA-2048 strong-name signing (`PublicKeyToken=8450d0a5e6bfe430`, verified with 32-bit and 64-bit `ngen.exe`).
- **18 Built-In Zero-Dependency Themes:** Consolidated into 3 pure-C#/XAML theme packages (`Type1Legacy`, `Type2Hybrid`, `Type3New`) with 100% frozen `Freezable` resources.
- **v4/v5 XML Layout Compatibility:** `AvalonDox.Serializer.Xml` loads existing `<LayoutRoot>` XML layout files from AvalonDock v4 and AvalonDock v5 unchanged.

---

## The 8 AvalonDox Packages

| Package ID | Target | Dependencies | Contents |
|:-----------|:-------|:-------------|:---------|
| [`AvalonDox`](https://www.nuget.org/packages/AvalonDox) | `net48` | `AvalonDox.Core` | `DockingManager`, `ToggleDockingManager`, layout tree, controls, `GenericTheme` |
| [`AvalonDox.Core`](https://www.nuget.org/packages/AvalonDox.Core) | `netstandard2.0` | *(none)* | UI-agnostic interfaces (`IDockable`, `IToolbox`, `IRootDock`, `IDockLayoutService`), 17 DTOs |
| [`AvalonDox.Mvvm`](https://www.nuget.org/packages/AvalonDox.Mvvm) | `netstandard2.0` | `AvalonDox.Core` | Zero-dependency MVVM primitives (`DockableBase`, `ToolboxBase`, `DockLayoutService`) |
| [`AvalonDox.DependencyInjection`](https://www.nuget.org/packages/AvalonDox.DependencyInjection) | `netstandard2.0` | `AvalonDox.Core`, `AvalonDox.Mvvm`, `Microsoft.Extensions.DependencyInjection*` **`[2.1.1]`** | `AddDockLayoutService`, `DockLayoutBuilder`, `DockingOptions`, `ToggleDockOptions` |
| [`AvalonDox.Serializer.Xml`](https://www.nuget.org/packages/AvalonDox.Serializer.Xml) | `netstandard2.0` | `AvalonDox.Core` | `XmlLayoutSerializer` (inbox `System.Xml.Serialization`, v4 XML compatible) |
| [`AvalonDox.Themes.Type1Legacy`](https://www.nuget.org/packages/AvalonDox.Themes.Type1Legacy) | `net48` | `AvalonDox` | `AeroTheme`, `ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, `VisualStudio2010BlueTheme` |
| [`AvalonDox.Themes.Type2Hybrid`](https://www.nuget.org/packages/AvalonDox.Themes.Type2Hybrid) | `net48` | `AvalonDox`, `AvalonDox.Themes.Type3New` | `Vs2013DarkTheme`, `Vs2013LightTheme`, `Vs2013BlueTheme` |
| [`AvalonDox.Themes.Type3New`](https://www.nuget.org/packages/AvalonDox.Themes.Type3New) | `net48` | `AvalonDox` | `VsTheme`, `VS2015*Theme`, `VS2022*Theme`, `VS2026*Theme` (`Dark`, `Light`, `Blue`) |

**Important Guardrails:**
- Install **`AvalonDox*`**, never upstream `Dirkster.AvalonDock*` (which uses incompatible namespaces and pulls `System.Text.Json` / OOB dependencies on `net48`).
- If you reference `AvalonDox.DependencyInjection`, keep `Microsoft.Extensions.DependencyInjection` and `.Abstractions` pinned to **`[2.1.1]`** (the highest non-deprecated release with zero OOB BCL dependencies on `net48`).

---

## Quick Start (`net48` WPF)

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net48</TargetFramework>
    <UseWPF>true</UseWPF>
    <LangVersion>12</LangVersion>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="AvalonDox" Version="5.1.1" />
    <PackageReference Include="AvalonDox.Themes.Type3New" Version="5.1.1" />
    <PackageReference Include="AvalonDox.Mvvm" Version="5.1.1" />
    <PackageReference Include="AvalonDox.Serializer.Xml" Version="5.1.1" />
  </ItemGroup>
</Project>
```

Declare your docking workspace using the exclusive **`https://github.com/NTLDR2/AvalonDox`** (`avalonDox:`) XAML namespace:

```xml
<Window x:Class="MyDockingApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        Title="My Docking Workspace" Height="600" Width="960">

    <avalonDox:DockingManager x:Name="dockManager">
        <avalonDox:DockingManager.Theme>
            <avalonDox:VS2026DarkTheme />
        </avalonDox:DockingManager.Theme>

        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel Orientation="Horizontal">
                <avalonDox:LayoutAnchorablePane DockWidth="240">
                    <avalonDox:LayoutAnchorable Title="Explorer" ContentId="explorer" />
                </avalonDox:LayoutAnchorablePane>
                <avalonDox:LayoutDocumentPane>
                    <avalonDox:LayoutDocument Title="Welcome.md" ContentId="welcome" />
                </avalonDox:LayoutDocumentPane>
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</Window>
```

---

## Documentation & Source Repository

- **Documentation Site (43 pages):** [https://ntldr2.github.io/AvalonDox/](https://ntldr2.github.io/AvalonDox/)
- **Source & Releases:** [https://github.com/NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox)
