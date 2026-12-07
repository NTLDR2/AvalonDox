---
title: API Reference
layout: default
nav_order: 7
has_children: true
description: "Source-verified API reference for AvalonDock v5 controls, layout model, events, MVVM, DI, serialization, and known engine quirks."
permalink: /api-reference/
---

# API Reference
{: .no_toc }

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

Source-verified reference documentation for AvalonDock v5 controls, layout model classes, events, and UI-agnostic `AvalonDock.Core` / `AvalonDock.Mvvm` / `AvalonDock.DependencyInjection` contracts.
{: .fs-6 .fw-300 }

---

## Reference Sections

| Section | Summary |
|:--------|:--------|
| [DockingManager](docking-manager.md) | Complete DependencyProperty, CLR property, method, and event reference for `AvalonDock.DockingManager`. |
| [ToggleDockingManager](toggle-docking-manager.md) | Rider/VS Code-style sidebar docking manager, `DockLayoutPriority`, `ToggleLayoutEngine`, `ToggleDock` attached properties, and sidebar controls. |
| [Layout Classes](layout-classes.md) | Full `AvalonDock.Layout` class hierarchy, `LayoutRoot`, `LayoutContent`, `LayoutDocument`, `LayoutAnchorable`, panes, `ILayoutEngine`, and layout interfaces. |
| [Controls](controls.md) | Visual WPF controls (`LayoutItem`, `LayoutDocumentItem`, `LayoutAnchorableItem`, floating windows, `DetachedAnchorableWindow`, `NavigatorWindow`, `OverlayWindow`). |
| [Events](events.md) | Lifecycle, floating, docking, and layout tree events on `DockingManager`, `IDockingManager`, `LayoutRoot`, and `LayoutContent`. |
| [Core, MVVM & DI](core-and-mvvm.md) | UI-agnostic interfaces (`IDockable`, `IToolbox`, `IDockLayoutService`, `ILayoutSerializer`), `AvalonDock.Mvvm`, and DI registration APIs. |
| [Known Engine Quirks](known-engine-quirks.md) | Shipped engine behaviors that differ from what an API name suggests (`KQ-01` to `KQ-17`), with exact source locations and workarounds. |

The reference pages describe the engine as it ships today. Some behavior is surprising, for example `ContentDocking` is not raised for direct `Dock()` calls ([KQ-03](known-engine-quirks.md#kq-03)) and `IToolbox.IsOpen` is honored only by `ToggleDockingManager` ([KQ-10](known-engine-quirks.md#kq-10)). Check [Known Engine Quirks](known-engine-quirks.md) before you rely on an event, a template property, or MVVM synchronization.

---

## Namespaces Across Shipped Packages

**Source:** `source/Components/AvalonDock/Properties/AssemblyInfo.cs`, `source/Components/AvalonDock.Themes.Type1Legacy/Properties/AssemblyInfo.cs`, `source/Components/AvalonDock.Themes.Type2Hybrid/Properties/AssemblyInfo.cs`, `source/Components/AvalonDock.Themes.Type3New/Properties/AssemblyInfo.cs`

The package IDs below are this fork's own builds. Reference the matching `source/Components/<Project>/<Project>.csproj` with a `ProjectReference`, or use the local feed described in [Installation](../getting-started/installation.md). Packages with the same IDs on nuget.org are the upstream Dirkster99 builds.

| Namespace | Package(s) | Purpose |
|:----------|:-----------|:--------|
| `AvalonDock` | `Dirkster.AvalonDock` | `DockingManager`, `ToggleDockingManager`, `DockLayoutPriority`, `ILayoutEngine`, `DefaultLayoutEngine`, `ToggleLayoutEngine`, the `ILayoutUpdateStrategy` implementations `DockAlignmentStrategy` and `ToggleLayoutStrategy`, `ThemeManager`, and root `*EventArgs` classes. |
| `AvalonDock.Layout` | `Dirkster.AvalonDock` | Layout tree models (`LayoutRoot`, `LayoutPanel`, `LayoutDocument`, `LayoutAnchorable`, panes, floating window models), `AnchorSide`, `AnchorableShowStrategy`, and `ILayout*` interfaces. |
| `AvalonDock.Controls` | `Dirkster.AvalonDock`, `Dirkster.AvalonDock.Core` | WPF visual controls, `LayoutItem` wrappers, `ToggleDock`, `ToggleDockButtonBar`, `LayoutFloatingWindowControl`, `DetachedAnchorableWindow`, and `NavigatorWindow` (in `AvalonDock`), plus the UI-agnostic overlay geometry rules `OverlayPreviewRules`, `OverlayTabTargetRules`, and `DropTargetType` (in `AvalonDock.Core`). |
| `AvalonDock.Themes` | `Dirkster.AvalonDock` | Abstract theme contracts: `Theme` (`Name`, `DefaultName`, `GetResourceUri()`) and `DictionaryTheme` (`ThemeResourceDictionary`, `CreateResourceDictionary()`). |
| `AvalonDock.Themes.Type1Legacy` | `Dirkster.AvalonDock`, `Dirkster.AvalonDock.Themes.Type1Legacy` | `GenericTheme` (in `AvalonDock`) plus URI-based classic themes (`VisualStudio2010BlueTheme`, `ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, `AeroTheme`, `AeroColors`). |
| `AvalonDock.Themes.Type1Legacy.Controls` | `Dirkster.AvalonDock.Themes.Type1Legacy` | Template controls used by the Aero and Expression themes (`AeroSplineBorder`, `ExpressionSplineBorder`). Not mapped to the `avalonDock` XAML namespace; declare `clr-namespace:AvalonDock.Themes.Type1Legacy.Controls;assembly=AvalonDock.Themes.Type1Legacy`. |
| `AvalonDock.Themes.Type2Hybrid` | `Dirkster.AvalonDock.Themes.Type2Hybrid` | `DictionaryTheme`-based Visual Studio 2013 theme classes (`Vs2013DarkTheme`, `Vs2013LightTheme`, `Vs2013BlueTheme`). |
| `AvalonDock.Themes.Type2Hybrid.Themes`, `AvalonDock.Themes.Type2Hybrid.Themes.Menu` | `Dirkster.AvalonDock.Themes.Type2Hybrid` | `ResourceKeys` and `MenuKeys`: `ComponentResourceKey` fields for the VS2013 brushes, colors, and menu resources, used by custom themes. Not mapped to the `avalonDock` XAML namespace; declare `clr-namespace:AvalonDock.Themes.Type2Hybrid.Themes;assembly=AvalonDock.Themes.Type2Hybrid` (or `.Themes.Menu`). |
| `AvalonDock.Themes.Type3New` | `Dirkster.AvalonDock.Themes.Type3New` | `VsTheme`, `{avalonDock:VsTheme}` (`VsThemeExtension`, `VsThemeBasePalette`), and Visual Studio 2015, 2022, and 2026 theme classes (`VS2015{Dark,Light,Blue}Theme`, `VS2022{Dark,Light,Blue}Theme`, `VS2026{Dark,Light,Blue}Theme`) plus `.vstheme` / JSON parsers. |
| `AvalonDock.Themes.Type3New.Themes`, `AvalonDock.Themes.Type3New.Themes.Menu` | `Dirkster.AvalonDock.Themes.Type3New` | `ResourceKeys` and `MenuKeys`: `ComponentResourceKey` fields for the VS2015/2022/2026 brushes, colors, and menu resources, used by custom themes. Not mapped to the `avalonDock` XAML namespace; declare `clr-namespace:AvalonDock.Themes.Type3New.Themes;assembly=AvalonDock.Themes.Type3New` (or `.Themes.Menu`). |
| `AvalonDock.Commands` | `Dirkster.AvalonDock` | **Internal, not consumable.** Every type (`RelayCommand<T>`, `WeakAction`, `WeakFunc`) is `internal`. For app commands use Caliburn.Micro actions; see [Caliburn.Micro](../guides/caliburn-micro.md). |
| `AvalonDock.Converters` | `Dirkster.AvalonDock` | Value converters used inside control templates (`BoolToVisibilityConverter`, `NullToDoNothingConverter`, `AnchorSideToOrientationConverter`, etc.). |
| `Microsoft.Windows.Shell` | `Dirkster.AvalonDock` | Bundled WPF Shell Integration types (`WindowChrome`, `SystemCommands`, `SystemParameters2`) used by floating-window and `NavigatorWindow` styles. Public so theme XAML can reference them; not an application API *(the companion `Standard` Win32 interop namespace is `internal`)*. |
| `AvalonDock.Serialization` | `Dirkster.AvalonDock` | `LayoutDtoMapper` (`ILayoutDtoMapper` implementation mapping WPF `LayoutRoot` ↔ `LayoutRootDto`). |
| `AvalonDock.Core` | `Dirkster.AvalonDock.Core` | UI-agnostic contracts (`IDockingManager`, `IDockable`, `IToolbox`, `IDockLayoutService`, `IRootDock`, `DockZone`, `DockAlignment`, `ILayoutSerializer`, `LayoutSerializerBase`). |
| `AvalonDock.Core.Events` | `Dirkster.AvalonDock.Core` | UI-agnostic event argument types (`DocumentCancelEventArgs`, `AnchorableCancelEventArgs`, `ContentCancelEventArgs`, etc.). |
| `AvalonDock.Core.Serialization` | `Dirkster.AvalonDock.Core` | `ILayoutDtoMapper` and `ISerializable*` layout interfaces. |
| `AvalonDock.Core.Serialization.Dto` | `Dirkster.AvalonDock.Core` | All 17 plain-C# layout serialization DTOs (`LayoutRootDto`, `LayoutPanelDto`, `LayoutDocumentDto`, `LayoutAnchorableDto`, etc.). |
| `AvalonDock.Mvvm` | `Dirkster.AvalonDock.Mvvm` | Zero-dependency MVVM base classes and services (`DockableBase`, `ToolboxBase`, `DockLayoutService`, `SideToggleManager`, `RootDock`, `DocumentDock`, `ToolDock`). |
| `AvalonDock.DependencyInjection` | `Dirkster.AvalonDock.DependencyInjection` | `IServiceCollection` extensions (`AddDockLayoutService(...)`, `AddAvalonDock<TFactory>()`, and the other `Add*` registrations listed in [Core, MVVM & DI](core-and-mvvm.md#4-avalondockdependencyinjection-classes)), `DockLayoutBuilder`, `DockingOptions`, `ToggleDockOptions`. |
| `AvalonDock.Serializer.Xml` | `Dirkster.AvalonDock.Serializer.Xml` | `XmlLayoutSerializer`. |
