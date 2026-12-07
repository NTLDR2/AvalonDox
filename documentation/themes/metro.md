---
title: Metro Theme
layout: default
parent: Themes
nav_order: 5
description: "Clean, flat Metro light theme with crisp borders and sky-blue accents."
---

# Metro Theme (`Type1Legacy`)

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

`MetroTheme` (shipped in `AvalonDox.Themes.Type1Legacy`) provides a clean, flat Modern UI / Windows 8 light theme with crisp single-pixel borders, generous whitespace, `#41B1E1` sky-blue accents, and full `IconSource` tab icon rendering.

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
| **Theme Class** | `MetroTheme` |
| **Default `Theme.Name`** | `Metro` |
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
            <avalonDox:MetroTheme />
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
    public static class MetroUsageSample
    {
        public static void Apply(DockingManager dockManager)
        {
            dockManager.Theme = new MetroTheme();
        }
    }
}
```

---

## Pack URIs & Compact 7-Brush Palette

**Source:** `source/Components/AvalonDox.Themes.Type1Legacy/MetroTheme.cs`, `source/Components/AvalonDox.Themes.Type1Legacy/Themes/Metro/Brushes.xaml`, `source/Components/AvalonDox.Themes.Type1Legacy/Themes/Metro/Theme.xaml`

`MetroTheme` uses one of the simplest brush dictionaries in AvalonDox—just seven `SolidColorBrush` keys in `/AvalonDox.Themes.Type1Legacy;component/Themes/Metro/Brushes.xaml`—making it straightforward to re-accent in a custom XAML `ResourceDictionary`:

| Resource Key (`x:Key`) | Default Color | Role |
|:-----------------------|:--------------|:-----|
| `AvalonDox_ThemeMetro_BaseColor1` | `White` (`#FFFFFFFF`) | Primary surface background |
| `AvalonDox_ThemeMetro_BaseColor2` | `Black` (`#FF000000`) | Primary foreground text |
| `AvalonDox_ThemeMetro_BaseColor3` | `#41B1E1` | Primary accent (active headers, tabs, highlights) |
| `AvalonDox_ThemeMetro_BaseColor4` | `#5EA1C0` | Secondary accent / hover border |
| `AvalonDox_ThemeMetro_BaseColor5` | `#333333` | Inactive tab and caption text |
| `AvalonDox_ThemeMetro_BaseColor6` | `#8C8E94` | Floating window border |
| `AvalonDox_ThemeMetro_BaseColor7` | `#EEEEEE` | Splitter (`LayoutGridResizerControl`), `NavigatorWindow` list surface, and `ToggleDockButton` checked/hover fill |

To override the `#41B1E1` accent, merge `/AvalonDox.Themes.Type1Legacy;component/Themes/Metro/Theme.xaml` into `Themes/TealMetroTheme.xaml` (Build Action `Page`), redefine `AvalonDox_ThemeMetro_BaseColor3` and `AvalonDox_ThemeMetro_BaseColor4` with `po:Freeze="True"`, and return that pack URI from a `Theme` subclass:

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
                    xmlns:po="http://schemas.microsoft.com/winfx/2006/xaml/presentation/options"
                    mc:Ignorable="po">

    <ResourceDictionary.MergedDictionaries>
        <ResourceDictionary Source="/AvalonDox.Themes.Type1Legacy;component/Themes/Metro/Theme.xaml" />
    </ResourceDictionary.MergedDictionaries>

    <SolidColorBrush x:Key="AvalonDox_ThemeMetro_BaseColor3" Color="#FF0D9488" po:Freeze="True" />
    <SolidColorBrush x:Key="AvalonDox_ThemeMetro_BaseColor4" Color="#FF14B8A6" po:Freeze="True" />
</ResourceDictionary>
```

```csharp
using System;
using AvalonDox.Themes;

namespace MyApp.Themes
{
    public sealed class TealMetroTheme : Theme
    {
        public override Uri GetResourceUri()
            => new Uri("/MyApp;component/Themes/TealMetroTheme.xaml", UriKind.Relative);
    }
}
```

---

## See Also

- [Aero Theme](aero.md) — Classic Windows Aero light theme (`Type1Legacy`).
- [VS Theme](vs.md) — Visual Studio 2015, 2022, and 2026 themes (`Type3New`).
- [Custom Themes](../guides/custom-themes.md) — Create reusable custom themes.