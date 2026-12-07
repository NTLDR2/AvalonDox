---
title: Tutorials
layout: default
nav_order: 5
has_children: true
description: "Hands-on step-by-step tutorials for building real-world net48 WPF applications with AvalonDock v5 and Caliburn.Micro 6.0.15-beta+."
permalink: /tutorials/
---

# Tutorials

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

Hands-on, step-by-step tutorials that walk you through building complete `.NET Framework 4.8` (`net48`) WPF applications with AvalonDock v5. Every tutorial contains self-contained, compile-verified C# 12 and XAML code.

{: .note }
> These tutorials assume you have completed the [Quick Start](../getting-started/quick-start.md) guide and configured the canonical consumer project from [Installation](../getting-started/installation.md#canonical-consumer-project).

---

## Choose a Tutorial

| Tutorial | What You'll Build | Key Topics |
|:---------|:------------------|:-----------|
| [MVVM IDE Application](mvvm-ide.md) | A VS Code / Rider-style multi-panel IDE (`MvvmIdeApp`) | `Caliburn.Micro 6.0.15-beta`, `SimpleContainer`, `DockLayoutConductor<T>`, `DocumentCloseBehavior`, async `CanCloseAsync`, `ToggleDockingManager`, `SideToggleManager`, implicit `DataTemplate` (`DataType`) view hosting |
| [Layout Persistence](layout-persistence.md) | Auto-save, startup restore, and instant **Reset Layout** | Continues `MvvmIdeApp`: `XmlLayoutSerializer`, `dockManager.Loaded` snapshot & restore ordering, pre-deactivation `SavingLayout`, `AdoptDocument`, `UnresolvedContentHandling`, classic MVVM & code-behind variants |
| [Styling & Theming](styling-and-theming.md) | A runtime theme studio with custom corporate branding | `Type1Legacy` / `Type2Hybrid` / `Type3New` (all 18 built-in themes), `DictionaryTheme.CreateResourceDictionary()` (`ResourceKeys`), `VsTheme.FromJson`, Caliburn.Micro `ShellViewModel` + `ThemeManager` |
| [Dependency Injection App](dependency-injection-app.md) | *Secondary DI path:* `IServiceCollection` app & headless verification | `AvalonDock.DependencyInjection` (`M.E.DI [2.1.1]`), `AddDockLayoutService`, `ConfigureToggleDock`, factory toolboxes, idempotent `IDisposable` cleanup, UI-free verification |

---

## See Also

- [Caliburn.Micro Integration](../guides/caliburn-micro.md) — Complete seam reference for both classic `DockingManager` and `ToggleDockingManager`.
- [Source Code Map](../concepts/source-code-map.md) — Subsystem-by-subsystem guide to `source/Components/`.
- Optional Caliburn.Micro companion samples in the repository: `source/AvalonDockCodeApp` (`ToggleDockingManager` + Caliburn.Micro `6.0.15-beta`) and `source/ExperimentalTestApp` (classic `DockingManager` + Caliburn.Micro `6.0.15-beta`).
