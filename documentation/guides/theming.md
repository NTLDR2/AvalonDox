---
title: Theming
layout: default
parent: Guides
nav_order: 5
description: "Apply and switch between all three AvalonDox theme category packages and GenericTheme in XAML, code-behind, MVVM, and Dependency Injection."
---

# Theming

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

AvalonDox ships **three consolidated theme category packages** (17 packaged theme classes plus `VsTheme` custom `.vstheme`/JSON loading) alongside the built-in `GenericTheme` (18 built-in themes total) and abstract `Theme` / `DictionaryTheme` contracts in `AvalonDox`. Every theme targets `net48` exclusively, supports both `DockingManager` and [`ToggleDockingManager`](toggle-docking-manager.md) out of the box, has zero third-party NuGet dependencies, and can be switched dynamically at runtime without recreating the layout.

---

## Available Theme Category Packages

Install one or more `AvalonDox.Themes.*` (`5.1.1`) packages from `nuget.org` or reference the projects from vendored source alongside `AvalonDox` (see [Installation](../getting-started/installation.md)):

| Project / Package ID (`net48`) | CLR Namespace & Direct Base | Built-in Theme Classes | Default `Theme.Name` Values |
|:-------------------------------|:----------------------------|:-----------------------|:----------------------------|
| `AvalonDox.Themes.Type3New` (`AvalonDox.Themes.Type3New`) | `AvalonDox.Themes.Type3New` (`VsTheme : DictionaryTheme`) | `VS2026{Dark,Light,Blue}Theme`, `VS2022{Dark,Light,Blue}Theme`, `VS2015{Dark,Light,Blue}Theme`, `VsTheme` | `VS2026Dark`, `VS2026Light`, `VS2026Blue`, `VS2022Dark`, `VS2022Light`, `VS2022Blue`, `VS2015Dark`, `VS2015Light`, `VS2015Blue` (`VsTheme` defaults to `Vs`) |
| `AvalonDox.Themes.Type2Hybrid` (`AvalonDox.Themes.Type2Hybrid`, *depends on `Type3New`*) | `AvalonDox.Themes.Type2Hybrid` (`DictionaryTheme`) | `Vs2013DarkTheme`, `Vs2013LightTheme`, `Vs2013BlueTheme` | `Vs2013Dark`, `Vs2013Light`, `Vs2013Blue` |
| `AvalonDox.Themes.Type1Legacy` (`AvalonDox.Themes.Type1Legacy`) | `AvalonDox.Themes.Type1Legacy` (`Theme`) | `VisualStudio2010BlueTheme`, `ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, `AeroTheme` | **`VisualStudio2010-Blue`**, `ExpressionDark`, `ExpressionLight`, `Metro`, `Aero` |
| `AvalonDox` (`AvalonDox`, *built-in*) | `AvalonDox.Themes.Type1Legacy` (`Theme`) | `GenericTheme` | `Generic` |

```xml
<ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type3New\AvalonDox.Themes.Type3New.csproj" />
<!-- Type2Hybrid has a ProjectReference to Type3New; keep both folders in your vendored tree -->
<ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type2Hybrid\AvalonDox.Themes.Type2Hybrid.csproj" />
<ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type1Legacy\AvalonDox.Themes.Type1Legacy.csproj" />
```

{: .note }
> - **Namespaces & split `Type1Legacy`:** Abstract `Theme` and `DictionaryTheme` reside in **`AvalonDox.Themes`**, while concrete themes live in **`AvalonDox.Themes.Type1Legacy`** (which spans two assemblies: `GenericTheme` in `AvalonDox.dll` and the five classic themes in `AvalonDox.Themes.Type1Legacy.dll`), **`AvalonDox.Themes.Type2Hybrid`**, and **`AvalonDox.Themes.Type3New`**.
> - **XAML namespace mapping:** All four WPF assemblies register `[assembly: XmlnsDefinition]` exclusively onto **`https://github.com/NTLDR2/AvalonDox`** (`XmlnsPrefix("avalonDox")`) and intentionally omit default WPF presentation URI (`http://schemas.microsoft.com/winfx/2006/xaml/presentation`) mappings for side-by-side `AppDomain` isolation. Always declare and use an explicit `xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"` prefix in XAML.

See the [Themes Gallery](../themes/index.md) for visual details, tab-icon support comparison, and package-specific customization keys.

---

## Applying a Theme in XAML

Reference the theme assembly in your project and assign `DockingManager.Theme` directly in XAML:

```xml
<Window x:Class="MyApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager x:Name="dockManager">
        <avalonDox:DockingManager.Theme>
            <avalonDox:VS2026DarkTheme />
        </avalonDox:DockingManager.Theme>

        <!-- Layout definition -->
    </avalonDox:DockingManager>
</Window>
```

---

## Applying and Switching Themes at Runtime

**Source:** `source/Components/AvalonDox/ThemeManager.cs`, `source/Components/AvalonDox.Core/Interfaces/IThemeManager.cs`

### Direct Assignment in Code-Behind

Assigning a new `Theme` instance to `DockingManager.Theme` (or `ToggleDockingManager.Theme`) immediately swaps the active resource dictionary across the docking tree, any open floating windows, and any detached standalone windows:

```csharp
using AvalonDox;
using AvalonDox.Themes;
using AvalonDox.Themes.Type1Legacy;
using AvalonDox.Themes.Type2Hybrid;
using AvalonDox.Themes.Type3New;

namespace MyApp
{
    public static class ThemeExamples
    {
        public static void SwitchThemes(DockingManager dockManager)
        {
            // Switch to Visual Studio 2026 / 2022 / 2015 / 2013 / 2010
            dockManager.Theme = new VS2026DarkTheme();
            dockManager.Theme = new VS2022LightTheme();
            dockManager.Theme = new Vs2013DarkTheme();
            dockManager.Theme = new VisualStudio2010BlueTheme();

            // Switch to Expression Dark
            dockManager.Theme = new ExpressionDarkTheme();

            // Revert to the default WPF system look
            dockManager.Theme = new GenericTheme(); // or null
        }
    }
}
```

### Data Binding in MVVM (Caliburn.Micro `6.0.15-beta`+)

`DockingManager.Theme` is a dependency property (`ThemeProperty`), so you can bind it directly to a `Screen` property and wire a `<ComboBox x:Name="Themes" />` via Caliburn.Micro's `Themes` ↔ `SelectedTheme` naming convention:

```csharp
using System.Collections.Generic;
using AvalonDox.Themes;
using AvalonDox.Themes.Type1Legacy;
using AvalonDox.Themes.Type2Hybrid;
using AvalonDox.Themes.Type3New;
using Caliburn.Micro;

namespace MyApp.ViewModels
{
    public sealed class ShellViewModel : Screen
    {
        private Theme _selectedTheme;

        public IReadOnlyList<Theme> Themes { get; } = new Theme[]
        {
            new VS2026DarkTheme(),
            new VS2026LightTheme(),
            new VS2022DarkTheme(),
            new Vs2013DarkTheme(),
            new VisualStudio2010BlueTheme(),
            new ExpressionDarkTheme(),
            new ExpressionLightTheme(),
            new MetroTheme(),
            new AeroTheme(),
            new GenericTheme()
        };

        public Theme SelectedTheme
        {
            get => _selectedTheme;
            set => Set(ref _selectedTheme, value);
        }

        public ShellViewModel()
        {
            DisplayName = "Theme Switcher";
            _selectedTheme = Themes[0];
        }
    }
}
```

```xml
<DockPanel xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
           xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
           xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">
    <ToolBar DockPanel.Dock="Top">
        <TextBlock Text="Theme:" VerticalAlignment="Center" Margin="4,0" />
        <!-- Caliburn.Micro x:Name="Themes" binds ItemsSource=Themes and SelectedItem=SelectedTheme -->
        <ComboBox x:Name="Themes"
                  DisplayMemberPath="Name"
                  Width="180" />
    </ToolBar>

    <avalonDox:DockingManager Theme="{Binding SelectedTheme}">
        <!-- Layout -->
    </avalonDox:DockingManager>
</DockPanel>
```

{: .tip }
> `Theme.Name` defaults to `DefaultName`, which strips one trailing `"Theme"` suffix from the class name (for example, `ExpressionDarkTheme.Name` returns `"ExpressionDark"` and `VS2026DarkTheme.Name` returns `"VS2026Dark"`), making `DisplayMemberPath="Name"` work cleanly in selector controls.
> - **Exception (`VisualStudio2010-Blue`):** `VisualStudio2010BlueTheme` overrides `DefaultName` to return **`"VisualStudio2010-Blue"`** (with a hyphen). Calling `ApplyTheme("VisualStudio2010Blue")` returns `false`.
> - **Runtime `VsTheme` instances:** `Theme.Name` is settable (setting `null` or whitespace restores `DefaultName`). Because every `VsTheme` instance defaults to `"Vs"` and `ThemeManager` deduplicates case-insensitively by `Name` (first registration wins), assign a distinct `Name` (for example `new VsTheme("ocean.vstheme") { Name = "Ocean" }`) before registering multiple `VsTheme` instances.

### Switching Themes via `ThemeManager` and `IThemeManager`

`AvalonDox.ThemeManager` (in `AvalonDox.dll`, implementing `AvalonDox.Core.IThemeManager`) provides a name-indexed registry (`RegisterTheme`, `ApplyTheme`, `AvailableThemes`, `CurrentThemeName`, and `ThemeChanged`) so ViewModels and UI-agnostic `netstandard2.0` services can switch themes by `string` name without referencing WPF `Theme` types.

#### Primary Path: Caliburn.Micro `SimpleContainer`

Register one shared `ThemeManager` instance under both `ThemeManager` (for the view to call `Attach(dockManager)`) and `IThemeManager` (for ViewModels):

```csharp
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.Themes;
using AvalonDox.Themes.Type1Legacy;
using AvalonDox.Themes.Type2Hybrid;
using AvalonDox.Themes.Type3New;
using Caliburn.Micro;

namespace MyApp
{
    public static class SimpleContainerThemeSetup
    {
        public static void RegisterThemes(SimpleContainer container)
        {
            var themeManager = new ThemeManager(new Theme[]
            {
                new VS2026DarkTheme(),
                new VS2026LightTheme(),
                new Vs2013DarkTheme(),
                new ExpressionDarkTheme(),
                new VisualStudio2010BlueTheme()
            });

            container.Instance(themeManager);
            container.Instance<IThemeManager>(themeManager);
        }
    }
}
```

#### Secondary Path: `AvalonDox.DependencyInjection` (`IServiceCollection`)

When using [`AvalonDox.DependencyInjection`](dependency-injection.md), register individual `Theme` singletons (injected into `ThemeManager(IEnumerable<Theme>)`) and call `AddAvalonDoxThemeManager<ThemeManager>()`, which registers both `ThemeManager` and `IThemeManager` as the same singleton:

```csharp
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.DependencyInjection;
using AvalonDox.Themes;
using AvalonDox.Themes.Type1Legacy;
using AvalonDox.Themes.Type2Hybrid;
using AvalonDox.Themes.Type3New;
using Microsoft.Extensions.DependencyInjection;

namespace MyApp
{
    public static class ThemeServiceRegistration
    {
        public static IServiceCollection AddAppThemes(this IServiceCollection services)
        {
            services.AddSingleton<Theme, VS2026DarkTheme>();
            services.AddSingleton<Theme, VS2026LightTheme>();
            services.AddSingleton<Theme, Vs2013DarkTheme>();
            services.AddSingleton<Theme, ExpressionDarkTheme>();
            services.AddSingleton<Theme, VisualStudio2010BlueTheme>();

            // Resolves IEnumerable<Theme> into ThemeManager and exposes both ThemeManager and IThemeManager:
            services.AddAvalonDoxThemeManager<ThemeManager>();
            return services;
        }
    }
}
```

Attach `ThemeManager` to your `DockingManager` in `Window.Loaded` **before** calling `ApplyTheme`, then switch themes by `Theme.Name` from any service or ViewModel:

```csharp
using AvalonDox;
using AvalonDox.Core;

namespace MyApp
{
    public static class ThemeAttachmentExample
    {
        public static void OnWindowLoaded(IThemeManager themeManager, DockingManager dockManager)
        {
            if (themeManager is ThemeManager concreteManager)
            {
                concreteManager.Attach(dockManager);
                concreteManager.ApplyTheme("VS2026Dark");
            }
        }

        public static void SwitchFromViewModel(IThemeManager themeManager)
        {
            // Case-insensitive match on Theme.Name; returns false if the name is not registered:
            themeManager.ApplyTheme("ExpressionDark");
            themeManager.ApplyTheme("VisualStudio2010-Blue");
        }
    }
}
```

{: .important }
> **Call `Attach(dockManager)` before `ApplyTheme(name)`, and set the initial theme through `ApplyTheme`.**
> - Calling `ApplyTheme` before `Attach` returns `true`, updates `CurrentThemeName`, and raises `ThemeChanged`, **without** updating any `DockingManager`.
> - `Attach(dockManager)` does not inspect `dockManager.Theme`, so a theme set only in XAML leaves `CurrentThemeName` as `null` until `ApplyTheme` is called.

---

## Syncing Host Window Chrome with the Active Theme

AvalonDox themes style the docking chrome, tabs, tool window headers, splitters, auto-hide strips, toggle sidebars, and floating windows. Your surrounding `Window`, `Menu`, `ToolBar`, `StatusBar`, and panel contents remain under your application's control.

To keep your outer window background synchronized with the active theme, bind `Window.Background` to `DockingManager.Background`—and include `TargetNullValue` / `FallbackValue` because `GenericTheme` (and `Theme == null`, backed by `/AvalonDox;component/Themes/generic.xaml`) leaves `DockingManager.Background` unset (`null`):

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        Background="{Binding Background,
                             ElementName=dockManager,
                             TargetNullValue={x:Static SystemColors.WindowBrush},
                             FallbackValue={x:Static SystemColors.WindowBrush}}"
        UseLayoutRounding="True">
    <avalonDox:DockingManager x:Name="dockManager">
        <avalonDox:DockingManager.Theme>
            <avalonDox:VS2026DarkTheme />
        </avalonDox:DockingManager.Theme>
        <!-- ... -->
    </avalonDox:DockingManager>
</Window>
```

---

## How the Theme Architecture Works

**Source:** `source/Components/AvalonDox/Themes/Theme.cs`, `source/Components/AvalonDox/Themes/DictionaryTheme.cs`, `source/Components/AvalonDox/Themes/ThemeResourceAttacher.cs`

AvalonDox's theming system is built on two base classes in `AvalonDox.Themes`:

1. **`Theme`** (`public abstract class Theme : DependencyObject, IThemeInfo`):
   - URI-based themes (`VisualStudio2010BlueTheme`, `ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, `AeroTheme`, `GenericTheme`) override `GetResourceUri()` to return a relative pack `Uri` to a compiled XAML `ResourceDictionary`.
2. **`DictionaryTheme`** (`public abstract class DictionaryTheme : Theme`):
   - Runtime-constructed themes (`VsTheme` / `VS2015*` / `VS2022*` / `VS2026*`, `Vs2013*Theme`, and custom subclasses) either override `protected virtual ResourceDictionary CreateResourceDictionary()` or pass a ready, non-null `ResourceDictionary` to the `protected` `base(themeResourceDictionary)` constructor, and return `null` from `GetResourceUri()`.
   - **Lazy vs. eager construction:** All 12 named built-in dictionary themes (`VS2015*`, `VS2022*`, `VS2026*`, and `Vs2013*`) override `CreateResourceDictionary()`, so instantiating them for a theme picker is cheap—each dictionary is built once on the first read of `ThemeResourceDictionary` and cached per instance. Conversely, `new VsTheme(...)` (`Stream`, file path, `byte[]`, `VsThemeColorPalette`), `VsTheme.FromJson(...)`, and `{avalonDox:VsTheme ...}` parse and build their `ResourceDictionary` eagerly at construction time.
   - **Reference-tracked dictionary swapping:** When `DockingManager.Theme` changes, internal `ThemeResourceAttacher` removes the exact previously attached theme dictionary reference (leaving any application-merged dictionaries intact) and merges either `ThemeResourceDictionary` (if `Theme is DictionaryTheme`) or a new `ResourceDictionary { Source = theme.GetResourceUri() }` into all five visual hosts: `DockingManager`, every active [`LayoutFloatingWindowControl`](../concepts/floating-windows.md) (and its drag overlay), every open `DetachedAnchorableWindow` (via `DetachedAnchorableWindow.UpdateThemeResources(oldTheme, newTheme)`), `NavigatorWindow`, and `OverlayWindow`. On [`ToggleDockingManager`](toggle-docking-manager.md), changing `Theme` also re-applies sidebar button-bar styles while preserving currently open toolboxes.

---

## Next Steps

- [Themes Gallery](../themes/index.md) — Compare all 3 theme category packages (18 built-in themes), tab icon behavior, and visual styles.
- [Custom Themes](custom-themes.md) — Build branded themes via `DictionaryTheme`, `.vstheme`/JSON palettes, or `Type1Legacy` XAML overrides.
- [Tutorial: Styling & Theming](../tutorials/styling-and-theming.md) — Build an end-to-end runtime theme switcher with persisted preferences and custom corporate branding.
