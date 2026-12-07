---
title: "Tutorial: Styling & Theming"
layout: default
parent: Tutorials
nav_order: 3
description: "Build a WPF docking application with live switching across AvalonDox theme packages, persisted user theme preferences, and custom corporate themes."
---

# Tutorial: Styling & Theming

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

In this tutorial you will build a **Caliburn.Micro `6.0.15-beta`** WPF application that switches live across AvalonDox theme packages (plus `GenericTheme`) via **`AvalonDox.ThemeManager`** (`IThemeManager`), synchronizes the host window chrome with light and dark themes, persists the user's selected `Theme.Name` across restarts, and adds custom corporate themes across both `Type3New` (`DictionaryTheme`) and `Type1Legacy` (pure XAML `Theme`).

---

## Prerequisites

Create a new WPF application from the [Canonical Consumer Project](../getting-started/installation.md#canonical-consumer-project) (`net48`, `LangVersion` 12, `Nullable` enabled, AvalonDox referenced from source; never install `Dirkster.AvalonDock*` from nuget.org). Keep `<RootNamespace>` and `<AssemblyName>` at `AvalonDoxThemeDemo` and delete the generated `MainWindow.xaml` / `MainWindow.xaml.cs`:

Use the same folder layout as the [Quick Start](../getting-started/quick-start.md), so the canonical `AvalonDoxComponents` path (`..\..\vendor\AvalonDox\source\Components\`) resolves.

```powershell
mkdir AvalonDoxThemeDemoSolution
cd AvalonDoxThemeDemoSolution
git init
git submodule add https://github.com/NTLDR2/AvalonDox.git vendor/AvalonDox
dotnet new wpf -n AvalonDoxThemeDemo -o src/AvalonDoxThemeDemo
# Replace src/AvalonDoxThemeDemo/AvalonDoxThemeDemo.csproj with the canonical consumer project, then keep these references:
```

```xml
<PropertyGroup>
  <WarningsAsErrors>$(WarningsAsErrors);CS0612;CS0618;CS0672</WarningsAsErrors>
</PropertyGroup>

<ItemGroup>
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox\AvalonDox.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type3New\AvalonDox.Themes.Type3New.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type1Legacy\AvalonDox.Themes.Type1Legacy.csproj" />
  <PackageReference Include="Caliburn.Micro" Version="6.0.15-beta" />
</ItemGroup>
```

---

## Step 1: Review All 18 Built-in Theme Classes

Across the three theme category packages (`Type3New`, `Type2Hybrid`, `Type1Legacy`) and `AvalonDox`, **18 ready-to-use `Theme` classes** are available (plus `VsTheme` in `Type3New` for loading `.vstheme`, `.vstheme.gz`, and Visual Studio 2026 `.json` files). Note that `AvalonDox.Themes.Type2Hybrid` has a `ProjectReference` to `AvalonDox.Themes.Type3New`, so both projects must be present if you add `Vs2013*Theme` later:

| Theme Class | CLR Namespace | Assembly / Package ID | Direct Base | Default `Theme.Name` | Palette |
|:------------|:--------------|:----------------------|:------------|:---------------------|:--------|
| `VS2026DarkTheme` | `AvalonDox.Themes.Type3New` | `AvalonDox.Themes.Type3New` | `VsTheme` | `VS2026Dark` | Dark |
| `VS2026LightTheme` | `AvalonDox.Themes.Type3New` | `AvalonDox.Themes.Type3New` | `VsTheme` | `VS2026Light` | Light |
| `VS2026BlueTheme` | `AvalonDox.Themes.Type3New` | `AvalonDox.Themes.Type3New` | `VsTheme` | `VS2026Blue` | Blue |
| `VS2022DarkTheme` | `AvalonDox.Themes.Type3New` | `AvalonDox.Themes.Type3New` | `VsTheme` | `VS2022Dark` | Dark |
| `VS2022LightTheme` | `AvalonDox.Themes.Type3New` | `AvalonDox.Themes.Type3New` | `VsTheme` | `VS2022Light` | Light |
| `VS2022BlueTheme` | `AvalonDox.Themes.Type3New` | `AvalonDox.Themes.Type3New` | `VsTheme` | `VS2022Blue` | Blue |
| `VS2015DarkTheme` | `AvalonDox.Themes.Type3New` | `AvalonDox.Themes.Type3New` | `VsTheme` | `VS2015Dark` | Dark |
| `VS2015LightTheme` | `AvalonDox.Themes.Type3New` | `AvalonDox.Themes.Type3New` | `VsTheme` | `VS2015Light` | Light |
| `VS2015BlueTheme` | `AvalonDox.Themes.Type3New` | `AvalonDox.Themes.Type3New` | `VsTheme` | `VS2015Blue` | Blue |
| `Vs2013DarkTheme` | `AvalonDox.Themes.Type2Hybrid` | `AvalonDox.Themes.Type2Hybrid` *(requires `Type3New`)* | `DictionaryTheme` | `Vs2013Dark` | Dark |
| `Vs2013LightTheme` | `AvalonDox.Themes.Type2Hybrid` | `AvalonDox.Themes.Type2Hybrid` *(requires `Type3New`)* | `DictionaryTheme` | `Vs2013Light` | Light |
| `Vs2013BlueTheme` | `AvalonDox.Themes.Type2Hybrid` | `AvalonDox.Themes.Type2Hybrid` *(requires `Type3New`)* | `DictionaryTheme` | `Vs2013Blue` | Blue |
| `VisualStudio2010BlueTheme` | `AvalonDox.Themes.Type1Legacy` | `AvalonDox.Themes.Type1Legacy` | `Theme` | **`VisualStudio2010-Blue`** | Blue-Gray |
| `ExpressionDarkTheme` | `AvalonDox.Themes.Type1Legacy` | `AvalonDox.Themes.Type1Legacy` | `Theme` | `ExpressionDark` | Dark |
| `ExpressionLightTheme` | `AvalonDox.Themes.Type1Legacy` | `AvalonDox.Themes.Type1Legacy` | `Theme` | `ExpressionLight` | Light |
| `MetroTheme` | `AvalonDox.Themes.Type1Legacy` | `AvalonDox.Themes.Type1Legacy` | `Theme` | `Metro` | Light |
| `AeroTheme` | `AvalonDox.Themes.Type1Legacy` | `AvalonDox.Themes.Type1Legacy` | `Theme` | `Aero` | Light |
| `GenericTheme` | `AvalonDox.Themes.Type1Legacy` | `AvalonDox` *(built-in)* | `Theme` | `Generic` | System |

*(This tutorial's `.csproj` above references `AvalonDox`, `Themes.Type3New`, and `Themes.Type1Legacy`; add `Themes.Type2Hybrid` as well if you also include `Vs2013*Theme` in your selector.)*

---

## Step 2: Create Custom Branded Themes

Before building the theme selector, let's create two XAML-backed custom themes demonstrating the two distinct architectures in AvalonDox:

1. **`CorporateTheme : DictionaryTheme` (`Type3New` VS 2022 templates):** Layers a small compiled `Themes/BrandOverrides.xaml` dictionary over `new VS2022DarkTheme().ThemeResourceDictionary`. *(Important: `/AvalonDox.Themes.Type3New;component/Themes/VS2022/Generic.xaml` contains templates only and defines zero `ResourceKeys` brushes of its own—merging `VS2022/Generic.xaml` without a complete base dictionary leaves ~74 `DynamicResource` keys unresolved. You can also supply a `.json` or `.vstheme` palette file via `{avalonDox:VsTheme Path=..., BasePalette=VS2022Dark, Name=...}` or `VsTheme.FromJson`; see [VS Theme](../themes/vs.md).)*
2. **`CorporateExpressionTheme : Theme` (`Type1Legacy` pure XAML pack-URI):** Merges the self-contained `/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/DarkTheme.xaml` dictionary (which includes all of its own brushes and templates) and overrides accent keys directly in XAML.

### `Themes/BrandOverrides.xaml`

Create a `Themes` folder and add `Themes/BrandOverrides.xaml` (Build Action **`Page`**) containing your corporate `AvalonDox.Themes.Type3New.Themes.ResourceKeys` overrides with `po:Freeze="True"` and `mc:Ignorable="po"`:

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
                    xmlns:po="http://schemas.microsoft.com/winfx/2006/xaml/presentation/options"
                    xmlns:avalonDoxControls="clr-namespace:AvalonDox.Controls;assembly=AvalonDox"
                    xmlns:vsKeys="clr-namespace:AvalonDox.Themes.Type3New.Themes;assembly=AvalonDox.Themes.Type3New"
                    mc:Ignorable="po">

    <!-- Corporate Teal Accent -->
    <Color x:Key="{x:Static vsKeys:ResourceKeys.ControlAccentColorKey}">#FF009688</Color>
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.ControlAccentBrushKey}"
                     po:Freeze="True" Color="#FF009688" />

    <!-- Deep Slate Surfaces -->
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.Background}"
                     po:Freeze="True" Color="#FF141B22" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.TabBackground}"
                     po:Freeze="True" Color="#FF1B242E" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.PanelBorderBrush}"
                     po:Freeze="True" Color="#FF293645" />

    <!-- Active Document Tab & Tool Window Caption -->
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.DocumentWellTabSelectedActiveBackground}"
                     po:Freeze="True" Color="#FF009688" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.DocumentWellTabSelectedActiveText}"
                     po:Freeze="True" Color="#FFFFFFFF" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.ToolWindowCaptionActiveBackground}"
                     po:Freeze="True" Color="#FF009688" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.ToolWindowCaptionActiveText}"
                     po:Freeze="True" Color="#FFFFFFFF" />

    <!-- Hover & Drop Indicators -->
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.AutoHideTabHoveredBorder}"
                     po:Freeze="True" Color="#FF26A69A" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.AutoHideTabHoveredText}"
                     po:Freeze="True" Color="#FF26A69A" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.DockingButtonForegroundBrushKey}"
                     po:Freeze="True" Color="#FF009688" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.PreviewBoxBorderBrushKey}"
                     po:Freeze="True" Color="#FF009688" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.PreviewBoxBackgroundBrushKey}"
                     po:Freeze="True" Color="#44009688" />

    <!-- ToggleDockingManager Sidebar Button Foreground -->
    <SolidColorBrush x:Key="{x:Static avalonDoxControls:ToggleDockButton.ForegroundBrushKey}"
                     po:Freeze="True" Color="#FFB0BEC5" />
</ResourceDictionary>
```

### `Themes/CorporateTheme.cs`

Create `Themes/CorporateTheme.cs` subclassing `DictionaryTheme` so an outer `ResourceDictionary` merges the full `VS2022DarkTheme` dictionary first and `BrandOverrides.xaml` second (in WPF `MergedDictionaries`, later dictionaries override earlier ones):

```csharp
using System;
using System.Windows;
using AvalonDox.Themes;
using AvalonDox.Themes.Type3New;

namespace AvalonDoxThemeDemo.Themes;

public sealed class CorporateTheme : DictionaryTheme
{
    protected override string DefaultName => "Corporate Teal";

    protected override ResourceDictionary CreateResourceDictionary()
    {
        var outer = new ResourceDictionary();
        outer.MergedDictionaries.Add(new VS2022DarkTheme().ThemeResourceDictionary);
        outer.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri(
                "/AvalonDoxThemeDemo;component/Themes/BrandOverrides.xaml",
                UriKind.Relative)
        });
        return outer;
    }
}
```

### `Themes/CorporateExpressionTheme.xaml` and `Themes/CorporateExpressionTheme.cs` (Pure XAML Pack-URI Option)

For a pure XAML pack-URI `Theme` built on a self-contained `Type1Legacy` base dictionary, add `Themes/CorporateExpressionTheme.xaml` and `Themes/CorporateExpressionTheme.cs`:

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
                    xmlns:po="http://schemas.microsoft.com/winfx/2006/xaml/presentation/options"
                    mc:Ignorable="po">

    <ResourceDictionary.MergedDictionaries>
        <ResourceDictionary Source="/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/DarkTheme.xaml" />
    </ResourceDictionary.MergedDictionaries>

    <SolidColorBrush x:Key="AvalonDox_Expression_BaseColor1" Color="#FF1B242E" po:Freeze="True" />
    <SolidColorBrush x:Key="AvalonDox_Expression_BaseColor4" Color="#FF141B22" po:Freeze="True" />
    <SolidColorBrush x:Key="AvalonDox_Expression_BaseColor8" Color="#FF222D3A" po:Freeze="True" />
    <SolidColorBrush x:Key="AvalonDox_Expression_BaseColor10" Color="#FF009688" po:Freeze="True" />
</ResourceDictionary>
```

```csharp
using System;
using AvalonDox.Themes;

namespace AvalonDoxThemeDemo.Themes;

public sealed class CorporateExpressionTheme : Theme
{
    protected override string DefaultName => "Corporate Expression";

    public override Uri GetResourceUri()
    {
        return new Uri(
            "/AvalonDoxThemeDemo;component/Themes/CorporateExpressionTheme.xaml",
            UriKind.Relative);
    }
}
```

---

## Step 3: Add a Dynamic C# Palette Theme (`DictionaryTheme`)

You can also create a custom accent theme purely in C# without writing an extra XAML file by subclassing `DictionaryTheme` on top of `VS2022DarkTheme`:

```csharp
using System.Windows;
using System.Windows.Media;
using AvalonDox.Themes;
using AvalonDox.Themes.Type3New;
using VsKeys = AvalonDox.Themes.Type3New.Themes.ResourceKeys;

namespace AvalonDoxThemeDemo.Themes;

public sealed class NordFrostTheme : DictionaryTheme
{
    protected override string DefaultName => "Nord Frost";

    protected override ResourceDictionary CreateResourceDictionary()
    {
        var dict = new VS2022DarkTheme().ThemeResourceDictionary;

        var accent = Color.FromRgb(0x88, 0xC0, 0xD0);
        var accentBrush = Frozen(accent);
        var darkText = Frozen(Color.FromRgb(0x2E, 0x34, 0x40));

        dict[VsKeys.ControlAccentColorKey] = accent;
        dict[VsKeys.ControlAccentBrushKey] = accentBrush;
        dict[VsKeys.Background] = Frozen(Color.FromRgb(0x2E, 0x34, 0x40));
        dict[VsKeys.TabBackground] = Frozen(Color.FromRgb(0x3B, 0x42, 0x52));
        dict[VsKeys.PanelBorderBrush] = Frozen(Color.FromRgb(0x43, 0x4C, 0x5E));
        dict[VsKeys.DocumentWellTabSelectedActiveBackground] = accentBrush;
        dict[VsKeys.DocumentWellTabSelectedActiveText] = darkText;
        dict[VsKeys.ToolWindowCaptionActiveBackground] = accentBrush;
        dict[VsKeys.ToolWindowCaptionActiveText] = darkText;
        dict[VsKeys.DockingButtonForegroundBrushKey] = accentBrush;
        dict[VsKeys.PreviewBoxBorderBrushKey] = accentBrush;

        return dict;
    }

    private static SolidColorBrush Frozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}
```

---

## Step 4: Build the UI-Agnostic Theme Option and Persistence Model

Because `AvalonDox.ThemeManager` (`IThemeManager` in `AvalonDox.Core`) indexes registered themes case-insensitively by `Theme.Name`, `ThemeOption` needs only the string `ThemeName`, a friendly `DisplayName`, and `IsDark`—keeping `ShellViewModel` completely free of WPF `DependencyObject` / `Brush` types:

**File: `Models/ThemeOption.cs`**

```csharp
using System.Collections.Generic;

namespace AvalonDoxThemeDemo.Models;

// A sealed class with a C# 12 primary constructor. Avoid `record` here: positional records
// generate `init` accessors, which need System.Runtime.CompilerServices.IsExternalInit,
// a type that .NET Framework 4.8 does not have (error CS0518).
public sealed class ThemeOption(string themeName, string displayName, bool isDark)
{
    public string ThemeName { get; } = themeName;
    public string DisplayName { get; } = displayName;
    public bool IsDark { get; } = isDark;

    // ThemeName matches each Theme's DefaultName (note hyphenated "VisualStudio2010-Blue"):
    public static IReadOnlyList<ThemeOption> All { get; } = new ThemeOption[]
    {
        new("VS2026Dark",           "Visual Studio 2026 Dark",      isDark: true),
        new("VS2026Light",          "Visual Studio 2026 Light",     isDark: false),
        new("VisualStudio2010-Blue","Visual Studio 2010 Blue",      isDark: false),
        new("ExpressionDark",       "Expression Dark",              isDark: true),
        new("ExpressionLight",      "Expression Light",             isDark: false),
        new("Metro",                "Metro",                        isDark: false),
        new("Aero",                 "Aero",                         isDark: false),
        new("Generic",              "Generic (System)",             isDark: false),
        new("Corporate Teal",       "Corporate Teal (VS2022)",      isDark: true),
        new("Corporate Expression", "Corporate Expression (XAML)",  isDark: true),
        new("Nord Frost",           "Nord Frost (C#)",              isDark: true)
    };

    public override string ToString() => DisplayName;
}
```

Create `Services/UserSettingsService.cs` to persist the user's chosen `ThemeName` in `%LOCALAPPDATA%` using `System.Xml.Linq`:

```csharp
using System;
using System.IO;
using System.Xml.Linq;

namespace AvalonDoxThemeDemo.Services;

public sealed class UserSettings
{
    public string ThemeName { get; set; } = "VS2026Dark";
}

public static class UserSettingsService
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AvalonDoxThemeDemo",
        "settings.xml");

    public static UserSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var doc = XDocument.Load(SettingsPath);
                var themeName = doc.Root?.Attribute("ThemeName")?.Value;
                if (themeName is not null && !string.IsNullOrWhiteSpace(themeName))
                {
                    return new UserSettings { ThemeName = themeName };
                }
            }
        }
        catch
        {
            // Fall back to default settings if settings.xml is unreadable
        }

        return new UserSettings();
    }

    public static void Save(UserSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
        var doc = new XDocument(
            new XElement("UserSettings", new XAttribute("ThemeName", settings.ThemeName)));
        doc.Save(SettingsPath);
    }
}
```

---

## Step 5: Build `ShellViewModel` and `Bootstrapper` (Caliburn.Micro `6.0.15-beta`)

`ShellViewModel` inherits from Caliburn.Micro's `Screen`, injects `IThemeManager` (`AvalonDox.Core`), and exposes `ThemeOptions` + `SelectedThemeOption` (which Caliburn's `<ComboBox x:Name="ThemeOptions" />` convention binds automatically):

**File: `ViewModels/ShellViewModel.cs`**

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using AvalonDox.Core;
using AvalonDoxThemeDemo.Models;
using AvalonDoxThemeDemo.Services;
using Caliburn.Micro;

namespace AvalonDoxThemeDemo.ViewModels;

public sealed class ShellViewModel : Screen
{
    private readonly IThemeManager _themeManager;
    private ThemeOption _selectedThemeOption;

    public IReadOnlyList<ThemeOption> ThemeOptions => ThemeOption.All;

    public ThemeOption SelectedThemeOption
    {
        get => _selectedThemeOption;
        set
        {
            if (value is not null && Set(ref _selectedThemeOption, value))
            {
                _themeManager.ApplyTheme(value.ThemeName);
                UserSettingsService.Save(new UserSettings { ThemeName = value.ThemeName });
            }
        }
    }

    public ShellViewModel(IThemeManager themeManager)
    {
        _themeManager = themeManager;
        DisplayName = "AvalonDox Theme Studio";

        var saved = UserSettingsService.Load();
        _selectedThemeOption = ThemeOptions.FirstOrDefault(t =>
            string.Equals(t.ThemeName, saved.ThemeName, StringComparison.OrdinalIgnoreCase))
            ?? ThemeOptions[0];
    }
}
```

**File: `Bootstrapper.cs`**

Register `ThemeManager` (with all 11 selectable `Theme` instances) under both `ThemeManager` and `IThemeManager` in `SimpleContainer`, register `ShellView` as a singleton, and launch via `await DisplayRootViewForAsync<ShellViewModel>()`:

```csharp
using System;
using System.Collections.Generic;
using System.Windows;
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.Themes;
using AvalonDox.Themes.Type1Legacy;
using AvalonDox.Themes.Type3New;
using AvalonDoxThemeDemo.Themes;
using AvalonDoxThemeDemo.ViewModels;
using AvalonDoxThemeDemo.Views;
using Caliburn.Micro;

namespace AvalonDoxThemeDemo;

public sealed class Bootstrapper : BootstrapperBase
{
    private readonly SimpleContainer _container = new();

    public Bootstrapper() => Initialize();

    protected override void Configure()
    {
        var themeManager = new ThemeManager(new Theme[]
        {
            new VS2026DarkTheme(),
            new VS2026LightTheme(),
            new VisualStudio2010BlueTheme(),
            new ExpressionDarkTheme(),
            new ExpressionLightTheme(),
            new MetroTheme(),
            new AeroTheme(),
            new GenericTheme(),
            new CorporateTheme(),
            new CorporateExpressionTheme(),
            new NordFrostTheme()
        });

        _container.Instance(_container);
        _container
            .Singleton<IWindowManager, WindowManager>()
            .Singleton<IEventAggregator, EventAggregator>()
            .Instance(themeManager)
            .Instance<IThemeManager>(themeManager)
            .Singleton<ShellViewModel>()
            .Singleton<ShellView>();
    }

    protected override object GetInstance(Type service, string key) => _container.GetInstance(service, key);
    protected override IEnumerable<object> GetAllInstances(Type service) => _container.GetAllInstances(service);
    protected override void BuildUp(object instance) => _container.BuildUp(instance);

    protected override async void OnStartup(object sender, StartupEventArgs e)
        => await DisplayRootViewForAsync<ShellViewModel>();
}
```

---

## Step 6: Wire Up `App.xaml` and `Views/ShellView.xaml`

Remove `StartupUri` from `App.xaml`, register `Bootstrapper`, and define the default host chrome brushes so `{DynamicResource}` bindings update live when `ThemeChanged` fires:

**File: `App.xaml`**

```xml
<Application x:Class="AvalonDoxThemeDemo.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:local="clr-namespace:AvalonDoxThemeDemo">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ResourceDictionary>
                    <local:Bootstrapper x:Key="Bootstrapper" />
                    <SolidColorBrush x:Key="AppToolbarBackground" Color="#252729" />
                    <SolidColorBrush x:Key="AppEditorBackground" Color="#1E1E1E" />
                    <SolidColorBrush x:Key="AppForeground" Color="#D4D4D4" />
                </ResourceDictionary>
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

**File: `Views/ShellView.xaml`**

```xml
<Window x:Class="AvalonDoxThemeDemo.Views.ShellView"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        Width="1050" Height="680"
        Background="{Binding Background,
                             ElementName=dockManager,
                             TargetNullValue={x:Static SystemColors.WindowBrush},
                             FallbackValue={x:Static SystemColors.WindowBrush}}"
        UseLayoutRounding="True">

    <DockPanel>
        <!-- Top Theme Selector Bar (ComboBox x:Name="ThemeOptions" pairs with SelectedThemeOption) -->
        <Border DockPanel.Dock="Top"
                Background="{DynamicResource AppToolbarBackground}"
                Padding="10,6">
            <StackPanel Orientation="Horizontal">
                <TextBlock Text="Active Theme:"
                           Foreground="{DynamicResource AppForeground}"
                           VerticalAlignment="Center"
                           Margin="0,0,8,0" />
                <ComboBox x:Name="ThemeOptions"
                          DisplayMemberPath="DisplayName"
                          Width="240" />
            </StackPanel>
        </Border>

        <!-- Docking Workspace -->
        <avalonDox:DockingManager x:Name="dockManager">
            <avalonDox:LayoutRoot>
                <avalonDox:LayoutPanel Orientation="Horizontal">

                    <!-- Left Tool Window -->
                    <avalonDox:LayoutAnchorablePane DockWidth="230">
                        <avalonDox:LayoutAnchorable Title="Solution Explorer"
                                                     ContentId="explorer">
                            <TreeView Background="{DynamicResource AppEditorBackground}"
                                      Foreground="{DynamicResource AppForeground}"
                                      BorderThickness="0">
                                <TreeViewItem Header="AvalonDoxThemeDemo" IsExpanded="True"
                                              Foreground="{DynamicResource AppForeground}">
                                    <TreeViewItem Header="Themes/BrandOverrides.xaml"
                                                  Foreground="{DynamicResource AppForeground}" />
                                    <TreeViewItem Header="Themes/CorporateExpressionTheme.xaml"
                                                  Foreground="{DynamicResource AppForeground}" />
                                    <TreeViewItem Header="Views/ShellView.xaml"
                                                  Foreground="{DynamicResource AppForeground}" />
                                </TreeViewItem>
                            </TreeView>
                        </avalonDox:LayoutAnchorable>
                    </avalonDox:LayoutAnchorablePane>

                    <!-- Center Document Well + Bottom Output -->
                    <avalonDox:LayoutPanel Orientation="Vertical">
                        <avalonDox:LayoutDocumentPane>
                            <avalonDox:LayoutDocument Title="Program.cs" ContentId="doc-program">
                                <TextBox Background="{DynamicResource AppEditorBackground}"
                                         Foreground="{DynamicResource AppForeground}"
                                         BorderThickness="0"
                                         FontFamily="Consolas"
                                         FontSize="13"
                                         AcceptsReturn="True"
                                         Text="// Switch themes in the toolbar above, float a pane, or press Ctrl+Tab!" />
                            </avalonDox:LayoutDocument>
                            <avalonDox:LayoutDocument Title="README.md" ContentId="doc-readme">
                                <TextBox Background="{DynamicResource AppEditorBackground}"
                                         Foreground="{DynamicResource AppForeground}"
                                         BorderThickness="0"
                                         FontFamily="Consolas"
                                         FontSize="13"
                                         AcceptsReturn="True"
                                         Text="# Theme Demo&#x0a;Selected theme persists automatically across restarts." />
                            </avalonDox:LayoutDocument>
                        </avalonDox:LayoutDocumentPane>

                        <avalonDox:LayoutAnchorablePane DockHeight="150">
                            <avalonDox:LayoutAnchorable Title="Output" ContentId="output">
                                <TextBox Background="{DynamicResource AppEditorBackground}"
                                         Foreground="{DynamicResource AppForeground}"
                                         BorderThickness="0"
                                         IsReadOnly="True"
                                         FontFamily="Consolas"
                                         Text="Build succeeded — 0 warnings, 0 errors." />
                            </avalonDox:LayoutAnchorable>
                        </avalonDox:LayoutAnchorablePane>
                    </avalonDox:LayoutPanel>

                </avalonDox:LayoutPanel>
            </avalonDox:LayoutRoot>
        </avalonDox:DockingManager>
    </DockPanel>
</Window>
```

**File: `Views/ShellView.xaml.cs`**

In the view layer, attach `ThemeManager` to `dockManager` on `Loaded` **before** calling `ApplyTheme`, and synchronize the surrounding host window brushes whenever `ThemeChanged` fires:

```csharp
using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using AvalonDox;
using AvalonDoxThemeDemo.Models;
using AvalonDoxThemeDemo.ViewModels;

namespace AvalonDoxThemeDemo.Views;

public partial class ShellView : Window
{
    private readonly ThemeManager _themeManager;

    public ShellView(ThemeManager themeManager)
    {
        _themeManager = themeManager;
        InitializeComponent();

        _themeManager.ThemeChanged += OnThemeChanged;
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Attach BEFORE ApplyTheme so both dockManager.Theme and CurrentThemeName stay in sync:
        _themeManager.Attach(dockManager);

        if (DataContext is ShellViewModel vm)
        {
            _themeManager.ApplyTheme(vm.SelectedThemeOption.ThemeName);
        }
    }

    private void OnThemeChanged(object? sender, EventArgs e)
    {
        var option = ThemeOption.All.FirstOrDefault(t =>
            string.Equals(t.ThemeName, _themeManager.CurrentThemeName, StringComparison.OrdinalIgnoreCase));

        ApplyAppChromeResources(option?.IsDark ?? true);
    }

    private static void ApplyAppChromeResources(bool isDark)
    {
        var resources = Application.Current?.Resources;
        if (resources is null)
            return;

        resources["AppToolbarBackground"] = Frozen(
            isDark ? Color.FromRgb(0x25, 0x27, 0x29) : Color.FromRgb(0xF3, 0xF3, 0xF3));
        resources["AppEditorBackground"] = Frozen(
            isDark ? Color.FromRgb(0x1E, 0x1E, 0x1E) : Colors.White);
        resources["AppForeground"] = Frozen(
            isDark ? Color.FromRgb(0xD4, 0xD4, 0xD4) : Color.FromRgb(0x1E, 0x1E, 0x1E));
    }

    private static SolidColorBrush Frozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}
```

---

## Step 7: Run and Verify

Run the application:

```powershell
dotnet run --project src/AvalonDoxThemeDemo
```

1. Switch between **Visual Studio 2026 Dark**, **Visual Studio 2026 Light**, **Visual Studio 2010 Blue**, **Expression Dark**, **Generic (System)**, **Corporate Teal (VS2022)**, **Corporate Expression (XAML)**, and **Nord Frost (C#)**—notice how tabs, headers, splitters, and host surfaces update immediately without losing open documents or docking positions.
2. Drag **Solution Explorer** out into a floating window (or right-click its header and choose **Window** to open a standalone `DetachedAnchorableWindow`) and switch themes again—both floating and standalone windows receive the new theme dictionary automatically.
3. Close and relaunch the app—your last chosen theme is restored from `%LOCALAPPDATA%\AvalonDoxThemeDemo\settings.xml`.

---

## Next Steps

- [Themes Gallery](../themes/index.md) — Explore visual details and tab-icon behavior across all three theme category packages.
- [Custom Themes](../guides/custom-themes.md) — Full `ResourceKeys` reference and `DictionaryTheme` customization patterns.
- [Tutorial: Layout Persistence](layout-persistence.md) — Combine persisted theme settings with XML docking layout save/restore.
