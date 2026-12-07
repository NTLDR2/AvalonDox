---
title: VS Theme
layout: default
parent: Themes
nav_order: 1
description: "Visual Studio 2015, 2022, and 2026 themes plus custom .vstheme, .vstheme.gz, and zero-dependency VS2026 JSON palette loading."
---

# VS Theme (`Type3New` — `.vstheme` & VS2026 JSON)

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

`AvalonDox.Themes.Type3New` (`AvalonDox.Themes.Type3New`) brings authentic Visual Studio 2015, Visual Studio 2022, and Visual Studio 2026 docking themes to AvalonDox, along with a runtime theme engine (`VsTheme : DictionaryTheme`) capable of loading custom `.vstheme` XML files, gzip-compressed `.vstheme.gz` resources, and Visual Studio 2026 JSON override files — targeting `.NET Framework 4.8` (`net48`) exclusively with **zero external NuGet dependencies**.

{: .note }
> <span class="label label-yellow">Changed in fork</span> Renamed from upstream's `Dirkster.AvalonDock.Themes.VS`, refactored to zero-dependency pure-C# `VsJsonThemeParser` (removing `System.Text.Json`), and mapped exclusively onto `https://github.com/NTLDR2/AvalonDox` via `[XmlnsDefinition]`. See [Fork Differences](../fork-differences.md#2-package-lineup-14-upstream--8-fork-libraries--xaml-namespace).

---

## Installation

Install `AvalonDox.Themes.Type3New` (`5.1.1`) from `nuget.org` or reference the project from vendored source (see [Installation](../getting-started/installation.md)):

```xml
<ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type3New\AvalonDox.Themes.Type3New.csproj" />
```

| Property | Value |
|:---------|:------|
| **Project** | `source/Components/AvalonDox.Themes.Type3New/AvalonDox.Themes.Type3New.csproj` |
| **Package ID** | `AvalonDox.Themes.Type3New` (`5.1.1` on `nuget.org`) |
| **Assembly** | `AvalonDox.Themes.Type3New` |
| **Target Framework** | `net48` *(zero external NuGet dependencies)* |
| **CLR Namespace** | **`AvalonDox.Themes.Type3New`** |
| **Resource Keys Class** | `AvalonDox.Themes.Type3New.Themes.ResourceKeys` |
| **Built-in Variants** | `VS2026DarkTheme`, `VS2026LightTheme`, `VS2026BlueTheme`, `VS2022DarkTheme`, `VS2022LightTheme`, `VS2022BlueTheme`, `VS2015DarkTheme`, `VS2015LightTheme`, `VS2015BlueTheme` |

{: .important }
> In C#, all types in this package reside in **`AvalonDox.Themes.Type3New`** (`using AvalonDox.Themes.Type3New;`). In XAML on **`NTLDR2 Fork v5.1.0`**, `AvalonDox.Themes.Type3New` is registered via `[assembly: XmlnsDefinition("https://github.com/NTLDR2/AvalonDox", "AvalonDox.Themes.Type3New")]`, so `<avalonDox:VS2026DarkTheme />` and `{avalonDox:VsTheme Path=...}` resolve directly under `xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"`.

---

## Built-in Theme Variants

**Source:** `source/Components/AvalonDox.Themes.Type3New/VS2026DarkTheme.cs`, `source/Components/AvalonDox.Themes.Type3New/VS2022DarkTheme.cs`, `source/Components/AvalonDox.Themes.Type3New/VS2015DarkTheme.cs`

### Visual Studio 2026 (`VS2026*Theme`)

Visual Studio 2026 introduced Fluent accents and independent color tokens for tool headers and tab strips (`EnvironmentHeader`, `EnvironmentHeaderInactive`, `EnvironmentTab`, `EnvironmentTabInactive`) layered via JSON overrides on top of modern VS2022 control templates (`/AvalonDox.Themes.Type3New;component/Themes/VS2022/Generic.xaml`, refined in **`NTLDR2 Fork v5.1.0`** with crisp square `CornerRadius="0"` geometry and generous `4px` tab / `5px` title-bar padding):

```csharp
using AvalonDox;
using AvalonDox.Themes.Type3New;

namespace MyApp
{
    public static class VsVariantSamples
    {
        public static void ApplyVs2026(DockingManager dockManager)
        {
            dockManager.Theme = new VS2026DarkTheme();
            dockManager.Theme = new VS2026LightTheme();
            dockManager.Theme = new VS2026BlueTheme();
        }

        public static void ApplyVs2022(DockingManager dockManager)
        {
            // Uses /AvalonDox.Themes.Type3New;component/Themes/VS2022/Generic.xaml
            dockManager.Theme = new VS2022DarkTheme();
            dockManager.Theme = new VS2022LightTheme();
            dockManager.Theme = new VS2022BlueTheme();
        }

        public static void ApplyVs2015(DockingManager dockManager)
        {
            // Uses classic /AvalonDox.Themes.Type3New;component/Themes/Generic.xaml
            dockManager.Theme = new VS2015DarkTheme();
            dockManager.Theme = new VS2015LightTheme();
            dockManager.Theme = new VS2015BlueTheme();
        }
    }
}
```

### Applying Built-in Variants in XAML

```xml
<Window x:Class="MyApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager x:Name="dockManager">
        <avalonDox:DockingManager.Theme>
            <avalonDox:VS2026DarkTheme />
        </avalonDox:DockingManager.Theme>

        <!-- Layout -->
    </avalonDox:DockingManager>
</Window>
```

---

## Template Selection Matrix (`VS2015` vs. `VS2022`)

**Source:** `source/Components/AvalonDox.Themes.Type3New/VsTheme.cs`, `source/Components/AvalonDox.Themes.Type3New/Themes/Generic.xaml`, `source/Components/AvalonDox.Themes.Type3New/Themes/VS2022/Generic.xaml`

`AvalonDox.Themes.Type3New` ships two compiled control-template dictionaries:
- **Classic VS2015 templates:** `/AvalonDox.Themes.Type3New;component/Themes/Generic.xaml`
- **Modern VS2022 / VS2026 templates:** `/AvalonDox.Themes.Type3New;component/Themes/VS2022/Generic.xaml`

Every public `VsTheme` constructor, factory, and markup-extension option selects one of those two template sets as follows:

| API / Entry Point | Control Templates Merged | Notes |
|:------------------|:-------------------------|:------|
| `VS2022{Dark,Light,Blue}Theme`, `VS2026{Dark,Light,Blue}Theme` | **VS2022** (`Themes/VS2022/Generic.xaml`) | Lazy `CreateResourceDictionary()` |
| `VS2015{Dark,Light,Blue}Theme` | **VS2015** (`Themes/Generic.xaml`) | Lazy `CreateResourceDictionary()` |
| `new VsTheme(Stream \| string \| byte[] \| VsThemeColorPalette)` | **VS2015** (`Themes/Generic.xaml`) | Eager; no public constructor overload takes a `Uri` (`VsTheme(Stream, Uri)` is `protected`) |
| `VsTheme.FromJson(pathOrStream, basePalette, genericXamlUri: null)` | **VS2015** (`Themes/Generic.xaml`) | Pass `genericXamlUri` explicitly for VS2022 templates |
| `VsTheme.FromJson(pathOrStream, basePalette, vs2022Uri)` | **VS2022** (`Themes/VS2022/Generic.xaml`) | Eager |
| `{avalonDox:VsTheme BasePalette=VS2022Dark\|VS2022Light\|VS2022Blue}` | **VS2022** (`Themes/VS2022/Generic.xaml`) | Works for `.vstheme`, `.vstheme.gz`, and `.json` files |
| `{avalonDox:VsTheme BasePalette=None\|VS2015Dark\|VS2015Light\|VS2015Blue}` | **VS2015** (`Themes/Generic.xaml`) | `None` is the default |
| `VsThemeResourceBuilder.Build(palette, vs2022Uri)` inside a `DictionaryTheme` | **VS2022** (`Themes/VS2022/Generic.xaml`) | Recommended C# route when combining a `VsThemeColorPalette` with VS2022 templates |

---

## Loading Custom `.vstheme` and `.vstheme.gz` Files

**Source:** `source/Components/AvalonDox.Themes.Type3New/VsTheme.cs`, `source/Components/AvalonDox.Themes.Type3New/VsThemeExtension.cs`, `source/Components/AvalonDox.Themes.Type3New/VsThemeParser.cs`

`VsTheme` extends `DictionaryTheme` and constructs a complete WPF `ResourceDictionary` of frozen `SolidColorBrush` entries at runtime from Visual Studio `Environment` category tokens (including `ToggleDockButton.ForegroundBrushKey` for [`ToggleDockingManager`](../guides/toggle-docking-manager.md)).

{: .important }
> **Set `Theme.Name` when registering multiple runtime `VsTheme` instances:** Every direct `VsTheme` instance (`new VsTheme(...)` or `VsTheme.FromJson(...)`) inherits `DefaultName == "Vs"`. Because `ThemeManager` deduplicates case-insensitively by `Name`, assign a distinct `theme.Name` (for example `theme.Name = "SolarizedDark"`) before passing multiple `VsTheme` instances to `ThemeManager`.

### From a File Path or Stream

`VsTheme(Stream)` and `VsTheme(string)` automatically detect GZIP compression via magic bytes (`0x1F 0x8B`), so both plain `.vstheme` XML files and compressed `.vstheme.gz` files work seamlessly:

```csharp
using System.IO;
using AvalonDox;
using AvalonDox.Themes.Type3New;

namespace MyApp
{
    public static class VsFileLoaderSample
    {
        public static void LoadFromDisk(DockingManager dockManager)
        {
            // From file path
            var fileTheme = new VsTheme("Themes/solarized-dark.vstheme") { Name = "SolarizedDark" };
            dockManager.Theme = fileTheme;

            // From stream (.vstheme or .vstheme.gz)
            using (var stream = File.OpenRead("Themes/solarized-dark.vstheme.gz"))
            {
                dockManager.Theme = new VsTheme(stream) { Name = "SolarizedDarkGz" };
            }
        }
    }
}
```

### From an Embedded `.vstheme.gz` Assembly Resource

Embed GZIP-compressed themes as `<EmbeddedResource Include="Resources\mytheme.vstheme.gz" />` in your `.csproj` and load them with `VsThemeResourceLoader` (`VsThemeResourceLoader.Load` throws `FileNotFoundException` if the manifest resource name is not found, and `new VsTheme(byte[])` calls `VsThemeParser.ParseGZip`, which requires GZIP-compressed bytes; for uncompressed embedded `.vstheme` resources, pass `assembly.GetManifestResourceStream(...)` to `new VsTheme(Stream)` instead):

```csharp
using System.Reflection;
using AvalonDox;
using AvalonDox.Themes.Type3New;

namespace MyApp
{
    public static class EmbeddedGzThemeSample
    {
        public static void LoadEmbedded(DockingManager dockManager)
        {
            byte[] gzipBytes = VsThemeResourceLoader.Load(
                Assembly.GetExecutingAssembly(),
                "MyApp.Resources.mytheme.vstheme.gz");

            dockManager.Theme = new VsTheme(gzipBytes) { Name = "MyEmbeddedTheme" };
        }
    }
}
```

### XAML Markup Extension (`VsThemeExtension`)

Load a `.vstheme` file directly in XAML using `{avalonDox:VsTheme Path=...}` (paths may be absolute or relative to the entry assembly directory):

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager Theme="{avalonDox:VsTheme Path=Themes/custom.vstheme}" />
</Window>
```

`VsThemeExtension` properties:

| Property | Description |
|:---------|:------------|
| `Path` (required) | A `.vstheme`, GZIP-compressed `.vstheme.gz`, or VS2026 `.json` override file. Relative paths resolve against the entry assembly folder, or `AppDomain.CurrentDomain.BaseDirectory` when there is no entry assembly (add-ins, secondary AppDomains). A missing `Path` throws `InvalidOperationException`. |
| `Name` | Sets `Theme.Name`, which `ThemeManager.ApplyTheme(name)` matches. Give each runtime theme a distinct name; `ThemeManager` skips a second theme with the same name. |
| `BasePalette` | `None` (default), `VS2022Dark`, `VS2022Light`, `VS2022Blue`, `VS2015Dark`, `VS2015Light` or `VS2015Blue`. The file's colors are layered on the built-in palette, so partial files still produce a complete theme. A `VS2022*` base also selects the VS2022 control templates (`Themes/VS2022/Generic.xaml`). |

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager
        Theme="{avalonDox:VsTheme Path=Themes/ocean.json, BasePalette=VS2022Dark, Name=Ocean}" />
</Window>
```

In the Visual Studio XAML designer the extension returns `null` instead of reading the file.

---

## Loading Custom Visual Studio 2026 JSON Overrides

**Source:** `source/Components/AvalonDox.Themes.Type3New/VsTheme.cs`, `source/Components/AvalonDox.Themes.Type3New/VsJsonThemeParser.cs`, `source/Components/AvalonDox.Themes.Type3New/Vs2026ThemeFactory.cs`

Visual Studio 2026 stores custom themes as flat JSON arrays of override entries (`Name`, optional `Category`, and 8-digit `AARRGGBB` `Background` / `Foreground` hex strings):

```json
[
  { "Name": "EnvironmentBackground",  "Category": "5af241b7-...", "Background": "FF1E222A" },
  { "Name": "EnvironmentHeader",      "Category": "5af241b7-...", "Background": "FF282C34" },
  { "Name": "EnvironmentTab",         "Category": "5af241b7-...", "Background": "FF282C34" },
  { "Name": "FileTabSelectedBorder",  "Category": "5af241b7-...", "Background": "FF61AFEF" }
]
```

Because VS2026 JSON files are override-only, layer them onto a full base palette. In XAML, `{avalonDox:VsTheme BasePalette=VS2022Dark}` loads the embedded base palette automatically. In C#, open one of the embedded `.vstheme` manifest resources shipped inside `AvalonDox.Themes.Type3New.dll` (`AvalonDox.Themes.Type3New.Resources.vs2022{dark,light,blue}.vstheme` or `vs2015{dark,light,blue}.vstheme`)—or parse your own `.vstheme` file—and pass the VS2022 `Generic.xaml` URI to `VsTheme.FromJson`:

```csharp
using System;
using AvalonDox;
using AvalonDox.Themes.Type3New;

namespace MyApp
{
    public static class Vs2026JsonSample
    {
        private static readonly Uri Vs2022TemplatesUri = new Uri(
            "/AvalonDox.Themes.Type3New;component/Themes/VS2022/Generic.xaml",
            UriKind.Relative);

        public static void ApplyOneDarkJson(DockingManager dockManager, string jsonFilePath)
        {
            using (var baseStream = typeof(VsTheme).Assembly.GetManifestResourceStream(
                "AvalonDox.Themes.Type3New.Resources.vs2022dark.vstheme")!)
            {
                var basePalette = VsThemeParser.Parse(baseStream);

                var theme = VsTheme.FromJson(
                    filePath: jsonFilePath,
                    basePalette: basePalette,
                    genericXamlUri: Vs2022TemplatesUri);
                theme.Name = "OneDark";

                dockManager.Theme = theme;
            }
        }
    }
}
```

If `basePalette` is `null`, `VsThemeResourceBuilder` supplies dark-theme fallback colors for any omitted tokens.

---

## Public Parsing & Resource Builder API

**Source:** `source/Components/AvalonDox.Themes.Type3New/VsThemeParser.cs`, `source/Components/AvalonDox.Themes.Type3New/VsThemeResourceBuilder.cs`, `source/Components/AvalonDox.Themes.Type3New/Themes/ResourceKeys.cs`, `source/Components/AvalonDox.Themes.Type3New/Themes/Menu/MenuKeys.cs`

For advanced scenarios—such as inspecting theme colors to style your own application's `Menu`, `ToolBar`, or `StatusBar`, building a palette in code, or merging multiple override layers—use the public parser and builder types in `AvalonDox.Themes.Type3New`:

| Type | Key Public Members | Purpose |
|:-----|:-------------------|:--------|
| `VsThemeParser` | `Parse(Stream)`, `ParseFile(string)`, `ParseGZip(byte[])` | Parses `.vstheme` / `.vstheme.gz` XML (`Environment` category) into a `VsThemeColorPalette` |
| `VsJsonThemeParser` | `Parse(string)`, `Parse(Stream)`, `ParseFile(string)` | Zero-dependency pure-C# parser for VS2026 JSON color arrays (supports `//` & `/* */` comments, trailing commas, UTF-8 BOM, and skips unknown fields; throws `FormatException` with line/column on invalid JSON syntax) |
| `VsThemeColorPalette` | `VsThemeColorPalette(Dictionary<string, VsThemeColorEntry>)`, `GetBackground(string)`, `GetForeground(string)`, `GetBackgroundOrDefault(string, Color)`, `GetForegroundOrDefault(string, Color)`, `Merge(VsThemeColorPalette)`, `Contains(string)`, `Count` | Lookup table of parsed VS color tokens (`Merge` allocates and returns a new palette without modifying either input; note that the constructor stores the passed `Dictionary` reference directly without copying) |
| `VsThemeColorEntry` | `VsThemeColorEntry(Color? background, Color? foreground)`, `Background` (`Color?`), `Foreground` (`Color?`) | Single token's background and foreground colors |
| `VsThemeResourceLoader` | `Load(Assembly, string)` | Reads an embedded manifest resource into a `byte[]` (throws `FileNotFoundException` if missing) |
| `VsThemeResourceBuilder` | `Build(VsThemeColorPalette)`, `Build(VsThemeColorPalette, Uri)` | Maps a `VsThemeColorPalette` to `AvalonDox.Themes.Type3New.Themes.ResourceKeys` (and `MenuKeys`) and merges the default VS2015 `Themes/Generic.xaml` or a caller-supplied `genericXamlUri` |

```csharp
using System;
using System.Windows;
using System.Windows.Media;
using AvalonDox;
using AvalonDox.Themes;
using AvalonDox.Themes.Type3New;

namespace MyApp
{
    public sealed class MergedPaletteVs2022Theme : DictionaryTheme
    {
        private static readonly Uri Vs2022TemplatesUri = new Uri(
            "/AvalonDox.Themes.Type3New;component/Themes/VS2022/Generic.xaml",
            UriKind.Relative);

        private readonly VsThemeColorPalette _palette;

        public MergedPaletteVs2022Theme(VsThemeColorPalette palette, string name)
        {
            _palette = palette ?? throw new ArgumentNullException(nameof(palette));
            Name = name;
        }

        protected override ResourceDictionary CreateResourceDictionary()
            => VsThemeResourceBuilder.Build(_palette, Vs2022TemplatesUri);
    }

    public static class PaletteMergeSample
    {
        public static void ApplyMergedPalette(DockingManager dockManager, string userJsonPath)
        {
            using (var baseStream = typeof(VsTheme).Assembly.GetManifestResourceStream(
                "AvalonDox.Themes.Type3New.Resources.vs2022dark.vstheme")!)
            {
                var basePalette = VsThemeParser.Parse(baseStream);
                var userOverrides = VsJsonThemeParser.ParseFile(userJsonPath);
                var merged = basePalette.Merge(userOverrides);

                // Reuse parsed colors in your own host window UI:
                Color headerBg = merged.GetBackgroundOrDefault("EnvironmentHeader", Color.FromRgb(0x2D, 0x2D, 0x30));
                Color accent = merged.GetBackgroundOrDefault("FileTabSelectedBorder", Color.FromRgb(0x00, 0x7A, 0xCC));
                _ = (headerBg, accent);

                // Apply with VS2022 templates via VsThemeResourceBuilder (note: `new VsTheme(merged)` uses VS2015 templates):
                dockManager.Theme = new MergedPaletteVs2022Theme(merged, "CustomMergedDark");
            }
        }
    }
}
```

---

## See Also

- [VS2013 Theme](vs2013.md) — Dedicated Visual Studio 2013 Dark, Light, and Blue themes (`Type2Hybrid`).
- [Custom Themes](../guides/custom-themes.md) — Compare JSON palettes, `DictionaryTheme`, and `Type1Legacy` XAML overrides.