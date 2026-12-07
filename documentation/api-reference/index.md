---
title: API Reference
layout: default
nav_order: 7
has_children: true
description: "Source-verified API reference for AvalonDox v5 controls, layout model, events, MVVM, DI, serialization, and known engine quirks."
permalink: /api-reference/
---

# API Reference
{: .no_toc }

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

Source-verified reference documentation for AvalonDox v5 controls, layout model classes, events, and UI-agnostic `AvalonDox.Core` / `AvalonDox.Mvvm` / `AvalonDox.DependencyInjection` contracts.
{: .fs-6 .fw-300 }

---

## Reference Sections

| Section | Summary |
|:--------|:--------|
| [DockingManager](docking-manager.md) | Complete DependencyProperty, CLR property, method, and event reference for `AvalonDox.DockingManager`. |
| [ToggleDockingManager](toggle-docking-manager.md) | Rider/VS Code-style sidebar docking manager, `DockLayoutPriority`, `ToggleLayoutEngine`, `ToggleDock` attached properties, and sidebar controls. |
| [Layout Classes](layout-classes.md) | Full `AvalonDox.Layout` class hierarchy, `LayoutRoot`, `LayoutContent`, `LayoutDocument`, `LayoutAnchorable`, panes, `ILayoutEngine`, and layout interfaces. |
| [Controls](controls.md) | Visual WPF controls (`LayoutItem`, `LayoutDocumentItem`, `LayoutAnchorableItem`, floating windows, `DetachedAnchorableWindow`, `NavigatorWindow`, `OverlayWindow`). |
| [Events](events.md) | Lifecycle, floating, docking, and layout tree events on `DockingManager`, `IDockingManager`, `LayoutRoot`, and `LayoutContent`. |
| [Core, MVVM & DI](core-and-mvvm.md) | UI-agnostic interfaces (`IDockable`, `IToolbox`, `IDockLayoutService`, `ILayoutSerializer`), `AvalonDox.Mvvm`, and DI registration APIs. |
| [Known Engine Quirks](known-engine-quirks.md) | Shipped engine behaviors that differ from what an API name suggests (`KQ-01` to `KQ-17`), with exact source locations and workarounds. |

The reference pages describe the engine as it ships today. Some behavior is surprising, for example `ContentDocking` is not raised for direct `Dock()` calls ([KQ-03](known-engine-quirks.md#kq-03)) and `IToolbox.IsOpen` is honored only by `ToggleDockingManager` ([KQ-10](known-engine-quirks.md#kq-10)). Check [Known Engine Quirks](known-engine-quirks.md) before you rely on an event, a template property, or MVVM synchronization.

---

## Namespaces Across Shipped Packages

**Source:** `source/Components/AvalonDox/Properties/AssemblyInfo.cs`, `source/Components/AvalonDox.Themes.Type1Legacy/Properties/AssemblyInfo.cs`, `source/Components/AvalonDox.Themes.Type2Hybrid/Properties/AssemblyInfo.cs`, `source/Components/AvalonDox.Themes.Type3New/Properties/AssemblyInfo.cs`

The package IDs below are this fork's own builds. Reference the matching `source/Components/<Project>/<Project>.csproj` with a `ProjectReference`, or use the local feed described in [Installation](../getting-started/installation.md). Packages with the same IDs on nuget.org are the upstream Dirkster99 builds.

| Namespace | Package(s) | Purpose |
|:----------|:-----------|:--------|
| `AvalonDox` | `AvalonDox` | `DockingManager`, `ToggleDockingManager`, `DockLayoutPriority`, `ILayoutEngine`, `DefaultLayoutEngine`, `ToggleLayoutEngine`, the `ILayoutUpdateStrategy` implementations `DockAlignmentStrategy` and `ToggleLayoutStrategy`, `ThemeManager`, and root `*EventArgs` classes. |
| `AvalonDox.Layout` | `AvalonDox` | Layout tree models (`LayoutRoot`, `LayoutPanel`, `LayoutDocument`, `LayoutAnchorable`, panes, floating window models), `AnchorSide`, `AnchorableShowStrategy`, and `ILayout*` interfaces. |
| `AvalonDox.Controls` | `AvalonDox`, `AvalonDox.Core` | WPF visual controls, `LayoutItem` wrappers, `ToggleDock`, `ToggleDockButtonBar`, `LayoutFloatingWindowControl`, `DetachedAnchorableWindow`, and `NavigatorWindow` (in `AvalonDox`), plus the UI-agnostic overlay geometry rules `OverlayPreviewRules`, `OverlayTabTargetRules`, and `DropTargetType` (in `AvalonDox.Core`). |
| `AvalonDox.Themes` | `AvalonDox` | Abstract theme contracts: `Theme` (`Name`, `DefaultName`, `GetResourceUri()`) and `DictionaryTheme` (`ThemeResourceDictionary`, `CreateResourceDictionary()`). |
| `AvalonDox.Themes.Type1Legacy` | `AvalonDox`, `AvalonDox.Themes.Type1Legacy` | `GenericTheme` (in `AvalonDox`) plus URI-based classic themes (`VisualStudio2010BlueTheme`, `ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, `AeroTheme`, `AeroColors`). |
| `AvalonDox.Themes.Type1Legacy.Controls` | `AvalonDox.Themes.Type1Legacy` | Template controls used by the Aero and Expression themes (`AeroSplineBorder`, `ExpressionSplineBorder`). Not mapped to the `avalonDox` XAML namespace; declare `clr-namespace:AvalonDox.Themes.Type1Legacy.Controls;assembly=AvalonDox.Themes.Type1Legacy`. |
| `AvalonDox.Themes.Type2Hybrid` | `AvalonDox.Themes.Type2Hybrid` | `DictionaryTheme`-based Visual Studio 2013 theme classes (`Vs2013DarkTheme`, `Vs2013LightTheme`, `Vs2013BlueTheme`). |
| `AvalonDox.Themes.Type2Hybrid.Themes`, `AvalonDox.Themes.Type2Hybrid.Themes.Menu` | `AvalonDox.Themes.Type2Hybrid` | `ResourceKeys` and `MenuKeys`: `ComponentResourceKey` fields for the VS2013 brushes, colors, and menu resources, used by custom themes. Not mapped to the `avalonDox` XAML namespace; declare `clr-namespace:AvalonDox.Themes.Type2Hybrid.Themes;assembly=AvalonDox.Themes.Type2Hybrid` (or `.Themes.Menu`). |
| `AvalonDox.Themes.Type3New` | `AvalonDox.Themes.Type3New` | `VsTheme`, `{avalonDox:VsTheme}` (`VsThemeExtension`, `VsThemeBasePalette`), and Visual Studio 2015, 2022, and 2026 theme classes (`VS2015{Dark,Light,Blue}Theme`, `VS2022{Dark,Light,Blue}Theme`, `VS2026{Dark,Light,Blue}Theme`) plus `.vstheme` / JSON parsers. |
| `AvalonDox.Themes.Type3New.Themes`, `AvalonDox.Themes.Type3New.Themes.Menu` | `AvalonDox.Themes.Type3New` | `ResourceKeys` and `MenuKeys`: `ComponentResourceKey` fields for the VS2015/2022/2026 brushes, colors, and menu resources, used by custom themes. Not mapped to the `avalonDox` XAML namespace; declare `clr-namespace:AvalonDox.Themes.Type3New.Themes;assembly=AvalonDox.Themes.Type3New` (or `.Themes.Menu`). |
| `AvalonDox.Commands` | `AvalonDox` | **Internal, not consumable.** Every type (`RelayCommand<T>`, `WeakAction`, `WeakFunc`) is `internal`. For app commands use Caliburn.Micro actions; see [Caliburn.Micro](../guides/caliburn-micro.md). |
| `AvalonDox.Converters` | `AvalonDox` | Value converters used inside control templates (`BoolToVisibilityConverter`, `NullToDoNothingConverter`, `AnchorSideToOrientationConverter`, etc.). |
| `Microsoft.Windows.Shell` | `AvalonDox` | Bundled WPF Shell Integration types (`WindowChrome`, `SystemCommands`, `SystemParameters2`) used by floating-window and `NavigatorWindow` styles. Public so theme XAML can reference them; not an application API *(the companion `Standard` Win32 interop namespace is `internal`)*. |
| `AvalonDox.Serialization` | `AvalonDox` | `LayoutDtoMapper` (`ILayoutDtoMapper` implementation mapping WPF `LayoutRoot` ↔ `LayoutRootDto`). |
| `AvalonDox.Core` | `AvalonDox.Core` | UI-agnostic contracts (`IDockingManager`, `IDockable`, `IToolbox`, `IDockLayoutService`, `IRootDock`, `DockZone`, `DockAlignment`, `ILayoutSerializer`, `LayoutSerializerBase`). |
| `AvalonDox.Core.Events` | `AvalonDox.Core` | UI-agnostic event argument types (`DocumentCancelEventArgs`, `AnchorableCancelEventArgs`, `ContentCancelEventArgs`, etc.). |
| `AvalonDox.Core.Serialization` | `AvalonDox.Core` | `ILayoutDtoMapper` and `ISerializable*` layout interfaces. |
| `AvalonDox.Core.Serialization.Dto` | `AvalonDox.Core` | All 17 plain-C# layout serialization DTOs (`LayoutRootDto`, `LayoutPanelDto`, `LayoutDocumentDto`, `LayoutAnchorableDto`, etc.). |
| `AvalonDox.Mvvm` | `AvalonDox.Mvvm` | Zero-dependency MVVM base classes and services (`DockableBase`, `ToolboxBase`, `DockLayoutService`, `SideToggleManager`, `RootDock`, `DocumentDock`, `ToolDock`). |
| `AvalonDox.DependencyInjection` | `AvalonDox.DependencyInjection` | `IServiceCollection` extensions (`AddDockLayoutService(...)`, `AddAvalonDox<TFactory>()`, and the other `Add*` registrations listed in [Core, MVVM & DI](core-and-mvvm.md#4-avalondoxdependencyinjection-classes)), `DockLayoutBuilder`, `DockingOptions`, `ToggleDockOptions`. |
| `AvalonDox.Serializer.Xml` | `AvalonDox.Serializer.Xml` | `XmlLayoutSerializer`. |
