---
title: Themes
layout: default
nav_order: 6
has_children: true
permalink: /themes/
description: "Gallery and technical reference for all three AvalonDox theme category packages and built-in GenericTheme."
---

# Themes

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

AvalonDox provides **three consolidated theme category packages** delivering **17 packaged theme classes** plus the built-in `GenericTheme` in `AvalonDox` (**18 built-in themes total**; `VsTheme` is the runtime `.vstheme` / JSON palette loader and is not counted among the 18), built on the abstract `Theme` and `DictionaryTheme` contracts.

Every theme package targets `net48` exclusively with zero third-party NuGet dependencies and styles both classic `DockingManager` layouts and [`ToggleDockingManager`](../guides/toggle-docking-manager.md) sidebars natively. All four WPF assemblies register `[assembly: XmlnsDefinition]` exclusively onto **`https://github.com/NTLDR2/AvalonDox`** (`XmlnsPrefix("avalonDox")`) and intentionally omit default WPF presentation namespace (`http://schemas.microsoft.com/winfx/2006/xaml/presentation`) mappings to guarantee 100% side-by-side `AppDomain` isolation; always declare an explicit `xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"` prefix in XAML.

{: .note }
> **Fork Scope (`NTLDR2 Fork v5.1.0` vs. Upstream `v5.0.0`):** `NTLDR2 Fork v5.1.0` removes `Themes.Arc`, splits concrete themes into 3 explicit CLR namespaces matching their direct base classes (`Type1Legacy`—shared between `GenericTheme` in `AvalonDox.dll` and the 5 classic themes in `AvalonDox.Themes.Type1Legacy.dll`—`Type2Hybrid`, and `Type3New`), consolidates them into 3 matching assemblies, and refactors `VsJsonThemeParser` and `VsThemePaletteFactory` to pure zero-dependency C# with 100% frozen brushes on `net48`.

---

## Theme Category Comparison

**Source:** `source/Components/AvalonDox/Themes/Theme.cs`, `source/Components/AvalonDox/Themes/DictionaryTheme.cs`, `source/Components/AvalonDox/Themes/GenericTheme.cs`

| Theme Family | Package ID (`net48`) | CLR Namespace | Built-in Variants | Default `Theme.Name` | Direct Base Class | Customization Mechanism |
|:-------------|:---------------------|:--------------|:------------------|:---------------------|:------------------|:------------------------|
| [**VS (2015–2026)**](vs.md) | `AvalonDox.Themes.Type3New` | `AvalonDox.Themes.Type3New` | `VS2026{Dark,Light,Blue}Theme`, `VS2022{Dark,Light,Blue}Theme`, `VS2015{Dark,Light,Blue}Theme` | `VS2026{Dark,Light,Blue}`, `VS2022{Dark,Light,Blue}`, `VS2015{Dark,Light,Blue}` (`VsTheme` → `Vs`) | `VsTheme : DictionaryTheme` | `.vstheme` / `.vstheme.gz` / VS2026 `.json` (`VsTheme`, `{avalonDox:VsTheme}`, `Type3New.Themes.ResourceKeys`) |
| [**VS2013**](vs2013.md) | `AvalonDox.Themes.Type2Hybrid` *(requires `Type3New`)* | `AvalonDox.Themes.Type2Hybrid` | `Vs2013DarkTheme`, `Vs2013LightTheme`, `Vs2013BlueTheme` | `Vs2013Dark`, `Vs2013Light`, `Vs2013Blue` | `DictionaryTheme` | `DictionaryTheme.CreateResourceDictionary()` / `ThemeResourceDictionary` overrides (`Type2Hybrid.Themes.ResourceKeys`) |
| [**VisualStudio2010-Blue**](visualstudio2010-blue.md) | `AvalonDox.Themes.Type1Legacy` | `AvalonDox.Themes.Type1Legacy` | `VisualStudio2010BlueTheme` | **`VisualStudio2010-Blue`** | `Theme` | `/AvalonDox.Themes.Type1Legacy;component/Themes/VisualStudio2010-Blue/Brushes.xaml` (`AvalonDox_ThemeVisualStudio2010Blue_BaseColor*`) |
| [**Expression**](expression.md) | `AvalonDox.Themes.Type1Legacy` | `AvalonDox.Themes.Type1Legacy` | `ExpressionDarkTheme`, `ExpressionLightTheme` | `ExpressionDark`, `ExpressionLight` | `Theme` | `/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/{Dark,Light}Brushes.xaml` (`AvalonDox_Expression_BaseColor*`) |
| [**Metro**](metro.md) | `AvalonDox.Themes.Type1Legacy` | `AvalonDox.Themes.Type1Legacy` | `MetroTheme` | `Metro` | `Theme` | `/AvalonDox.Themes.Type1Legacy;component/Themes/Metro/Brushes.xaml` (`AvalonDox_ThemeMetro_BaseColor1`..`7`) |
| [**Aero**](aero.md) | `AvalonDox.Themes.Type1Legacy` | `AvalonDox.Themes.Type1Legacy` | `AeroTheme` | `Aero` | `Theme` | `/AvalonDox.Themes.Type1Legacy;component/Themes/Aero/Brushes.xaml` (`AeroColors.BaseColor*Key`) |
| **Generic** *(built-in)* | `AvalonDox` | `AvalonDox.Themes.Type1Legacy` | `GenericTheme` | `Generic` | `Theme` | `/AvalonDox;component/Themes/generic.xaml` (`SystemColors`) |

---

## Feature & Tab Icon Matrix

**Source:** `source/Components/AvalonDox.Themes.Type3New/Themes/VS2022/Generic.xaml`, `source/Components/AvalonDox.Themes.Type2Hybrid/Themes/Generic.xaml`, `source/Components/AvalonDox.Themes.Type1Legacy/Themes/Aero/Theme.xaml`

All 18 built-in themes render `LayoutContent.IconSource` in the `Ctrl+Tab` `NavigatorWindow`, document overflow menus (`MenuItemEx`), standalone `DetachedAnchorableWindow` window icons, and [`ToggleDockingManager`](../guides/toggle-docking-manager.md) sidebar buttons. The 6 `Type1Legacy` themes (`VisualStudio2010-Blue`, `Expression*`, `Metro`, `Aero`, and `GenericTheme`) also render `IconSource` directly inside document tabs (`DocumentHeaderTemplate`) and tool-window / auto-hide tabs (`AnchorableHeaderTemplate`) out of the box, whereas `VS2013` and `VS (2015 / 2022 / 2026)` keep tab headers text-only by default to match Visual Studio 2013–2026 (opt in via `DockingManager.DocumentHeaderTemplate` / `AnchorableHeaderTemplate`):

| Theme | Dark Variant | Light Variant | Blue Variant | Document Tab Icons (`IconSource`) | `Ctrl+Tab` Navigator Icons | `ToggleDockingManager` Native Styling |
|:------|:------------:|:-------------:|:------------:|:---------------------------------:|:--------------------------:|:-------------------------------------:|
| **VS (2015 / 2022 / 2026)** | Yes | Yes | Yes | Opt-in (`DocumentHeaderTemplate`) | Yes | Yes |
| **VS2013** | Yes | Yes | Yes | Opt-in (`DocumentHeaderTemplate`) | Yes | Yes |
| **VisualStudio2010-Blue** | — | — | Yes | Yes | Yes | Yes |
| **Expression** | Yes | Yes | — | Yes | Yes | Yes |
| **Metro** | — | Yes | — | Yes | Yes | Yes |
| **Aero** | — | Yes | — | Yes | Yes | Yes |
| **GenericTheme** | System | System | — | Yes | Yes | Yes |

---

## Quick Usage

### Reference

Install the theme packages (`5.1.1`) from `nuget.org` or reference the projects from vendored source (see [Installation](../getting-started/installation.md)). The snippet below uses one theme from each of two packages, so it needs both references:

```xml
<!-- Visual Studio 2015 / 2022 / 2026 themes -->
<ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type3New\AvalonDox.Themes.Type3New.csproj" />
<!-- Aero, Expression, Metro, VisualStudio2010-Blue themes -->
<ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type1Legacy\AvalonDox.Themes.Type1Legacy.csproj" />
```

### Apply in C#

```csharp
using AvalonDox;
using AvalonDox.Themes.Type1Legacy;
using AvalonDox.Themes.Type3New;

namespace MyApp
{
    public static class GalleryThemeSample
    {
        public static void Apply(DockingManager dockManager)
        {
            dockManager.Theme = new VS2026DarkTheme();
            // or (requires the Type1Legacy ProjectReference above):
            dockManager.Theme = new ExpressionDarkTheme();
        }
    }
}
```

---

## Related Guides

- [Theming Guide](../guides/theming.md) — XAML setup, MVVM data binding, and `ThemeManager` / `IThemeManager`.
- [Custom Themes](../guides/custom-themes.md) — Build branded themes using `DictionaryTheme`, `.vstheme` / JSON palettes, or `Type1Legacy` XAML overrides.
- [Tutorial: Styling & Theming](../tutorials/styling-and-theming.md) — End-to-end multi-theme application with saved user preferences.
