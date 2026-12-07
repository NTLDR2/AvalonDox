---
title: Expression Theme
layout: default
parent: Themes
nav_order: 4
description: "Expression Blend-inspired Dark and Light themes for creative, media, and design tools."
---

# Expression Theme (`Type1Legacy`)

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

`ExpressionDarkTheme` and `ExpressionLightTheme` (shipped in `AvalonDox.Themes.Type1Legacy`) deliver the high-contrast charcoal **Dark** and neutral **Light** styling inspired by Microsoft Expression Blend. They are well suited for creative tools, 3D viewports, node editors, timelines, and inspection panels, and render `IconSource` icons directly in both document and tool window tabs.

---

## Installation

Install `AvalonDox.Themes.Type1Legacy` (`5.1.1`) from `nuget.org` or reference the project from vendored source (see [Installation](../getting-started/installation.md)):

```xml
<ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type1Legacy\AvalonDox.Themes.Type1Legacy.csproj" />
```

| Property | Value |
|:---------|:------|
| **Project** | `source/Components/AvalonDox.Themes.Type1Legacy/AvalonDox.Themes.Type1Legacy.csproj` |
| **Package ID** | `AvalonDox.Themes.Type1Legacy` (`5.1.1` on `nuget.org`) |
| **Assembly** | `AvalonDox.Themes.Type1Legacy` |
| **CLR Namespace** | `AvalonDox.Themes.Type1Legacy` |
| **Theme Classes** | `ExpressionDarkTheme`, `ExpressionLightTheme` |
| **Default `Theme.Name` Values** | `ExpressionDark`, `ExpressionLight` |
| **Spline Control** | `AvalonDox.Themes.Type1Legacy.Controls.ExpressionSplineBorder` |
| **Document Tab Icons** | Supported (`IconSource` displayed directly in tab headers) |

---

## Usage

### XAML

```xml
<Window x:Class="MyApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager x:Name="dockManager">
        <avalonDox:DockingManager.Theme>
            <avalonDox:ExpressionDarkTheme />
            <!-- Or: <avalonDox:ExpressionLightTheme /> -->
        </avalonDox:DockingManager.Theme>

        <!-- Layout -->
    </avalonDox:DockingManager>
</Window>
```

### Code-Behind

```csharp
using AvalonDox;
using AvalonDox.Themes.Type1Legacy;

namespace MyApp
{
    public static class ExpressionUsageSample
    {
        public static void Apply(DockingManager dockManager)
        {
            dockManager.Theme = new ExpressionDarkTheme();
            // Switch to Expression Light:
            dockManager.Theme = new ExpressionLightTheme();
        }
    }
}
```

---

## Pack URIs, Brush Customization & Notes

**Source:** `source/Components/AvalonDox.Themes.Type1Legacy/ExpressionDarkTheme.cs`, `source/Components/AvalonDox.Themes.Type1Legacy/ExpressionLightTheme.cs`, `source/Components/AvalonDox.Themes.Type1Legacy/Themes/Expression/DarkBrushes.xaml`, `source/Components/AvalonDox.Themes.Type1Legacy/Themes/Expression/Theme.xaml`

| Pack URI | Description |
|:---------|:------------|
| `/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/DarkTheme.xaml` | Dark variant returned by `ExpressionDarkTheme.GetResourceUri()` |
| `/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/LightTheme.xaml` | Light variant returned by `ExpressionLightTheme.GetResourceUri()` |
| `/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/DarkBrushes.xaml` | Charcoal brush palette (`AvalonDox_Expression_BaseColor1`..`5`, `8`..`11`, `13`, `NavigatorWindow*`) |
| `/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/LightBrushes.xaml` | Light brush palette (`AvalonDox_Expression_BaseColor1`.. keys) |
| `/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/Theme.xaml` | Shared control templates merged by `DarkTheme.xaml` and `LightTheme.xaml` |

Because `DarkTheme.xaml` and `LightTheme.xaml` merge both their brush palettes and `Theme.xaml` control templates (referencing brushes via `{DynamicResource}`), you can create a custom pack-URI `Theme` by merging `DarkTheme.xaml` and overriding `AvalonDox_Expression_BaseColor*` keys in the outer dictionary:

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
                    xmlns:po="http://schemas.microsoft.com/winfx/2006/xaml/presentation/options"
                    mc:Ignorable="po">

    <ResourceDictionary.MergedDictionaries>
        <ResourceDictionary Source="/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/DarkTheme.xaml" />
    </ResourceDictionary.MergedDictionaries>

    <!-- Override selected tab / active floating header / hover highlight surface -->
    <SolidColorBrush x:Key="AvalonDox_Expression_BaseColor10" Color="#FF3B82F6" po:Freeze="True" />
</ResourceDictionary>
```

{: .note }
> AvalonDox v5 includes updated docking target overlay hints (`#494`, `#634`), native [`ToggleDockingManager`](../guides/toggle-docking-manager.md) sidebar support (`#636`), `100%` frozen brushes (`po:Freeze="True"`) and cached `ExpressionSplineBorder` geometry, `LayoutDocumentPane.ShowHeader` visibility support, and working auto-hide flyout header right-click context menus in both `ExpressionDarkTheme` and `ExpressionLightTheme`.

---

## See Also

- [VS Theme](vs.md) — Visual Studio 2015, 2022, and 2026 themes (`Type3New`).
- [Custom Themes](../guides/custom-themes.md) — Customize brushes or build your own `Theme` subclass.