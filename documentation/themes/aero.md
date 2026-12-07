---
title: Aero Theme
layout: default
parent: Themes
nav_order: 6
description: "Classic Windows 7 Aero theme with soft gradients and AeroColors resource keys."
---

# Aero Theme (`Type1Legacy`)

<!-- fork-guardrails:start -->

{: .warning }
> **Fork guardrails: NTLDR2/AvalonDock `v5.1.0`.** Read these before copying code from this page.
>
> - **App target:** WPF on `net48` only (`<TargetFramework>net48</TargetFramework>`, `<UseWPF>true</UseWPF>`), built with the .NET SDK 8.0+ and `<LangVersion>12</LangVersion>`. There are no `net8.0-windows`+ builds.
> - **Consume from source, never from nuget.org.** Use a `ProjectReference` to `source/Components/*/*.csproj`, or a local feed packed from this repository. `dotnet add package Dirkster.AvalonDock*` against nuget.org resolves the **upstream** Dirkster99 packages. See `documentation/getting-started/installation.md`.
> - **No `System.Text.Json` and no Microsoft out-of-band (OOB) BCL packages.** Do not add `System.Text.Json`, `System.Memory`, `System.Threading.Tasks.Extensions`, `Microsoft.Bcl.*`, or newer `Microsoft.Extensions.*` packages.
> - **`Microsoft.Extensions.DependencyInjection` and `.Abstractions` are pinned to exactly `[2.1.1]`.** Never float or upgrade them.
> - **XAML namespace:** `xmlns:avalonDock="https://github.com/NTLDR2/AvalonDock"`. The `Dirkster99` URI does not resolve in this fork.
> - **MVVM:** Caliburn.Micro `6.0.15-beta`+ is the application framework, and `AvalonDock.Mvvm` is the primitive layer underneath it. Do not use `CommunityToolkit.Mvvm`.
> - **Removed in this fork:** `Serializer.Json`, `Themes.Arc`, `Mvvm.CommunityToolkit`. `VS2010Theme` is now `VisualStudio2010BlueTheme`.

<!-- fork-guardrails:end -->

`AeroTheme` (shipped in `Dirkster.AvalonDock.Themes.Type1Legacy`) provides classic Windows 7 Aero styling with soft blue-tinted `LinearGradientBrush` headers, curved spline tab borders (`AeroSplineBorder`), and full `IconSource` support on both document and tool window tabs. It fits naturally into traditional enterprise and desktop line-of-business WPF applications using standard Windows controls.

---

## Installation

Reference the project from source (see [Installation](../getting-started/installation.md); this package is not published on nuget.org):

```xml
<ProjectReference Include="$(AvalonDockComponents)AvalonDock.Themes.Type1Legacy\AvalonDock.Themes.Type1Legacy.csproj" />
```

| Property | Value |
|:---------|:------|
| **Project** | `source/Components/AvalonDock.Themes.Type1Legacy/AvalonDock.Themes.Type1Legacy.csproj` |
| **Package ID** | `Dirkster.AvalonDock.Themes.Type1Legacy` *(local feed only; not on nuget.org)* |
| **Assembly** | `AvalonDock.Themes.Type1Legacy` |
| **CLR Namespace** | `AvalonDock.Themes.Type1Legacy` |
| **Theme Class** | `AeroTheme` |
| **Default `Theme.Name`** | `Aero` |
| **Resource Keys Class** | `AvalonDock.Themes.Type1Legacy.AeroColors` |
| **Spline Control** | `AvalonDock.Themes.Type1Legacy.Controls.AeroSplineBorder` |
| **Document Tab Icons** | Supported (`IconSource` displayed directly in tab headers) |

---

## Usage

### XAML

```xml
<Window x:Class="MyApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDock="https://github.com/NTLDR2/AvalonDock">

    <avalonDock:DockingManager x:Name="dockManager">
        <avalonDock:DockingManager.Theme>
            <avalonDock:AeroTheme />
        </avalonDock:DockingManager.Theme>

        <!-- Layout -->
    </avalonDock:DockingManager>
</Window>
```

### Code-Behind

```csharp
using AvalonDock;
using AvalonDock.Themes.Type1Legacy;

namespace MyApp
{
    public static class AeroUsageSample
    {
        public static void Apply(DockingManager dockManager)
        {
            dockManager.Theme = new AeroTheme();
        }
    }
}
```

---

## Pack URIs & `AeroColors` Resource Keys

**Source:** `source/Components/AvalonDock.Themes.Type1Legacy/AeroTheme.cs`, `source/Components/AvalonDock.Themes.Type1Legacy/AeroColors.cs`, `source/Components/AvalonDock.Themes.Type1Legacy/Themes/Aero/Brushes.xaml`, `source/Components/AvalonDock.Themes.Type1Legacy/Themes/Aero/Theme.xaml`

| Pack URI | Description |
|:---------|:------------|
| `/AvalonDock.Themes.Type1Legacy;component/Themes/Aero/Theme.xaml` | Complete Aero theme dictionary returned by `AeroTheme.GetResourceUri()` |
| `/AvalonDock.Themes.Type1Legacy;component/Themes/Aero/Brushes.xaml` | Gradient and solid brushes keyed by `AvalonDock.Themes.Type1Legacy.AeroColors` |

`AvalonDock.Themes.Type1Legacy.AeroColors` exposes `public static readonly ComponentResourceKey` fields `BaseColor1Key` through `BaseColor17Key` and `BaseColor24Key` through `BaseColor33Key` (`BaseColor18Key`–`BaseColor23Key` are omitted, and `BaseColor29Key` is declared on `AeroColors` without an entry in `Brushes.xaml`). Merge `/AvalonDock.Themes.Type1Legacy;component/Themes/Aero/Theme.xaml` into a compiled XAML `ResourceDictionary` (Build Action `Page`), override any `AeroColors` key with `po:Freeze="True"`, and return its pack URI from a `Theme` subclass:

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
                    xmlns:po="http://schemas.microsoft.com/winfx/2006/xaml/presentation/options"
                    xmlns:aero="clr-namespace:AvalonDock.Themes.Type1Legacy;assembly=AvalonDock.Themes.Type1Legacy"
                    mc:Ignorable="po">

    <ResourceDictionary.MergedDictionaries>
        <ResourceDictionary Source="/AvalonDock.Themes.Type1Legacy;component/Themes/Aero/Theme.xaml" />
    </ResourceDictionary.MergedDictionaries>

    <!-- Override Aero BaseColor1 workspace gradient -->
    <LinearGradientBrush x:Key="{x:Static aero:AeroColors.BaseColor1Key}"
                         StartPoint="0,0" EndPoint="1,0"
                         po:Freeze="True">
        <GradientStop Offset="0" Color="#FFF0F4FA" />
        <GradientStop Offset="1" Color="#FFF8FAFC" />
    </LinearGradientBrush>
</ResourceDictionary>
```

```csharp
using System;
using AvalonDock.Themes;

namespace MyApp.Themes
{
    public sealed class CustomAeroTheme : Theme
    {
        public override Uri GetResourceUri()
            => new Uri("/MyApp;component/Themes/CustomAeroTheme.xaml", UriKind.Relative);
    }
}
```

---

## See Also

- [Metro Theme](metro.md) — Clean, flat Windows Modern UI light theme (`Type1Legacy`).
- [Visual Studio 2010 Blue Theme](visualstudio2010-blue.md) — Classic Visual Studio 2010 theme (`Type1Legacy`).
- [Themes Gallery](index.md) — Compare all three theme category packages and `GenericTheme`.