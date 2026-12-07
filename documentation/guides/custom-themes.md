---
title: Custom Themes
layout: default
parent: Guides
nav_order: 6
description: "Create custom AvalonDox themes using DictionaryTheme / VsTheme subclasses or XAML ResourceDictionary overrides."
---

# Custom Themes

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

AvalonDox supports **three verified approaches** for creating custom themes—from layering C# or compiled XAML `ResourceKeys` overrides onto a built-in Visual Studio `DictionaryTheme`, to loading `.vstheme` / Visual Studio 2026 `.json` palettes, to building a pure XAML pack-URI `Theme` over a self-contained `Type1Legacy` dictionary.

| Approach | Base Class | Best When You Want To… |
|:---------|:-----------|:-----------------------|
| **1. `DictionaryTheme` Subclass (`CreateResourceDictionary()`)** | `DictionaryTheme` | Layer C# `ResourceKeys` overrides—or a compiled `BrandOverrides.xaml` dictionary—on top of a complete `VS2022*` / `VS2026*` / `Vs2013*` theme |
| **2. Palette / JSON Theme (`VsTheme` & `{avalonDox:VsTheme}`)** | `VsTheme : DictionaryTheme` | Load a Visual Studio `.vstheme`, `.vstheme.gz`, or VS2026 `.json` override file layered onto a built-in `BasePalette` |
| **3. Pure XAML Pack-URI `Theme` Subclass (`Type1Legacy` Base)** | `Theme` | Package a self-contained XAML `ResourceDictionary` based on `Expression`, `Metro`, `Aero`, or `VisualStudio2010-Blue` (or a full custom template set) |

---

## Approach 1: `DictionaryTheme` Subclass (`CreateResourceDictionary()`)

**Source:** `source/Components/AvalonDox/Themes/DictionaryTheme.cs`, `source/Components/AvalonDox.Themes.Type3New/Themes/ResourceKeys.cs`

When you want to start from a modern Visual Studio theme (`VS2026*`, `VS2022*`, `VS2015*`, or `Vs2013*`) and re-brand specific colors—either dynamically in C# or from a small compiled XAML `BrandOverrides.xaml` file—subclass `DictionaryTheme` (or `VsTheme`) and override `CreateResourceDictionary()`.

{: .important }
> - **Protected constructors & lazy caching:** `DictionaryTheme` is `abstract` (`public abstract class DictionaryTheme : Theme`) and both constructors are `protected`. Override `protected override ResourceDictionary CreateResourceDictionary()` (recommended: invoked once on the first read of `ThemeResourceDictionary` and cached) or pass a ready, non-null dictionary to `base(dictionary)`. `base(null)` throws `ArgumentNullException`, and omitting `CreateResourceDictionary()` on a parameterless subclass throws `InvalidOperationException` on first use.
> - **Separate `ResourceKeys` classes per assembly:** `VS2015*`, `VS2022*`, `VS2026*`, and `VsTheme` use **`AvalonDox.Themes.Type3New.Themes.ResourceKeys`** (`88` fields), whereas `Vs2013*Theme` uses **`AvalonDox.Themes.Type2Hybrid.Themes.ResourceKeys`** (`92` fields). Each `ComponentResourceKey` carries a distinct `TypeInTargetAssembly`, so `Type3New` keys have **no effect** on a `Vs2013*Theme` dictionary and vice versa.

### Variant 1A: Dynamic Accent Override in C#

```csharp
using System.Windows;
using System.Windows.Media;
using AvalonDox.Controls;
using AvalonDox.Themes;
using AvalonDox.Themes.Type3New;
using VsKeys = AvalonDox.Themes.Type3New.Themes.ResourceKeys;

namespace MyApp.Themes
{
    public sealed class AccentedVsDarkTheme : DictionaryTheme
    {
        private readonly Color _accent;

        public AccentedVsDarkTheme(Color accentColor)
        {
            _accent = accentColor;
        }

        // Called once, the first time AvalonDox (or your code) reads ThemeResourceDictionary.
        protected override ResourceDictionary CreateResourceDictionary()
        {
            // 1. Start from a fresh VS 2022 Dark dictionary (all 88 ResourceKeys + VS2022 Generic.xaml)
            var dict = new VS2022DarkTheme().ThemeResourceDictionary;

            // 2. Override accent and active tab/caption keys in place with frozen brushes
            var accent = _accent;
            var accentBrush = CreateFrozenBrush(accent);
            var whiteBrush = CreateFrozenBrush(Colors.White);
            var previewFill = CreateFrozenBrush(Color.FromArgb(0x66, accent.R, accent.G, accent.B));

            dict[VsKeys.ControlAccentColorKey] = accent;
            dict[VsKeys.ControlAccentBrushKey] = accentBrush;
            dict[VsKeys.DocumentWellTabSelectedActiveBackground] = accentBrush;
            dict[VsKeys.DocumentWellTabSelectedActiveText] = whiteBrush;
            dict[VsKeys.ToolWindowCaptionActiveBackground] = accentBrush;
            dict[VsKeys.ToolWindowCaptionActiveText] = whiteBrush;
            dict[VsKeys.ToolWindowTabSelectedActiveText] = accentBrush;
            dict[VsKeys.AutoHideTabHoveredBorder] = accentBrush;
            dict[VsKeys.AutoHideTabHoveredText] = accentBrush;
            dict[VsKeys.DockingButtonForegroundBrushKey] = accentBrush;
            dict[VsKeys.PreviewBoxBorderBrushKey] = accentBrush;
            dict[VsKeys.PreviewBoxBackgroundBrushKey] = previewFill;

            // Optional: customize ToggleDockingManager sidebar button text
            dict[ToggleDockButton.ForegroundBrushKey] = CreateFrozenBrush(Color.FromRgb(0xD0, 0xD4, 0xDC));

            return dict;
        }

        private static SolidColorBrush CreateFrozenBrush(Color color)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
    }
}
```

Apply it at runtime whenever the user picks a new accent color:

```csharp
using System.Windows.Media;
using AvalonDox;
using MyApp.Themes;

namespace MyApp
{
    public static class AccentUsage
    {
        public static void ApplyEmeraldAccent(DockingManager dockManager)
        {
            dockManager.Theme = new AccentedVsDarkTheme(Color.FromRgb(0x10, 0xB9, 0x81));
        }
    }
}
```

### Variant 1B: Compiled `BrandOverrides.xaml` Layered Over `VS2022DarkTheme`

{: .warning }
> **Why you cannot merge `/AvalonDox.Themes.Type3New;component/Themes/VS2022/Generic.xaml` alone in XAML:** Neither `Themes/VS2022/Generic.xaml` nor `Themes/Generic.xaml` defines any `ResourceKeys` or `MenuKeys` brushes—apart from two `<sys:Double>` defaults (`DockingButtonWidthKey` and `DockingButtonHeightKey`) in `OverlayButtons.xaml`, the templates reference **85 `ResourceKeys` brushes, 13 `MenuKeys` brushes, and `ToggleDockButton.ForegroundBrushKey`** (`390+` `{DynamicResource}` lookups) that `VsThemeResourceBuilder.Build(...)` populates in code. Merging `VS2022/Generic.xaml` plus a handful of brand brushes in a standalone XAML `Theme` leaves ~74+ brush keys unresolved, causing inactive tabs, context menus, auto-hide strips, floating window borders, and `NavigatorWindow` to render transparent.

To author your brand tokens in XAML while keeping all 88 base brushes and VS 2022 templates intact, put only your overrides in `Themes/BrandOverrides.xaml` (Build Action **`Page`**) and merge `new VS2022DarkTheme().ThemeResourceDictionary` **first** and `BrandOverrides.xaml` **second** inside an outer `DictionaryTheme`:

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
                    xmlns:po="http://schemas.microsoft.com/winfx/2006/xaml/presentation/options"
                    xmlns:avalonDoxControls="clr-namespace:AvalonDox.Controls;assembly=AvalonDox"
                    xmlns:vsKeys="clr-namespace:AvalonDox.Themes.Type3New.Themes;assembly=AvalonDox.Themes.Type3New"
                    mc:Ignorable="po">

    <!-- Brand accent -->
    <Color x:Key="{x:Static vsKeys:ResourceKeys.ControlAccentColorKey}">#FF7C4DFF</Color>
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.ControlAccentBrushKey}"
                     po:Freeze="True" Color="#FF7C4DFF" />

    <!-- Frame & panel surfaces -->
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.Background}"
                     po:Freeze="True" Color="#FF161822" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.TabBackground}"
                     po:Freeze="True" Color="#FF1E2030" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.PanelBorderBrush}"
                     po:Freeze="True" Color="#FF2E3248" />

    <!-- Active document tab & tool window header -->
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.DocumentWellTabSelectedActiveBackground}"
                     po:Freeze="True" Color="#FF7C4DFF" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.DocumentWellTabSelectedActiveText}"
                     po:Freeze="True" Color="#FFFFFFFF" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.ToolWindowCaptionActiveBackground}"
                     po:Freeze="True" Color="#FF7C4DFF" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.ToolWindowCaptionActiveText}"
                     po:Freeze="True" Color="#FFFFFFFF" />

    <!-- Drag-drop indicators & preview box -->
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.DockingButtonForegroundBrushKey}"
                     po:Freeze="True" Color="#FF7C4DFF" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.PreviewBoxBorderBrushKey}"
                     po:Freeze="True" Color="#FF7C4DFF" />
    <SolidColorBrush x:Key="{x:Static vsKeys:ResourceKeys.PreviewBoxBackgroundBrushKey}"
                     po:Freeze="True" Color="#447C4DFF" />

    <!-- ToggleDockingManager sidebar button foreground -->
    <SolidColorBrush x:Key="{x:Static avalonDoxControls:ToggleDockButton.ForegroundBrushKey}"
                     po:Freeze="True" Color="#FFC8D3F5" />
</ResourceDictionary>
```

Wrap both dictionaries in an outer `ResourceDictionary` inside `CreateResourceDictionary()` (in WPF `MergedDictionaries`, **later dictionaries win**; do not add `BrandOverrides.xaml` to `VS2022DarkTheme().ThemeResourceDictionary.MergedDictionaries` directly, because a `ResourceDictionary`'s own direct keys shadow its `MergedDictionaries`):

```csharp
using System;
using System.Windows;
using AvalonDox.Themes;
using AvalonDox.Themes.Type3New;

namespace MyApp.Themes
{
    public sealed class BrandDarkTheme : DictionaryTheme
    {
        protected override string DefaultName => "Brand Dark";

        protected override ResourceDictionary CreateResourceDictionary()
        {
            var outer = new ResourceDictionary();
            outer.MergedDictionaries.Add(new VS2022DarkTheme().ThemeResourceDictionary);
            outer.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("/MyApp;component/Themes/BrandOverrides.xaml", UriKind.Relative)
            });
            return outer;
        }
    }
}
```

---

## Approach 2: Palette & Visual Studio 2026 JSON Themes (`VsTheme`)

**Source:** `source/Components/AvalonDox.Themes.Type3New/VsTheme.cs`, `source/Components/AvalonDox.Themes.Type3New/VsJsonThemeParser.cs`, `source/Components/AvalonDox.Themes.Type3New/VsThemeResourceBuilder.cs`

If you want to ship data-driven color themes (`.vstheme`, `.vstheme.gz`, or Visual Studio 2026 `.json` token arrays) without writing C# subclasses or XAML brush keys, use `{avalonDox:VsTheme}` in XAML or `VsTheme.FromJson` / `VsThemeResourceBuilder.Build` in C#.

### XAML Markup Extension with `BasePalette`

Setting `BasePalette="VS2022Dark"` (or `VS2022Light` / `VS2022Blue`) automatically layers your partial `.json` or `.vstheme` file onto the embedded VS 2022 base palette **and** selects the modern `Themes/VS2022/Generic.xaml` control templates:

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager
        Theme="{avalonDox:VsTheme Path=Themes/brand-overrides.json, BasePalette=VS2022Dark, Name=BrandJson}" />
</Window>
```

### Programmatic Palette Loading in C#

When calling `VsTheme.FromJson` or `VsThemeResourceBuilder.Build` in C#, pass the VS 2022 template `Uri` explicitly if you want modern VS 2022 tab geometry (omitting `genericXamlUri`—or calling `new VsTheme(palette)`—selects the classic VS 2015 `Themes/Generic.xaml` templates; see the full template matrix in [VS Theme](../themes/vs.md#template-selection-matrix-vs2015-vs-vs2022)):

```csharp
using System;
using AvalonDox;
using AvalonDox.Themes.Type3New;

namespace MyApp.Themes
{
    public static class JsonPaletteLoader
    {
        private static readonly Uri Vs2022TemplatesUri = new Uri(
            "/AvalonDox.Themes.Type3New;component/Themes/VS2022/Generic.xaml",
            UriKind.Relative);

        public static VsTheme LoadBrandJsonTheme(string jsonPath)
        {
            using (var baseStream = typeof(VsTheme).Assembly.GetManifestResourceStream(
                "AvalonDox.Themes.Type3New.Resources.vs2022dark.vstheme")!)
            {
                var basePalette = VsThemeParser.Parse(baseStream);
                var theme = VsTheme.FromJson(jsonPath, basePalette, Vs2022TemplatesUri);
                theme.Name = "BrandJson"; // Distinct name for ThemeManager registration
                return theme;
            }
        }
    }
}
```

---

## Approach 3: Pure XAML Pack-URI `Theme` Subclass (`Type1Legacy` Base)

**Source:** `source/Components/AvalonDox/Themes/Theme.cs`, `source/Components/AvalonDox.Themes.Type1Legacy/Themes/Expression/DarkTheme.xaml`

Unlike `Type2Hybrid` and `Type3New`, every theme in **`AvalonDox.Themes.Type1Legacy`** (`ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, `AeroTheme`, and `VisualStudio2010BlueTheme`) stores **both** its brushes and its control templates in compiled XAML dictionaries. You can therefore build a 100% XAML pack-URI `Theme` subclass by merging one of those complete dictionaries and overriding its brush keys in the outer dictionary.

### Step 1: Create `Themes/CustomExpressionTheme.xaml` (Build Action `Page`)

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
                    xmlns:po="http://schemas.microsoft.com/winfx/2006/xaml/presentation/options"
                    mc:Ignorable="po">

    <!-- 1. Merge the complete, self-contained Expression Dark dictionary (brushes + templates) -->
    <ResourceDictionary.MergedDictionaries>
        <ResourceDictionary Source="/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/DarkTheme.xaml" />
    </ResourceDictionary.MergedDictionaries>

    <!-- 2. Override Expression brush keys in the outer dictionary (outer entries win over MergedDictionaries) -->
    <SolidColorBrush x:Key="AvalonDox_Expression_BaseColor1" Color="#FF1E222A" po:Freeze="True" />
    <SolidColorBrush x:Key="AvalonDox_Expression_BaseColor4" Color="#FF161920" po:Freeze="True" />
    <SolidColorBrush x:Key="AvalonDox_Expression_BaseColor8" Color="#FF222834" po:Freeze="True" />
    <SolidColorBrush x:Key="AvalonDox_Expression_BaseColor10" Color="#FF3B82F6" po:Freeze="True" />
</ResourceDictionary>
```

### Step 2: Implement the `Theme` Subclass and Apply It

Replace `MyApp` in the pack URI with your assembly name:

```csharp
using System;
using AvalonDox.Themes;

namespace MyApp.Themes
{
    public sealed class CustomExpressionTheme : Theme
    {
        protected override string DefaultName => "Custom Expression";

        public override Uri GetResourceUri()
        {
            return new Uri(
                "/MyApp;component/Themes/CustomExpressionTheme.xaml",
                UriKind.Relative);
        }
    }
}
```

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        xmlns:localThemes="clr-namespace:MyApp.Themes">

    <avalonDox:DockingManager>
        <avalonDox:DockingManager.Theme>
            <localThemes:CustomExpressionTheme />
        </avalonDox:DockingManager.Theme>
    </avalonDox:DockingManager>
</Window>
```

---

## Freeze Your Theme Resources

**Source:** `source/Components/AvalonDox/Controls/FreezableExtensions.cs`

All built-in AvalonDox themes ship with every constant brush, pen, and icon geometry **frozen**. Do the same in custom themes.

A frozen `Freezable` (`SolidColorBrush`, `LinearGradientBrush`, `DrawingBrush`, `Pen`, `Geometry`, `Transform`) is immutable. WPF keeps no list of the elements that use it, raises no change notifications for it, and lets any thread use it. An unfrozen brush shared by many elements costs CPU and memory for every element that uses it.

**In XAML**, declare the presentation options namespace and mark each keyed resource:

```xml
<ResourceDictionary
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
    xmlns:po="http://schemas.microsoft.com/winfx/2006/xaml/presentation/options"
    mc:Ignorable="po">
    <SolidColorBrush x:Key="MyAccentBrush" Color="#FF7C4DFF" po:Freeze="True" />
    <PathGeometry x:Key="MyPinGlyph" Figures="M0,0 L10,10" po:Freeze="True" />
</ResourceDictionary>
```

**In C#** (`DictionaryTheme` subclasses), call `brush.Freeze()` before adding a brush to the dictionary, as the example in Approach 1 does.

{: .important }
> `po:Freeze` only takes effect in **compiled** XAML (Build Action `Page`). It is ignored when XAML is parsed at runtime with `XamlReader`.

**Do not freeze:**
- Freezables that contain a `{Binding}`, `{DynamicResource}`, or `{TemplateBinding}`; they cannot be frozen.
- A `VisualBrush` that wraps a live element.
- Brushes your code intends to change at runtime. Call `Clone()` on a frozen brush to get a mutable copy instead.

---

## Key `ResourceKeys` Reference (`Type3New` vs. `Type2Hybrid`)

**Source:** `source/Components/AvalonDox.Themes.Type3New/Themes/ResourceKeys.cs`, `source/Components/AvalonDox.Themes.Type2Hybrid/Themes/ResourceKeys.cs`

`AvalonDox.Themes.Type3New.Themes.ResourceKeys` declares **`88` `public static readonly ComponentResourceKey` fields** (and `AvalonDox.Themes.Type2Hybrid.Themes.ResourceKeys` declares **`92` `public static readonly ComponentResourceKey` fields**, plus context-menu keys on `MenuKeys` in `.Themes.Menu`). Always reference the `ResourceKeys` class from the **same** assembly as your base theme (`Type3New` for `VS2015*`/`VS2022*`/`VS2026*`/`VsTheme`, `Type2Hybrid` for `Vs2013*`):

| UI Area | `ComponentResourceKey` Fields on `Type3New.Themes.ResourceKeys` | Value Type |
|:--------|:----------------------------------------------------------------|:-----------|
| **Accent** | `ControlAccentColorKey` (`Color`), `ControlAccentBrushKey` (`Brush`) | `Color` / `Brush` |
| **Workspace & Borders** | `Background`, `PanelBorderBrush`, `TabBackground` | `Brush` |
| **Document Tabs** | `DocumentWellTabSelectedActiveBackground`, `DocumentWellTabSelectedActiveText`, `DocumentWellTabSelectedInactiveBackground`, `DocumentWellTabSelectedInactiveText`, `DocumentWellTabUnselectedBackground`, `DocumentWellTabUnselectedText`, `DocumentWellTabUnselectedHoveredBackground`, `DocumentWellTabUnselectedHoveredText` | `Brush` |
| **Document Close & Overflow Buttons** | `DocumentWellOverflowButtonDefaultGlyph`, `DocumentWellOverflowButtonHoveredBackground`, `DocumentWellTabButtonSelectedActiveGlyph`, `DocumentWellTabButtonSelectedActiveHoveredBackground`, … | `Brush` |
| **Tool Window Headers** | `ToolWindowCaptionActiveBackground`, `ToolWindowCaptionActiveGrip`, `ToolWindowCaptionActiveText`, `ToolWindowCaptionInactiveBackground`, `ToolWindowCaptionInactiveGrip`, `ToolWindowCaptionInactiveText` | `Brush` |
| **Tool Window Header Buttons** | `ToolWindowCaptionButtonActiveGlyph`, `ToolWindowCaptionButtonActiveHoveredBackground`, `ToolWindowCaptionButtonInactiveGlyph`, … | `Brush` |
| **Tool Window Tabs** | `ToolWindowTabSelectedActiveBackground`, `ToolWindowTabSelectedActiveText`, `ToolWindowTabSelectedInactiveBackground`, `ToolWindowTabSelectedInactiveText`, `ToolWindowTabUnselectedBackground`, `ToolWindowTabUnselectedText`, `ToolWindowTabUnselectedHoveredBackground`, `ToolWindowTabUnselectedHoveredText` | `Brush` |
| **Auto-Hide Strips** | `AutoHideTabDefaultBackground`, `AutoHideTabDefaultBorder`, `AutoHideTabDefaultText`, `AutoHideTabHoveredBackground`, `AutoHideTabHoveredBorder`, `AutoHideTabHoveredText` | `Brush` |
| **Toggle Sidebar (`ToggleDockingManager`)** | `AvalonDox.Controls.ToggleDockButton.ForegroundBrushKey` | `Brush` |
| **Floating Windows** | `FloatingDocumentWindowBackground`, `FloatingDocumentWindowBorder`, `FloatingToolWindowBackground`, `FloatingToolWindowBorder` | `Brush` |
| **Ctrl+Tab Navigator** | `NavigatorWindowBackground`, `NavigatorWindowForeground`, `NavigatorWindowSelectedBackground`, `NavigatorWindowSelectedText` | `Brush` |
| **Docking Drop Indicators** | `DockingButtonWidthKey` (`double`), `DockingButtonHeightKey` (`double`), `DockingButtonForegroundBrushKey`, `DockingButtonForegroundArrowBrushKey`, `DockingButtonStarBorderBrushKey`, `DockingButtonStarBackgroundBrushKey`, `PreviewBoxBorderBrushKey`, `PreviewBoxBackgroundBrushKey` | `double` / `Brush` |

---

## Controls Styled by AvalonDox Themes

**Source:** `source/Components/AvalonDox/Themes/generic.xaml`, `source/Components/AvalonDox.Themes.Type3New/Themes/VS2022/Generic.xaml`

If you build a completely custom theme from scratch (copying `/AvalonDox;component/Themes/generic.xaml` or supplying all referenced `ResourceKeys` entries—plus `MenuKeys` and `ToggleDockButton.ForegroundBrushKey`—alongside `/AvalonDox.Themes.Type3New;component/Themes/VS2022/Generic.xaml`), ensure `Style`s and `ControlTemplate`s exist for every styled AvalonDox control:

| Control | CLR Namespace | Role |
|:--------|:--------------|:-----|
| `DockingManager` / `ToggleDockingManager` | `AvalonDox` | Root docking host and 6-zone toggle-sidebar subclass |
| `ToggleDockButton` / `ToggleAnchorablePaneTitle` | `AvalonDox.Controls` | Sidebar toggle button and toggle-mode tool header in `ToggleDockingManager` |
| `LayoutDocumentPaneControl` | `AvalonDox.Controls` | Document tab well (hosts `DocumentPaneTabPanel` inside its template) |
| `LayoutAnchorablePaneControl` | `AvalonDox.Controls` | Tool window tab strip and docked container (hosts `AnchorablePaneTabPanel` inside its template) |
| `AnchorablePaneTitle` | `AvalonDox.Controls` | Tool window header bar (drag handle, pin, close, options menu buttons) |
| `LayoutDocumentTabItem` / `LayoutAnchorableTabItem` | `AvalonDox.Controls` | Individual document and tool window tab headers |
| `LayoutDocumentControl` / `LayoutAnchorableControl` | `AvalonDox.Controls` | Inner content wrappers inside document and tool panes |
| `LayoutAnchorSideControl` / `LayoutAnchorGroupControl` / `LayoutAnchorControl` | `AvalonDox.Controls` | Edge auto-hide strips, button groups, and individual auto-hide tab buttons |
| `LayoutAutoHideWindowControl` | `AvalonDox.Controls` | Slide-out `HwndHost` auto-hide flyout container |
| `LayoutGridResizerControl` | `AvalonDox.Controls` | Splitter thumb between docked panes |
| `LayoutDocumentFloatingWindowControl` / `LayoutAnchorableFloatingWindowControl` | `AvalonDox.Controls` | Tear-off borderless floating windows *(note [KQ-17](../api-reference/known-engine-quirks.md#kq-17) if mutating `ResizeBorderThickness`)* |
| `OverlayWindow` | `AvalonDox.Controls` | Drag-and-drop docking target indicators and preview box |
| `NavigatorWindow` | `AvalonDox.Controls` | `Ctrl+Tab` switcher popup |
| `DropDownControlArea` / `ContextMenuEx` / `MenuItemEx` | `AvalonDox.Controls` | Right-click context-menu host and themed menu items |

*(Note: standalone **Window**-mode tool windows use `AvalonDox.Controls.DetachedAnchorableWindow`, an OS `SingleBorderWindow` that merges the active theme dictionary automatically via `UpdateThemeResources(oldTheme, newTheme)` so inner `AnchorablePaneTitle` and content resources match the main window.)*

---

## Testing Checklist for Custom Themes

Before shipping a custom theme, verify every visual state:

1. **Active vs. inactive focus:** Click inside an editor, then click inside a tool window—verify active/inactive caption and tab contrast.
2. **Tab hover, close, and overflow:** Open enough documents to trigger the overflow dropdown button and test hover/pressed button states and right-click context menus (`ContextMenuEx` / `MenuItemEx`).
3. **Auto-hide and `ToggleDockingManager`:** Unpin a tool window to the edge strip (`LayoutAnchorControl`), and test sidebar buttons (`ToggleDockButton`) and `ToggleAnchorablePaneTitle` if your app uses `ToggleDockingManager`.
4. **Floating and standalone windows + drag indicators:** Drag a pane out to float, detach a tool window via **Window** (`DetachedAnchorableWindow`), switch themes live, and drag a floating pane over the center/edge drop targets to verify `OverlayWindow` visibility and `PreviewBox` contrast.
5. **`Ctrl+Tab` navigator:** Press `Ctrl+Tab` with multiple documents and tool windows open to check `NavigatorWindow` legibility.

---

## See Also

- [Theming Guide](theming.md) — Applying and switching built-in themes and wiring `ThemeManager`.
- [VS Theme](../themes/vs.md) — Loading custom `.vstheme`, `.vstheme.gz`, and VS2026 JSON color overrides via `VsTheme`.
- [Tutorial: Styling & Theming](../tutorials/styling-and-theming.md) — Step-by-step walkthrough building a multi-theme app with custom corporate branding.
