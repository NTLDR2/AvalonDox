---
title: Guides
layout: default
nav_order: 4
has_children: true
description: "Practical how-to guides for Caliburn.Micro 6.0.15-beta+, MVVM, ToggleDockingManager, Serialization, Theming, and Dependency Injection in AvalonDox v5."
permalink: /guides/
---

# Guides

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

Practical how-to guides covering Caliburn.Micro `6.0.15-beta`+ integration, `AvalonDox.Mvvm`, 6-zone sidebar toggle docking, XML layout persistence, runtime and custom theming, and secondary `IServiceCollection` Dependency Injection.

---

| Guide | Description |
|:------|:------------|
| [Caliburn.Micro Integration](caliburn-micro.md) | <span class="label label-purple">Fork-only</span> **Primary MVVM reference:** non-obsolete `*Async` lifecycles (`CS0612`/`CS0618`/`CS0672`), `SimpleContainer`, `DockableScreen`, `DockLayoutConductor<T>`, async `CanCloseAsync` close routing, `PanesStyleSelector`, and layout persistence. |
| [MVVM Integration](mvvm.md) | Compare Mode A (`DockLayout` + `IDockLayoutService`) vs. Mode B (`DocumentsSource` / `AnchorablesSource`), `ToggleDockingManager`-only `IToolbox` members, container-typed style selection, and filtered `ActiveContent`. |
| [ToggleDockingManager](toggle-docking-manager.md) | Configure VS Code / JetBrains Rider-style 6-zone sidebar toggle docking, `IToolbox.Shortcut` bindings, `UIElement` icons, and `DockLayoutPriority`. |
| [Layout Serialization](serialization.md) | Save and restore complex layouts in XML (`XmlLayoutSerializer`), handle pre-seeded `args.Content` and `UnresolvedContentHandling`, and subclass `LayoutSerializerBase` over the 17 DTOs. |
| [Theming](theming.md) | Apply and switch at runtime across all 18 built-in themes (17 in `Type3New`, `Type2Hybrid`, and `Type1Legacy` plus built-in `GenericTheme`, plus custom `VsTheme` palettes) via `ThemeManager`. |
| [Custom Themes](custom-themes.md) | Build frozen custom themes by overriding `DictionaryTheme.CreateResourceDictionary()` (`Type3New` or `Type2Hybrid` `ResourceKeys`), loading `.vstheme`/JSON palettes, or merging `Type1Legacy` XAML dictionaries. |
| [Dependency Injection](dependency-injection.md) | **Secondary DI path:** register `IDockLayoutService`, toolboxes, `DockingOptions`, and `ToggleDockOptions` with `Microsoft.Extensions.DependencyInjection` pinned to `[2.1.1]` (alongside primary `SimpleContainer` setup). |
