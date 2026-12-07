---
title: Migration Guide
layout: default
nav_order: 8
has_children: true
description: "Step-by-step guide to migrating applications from AvalonDock v4.x to v5."
permalink: /migration/
---

# Migration Guide

v4 → v5.1.0 (Fork & Upstream Scope Labeled)
{: .label .label-yellow }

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

This guide walks through every step required to upgrade an existing WPF application from AvalonDock v4.x (such as `v4.74.1`) to **[NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox) (`v5.1.0` fork)**, while explicitly distinguishing upstream `Dirkster99/AvalonDock` (`v5.0.0`–`v5.1.0`) changes from fork-specific changes.

---

## Scope & Version Baselines

Every migration item below carries an explicit origin badge so you can distinguish upstream v5 changes from fork-specific policy (see [Fork Differences](../fork-differences.md) for the complete 8-library comparison):

- <span class="label label-blue">Upstream v5</span> — Introduced in upstream [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock) (`v5.0.0`–`v5.1.0`): extracted `Core`, `Mvvm`, `DependencyInjection`, and `Serializer.Xml`; replaced `IXmlSerializable` with DTOs; added `ToggleDockingManager`, `DetachedAnchorableWindow`, and `AllowFloatingWindows` / `AllowDetachedWindows`; dropped `< net48` and `.NET Core 3.x / .NET 5`.
- <span class="label label-yellow">Changed in fork</span> / <span class="label label-purple">Fork-only</span> — **[NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox) (`v5.1.0`)**: isolates package, assembly, strong-name (`PublicKeyToken=8450d0a5e6bfe430`), and root namespace identity under **`AvalonDox*`**, targets `net48` WPF + `netstandard2.0` exclusively with **zero `System.Text.Json`** and **zero Microsoft OOB BCL** dependencies, locks `M.E.DI` to `[2.1.1]`, consolidates 14 packages into 8 (`Themes.{Type1Legacy,Type2Hybrid,Type3New}`, omitting `Serializer.Json`, `Themes.Arc`, and `Mvvm.CommunityToolkit`), maps XAML exclusively onto `https://github.com/NTLDR2/AvalonDox`, standardizes on **Caliburn.Micro `6.0.15-beta`+**, and distributes via vendored `ProjectReference` or local/GitHub-Release `AvalonDox*` artifacts rather than `nuget.org`.

{: .important }
> Review this guide alongside [Fork Differences](../fork-differences.md) and [Breaking Changes](breaking-changes.md) before starting your upgrade.

---

## Quick Upgrade Checklist

- [ ] Ensure your WPF project targets `.NET Framework 4.8` (`net48`) with `<LangVersion>12</LangVersion>` and `<WarningsAsErrors>$(WarningsAsErrors);CS0612;CS0618;CS0672</WarningsAsErrors>`
- [ ] Update XAML `xmlns` declarations from `https://github.com/Dirkster99/AvalonDock` (or `NTLDR2/AvalonDock`) → **`xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"`**, and ensure every `AvalonDox` XAML element carries an explicit `avalonDox:` prefix (default WPF `presentation` `xmlns` mappings are intentionally omitted for side-by-side `AppDomain` isolation)
- [ ] Replace every `Dirkster.AvalonDock*` `PackageReference` with `AvalonDox*` (`5.1.1`) from `nuget.org`, a vendored `ProjectReference` to `source/Components/*`, or an offline local feed mapped via `<packageSourceMapping>` (see [Installation](../getting-started/installation.md)). Never install `Dirkster.AvalonDock*` from `nuget.org`
- [ ] Add the `AvalonDox.Serializer.Xml` reference if you persist layouts (existing `<LayoutRoot>` `.xml` layout files from `AvalonDock` v4.x and v5.x remain 100% compatible)
- [ ] Update C# namespaces (`AvalonDock*` → `AvalonDox*`, and `AvalonDock.Layout.Serialization` → `AvalonDox.Serializer.Xml` + `AvalonDox.Core`), secondary DI methods (`AddAvalonDock*` → `AddAvalonDox*`), pack URIs (`/AvalonDox*;component/...`), theme resource keys (`AvalonDox_*`), concrete theme namespaces (`AvalonDox.Themes.{Type1Legacy,Type2Hybrid,Type3New}`), and the hard rename **`VS2010Theme` → `VisualStudio2010BlueTheme`** (`Theme.Name == "VisualStudio2010-Blue"`, `AvalonDox_ThemeVisualStudio2010Blue_*` resource keys)
- [ ] Migrate any custom `IXmlSerializable` layout hooks to `LayoutSerializerBase` / DTOs
- [ ] Audit custom theme overrides and frozen brushes: `DictionaryTheme` constructors are now `protected`, custom dictionary themes override `protected virtual CreateResourceDictionary()`, all constant brushes/geometries must be frozen (`po:Freeze="True"` / `.Freeze()`), and mutating a cached dictionary brush requires `.Clone()` first; `ThemeManager` deduplicates themes case-insensitively by `Theme.Name` (see [Breaking Changes](breaking-changes.md#built-in-theme-brushes-and-geometries-are-frozen-ntldr2-fork-v510) and [Custom Themes](../guides/custom-themes.md))
- [ ] Migrate Caliburn.Micro 3.x / 4.x host shells to **Caliburn.Micro `6.0.15-beta`+** non-obsolete `*Async` APIs (`await DisplayRootViewForAsync<TShell>()`, `OnInitializedAsync`, `OnActivatedAsync`, `OnDeactivateAsync`, `CanCloseAsync`, `SubscribeOnUIThread` / `SubscribeOnPublishedThread` + `IHandle<T>.HandleAsync`), `DockLayoutConductor<T>`, and `DocumentCloseBehavior` (see [Caliburn.Micro Integration](../guides/caliburn-micro.md))
- [ ] Check unresolved anchorable handling (`UnresolvedContentHandling.Hide`) if late-loaded plugins rely on `LayoutRoot.Hidden`
- [ ] Rebuild and test layout round-trips, floating/detached windows, and theme switching

---

## Step 1: Update Target Frameworks

Legacy out-of-support frameworks were dropped in `Upstream v5.0.0`, while `.NET 8` and `.NET 11` were added in subsequent `5.x` updates:

| v4.x Target | v5.1.0 Fork Status | Origin / Scope |
|:------------|:-------------------|:---------------|
| `.NET Framework 4.0` / `4.5.2` | ❌ Dropped — upgrade to `net48` | `Upstream v5.0.0` |
| `.NET Framework 4.8` (`net48`) | ✅ **Supported (Exclusive Desktop Target)** | `Upstream v5.0.0` + **`NTLDR2 Fork v5.1.0`** (Win7 SP1 64-bit – Win11) |
| `.NET Core 3.0` / `3.1`, `.NET 5` | ❌ Dropped | `Upstream v5.0.0` |
| `.NET 8` (`net8.0-windows`) | Upstream only (`NTLDR2 Fork v5.1.0` targets `net48` strictly for WPF) | `Upstream v5.0.2` (`#673`) |
| `.NET 9` (`net9.0-windows`) | Upstream only (`NTLDR2 Fork v5.1.0` targets `net48` strictly for WPF) | `Upstream v5.0.0` |
| `.NET 10` (`net10.0-windows`) | Upstream only (`NTLDR2 Fork v5.1.0` targets `net48` strictly for WPF) | `Upstream v5.0.0` |
| `.NET 11` (`net11.0-windows`) | Upstream only (`NTLDR2 Fork v5.1.0` targets `net48` strictly for WPF) | `Upstream v5.1.0` |

---

## Step 2: Update Project / Package References

<!-- docs-lint:allow reason="historical pre-cutover package identity" -->

In v4, XML serialization was bundled inside `Dirkster.AvalonDock`. Starting in `Upstream v5.0.0`, the XML serializer, MVVM helpers, and DI extensions ship in dedicated libraries, and in **`NTLDR2/AvalonDox` (`v5.1.1`)** all 8 libraries use top-level `AvalonDox*` package/assembly names on `nuget.org` signed with a dedicated RSA-2048 key (`PublicKeyToken=8450d0a5e6bfe430`). Replace your v4 `Dirkster.AvalonDock*` `PackageReference` items either with `AvalonDox*` (`5.1.1`) `PackageReference` items from `nuget.org` or with vendored `ProjectReference` items to `source/Components/*` (see [Installation](../getting-started/installation.md)):

<!-- docs-lint:end -->

### Before (v4.x)

<!-- docs-lint:allow reason="v4 'Before' migration example" -->

```xml
<PackageReference Include="Dirkster.AvalonDock" Version="4.74.1" />
<PackageReference Include="Dirkster.AvalonDock.Themes.VS2013" Version="4.74.1" />
```

<!-- docs-lint:end -->

### After (`NTLDR2 Fork v5.1.1`, NuGet.org `PackageReference` or vendored `ProjectReference`)

```xml
<PropertyGroup>
  <!-- Adjust to where you vendored the repository. -->
  <AvalonDoxComponents>$(MSBuildThisFileDirectory)..\..\vendor\AvalonDox\source\Components\</AvalonDoxComponents>
</PropertyGroup>

<ItemGroup>
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox\AvalonDox.csproj" />
  <!-- VS2013 themes moved to Type2Hybrid (which also needs Type3New); VS2015/2022/2026 live in Type3New. -->
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type2Hybrid\AvalonDox.Themes.Type2Hybrid.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type3New\AvalonDox.Themes.Type3New.csproj" />

  <!-- REQUIRED if you use XmlLayoutSerializer (extracted in Upstream v5.0.0) -->
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Serializer.Xml\AvalonDox.Serializer.Xml.csproj" />

  <!-- OPTIONAL v5 MVVM & DI libraries (zero Microsoft OOB BCL dependencies on net48) -->
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Mvvm\AvalonDox.Mvvm.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.DependencyInjection\AvalonDox.DependencyInjection.csproj" />
</ItemGroup>
```

Or install the `AvalonDox*` (`5.1.1`) binary packages directly from `nuget.org` (`<PackageReference Include="AvalonDox" Version="5.1.1" />`, `<PackageReference Include="AvalonDox.Themes.Type2Hybrid" Version="5.1.1" />`, `<PackageReference Include="AvalonDox.Serializer.Xml" Version="5.1.1" />`; see [Installation](../getting-started/installation.md#install-from-nugetorg)), or restore packed `AvalonDox*.5.1.1.nupkg` artifacts from an offline local folder mapped via `<packageSourceMapping>` ([Installation, Path 2](../getting-started/installation.md#path-2-local-nuget-feed-alternative)). Because `AvalonDox*` package IDs are distinct from upstream `Dirkster.AvalonDock*`, they never collide in `%UserProfile%\.nuget\packages`.

### Package Architecture Mapping

<!-- docs-lint:allow reason="historical pre-cutover package identity" -->

| v4.x Package | `NTLDR2 Fork v5.1.0` Library | Origin / Scope | Action Required |
|:-------------|:-----------------------------|:---------------|:----------------|
| `Dirkster.AvalonDock` (included XML serializer) | `AvalonDox` (WPF controls, `GenericTheme`, & layout model) | `Upstream v5.0.0` + **`NTLDR2 Fork v5.1.0`** | Replace with `AvalonDox`; add `AvalonDox.Serializer.Xml` separately if saving layouts |
| — | `AvalonDox.Core` | `Upstream v5.0.0` | Transitive for WPF apps; reference directly in UI-agnostic `netstandard2.0` libraries |
| *(bundled in `Dirkster.AvalonDock`)* | `AvalonDox.Serializer.Xml` | `Upstream v5.0.0` | **Reference explicitly** if using `XmlLayoutSerializer` |
| — | `AvalonDox.Mvvm` | `Upstream v5.0.0` | Optional zero-dependency MVVM base classes & `DockLayoutService` |
| *(upstream `v5.0.0` `Mvvm.CommunityToolkit`)* | `AvalonDox.Mvvm` *(with Caliburn.Micro)* | **`NTLDR2 Fork v5.1.0`** *(introduced in upstream `v5.0.0`)* | Permanently omitted due to thin-library vs. full-framework philosophical divergence and `System.Memory`/`Unsafe` OOB dependencies on `net48`; use **Caliburn.Micro `6.0.15-beta`+** (full MVVM framework) over zero-dep `AvalonDox.Mvvm` |
| — | `AvalonDox.DependencyInjection` | `Upstream v5.0.0` + **`NTLDR2 Fork v5.1.0`** | Optional `IServiceCollection` & `DockLayoutBuilder` integration (`Microsoft.Extensions.DependencyInjection` and `.Abstractions` are **exactly pinned to `[2.1.1]`** for zero OOB DLLs on `net48`; hosts using newer M.E.DI will hit `NU1608`/`NU1107` and should register `DockLayoutService` directly in Caliburn.Micro's `SimpleContainer` or their own container via `AvalonDox.Mvvm` instead) |
| `Dirkster.AvalonDock.Themes.VS2013` | `AvalonDox.Themes.Type2Hybrid` *(requires `Themes.Type3New`)* | `Upstream v5.0.0` (`#572`) + **`NTLDR2 Fork v5.1.0`** | `Vs2013*Theme` live in `AvalonDox.Themes.Type2Hybrid` and depend on `AvalonDox.Themes.Type3New` (include both `ProjectReference`s when consuming from source); loose v4 XAML files (`DarkBrushs.xaml` / `DarkTheme.xaml`) were replaced by embedded `.vstheme.gz` resources |
| — | `AvalonDox.Themes.Type3New` | `Upstream v5.0.0` + **`NTLDR2 Fork v5.1.0`** | Optional `VS2015*`, `VS2022*`, and `VS2026*` themes + `.vstheme` / pure-C# VS2026 JSON loader (`AvalonDox.Themes.Type3New` namespace; zero `System.Text.Json`) |
| *(early v5 `Serializer.Json`)* | `AvalonDox.Serializer.Xml` | **`NTLDR2 Fork v5.1.0`** *(introduced in upstream `v5.0.0`)* | Not shipped in this fork (zero `System.Text.Json` policy); use `XmlLayoutSerializer` or subclass `LayoutSerializerBase` |
| `Dirkster.AvalonDock.Themes.{VS2010,Expression,Metro,Aero}` | `AvalonDox.Themes.Type1Legacy` | **`NTLDR2 Fork v5.1.0`** | Consolidated into `Type1Legacy` (`using AvalonDox.Themes.Type1Legacy;`); **`VS2010Theme` is hard-renamed to `VisualStudio2010BlueTheme`** (`Theme.Name == "VisualStudio2010-Blue"`, pack folder `/Themes/VisualStudio2010-Blue/`, `AvalonDox_ThemeVisualStudio2010Blue_*` keys) |

<!-- docs-lint:end -->

---

## Step 3: Apply the `AvalonDock` → `AvalonDox` Identity Cutover & Serialization Updates

### `AvalonDock` → `AvalonDox` Identity Summary (`NTLDR2 Fork v5.1.0`)

| Surface | Legacy `AvalonDock` (v4 / Upstream v5) | `NTLDR2/AvalonDox` (`v5.1.0`) |
|:--------|:---------------------------------------|:------------------------------|
| **Packages & Assemblies** | `Dirkster.AvalonDock*` (`PublicKeyToken=3e4669d2f30244f4`) | **`AvalonDox*`** (`PublicKeyToken=8450d0a5e6bfe430`, RSA-2048, NGEN-ready) |
| **C# Namespaces** | `AvalonDock`, `AvalonDock.Layout`, `AvalonDock.Controls`, `AvalonDock.Themes.*` | **`AvalonDox`**, **`AvalonDox.Layout`**, **`AvalonDox.Controls`**, **`AvalonDox.Themes.{Type1Legacy,Type2Hybrid,Type3New}`** |
| **XAML Namespace URI** | `https://github.com/Dirkster99/AvalonDock` (or unprefixed default WPF `xmlns`) | Exclusive **`xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"`** (no unprefixed default WPF `xmlns` mapping) |
| **DI Extension Methods** | `AddAvalonDock<T>`, `AddAvalonDockSerializer<T>`, `AddAvalonDockState<T>`, `AddAvalonDockThemeManager<T>` | **`AddAvalonDox<T>`**, **`AddAvalonDoxSerializer<T>`**, **`AddAvalonDoxState<T>`**, **`AddAvalonDoxThemeManager<T>`** (+ `AddDockLayoutService`) |
| **Pack URIs & Resource Keys** | `/AvalonDock*;component/...`, `AvalonDock_*` / `AvalonDockTheme*` | **`/AvalonDox*;component/...`**, **`AvalonDox_*`** / **`AvalonDoxTheme*`** |
| **XML Layout Files** | `<LayoutRoot>` (`XmlLayoutSerializer`) | **100% compatible `<LayoutRoot>`** (`AvalonDox.Serializer.Xml.XmlLayoutSerializer` loads v4 & v5 XML unchanged) |

**Before (`AvalonDock` v4 / upstream v5 XAML):**

<!-- docs-lint:allow reason="migration before-example" -->

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDock="https://github.com/Dirkster99/AvalonDock">
    <avalonDock:DockingManager x:Name="dockManager" />
</Window>
```

<!-- docs-lint:end -->

**After (`NTLDR2/AvalonDox` v5.1.0 XAML):**

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">
    <avalonDox:DockingManager x:Name="dockManager" />
</Window>
```

### Standard `XmlLayoutSerializer` Usage

Update your `using` directive from `AvalonDock.Layout.Serialization` to `AvalonDox.Serializer.Xml` (and `AvalonDox.Core` if referencing `LayoutSerializationCallbackEventArgs` or `UnresolvedContentHandling` explicitly):

**Before (v4.x):**

<!-- docs-lint:allow reason="migration before-example" -->

```csharp
using AvalonDock;
using AvalonDock.Layout.Serialization;

var serializer = new XmlLayoutSerializer(dockManager);
serializer.Serialize("layout.xml");
```

<!-- docs-lint:end -->

**After (v5):**
```csharp
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.Serializer.Xml;

namespace MyMigratedApp
{
    public static class LayoutMigrationSample
    {
        public static void SaveLayout(DockingManager dockManager)
        {
            var serializer = new XmlLayoutSerializer(dockManager);
            serializer.Serialize("layout.xml");
        }
    }
}
```

{: .important }
> **Key v5 Serialization Differences:**
> 1. **Legacy v4 XML files still load in v5:** `XmlLayoutSerializer` automatically normalizes legacy v4 capitalized booleans (`"True"`/`"False"`) and mismatched XML encoding prologs. However, **files written by v5 are not guaranteed to load in v4**.
> 2. **`IXmlSerializable` removed from layout classes:** `LayoutRoot`, `LayoutPanel`, `LayoutAnchorable`, `LayoutDocument`, etc. no longer implement `IXmlSerializable`. Custom serializers or hooks into `ReadXml`/`WriteXml` must move to `LayoutSerializerBase` and DTOs in `AvalonDox.Core.Serialization.Dto`.
> 3. **Unresolved anchorables are removed by default:** Set `serializer.UnresolvedContentHandling = UnresolvedContentHandling.Hide` if late-loaded plugins expect unresolved anchorables to remain in `LayoutRoot.Hidden`.
> 4. **`ToolTip` is no longer written to layout files:** Bind or assign tooltips on your view or view model instead.

---

## Step 4: Review Theme & Custom Dictionary Usage

- **3-Tier Theme Namespaces & XAML URI (`NTLDR2 Fork v5.1.0`):** Abstract `Theme` and `DictionaryTheme` remain in `AvalonDox.Themes`. `GenericTheme` moved to namespace `AvalonDox.Themes.Type1Legacy` **inside the core `AvalonDox` (`AvalonDox.dll`) assembly** (so v4 code referencing `AvalonDox.Themes.GenericTheme` only needs a `using` update—no extra theme package is required). The remaining concrete themes live in `AvalonDox.Themes.Type1Legacy` (`VisualStudio2010BlueTheme` [`"VisualStudio2010-Blue"`], `Expression*`, `Metro`, `Aero`), `AvalonDox.Themes.Type2Hybrid` (`Vs2013*`), and `AvalonDox.Themes.Type3New` (`VS2015*`, `VS2022*`, `VS2026*`, `VsTheme`), all mapped onto `xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"`.
- **`VS2013` loose XAML dictionaries removed (`Upstream v5.0.0`, `#572`):** `new Vs2013DarkTheme()`, `new Vs2013LightTheme()`, and `new Vs2013BlueTheme()` continue to work in v5 (in `AvalonDox.Themes.Type2Hybrid` with zero `System.Text.Json` dependencies in `NTLDR2 Fork v5.1.0`). However, v4's loose XAML files (`DarkBrushs.xaml`, `LightBrushs.xaml`, `BlueBrushs.xaml`, `DarkTheme.xaml`) were replaced by embedded `.vstheme.gz` resources — subclass `DictionaryTheme` and override `CreateResourceDictionary()` (layering frozen overrides onto `new Vs2013DarkTheme().ThemeResourceDictionary` with `Type2Hybrid.Themes.ResourceKeys`, or `new VS2022DarkTheme().ThemeResourceDictionary` with `Type3New.Themes.ResourceKeys`), load a `.vstheme`/JSON palette via `VsTheme`, or merge a self-contained `Type1Legacy` XAML dictionary such as `/AvalonDox.Themes.Type1Legacy;component/Themes/Expression/DarkTheme.xaml` (see [Custom Themes](../guides/custom-themes.md)).
- Explore all 3 theme category packages in [Themes](../themes/index.md).

---

## Step 5: Migrate Caliburn.Micro 3.x / 4.x Shells & DI Updates

If your v4 WPF application hosts AvalonDox inside **Caliburn.Micro**, upgrade to **`Caliburn.Micro 6.0.15-beta`+** (`net462` platform DLL + `Microsoft.Xaml.Behaviors.Wpf 1.1.135`, zero Microsoft OOB BCL dependencies on `net48`) and enable `<WarningsAsErrors>$(WarningsAsErrors);CS0612;CS0618;CS0672</WarningsAsErrors>` so deprecated v4 shims fail at compile time (see the complete self-contained seam code in [Caliburn.Micro Integration](../guides/caliburn-micro.md)):

1. **Non-obsolete `*Async` lifecycle & startup:**
   - Replace synchronous `DisplayRootViewFor<TShell>()` in `BootstrapperBase.OnStartup` with `await DisplayRootViewForAsync<TShell>()`.
   - Replace v3 `OnInitialize()` / `OnActivate()` / `OnDeactivate(bool)` and v4 `[Obsolete]` `OnInitializeAsync` / `OnActivateAsync` with **`OnInitializedAsync(CancellationToken)`** (runs once *after* `IsInitialized = true`), **`OnActivatedAsync(CancellationToken)`** (runs *after* `IsActive = true`), and **`OnDeactivateAsync(bool close, CancellationToken)`** (save docking layouts *before* `await base.OnDeactivateAsync(close, ct)` when `close == true`).
   - Replace callback-based `CanClose(Action<bool>)` with `public override Task<bool> CanCloseAsync(CancellationToken cancellationToken = default)`, and replace `IWindowManager`'s synchronous v3 methods with `ShowDialogAsync` / `ShowWindowAsync` / `ShowPopupAsync`. Never block on Caliburn `*Async` methods with `.Wait()`, `.Result`, or `.GetAwaiter().GetResult()` on the WPF STA thread.
2. **Non-obsolete `IEventAggregator`:** Replace single-argument `Subscribe(this)` and synchronous `Handle(T)` with `SubscribeOnUIThread(this)` or `SubscribeOnPublishedThread(this)` + `IHandle<T>.HandleAsync(T message, CancellationToken cancellationToken)` + `PublishOnUIThreadAsync` / `PublishOnCurrentThreadAsync`, and call `_events.Unsubscribe(this)` in `OnDeactivateAsync`.
3. **Conducted `DockLayout` & async tab close seam:**
   - Host documents in `DockLayoutConductor<TDocument> : Conductor<TDocument>.Collection.OneActive` backed by `IDockLayoutService` (`DockLayout="{Binding DockLayout}"`), implementing `bool IDockable.IsActive` **explicitly** on `Screen` subclasses (`IsDockActive`) so it never collides with `Screen.IsActive`.
   - Route `DockingManager.DocumentClosing` synchronously (`e.Cancel = true`) into a FIFO queue that awaits `conductor.CloseItemAsync(doc, CancellationToken.None)` (`DocumentCloseBehavior`) so dirty tabs prompt one modal dialog at a time without re-entrancy.
   - Use implicit `<DataTemplate DataType="{x:Type ...}"><ContentControl cal:View.Model="{Binding}" IsTabStop="False" /></DataTemplate>` resources (leaving `DockingManager.LayoutItemTemplate` unset) so views bind cleanly in docked panes, floating windows, and standalone `DetachedAnchorableWindow`s, and attach guarded `<cal:ActionMessage>` keyboard `KeyTrigger`s to a zero-size leaf `FrameworkElement` rather than `<Window>`.
4. **Primary `SimpleContainer` vs. Secondary `IServiceCollection` DI:**
   - **Primary (Caliburn.Micro):** Register `IDockLayoutService` (`DockLayoutService`), `IThemeManager` (`ThemeManager`), and `IToolbox` singletons directly in `SimpleContainer` inside `Bootstrapper.Configure()` (zero extra DI packages).
   - **Secondary (`AvalonDox.DependencyInjection`, `Upstream v5.0.0` `#584`):** If your non-Caliburn host uses `Microsoft.Extensions.DependencyInjection` pinned at `[2.1.1]`, consolidate any early v5 preview calls (`services.AddToolbox<T>()` / `services.AddToggleDockOptions(...)`) into `services.AddDockLayoutService(dock => { dock.ConfigureToggleDock(...); dock.ConfigureDocking(...); dock.AddToolbox<T>(); })` (see [Dependency Injection](../guides/dependency-injection.md)).
5. **`ILayoutEngine` (`Upstream v5.0.0`):** Layout tree insertion logic is formalized behind `ILayoutEngine` (`DefaultLayoutEngine` on `DockingManager`, `ToggleLayoutEngine` on `ToggleDockingManager`). Default behavior requires no changes.

---

## Step 6: Build & Verify

1. **Compile** your solution with `--warnaserror` (including `CS0612;CS0618;CS0672`) and resolve any namespace or API cleanup errors.
2. **Test legacy layout loading:** Load an existing v4 `.xml` layout file from production and verify tool window and document restoration.
3. **Test docking & window modes:** Verify docking, auto-hide, floating windows, and standalone detached windows (via the anchorable tab/header context menu item **Window**, or `dockManager.DetachAnchorableToWindow(anchorable)`).
4. **Test themes:** Confirm all themes and custom frozen brush overrides load cleanly at runtime.

---

## Detailed Reference & Support

- Read the complete [Breaking Changes](breaking-changes.md) list for per-item origin tags (`Upstream v5.0.0`–`v5.1.0` vs. `NTLDR2 Fork v5.1.0`), impact, and code fixes.
- Report fork-specific migration issues on [NTLDR2/AvalonDox Issues](https://github.com/NTLDR2/AvalonDox/issues) (or consult upstream [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock) for upstream `nuget.org` releases).
