---
title: Breaking Changes
layout: default
parent: Migration Guide
nav_order: 1
description: "Complete reference of breaking and behavioral changes between AvalonDock v4.x and v5."
---

# Breaking Changes (v4.x → v5.0.0 Upstream & NTLDR2 Fork v5.1.0)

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

This page catalogs every source, binary, package, target-framework, and behavioral breaking change between AvalonDock v4.x and **[NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox) (`v5.1.0` fork)**, along with new non-breaking v5 capabilities.

{: .note }
> **Scope Attribution:** Changes on this page distinguish <span class="label label-blue">Upstream v5</span> (`Dirkster99/AvalonDock` `v5.0.0`–`v5.1.0`) from <span class="label label-yellow">Changed in fork</span> / <span class="label label-purple">Fork-only</span> (`NTLDR2/AvalonDox` `v5.1.0`). For the concise 8-library comparison table, see [Fork Differences](../fork-differences.md).

---

## 1. Package & Namespace Changes

**Source:** `source/AvalonDox.Components.slnf`, `source/Components/AvalonDox/Properties/AssemblyInfo.cs`

### XML Serializer Extracted to a Separate NuGet Package

**Origin / Scope:** `Upstream v5.0.0` *(retained in `NTLDR2 Fork v5.1.0`)*  
**Impact:** High — affects every project that saves or restores layouts.

`XmlLayoutSerializer` is no longer bundled inside `AvalonDox`. It now lives in a dedicated zero-dependency `netstandard2.0` package:

| Change | Details |
|:-------|:--------|
| **Removed from** | `AvalonDox` |
| **Moved to** | `AvalonDox.Serializer.Xml` |
| **Old namespace** | `AvalonDock.Layout.Serialization` |
| **New namespaces** | `AvalonDox.Serializer.Xml` + `AvalonDox.Core` (for `LayoutSerializationCallbackEventArgs` and `UnresolvedContentHandling`) |

<!-- docs-lint:allow reason="migration before-example" -->

```diff
- using AvalonDock.Layout.Serialization;
+ using AvalonDox.Core;
+ using AvalonDox.Serializer.Xml;
```

<!-- docs-lint:end -->

### `AvalonDock` → `AvalonDox` Identity Cutover (`NTLDR2 Fork v5.1.0`)

**Origin / Scope:** **`NTLDR2 Fork v5.1.0` (Fork-Specific)**  
**Impact:** High — affects package/project references, C# `using` directives, XAML `xmlns` declarations, DI extension names, pack URIs, and theme resource keys.

To guarantee zero NuGet cache collisions, zero CLR Fusion / GAC / NGEN strong-name collisions, and 100% side-by-side `AppDomain` isolation on `.NET Framework 4.8`, this fork completes a full identity cutover from `AvalonDock` / `Dirkster.AvalonDock*` to **`AvalonDox`**:

- **Top-Level `AvalonDox*` Packages & Assemblies:** All 8 libraries drop the `Dirkster.` prefix and align `<PackageId>`, `<AssemblyName>`, and root namespace 1:1 (`AvalonDox`, `AvalonDox.Core`, `AvalonDox.Mvvm`, `AvalonDox.DependencyInjection`, `AvalonDox.Serializer.Xml`, `AvalonDox.Themes.{Type1Legacy,Type2Hybrid,Type3New}`).
- **C# Namespaces, DI Methods & Resource Keys:** Replace `using AvalonDock*` with `using AvalonDox*`, update secondary DI registration calls (`AddAvalonDock*` → `AddAvalonDox<TFactory>`, `AddAvalonDoxSerializer<TSerializer>`, `AddAvalonDoxState<TState>`, `AddAvalonDoxThemeManager<TThemeManager>`), update pack URIs (`/AvalonDock...;component/...` → `/AvalonDox...;component/...`), and update custom theme resource keys (`AvalonDock_*` / `AvalonDockTheme*` → `AvalonDox_*` / `AvalonDoxTheme*`).
- **Exclusive `https://github.com/NTLDR2/AvalonDox` XAML URI (No Default Presentation Mapping):** All four WPF assemblies register `[assembly: XmlnsDefinition]` **only** onto `https://github.com/NTLDR2/AvalonDox` (`XmlnsPrefix("avalonDox")`). Default WPF `http://schemas.microsoft.com/winfx/2006/xaml/presentation` `[XmlnsDefinition]` mappings are intentionally omitted so loading upstream `AvalonDock.dll` in the same `AppDomain` never causes XAML `DockingManager` type-ambiguity crashes—every `AvalonDox` XAML element must carry an explicit `avalonDox:` prefix.
- **RSA-2048 Strong-Name Key & NGEN Readiness:** All 8 assemblies are signed with `source/Components/AvalonDox.snk` (`PublicKeyToken=8450d0a5e6bfe430`, replacing upstream's RSA-1024 `3e4669d2f30244f4`), carry distinct assembly TypeLib `[Guid]`s, and embed `[NeutralResourcesLanguage("en-US")]` for zero-warning 32-bit and 64-bit `ngen.exe` native image compilation.
- **100% Backward-Compatible `<LayoutRoot>` XML Layout Files:** `[XmlRoot("LayoutRoot")]` and all 17 DTO element/attribute names in `AvalonDox.Core.Serialization.Dto` are preserved unchanged—saved `.xml` layouts from `AvalonDock` v4.x and v5.x deserialize without modification.

<!-- docs-lint:allow reason="migration before-example" -->

```xml
<!-- BEFORE (AvalonDock v4 / upstream v5) -->
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:avalonDock="https://github.com/Dirkster99/AvalonDock">
    <avalonDock:DockingManager />
</Window>
```

<!-- docs-lint:end -->

```xml
<!-- AFTER (NTLDR2/AvalonDox v5.1.0) -->
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">
    <avalonDox:DockingManager />
</Window>
```

### Fork Theme Taxonomy (`Type1Legacy` / `Type2Hybrid` / `Type3New`), XAML Namespace URI & Omission of `Serializer.Json`

**Origin / Scope:** **`NTLDR2 Fork v5.1.0` (Fork-Specific)** + `Upstream v5.0.0` (`#572` XAML dictionary removal in `Themes.VS2013`)  
**Impact:** High — affects XAML `xmlns` headers, theme `ProjectReference`/`PackageReference` entries, and concrete theme `using` directives.

To guarantee clean, binding-redirect-free deployment on `.NET Framework 4.8` from Windows 7 SP1 64-bit through Windows 11 with zero out-of-band `System.Text.Json` or `System.Memory` assemblies and an unambiguous 3-tier theme architecture, **`NTLDR2/AvalonDox` (`v5.1.1` fork)** ships **8 libraries**:
- **NuGet.org & Vendored Distribution (`AvalonDox*` `5.1.1`):** Published on `nuget.org` under top-level `AvalonDox*` package IDs (completely separate from upstream `Dirkster.AvalonDock*` on `nuget.org`). Install `AvalonDox*` (`5.1.1`) from `nuget.org`, consume `source/Components/*/*.csproj` via vendored `ProjectReference`, or use an offline local feed mapped via `<packageSourceMapping>` (see [Installation](../getting-started/installation.md)).
- **Exclusive XAML Namespace URI:** In every `xmlns:` declaration, replace `https://github.com/Dirkster99/AvalonDock` (or pre-rebrand `https://github.com/NTLDR2/AvalonDock`) with **`https://github.com/NTLDR2/AvalonDox`** (`xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"`), and prefix all `AvalonDox` XAML tags explicitly (`<avalonDox:DockingManager>`).
- **3-Tier Theme Assemblies & CLR Namespaces:** Abstract `Theme` and `DictionaryTheme` stay in `AvalonDox.Themes`, while concrete themes are consolidated into `AvalonDox.Themes.Type1Legacy` (`AvalonDox.Themes.Type1Legacy`; note that `GenericTheme` also moved to `AvalonDox.Themes.Type1Legacy` while staying inside core `AvalonDox`), `AvalonDox.Themes.Type2Hybrid` (`AvalonDox.Themes.Type2Hybrid`, which depends on `Type3New`), and `AvalonDox.Themes.Type3New` (`AvalonDox.Themes.Type3New`).
- `Dirkster.AvalonDock.Mvvm.CommunityToolkit` *(thin-library wrapper rejected in favor of full-framework **Caliburn.Micro**)*, `Dirkster.AvalonDock.Serializer.Json`, and `Dirkster.AvalonDock.Themes.Arc` are **omitted**, and `AvalonDox.DependencyInjection` is strictly locked at `Microsoft.Extensions.DependencyInjection*` `[2.1.1]` (zero transitive OOB dependencies) — use **Caliburn.Micro** or zero-dep `AvalonDox.Mvvm` for MVVM, `AvalonDox.Serializer.Xml` (`XmlLayoutSerializer`) for persistence, and `Themes.Type3New` (`VS2026*` / `VS2022*` / `VS2015*`) or `Themes.Type1Legacy` (`Expression*`) for dark/light themes.
- `Themes.Type3New` & `Themes.Type2Hybrid` ship with zero `System.Text.Json` dependencies (`VsJsonThemeParser` uses a pure-C# parser that throws `FormatException` instead of `JsonException` on invalid JSON syntax). Note that `VS2013` (`Type2Hybrid`) replaced its v4 loose XAML files (`DarkBrushs.xaml`, `DarkTheme.xaml`) with embedded `.vstheme.gz` resources in v5 (`#572`); subclass `DictionaryTheme` and override `CreateResourceDictionary()` (layering overrides onto `new Vs2013DarkTheme().ThemeResourceDictionary` with `AvalonDox.Themes.Type2Hybrid.Themes.ResourceKeys`, or `new VS2022DarkTheme().ThemeResourceDictionary` with `AvalonDox.Themes.Type3New.Themes.ResourceKeys`), load a `.vstheme`/JSON palette via `VsTheme`, or merge a self-contained `Type1Legacy` XAML dictionary (see [Custom Themes](../guides/custom-themes.md)).

### UI-Agnostic Core Package Extracted

**Origin / Scope:** `Upstream v5.0.0`  
**Impact:** Low — transitive for WPF apps.

`AvalonDox.Core` (`netstandard2.0`) holds UI-agnostic interfaces, enums, and serialization DTOs. `AvalonDox` references it transitively.

---

## 2. Serialization & Architecture Breaking Changes (`Upstream v5.0.0`)

**Source:** `source/Components/AvalonDox.Core/Serialization/LayoutSerializerBase.cs`, `source/Components/AvalonDox.DependencyInjection/ServiceCollectionExtensions.cs`

### `IXmlSerializable` Removed in Favor of DTO Serialization (`#580`)

**Origin / Scope:** `Upstream v5.0.0`  
**Impact:** Medium — affects custom serializers or subclasses calling `ReadXml` / `WriteXml`.

All layout model classes (`LayoutRoot`, `LayoutPanel`, `LayoutGroup<T>`, `LayoutPositionableGroup<T>`, `LayoutContent`, `LayoutDocument`, `LayoutAnchorable`, `LayoutDocumentPane`, `LayoutAnchorablePane`, `LayoutAnchorSide`, `LayoutAnchorGroup`, `LayoutFloatingWindow`, etc.) **no longer implement `IXmlSerializable`**.

- **Why:** Coupling WPF layout elements directly to `IXmlSerializable` prevented custom formats, caused `XmlSerializer` assembly-probing issues on modern .NET, and tied serialization to UI types.
- **Backward Compatibility:** `XmlLayoutSerializer` **continues to read existing v4 XML layout files** (normalizing v4 `"True"`/`"False"` booleans and mismatched XML encoding declarations). However, **files saved by v5 are not guaranteed to load in v4**.
- **Fix for Custom Serializers:** Subclass `AvalonDox.Core.LayoutSerializerBase` and override `SerializeCore(Stream, LayoutRootDto)` and `DeserializeCore(Stream)` against the plain DTO types in `AvalonDox.Core.Serialization.Dto` (see [Layout Serialization](../guides/serialization.md)).

### Dependency Injection Builder Consolidation (`#584`)

**Impact:** Low — affects code written against early v5 preview DI APIs.

Top-level `IServiceCollection.AddToolbox<T>()` and `IServiceCollection.AddToggleDockOptions(...)` methods were replaced by a single `DockLayoutBuilder` callback on `AddDockLayoutService`:

```csharp
using AvalonDox.Core;
using AvalonDox.DependencyInjection;
using AvalonDox.Mvvm;
using Microsoft.Extensions.DependencyInjection;

namespace MigrationSample
{
    public sealed class ExplorerToolbox : ToolboxBase
    {
        public ExplorerToolbox() { Id = "Explorer"; Title = "Explorer"; Zone = DockZone.LeftTop; }
    }

    public static class DiMigrationSample
    {
        public static void Register(IServiceCollection services)
        {
            services.AddDockLayoutService(dock =>
            {
                dock.ConfigureToggleDock(opts => opts.ButtonSize = 28);
                dock.ConfigureDocking(opts => opts.AllowDetachedWindows = true);
                dock.AddToolbox<ExplorerToolbox>();
            });
        }
    }
}
```

### Window Policy Properties on `IDockingManager` & `IRootDock` (`#637`)

**Impact:** Low — affects only custom implementations of `IDockingManager` or `IRootDock`.

Both `IDockingManager` and `IRootDock` added `bool AllowFloatingWindows { get; set; }` and `bool AllowDetachedWindows { get; set; }`. Built-in classes (`DockingManager`, `AvalonDox.Mvvm.RootDock`) implement them; custom implementations must add both properties (defaulting to `true`).

### Public API Cleanup (`#567`, `#581`, `#625`)

**Impact:** Low — binary breaking, mostly source-compatible.

- `DockingManager.SuspendDocumentsSourceBinding` and `DockingManager.SuspendAnchorablesSourceBinding` changed from public `bool` **fields** to public `bool` **properties** (`{ get; set; }`). Normal assignments compile unchanged, but assemblies compiled against v4 must be recompiled against v5.
- `LayoutSerializationCallbackEventArgs.Model` is typed as `ISerializableLayoutContent` (from `AvalonDox.Core.Serialization`) rather than `LayoutContent` so callbacks work identically across UI-agnostic serializers.

---

## 3. Target Framework Changes

**Source:** `source/Directory.Build.props`

**Impact:** High — if targeting legacy runtimes.

| Target Framework | Status in `v5.1.0` Fork | Origin / Scope |
|:-----------------|:------------------------|:---------------|
| `.NET Framework 4.0` / `4.5.2` | ❌ **Removed** | `Upstream v5.0.0` |
| `.NET Core 3.0` / `3.1` | ❌ **Removed** | `Upstream v5.0.0` |
| `.NET 5.0` | ❌ **Removed** | `Upstream v5.0.0` |
| `.NET 6.0` / `7.0` | ❌ **Not targeted** (out of Microsoft support) | `Upstream v5.0.0` |
| `.NET Framework 4.8` (`net48`) | ✅ **Supported (Exclusive Desktop Target)** | `Upstream v5.0.0` + **`NTLDR2 Fork v5.1.0`** (Win7 SP1–Win11) |
| `.NET 8.0` (`net8.0-windows`) | Upstream only (`NTLDR2 Fork v5.1.0` targets `net48` strictly for WPF) | `Upstream v5.0.2` (`#673`) |
| `.NET 9.0` (`net9.0-windows`) | Upstream only (`NTLDR2 Fork v5.1.0` targets `net48` strictly for WPF) | `Upstream v5.0.0` |
| `.NET 10.0` (`net10.0-windows`) | Upstream only (`NTLDR2 Fork v5.1.0` targets `net48` strictly for WPF) | `Upstream v5.0.0` |
| `.NET 11.0` (`net11.0-windows`) | Upstream only (`NTLDR2 Fork v5.1.0` targets `net48` strictly for WPF) | `Upstream v5.1.0` |
| `.NET Standard 2.0` (`netstandard2.0`) | ✅ **Supported** on `Core`, `Mvvm`, `DependencyInjection`, and `Serializer.Xml` | `Upstream v5.0.0` & `NTLDR2 Fork v5.1.0` |

---

## 4. Behavioral Changes (`Upstream v5.0.0`–`v5.1.0`)

**Source:** `source/Components/AvalonDox.Core/Serialization/LayoutSerializerBase.cs`, `source/Components/AvalonDox/Themes/DictionaryTheme.cs`, `source/Components/AvalonDox/ThemeManager.cs`

### Unresolved Layout Items Are Removed on Deserialization (`#625`)

**Impact:** Low — affects applications that inspect `LayoutRoot.Hidden` after loading a layout.

When a saved layout contains an item whose content is not supplied by `LayoutSerializationCallback` (for example, a retired tool window), v5 **removes that item from the layout** (`UnresolvedContentHandling.Remove`). In v4, unresolved documents were removed while unresolved anchorables stayed in `LayoutRoot.Hidden` forever across subsequent saves.

**Fix:** If your application loads plugins lazily after deserialization and expects parked anchorables in `LayoutRoot.Hidden`, opt into `UnresolvedContentHandling.Hide` globally or per item:

```csharp
using System.Collections.Generic;
using System.Linq;
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.Serializer.Xml;

namespace MigrationSample
{
    public static class UnresolvedMigrationSample
    {
        public static void AttachCallback(
            DockingManager dockManager,
            HashSet<string> knownPluginContentIds,
            System.Func<string?, object?> findContent)
        {
            var serializer = new XmlLayoutSerializer(dockManager);

            serializer.LayoutSerializationCallback += (s, args) =>
            {
                var content = findContent(args.Model.ContentId);
                if (content != null)
                {
                    args.Content = content;
                    return;
                }

                // Keep known not-yet-loaded plugin tool windows parked in LayoutRoot.Hidden;
                // let unknown retired tool windows be removed cleanly.
                if (args.Model.ContentId != null && knownPluginContentIds.Contains(args.Model.ContentId))
                    args.UnresolvedContentHandling = UnresolvedContentHandling.Hide;
            };
        }

        public static void ShowParkedPlugin(DockingManager dockManager, string contentId, object pluginViewModel)
        {
            var parked = dockManager.Layout.Hidden.FirstOrDefault(a => a.ContentId == contentId);
            if (parked != null)
            {
                parked.Content = pluginViewModel;
                parked.Show();
            }
        }
    }
}
```

`Show()` restores the anchorable to its remembered pane and index, or docks it into an existing/new tool window pane if the remembered pane no longer exists. *(Note: `args.Cancel = true` always drops the item regardless of `UnresolvedContentHandling`.)*

### `ToolTip` Is No Longer Stored in Layout Files (`#625`)

**Impact:** Low — affects applications that only set `LayoutContent.ToolTip` once before saving.

Tooltips belong to the view/content (often UI elements or bindings that cannot be serialized as text) and are pushed from `LayoutItem` whenever a view attaches. v5 omits `ToolTip` when writing layouts and ignores legacy `ToolTip` attributes when reading v4 XML files. Set tooltips in your view template, `LayoutItemContainerStyle`, or view model instead.

### Floating Anchorable System Close Routes Through `HideWindowCommand` (`#368`, `#610`)

**Impact:** Low — improves consistency.

System-initiated closes (`WM_CLOSE` via `Alt+F4`, taskbar close, or the OS system menu) on a floating anchorable window now execute `HideWindowCommand` when hiding is allowed, falling back to `CloseWindowCommand` otherwise—matching the custom title-bar close button.

### Stable Pane Insertion Order & Restacking Fixes (`#556`)

**Impact:** Low.

Pane insertion order for `DocumentPaneDockRight` / `DocumentPaneDockBottom` and bottom panel restacking were corrected in v5. Verify hardcoded index assumptions if you manipulate `LayoutPanel.Children` directly by index.

### `VS2010Theme` Renamed to `VisualStudio2010BlueTheme` (**`NTLDR2 Fork v5.1.0`**)

**Impact:** Medium. It affects applications that use the classic Visual Studio 2010 theme.

The theme was renamed to describe what it is: Visual Studio 2010's "Blue" theme. This is a **hard rename**. There is no compatibility alias, and nothing remains at the old pack URI.

| Old | New |
|:----|:----|
| `VS2010Theme` (`Dirkster.AvalonDock.Themes.VS2010`) | `VisualStudio2010BlueTheme` / `<avalonDox:VisualStudio2010BlueTheme />` (`AvalonDox.Themes.Type1Legacy`) |
| `Theme.Name` `"VS2010"` (e.g. `themeManager.ApplyTheme("VS2010")`) | `"VisualStudio2010-Blue"` |
| `/AvalonDock.Themes.VS2010;component/Themes/…` | `/AvalonDox.Themes.Type1Legacy;component/Themes/VisualStudio2010-Blue/…` |
| `AvalonDock_ThemeVS2010_*` resource keys | `AvalonDox_ThemeVisualStudio2010Blue_*` |

**Fix:** search your code and XAML for `VS2010` and apply the table above.

The class and pack-URI changes fail loudly, at compile time and at load time respectively. A `ThemeManager.ApplyTheme("VS2010")` call simply returns `false`. **Overrides of legacy `VS2010` resource keys fail silently**: they still compile and load but no longer apply, so check every dictionary that redefines them.

### Built-in Theme Brushes and Geometries Are Frozen (**`NTLDR2 Fork v5.1.0`**)

**Impact:** Low. It only affects code that fetches a built-in theme resource and then changes it.

Every constant `Brush`, `Pen`, and icon `Geometry` in the 18 built-in themes is now frozen. That covers `po:Freeze="True"` in the `Type1Legacy` and `generic.xaml` dictionaries and the `Type2Hybrid`/`Type3New` icon geometries. The drawing resources that AvalonDox creates in code are frozen too. Frozen resources are immutable, so WPF no longer tracks every element that uses them, which saves CPU and memory.

Changing a frozen resource throws `InvalidOperationException` ("Cannot set a property on object '…' because it is in a read-only state"):

```csharp
using System.Windows.Media;
using AvalonDox;

namespace MigrationSample
{
    public static class FrozenBrushSample
    {
        public static void ThrowsWhenMutatingFrozenBrush(DockingManager dockManager)
        {
            // Throws in v5.1.0 (NTLDR2 Fork): theme brushes are frozen.
            var brush = (SolidColorBrush)dockManager.FindResource("AvalonDox_Expression_BaseColor1");
            brush.Color = Colors.Red;
        }

        public static void CloneBeforeMutating(DockingManager dockManager)
        {
            var brush = ((SolidColorBrush)dockManager.FindResource("AvalonDox_Expression_BaseColor1")).Clone();
            brush.Color = Colors.Red;
            dockManager.Resources["AvalonDox_Expression_BaseColor1"] = brush;
        }
    }
}
```

**Fix:** clone the resource (`Clone()`) and use or replace the copy. For theme-wide color changes, override the key in your own dictionary or `DictionaryTheme` instead (see [Custom Themes](../guides/custom-themes.md)).

### `DictionaryTheme` Constructors Are Protected and Reject `null` (**`NTLDR2 Fork v5.1.0`**)

**Impact:** Low. It only affects custom `DictionaryTheme` subclasses.

Both `DictionaryTheme` constructors are now `protected` (the class was already `abstract`). `base(null)` throws `ArgumentNullException`, and a subclass that calls the parameterless `base()` must override the new `protected virtual ResourceDictionary CreateResourceDictionary()`; otherwise the first read of `ThemeResourceDictionary` throws `InvalidOperationException` instead of returning `null`. `ThemeResourceDictionary` is now a get-only property that builds the dictionary on first access and caches it. The built-in `Vs2013*`, `VS2015*`, `VS2022*` and `VS2026*` themes use this lazy path, so `new VS2022DarkTheme()` no longer parses its palette until the theme is applied or `ThemeResourceDictionary` is read. See [Custom Themes](../guides/custom-themes.md).

### `ThemeManager` Identifies Themes by Name (**`NTLDR2 Fork v5.1.0`**)

**Impact:** Low.

- `Theme.Name` is now settable (`null` or blank restores the default). The default name strips only a **trailing** `"Theme"` from the class name; previously every occurrence was removed, so a class such as `ThemeAlphaTheme` was named `"Alpha"` and is now `"ThemeAlpha"`. Built-in theme names are unchanged.
- `ThemeManager` now deduplicates by `Name` (case-insensitive) in **both** its constructor and `RegisterTheme`; the first registration wins. Previously `RegisterTheme` deduplicated by CLR type (so a second `VsTheme` palette could never be registered) while the constructor did not deduplicate at all.
- A `null` theme throws `ArgumentNullException` and a theme with a blank name throws `ArgumentException`, in both places.

**Fix:** give runtime themes of the same class distinct names, e.g. `new VsTheme("ocean.vstheme") { Name = "Ocean" }` or `{avalonDox:VsTheme Path=ocean.vstheme, Name=Ocean}`.

---

## 5. New Non-Breaking Features (`Upstream v5.0.0`)

**Source:** `source/Components/AvalonDox/ToggleDockingManager.cs`, `source/Components/AvalonDox/Controls/DetachedAnchorableWindow.cs`, `source/Components/AvalonDox.Themes.Type3New/VsTheme.cs`

*(Note: `Upstream v5.0.0` also introduced `Dirkster.AvalonDock.Serializer.Json`, which is excluded in `NTLDR2 Fork v5.1.0` per the zero-`System.Text.Json` policy above.)*

| Feature | Package | Description |
|:--------|:--------|:------------|
| `ToggleDockingManager` | `AvalonDox` | VS Code / JetBrains Rider-style 6-zone sidebar toggle docking control (supported across all 3 theme category packages and `GenericTheme`). |
| Standalone Windows | `AvalonDox` | `DetachAnchorableToWindow` detaches a tool window into a top-level OS window with its own taskbar entry (**Window** in the anchorable context menu on `DockingManager`, or **View Mode → Window** on `ToggleDockingManager`), persisted via `LayoutAnchorable.IsDetached`. |
| Window Policy Switches | `AvalonDox` | `AllowFloatingWindows` and `AllowDetachedWindows` on `DockingManager`, `IRootDock`, and `DockingOptions` disable floating and/or standalone windows manager-wide. |
| Toolbox Shortcuts | `AvalonDox.Core` / `AvalonDox` | `IToolbox.Shortcut` (`AvalonDox.Core`) registers a host-window `KeyBinding` to toggle a toolbox and appends the shortcut to its sidebar tooltip **on `ToggleDockingManager`**. |
| Tab KeyBinding Bypass | `AvalonDox` | `DockingManager.IgnoreTabControlKeyBindings` (`#508`) prevents `TabControlEx` from intercepting `Home`/`End` and other shortcuts needed by inner controls. |
| VS Themes (`.vstheme` & JSON) | `AvalonDox.Themes.Type3New` | Visual Studio 2015, 2022, and 2026 dark/light/blue themes plus runtime `.vstheme` and VS2026 JSON loading (`VsTheme`). *(Upstream `v5.0.0` named this `Themes.VS` and added `Themes.Arc`, omitted in `NTLDR2 Fork`.)* |
| MVVM Packages | `AvalonDox.Mvvm` | Zero-dependency (`DockableBase`, `ToolboxBase`, `DockLayoutService`, `SideToggleManager`) view-model bases; pairs natively with **Caliburn.Micro `6.0.15-beta`+**. *(Upstream `v5.0.0` also added `AvalonDox.Mvvm.CommunityToolkit`, permanently omitted in `NTLDR2 Fork v5.1.0`.)* |
| DI Builder | `AvalonDox.DependencyInjection` | Secondary `IServiceCollection` `AddDockLayoutService(dock => ...)` builder and `AddAvalonDox<TFactory>()` service extensions (locked at `M.E.DI` `[2.1.1]`). |

---

## Summary Matrix

| Category | Change | Origin / Scope | Impact | Required Action |
|:---------|:-------|:---------------|:-------|:----------------|
| **Identity & Distribution** | Rebranded to top-level `AvalonDox*` (`5.1.1` on `nuget.org`, RSA-2048 `PublicKeyToken=8450d0a5e6bfe430`, `AvalonDox.*` namespaces, `AddAvalonDox*`, `AvalonDox_*` keys) | **`NTLDR2 Fork v5.1.0+`** | High | Install `AvalonDox*` (`5.1.1`) from `nuget.org` or use vendored `ProjectReference` to `source/Components/*` ([Installation](../getting-started/installation.md)); update `using AvalonDock*` → `using AvalonDox*` |
| **Packages** | XML serializer extracted to `AvalonDox.Serializer.Xml` | `Upstream v5.0.0` | High | Reference `AvalonDox.Serializer.Xml` (`5.1.1` from `nuget.org` or vendored source; see [Installation](../getting-started/installation.md)) |
| **XAML URI** | Exclusive `https://github.com/NTLDR2/AvalonDox` (`avalonDox:`); default WPF `presentation` `xmlns` mapping removed | **`NTLDR2 Fork v5.1.0`** | High | Update `xmlns:avalonDox` declarations and add `avalonDox:` prefix to any unprefixed `<DockingManager>` tags |
| **Themes** | Concrete themes consolidated into `Themes.{Type1Legacy,Type2Hybrid,Type3New}` (`GenericTheme` namespace moved to `Type1Legacy` inside `AvalonDox`; `Type2Hybrid` depends on `Type3New`); `Themes.Arc` removed | **`NTLDR2 Fork v5.1.0`** | High | Update theme project references & `using AvalonDox.Themes.Type*;` |
| **Packages** | `Serializer.Json` & `Mvvm.CommunityToolkit` omitted; `DependencyInjection` pins `Microsoft.Extensions.DependencyInjection*` to exactly `[2.1.1]`; `VsJsonThemeParser` refactored to pure C# (`FormatException` on invalid JSON) | **`NTLDR2 Fork v5.1.0`** | Medium | Use `Serializer.Xml` (`XmlLayoutSerializer`) and zero-dep `AvalonDox.Mvvm` / **Caliburn.Micro** |
| **Themes** | `VS2013` (`Type2Hybrid`) loose XAML dictionaries (`DarkBrushs.xaml`, `DarkTheme.xaml`) replaced by embedded `.vstheme.gz` (`#572`) | `Upstream v5.0.0` | Medium | Subclass `DictionaryTheme` and override `CreateResourceDictionary()`, load a `.vstheme`/JSON palette via `VsTheme`, or merge a self-contained `Type1Legacy` dictionary |
| **Namespaces** | `AvalonDox.Layout.Serialization` → `AvalonDox.Serializer.Xml` | `Upstream v5.0.0` | High | Update `using` statements |
| **Serialization** | `IXmlSerializable` replaced by DTOs & `LayoutSerializerBase` | `Upstream v5.0.0` | Medium | Move custom `ReadXml`/`WriteXml` logic to DTOs |
| **Frameworks** | `.NET < 4.8` & `.NET Core 3.x / 5` dropped; `.NET 8` & `.NET 11` added upstream | `Upstream v5.0.0`–`v5.1.0` | High | Target `net48` in `NTLDR2 Fork v5.1.0` (`Upstream v5.0.2+` also ships `net8.0-windows`–`net11.0-windows`) |
| **DI** | `AddDockLayoutService(dock => ...)` builder pattern (`#584`) | `Upstream v5.0.0` | Low | Move `AddToolbox` / options inside builder |
| **Interfaces** | `AllowFloatingWindows` / `AllowDetachedWindows` on `IDockingManager` & `IRootDock` | `Upstream v5.0.0` | Low | Implement on custom interface implementations |
| **Binary API** | `Suspend*SourceBinding` fields became properties | `Upstream v5.0.0` | Low | Recompile assemblies against v5 |
| **Behavior** | Unresolved deserialized items default to `Remove` | `Upstream v5.0.0` | Low | Set `UnresolvedContentHandling.Hide` for lazy plugins |
| **Behavior** | `ToolTip` excluded from serialized layout files | `Upstream v5.0.0` | Low | Set tooltips in views, styles, or view models |
| **Themes** | Built-in theme brushes, pens, and icon geometries are frozen (immutable) | **`NTLDR2 Fork v5.1.0`** | Low | `Clone()` a theme resource before changing it, or override the key in your own dictionary |
| **Themes** | `VS2010Theme` hard-renamed to `VisualStudio2010BlueTheme` (name `VisualStudio2010-Blue`, folder `Themes/VisualStudio2010-Blue/`, keys `AvalonDox_ThemeVisualStudio2010Blue_*`) | **`NTLDR2 Fork v5.1.0`** | Medium | Replace the class, theme name, pack URIs and resource keys |
| **Themes** | `DictionaryTheme` constructors are `protected`; `base(null)` throws; `ThemeResourceDictionary` is built lazily via `CreateResourceDictionary()` | **`NTLDR2 Fork v5.1.0`** | Low | Pass a non-null dictionary or override `CreateResourceDictionary()` |
| **Themes** | `Theme.Name` settable; default strips only a trailing `"Theme"`; `ThemeManager` deduplicates by name (constructor and `RegisterTheme`) and rejects `null`/blank-named themes | **`NTLDR2 Fork v5.1.0`** | Low | Give same-class runtime themes distinct `Name`s |
| **Themes** | Square corners (`CornerRadius="0"`) and taller `4px` tab / `5px` pane title-bar padding in `VisualStudio2010-Blue`, `VS2013`, `VS2015`, `VS2022`, and `VS2026` | **`NTLDR2 Fork v5.1.0`** | Low | Refresh pixel-exact layout assumptions or UI snapshot baselines |