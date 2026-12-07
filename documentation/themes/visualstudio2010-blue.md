---
title: Visual Studio 2010 Blue Theme
layout: default
parent: Themes
nav_order: 3
description: "Classic Visual Studio 2010 Blue theme (textured navy workspace, blue-grey frames, gold active tabs) with full tab icon support."
---

# Visual Studio 2010 Blue Theme (`Type1Legacy`)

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

`VisualStudio2010BlueTheme` (shipped in `Dirkster.AvalonDock.Themes.Type1Legacy`) reproduces the classic Visual Studio 2010 "Blue" docking appearance: a textured navy workspace, blue-grey pane frames, warm gold active document tabs and tool window captions, crisp square-cornered (`CornerRadius="0"`) chrome with generous `4px` tab and `5px` title-bar padding, and full `IconSource` rendering on document and tool window tabs.

{: .note }
> This theme was named `VS2010Theme` before **NTLDR2 Fork v5.1.0**. It was renamed with no compatibility alias. See [Breaking Changes](../migration/breaking-changes.md) for the old-to-new mapping of the class, theme name, pack URIs, and resource keys.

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
| **Theme Class** | `VisualStudio2010BlueTheme` |
| **Theme Name** (`Theme.Name`, used by `ThemeManager.ApplyTheme`) | `VisualStudio2010-Blue` |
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
            <avalonDock:VisualStudio2010BlueTheme />
        </avalonDock:DockingManager.Theme>

        <!-- Layout -->
    </avalonDock:DockingManager>
</Window>
```

### Code-Behind and `ThemeManager`

```csharp
using AvalonDock;
using AvalonDock.Themes;
using AvalonDock.Themes.Type1Legacy;

namespace MyApp
{
    public static class Vs2010UsageSample
    {
        public static void ApplyDirect(DockingManager dockManager)
        {
            dockManager.Theme = new VisualStudio2010BlueTheme();
        }

        public static void ApplyViaThemeManager(DockingManager dockManager)
        {
            var themeManager = new ThemeManager(new Theme[]
            {
                new VisualStudio2010BlueTheme()
            });

            // Attach before ApplyTheme; note the hyphenated DefaultName "VisualStudio2010-Blue":
            themeManager.Attach(dockManager);
            themeManager.ApplyTheme("VisualStudio2010-Blue");
        }
    }
}
```

---

## Pack URIs & Brush Customization

**Source:** `source/Components/AvalonDock.Themes.Type1Legacy/VisualStudio2010BlueTheme.cs`, `source/Components/AvalonDock.Themes.Type1Legacy/Themes/VisualStudio2010-Blue/Brushes.xaml`, `source/Components/AvalonDock.Themes.Type1Legacy/Themes/VisualStudio2010-Blue/Theme.xaml`

`VisualStudio2010BlueTheme` is a URI-based `Theme` backed by compiled XAML dictionaries inside `AvalonDock.Themes.Type1Legacy`:

| Pack URI | Description |
|:---------|:------------|
| `/AvalonDock.Themes.Type1Legacy;component/Themes/VisualStudio2010-Blue/Theme.xaml` | Complete theme dictionary returned by `VisualStudio2010BlueTheme.GetResourceUri()` |
| `/AvalonDock.Themes.Type1Legacy;component/Themes/VisualStudio2010-Blue/Brushes.xaml` | Textured `DrawingBrush`, `LinearGradientBrush`, and `SolidColorBrush` resources (`AvalonDock_ThemeVisualStudio2010Blue_BaseColor1`, etc.) |

To customize specific brushes while keeping the Visual Studio 2010 Blue chrome and tab icons, merge `/AvalonDock.Themes.Type1Legacy;component/Themes/VisualStudio2010-Blue/Theme.xaml` into your own `ResourceDictionary` and redefine the desired `AvalonDock_ThemeVisualStudio2010Blue_BaseColor*` string keys (marking constant brushes with `po:Freeze="True"`).

All brushes in this theme are frozen. To change a color, define a new frozen brush under the same key instead of modifying the existing one.

---

## See Also

- [VS2013 Theme](vs2013.md) — Visual Studio 2013 Dark, Light, and Blue themes (`Type2Hybrid`).
- [Themes Gallery](index.md) — Compare all three theme category packages.