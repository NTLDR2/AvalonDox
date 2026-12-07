---
title: Getting Started
layout: default
nav_order: 2
has_children: true
description: "Learn how to install, configure, and build AvalonDox v5 in your WPF application."
permalink: /getting-started/
---

# Getting Started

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

Get up and running with **[NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox) (`v5.1.1` fork)** in minutes. This section covers installing the 8 zero-`System.Text.Json` component libraries from `nuget.org` or vendored source, building your first docking layout, and compiling the solution from source.

---

## Choose Your Path

| Guide | Description |
|:------|:------------|
| [Installation](installation.md) | Install `AvalonDox*` (`5.1.1`) from `nuget.org`, consume through a vendored `ProjectReference`, or set up an offline local NuGet feed for the canonical `net48` / C# 12 consumer project. |
| [Quick Start](quick-start.md) | Build a working Visual Studio-style docking window in under 5 minutes. |
| [Caliburn.Micro Integration](../guides/caliburn-micro.md) | Wire `Screen`, `Conductor<T>`, `SimpleContainer`, async close guards (`CanCloseAsync`), and `IDockLayoutService` in a Caliburn.Micro `6.0.15-beta`+ host. |
| [Building from Source](building-from-source.md) | Clone `NTLDR2/AvalonDox`, compile with `--warnaserror`, and run the unit and FlaUI UI test suites locally. |

---

## Prerequisites

- **Windows** — AvalonDox's UI controls use WPF and run on Windows.
- **Supported Application Runtime:** **`.NET Framework 4.8`** (`net48`, exclusive desktop WPF target in `NTLDR2 Fork v5.1.1` — Windows 7 SP1 64-bit to Windows 11). *(Upstream `v5.0.2+` additionally ships `net8.0-windows`–`net11.0-windows` builds.)*
- **MVVM Framework:** **Caliburn.Micro `6.0.15-beta`+** paired with `AvalonDox.Mvvm` (`netstandard2.0`, zero external dependencies).
- **UI-Agnostic Class Libraries:** View-model and service projects can target **`.NET Standard 2.0`** (`netstandard2.0`) when referencing `AvalonDox.Core`, `AvalonDox.Mvvm`, `AvalonDox.DependencyInjection`, or `AvalonDox.Serializer.Xml`.
- **IDE / Tooling:** the **.NET SDK 8.0+** with the **.NET Framework 4.8 Developer Pack**, plus Visual Studio 2022 / 2026 (recommended), JetBrains Rider, or VS Code.
