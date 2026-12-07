---
title: Fork Differences
layout: default
nav_order: 9
description: "Consumer summary of all package, target-framework, XAML namespace, API, serialization, theme, and dependency differences between NTLDR2/AvalonDox v5.1.1 and upstream Dirkster99/AvalonDock."
permalink: /fork-differences/
---

# Fork Differences (`NTLDR2/AvalonDox` vs. Upstream)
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

**[NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox) (`v5.1.1`)** preserves upstream `Dirkster99/AvalonDock` v5's core docking engine while isolating its package/assembly identity (`AvalonDox*`) and hardening dependencies, themes, NGEN native-image compilation, and MVVM conventions exclusively for **`.NET Framework 4.8` (`net48`) WPF** applications. This page summarizes every consumer-visible difference across the 8 shipped component libraries compared to upstream [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock) (`v5.0.0`–`v5.1.0`).
{: .fs-6 .fw-300 }

## Table of Contents
{: .no_toc .text-delta }

1. TOC
{:toc}

---

## Attribution Badge Legend

Throughout this documentation site, three compact labels distinguish fork policy from upstream v5 features:

| Badge | Meaning |
|:------|:--------|
| <span class="label label-purple">Fork-only</span> | Added only in `NTLDR2/AvalonDox` (`v5.1.1`). |
| <span class="label label-yellow">Changed in fork</span> | Exists in upstream v5, but renamed, narrowed, or behaviorally refined in this fork. |
| <span class="label label-blue">Upstream v5</span> | Introduced in upstream `Dirkster99/AvalonDock` (`v5.0.0`–`v5.1.0`) and retained unchanged here. |

---

## 1. Distribution, Target Frameworks & Banned Dependencies

**Source:** `source/Directory.Build.props`, `source/Directory.Build.targets`, `source/AvalonDox.Components.slnf`

| Area | Upstream `Dirkster99` (`v5.0.0`–`v5.1.0`) | `NTLDR2/AvalonDox` (`v5.1.1`) | Badge |
|:-----|:------------------------------------------|:-------------------------------|:------|
| **Distribution & Identity** | Published to `nuget.org` as `Dirkster.AvalonDock*` (`5.1.0`, RSA-1024 `PublicKeyToken=3e4669d2f30244f4`). | **Published to `nuget.org` under top-level `AvalonDox*` (`5.1.1`)** package IDs, assembly names, and `AvalonDox.*` namespaces signed with a dedicated RSA-2048 key (`PublicKeyToken=8450d0a5e6bfe430`, 32/64-bit `ngen.exe` verified, `.snupkg` SourceLink symbols). Consume from **`nuget.org`** (`AvalonDox*` `5.1.1`), via vendored `ProjectReference` to `source/Components/*`, or from an offline local feed / GitHub Releases (see [Installation](getting-started/installation.md)). | <span class="label label-yellow">Changed in fork</span> |
| **WPF Target Frameworks** | `net48`, `net8.0-windows`, `net9.0-windows`, `net10.0-windows`, `net11.0-windows`. | **`net48` exclusively** (Windows 7 SP1 64-bit – Windows 11), compiled with the `.NET 8.0+` SDK and `<LangVersion>12</LangVersion>`. | <span class="label label-yellow">Changed in fork</span> |
| **UI-Agnostic Target Frameworks** | `netstandard2.0` (`Core`, `Mvvm`, `DependencyInjection`, `Serializer.Xml`). | `netstandard2.0` (unchanged). | <span class="label label-blue">Upstream v5</span> |
| **`System.Text.Json` & OOB BCL** | Referenced (`System.Text.Json 10.x`) by `Serializer.Json` and `Themes.VS`, pulling `System.Memory`, `Unsafe`, `Threading.Tasks.Extensions`, and `Microsoft.Bcl.AsyncInterfaces` onto `net48`. | **Zero `System.Text.Json` and zero Microsoft out-of-band (OOB) BCL dependencies** across all 8 libraries—eliminating `.exe.config` binding-redirect conflicts on `net48`. | <span class="label label-yellow">Changed in fork</span> |
| **`AvalonDox.DependencyInjection` Pin** | References `Microsoft.Extensions.DependencyInjection.Abstractions` `10.x`. | Locks **both** `Microsoft.Extensions.DependencyInjection` and `.Abstractions` to exact **`[2.1.1]`** (vendored signed `.nupkg` files in `source/vendor/nuget/`). | <span class="label label-yellow">Changed in fork</span> |
| **Hermetic Vendoring Isolation** | None (`Directory.Packages.props` and parent MSBuild props/targets leak in when vendored). | `AvalonDox.Components.slnf` (8 libraries only), `ImportDirectoryPackagesProps=false`, `ManagePackageVersionsCentrally=false`, root-stopping `source/Directory.Build.targets`, `root = true` `source/.editorconfig`, and repo-wide CRLF enforcement. | <span class="label label-purple">Fork-only</span> |

---

## 2. Package Lineup (`14` Upstream → `8` Fork Libraries) & XAML Namespace

**Source:** `source/AvalonDox.Components.slnf`, `source/Components/AvalonDox/Properties/AssemblyInfo.cs`, `source/Components/AvalonDox.Themes.Type1Legacy/AvalonDox.Themes.Type1Legacy.csproj`, `source/Components/AvalonDox.Themes.Type2Hybrid/AvalonDox.Themes.Type2Hybrid.csproj`, `source/Components/AvalonDox.Themes.Type3New/AvalonDox.Themes.Type3New.csproj`

### Omitted Upstream Packages

| Upstream Package | Status in Fork | Replacement |
|:-----------------|:---------------|:------------|
| `Dirkster.AvalonDock.Serializer.Json` | **Omitted** (<span class="label label-yellow">Changed in fork</span>) | Use `AvalonDox.Serializer.Xml` (`XmlLayoutSerializer`) or subclass `AvalonDox.Core.LayoutSerializerBase` over `LayoutRootDto`. |
| `Dirkster.AvalonDock.Mvvm.CommunityToolkit` | **Omitted** (<span class="label label-yellow">Changed in fork</span>) | Use **Caliburn.Micro `6.0.15-beta`+** (`Screen`, `Conductor<T>`, `SimpleContainer`) over zero-dependency `AvalonDox.Mvvm` (`IDockLayoutService`). `CommunityToolkit.Mvvm` is permanently excluded (thin helper library + `System.Memory`/`Unsafe` OOB deps on `net48`). |
| `Dirkster.AvalonDock.Themes.Arc` (`ArcDarkTheme`, `ArcLightTheme`) | **Removed** (<span class="label label-yellow">Changed in fork</span>) | Use `VS2026DarkTheme` / `VS2026LightTheme` (`AvalonDox.Themes.Type3New`) or `Expression*Theme` (`AvalonDox.Themes.Type1Legacy`). |

### Consolidated Theme Category Assemblies (`18` Built-in Themes)

| Upstream Package(s) | Fork Library & Namespace | Notes |
|:--------------------|:-------------------------|:------|
| *(built into `AvalonDox`)* | `AvalonDox` (`AvalonDox.Themes.Type1Legacy.GenericTheme`) | Remains in core `AvalonDox.dll`; CLR namespace moved from `AvalonDox.Themes` to `AvalonDox.Themes.Type1Legacy`. |
| `Themes.Aero`, `Themes.Expression`, `Themes.Metro`, `Themes.VS2010` | `AvalonDox.Themes.Type1Legacy` (`AvalonDox.Themes.Type1Legacy`) | Consolidates `AeroTheme`, `ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, and **`VisualStudio2010BlueTheme`** (hard-renamed from `VS2010Theme`; `Theme.Name == "VisualStudio2010-Blue"`, `AvalonDox_ThemeVisualStudio2010Blue_*` keys). |
| `Themes.VS2013` | `AvalonDox.Themes.Type2Hybrid` (`AvalonDox.Themes.Type2Hybrid`) | `Vs2013BlueTheme`, `Vs2013DarkTheme`, `Vs2013LightTheme` built lazily from embedded `.vstheme.gz` resources (`Type2Hybrid.Themes.ResourceKeys`, `92` keys). Depends on `Themes.Type3New`. |
| `Themes.VS` | `AvalonDox.Themes.Type3New` (`AvalonDox.Themes.Type3New`) | `VsTheme`, `{avalonDox:VsTheme}`, `VS2015*`, `VS2022*`, and `VS2026*` themes (`Type3New.Themes.ResourceKeys`, `88` keys + `13` populated `MenuKeys` brushes), powered by pure-C# zero-dependency `VsJsonThemeParser` and `VsThemeParser`. |

### `AvalonDock` → `AvalonDox` Identity, Strong-Name & XAML Cutover

- **1:1 Package, Assembly & Namespace Identity (<span class="label label-yellow">Changed in fork</span>):** All 8 libraries use top-level `AvalonDox*` `<PackageId>`s and `<AssemblyName>`s (`AvalonDox`, `AvalonDox.Core`, `AvalonDox.Mvvm`, `AvalonDox.DependencyInjection`, `AvalonDox.Serializer.Xml`, `AvalonDox.Themes.{Type1Legacy,Type2Hybrid,Type3New}`), `AvalonDox.*` CLR namespaces, `AddAvalonDox*` DI registration methods (`AddAvalonDox<TFactory>`, `AddAvalonDoxSerializer<TSerializer>`, `AddAvalonDoxState<TState>`, `AddAvalonDoxThemeManager<TThemeManager>`), `/AvalonDox*;component/...` pack URIs, and `AvalonDox_*` / `AvalonDoxTheme*` XAML resource keys.
- **Cryptographic Strong-Name & NGEN Isolation (<span class="label label-purple">Fork-only</span>):** Signed with a dedicated shared RSA-2048 keypair (`source/Components/AvalonDox.snk`, `PublicKeyToken=8450d0a5e6bfe430`), distinct assembly `[Guid]`s, and `[NeutralResourcesLanguage("en-US")]`—eliminating CLR Fusion / GAC / Native Image Cache collisions with upstream `AvalonDock.dll` (`3e4669d2f30244f4`).
- **Exclusive XAML Namespace URI (<span class="label label-yellow">Changed in fork</span>):** **`https://github.com/NTLDR2/AvalonDox`** (`XmlnsPrefix("avalonDox")`) is registered across `AvalonDox` and **all three** theme category assemblies (`Type1Legacy`, `Type2Hybrid`, and `Type3New`). Neither `https://github.com/Dirkster99/AvalonDock`, `https://github.com/NTLDR2/AvalonDock`, nor unprefixed default WPF presentation namespace (`http://schemas.microsoft.com/winfx/2006/xaml/presentation`) tags are mapped, guaranteeing 100% side-by-side `AppDomain` isolation if upstream `AvalonDock.dll` is loaded in the same process.
- **100% Backward-Compatible `<LayoutRoot>` XML Files (<span class="label label-blue">Upstream v5</span>):** `XmlLayoutSerializer` and all 17 DTO element/attribute names in `AvalonDox.Core.Serialization.Dto` remain unchanged, so saved `.xml` user layouts from `AvalonDock` v4.x and v5.x load seamlessly in `AvalonDox`.

---

## 3. Public API Additions & Signature Refinements

**Source:** `source/Components/AvalonDox.Core/Serialization/ISerializableLayout.cs`, `source/Components/AvalonDox/Layout/LayoutAnchorable.cs`, `source/Components/AvalonDox/Layout/LayoutDocumentPane.cs`, `source/Components/AvalonDox/Themes/Theme.cs`, `source/Components/AvalonDox/Themes/DictionaryTheme.cs`, `source/Components/AvalonDox/ThemeManager.cs`, `source/Components/AvalonDox.Themes.Type3New/VsThemeExtension.cs`

| API / Member | Origin | Behavior |
|:-------------|:-------|:---------|
| `ISerializableLayoutAnchorable.ParkInHidden()` (`LayoutAnchorable.ParkInHidden()`) | <span class="label label-purple">Fork-only</span> | Parks an unresolved anchorable in `LayoutRoot.Hidden` during deserialization (`UnresolvedContentHandling.Hide`), clearing `IsDetached` without mutating `IsSelected`/`IsActive` or spawning blank standalone windows. |
| `LayoutDocumentPane.IndexOf(LayoutContent)` | <span class="label label-yellow">Changed in fork</span> | Accepts any `LayoutContent` (both `LayoutDocument` and document-well `LayoutAnchorable`), preventing failures when tool windows dock into the document well. |
| `Theme.Name { get; set; }` & `protected virtual string DefaultName` | <span class="label label-yellow">Changed in fork</span> | `Theme.Name` is settable (assigning `null`/whitespace resets to `DefaultName`, which strips one trailing `"Theme"`; `VisualStudio2010BlueTheme` overrides `DefaultName => "VisualStudio2010-Blue"`). |
| `ThemeManager` name-based deduplication | <span class="label label-yellow">Changed in fork</span> | `ThemeManager` deduplicates themes case-insensitively by `Theme.Name` (first registration wins) and rejects null/whitespace names in `RegisterTheme`. |
| `DictionaryTheme` `protected` constructors & `CreateResourceDictionary()` | <span class="label label-yellow">Changed in fork</span> | Both `DictionaryTheme()` and `DictionaryTheme(ResourceDictionary)` constructors are `protected` (`null` throws `ArgumentNullException`); derived classes override `protected virtual ResourceDictionary CreateResourceDictionary()`, cached lazily on first read of `ThemeResourceDictionary`. |
| `{avalonDox:VsTheme Path=..., Name=..., BasePalette=...}` | <span class="label label-yellow">Changed in fork</span> | Adds `.json` palette support (`BasePalette` `VS2022{Dark,Light,Blue}` / `VS2015{Dark,Light,Blue}`), custom `Name`, design-mode safety (returns `null` in XAML designer), and `AppDomain.CurrentDomain.BaseDirectory` fallback resolution. |

---

## 4. Engine, Serialization & Theme Runtime Improvements

**Source:** `source/Components/AvalonDox/Themes/ThemeResourceAttacher.cs`, `source/Components/AvalonDox/Controls/FreezableExtensions.cs`, `source/Components/AvalonDox/Serialization/LayoutDtoMapper.cs`, `source/Components/AvalonDox/Layout/LayoutRoot.cs`, `source/Components/AvalonDox/Controls/ToggleDockButtonBar.cs`

| Subsystem | Upstream Behavior | Fork Hardening |
|:----------|:------------------|:---------------|
| **5-Host Theme Dictionary Tracking (`ThemeResourceAttacher`)** | Matched merged dictionaries by URI, leaking or duplicating `DictionaryTheme` dictionaries (`GetResourceUri() == null`) across repeated theme switches. | Tracks the exact attached `ResourceDictionary` object reference per host across all 5 visual hosts (`DockingManager`, `LayoutFloatingWindowControl`, `DetachedAnchorableWindow`, `NavigatorWindow`, `OverlayWindow`), removing only the prior theme dictionary and preserving app-merged dictionaries. |
| **100% Frozen Theme & Runtime Freezables** | Unfrozen theme brushes and runtime drop-target pens/geometries allocated per render or failed cross-host sharing. | Every brush, pen, geometry, and transform across all 18 themes (`po:Freeze="True"` / `.Freeze()`) and runtime drawing caches (`FreezableExtensions.Frozen()`) is frozen. **Breaking note:** call `.Clone()` before mutating any brush read from a theme dictionary (and `.Clone()` on `WindowChrome` before mutating `ResizeBorderThickness`; see [KQ-17](api-reference/known-engine-quirks.md#kq-17)). |
| **Deterministic Multi-Tab DTO Round-Trips** | Restored `SelectedContentIndex` could disagree with per-item `IsSelected`, `LastFocusedDocument` was not reconnected from `IsLastFocusedDocument`, and `LayoutAnchorGroup.PreviousContainerId` dropped when only the string ID was present. | `LayoutDtoMapper.ReconcileSelectedContent()` reconciles `SelectedContentIndex` after batch child insertion, internal `LayoutRoot.RestoreLastFocusedDocument()` reconnects `_lastFocusedDocument` on load, and `PreviousContainerId` survives multi-pass XML round-trips. |
| **`LayoutRoot.CollectGarbage()` Safety** | Could leave empty `LayoutDocumentPaneGroup` wrappers, retain stale `LastFocusedDocument` references, or strand the workspace with zero main-window document panes when closing a floating document window. | Prunes empty `LayoutDocumentPaneGroup`s, clears stale `LastFocusedDocument` references (`UpdateActiveContentProperty`), preserves any group referenced by `PreviousContainer`, and re-homes the last surviving `LayoutDocumentPane` back into the main window. |
| **`ToggleDockButtonBar` UI Automation on `net48`** | `ItemsControl.OnCreateAutomationPeer()` returns `null` on `.NET Framework 4.8`, hiding `ToggleDockBar_*` rails from UIA3 / FlaUI and screen readers. | Implements `ToggleDockButtonBarAutomationPeer` and `ToggleDockButtonItemAutomationPeer` (`PatternInterface.Toggle`), exposing all 6 `ToggleDockBar_*` rails and button states on `net48`. |
| **Theme Visual Polish & Template Fixes** | Rounded tab/button corners on VS themes; `Expression` auto-hide header menu & `ShowHeader` regressions; `VS2010` focus flood & dark stipple bleed. | Square `CornerRadius="0"` geometry and `4px` tab / `5px` title-bar padding across `VisualStudio2010-Blue` and `VS2013`–`VS2026`; restored `Expression` `DropDownControlArea` & `ShowHeader`; fixed `VisualStudio2010-Blue` document-well and tool-pane surface brushes across all host modes. |

---

## 5. MVVM Story: First-Class Caliburn.Micro `6.0.15-beta`+

**Source:** `source/Components/AvalonDox.Mvvm/DockLayoutService.cs`, `source/Components/AvalonDox/LayoutSyncBridge.cs`

- **Caliburn.Micro `6.0.15-beta`+ is the primary application framework (<span class="label label-purple">Fork-only</span>):** Documented end-to-end with non-obsolete `*Async` APIs (`DisplayRootViewForAsync`, `OnInitializedAsync`, `OnActivatedAsync`, `OnDeactivateAsync`, `CanCloseAsync`, `SubscribeOnUIThread`/`SubscribeOnPublishedThread` + `IHandle<T>.HandleAsync`) and `SimpleContainer` over `AvalonDox.Mvvm` (`IDockLayoutService` + `DockLayout`).
- **No separate BCIL NuGet package:** Rather than coupling `AvalonDox` to a specific Caliburn.Micro binary version, host apps copy the concise, transparent seam classes in [Caliburn.Micro Integration](guides/caliburn-micro.md) (`DockableScreen`, `DockLayoutConductor<T>`, `DocumentCloseBehavior`, `PanesStyleSelector`).
- **Secondary `IServiceCollection` DI:** Non-Caliburn hosts can use `AvalonDox.DependencyInjection` (`AddDockLayoutService`) pinned to `Microsoft.Extensions.DependencyInjection` `[2.1.1]` (see [Dependency Injection](guides/dependency-injection.md)).

---

## Related Documentation

- [Installation](getting-started/installation.md) — Canonical vendored `ProjectReference` setup and local `AvalonDox*` NuGet feed configuration.
- [Migration Guide](migration/index.md) and [Breaking Changes](migration/breaking-changes.md) — Step-by-step v4 → v5.1.0 upgrade checklist.
- [Source Code Map](concepts/source-code-map.md) — Subsystem-by-subsystem atlas of `source/Components/`.
- [Caliburn.Micro Integration](guides/caliburn-micro.md) — Self-contained `net48` WPF + Caliburn.Micro `6.0.15-beta`+ seam reference.
