# Dirkster99/AvalonDock vs. NTLDR2/AvalonDox fork: similarities and differences

| Item | Value |
| :--- | :--- |
| **Upstream (baseline)** | [`Dirkster99/AvalonDock`](https://github.com/Dirkster99/AvalonDock/) `master` @ `1ccb3f0` (1 Dec 2026) |
| **Fork point** | `b706128183a8edce302b1b633396e2c98d48ba32` (22 Nov 2026), "[Fix] #696 - [Serializer] Relink LayoutAnchorGroup.PreviousContainer on layout restore" |
| **Fork (compared)** | [`NTLDR2/AvalonDox`](https://github.com/NTLDR2/AvalonDox) `master` @ `e5e3796` (5 Dec 2026), clean working tree. Similarity indices were measured at this commit, before the `1ccb3f0` cherry-pick (`c54bb5a`), which changed only 12 lines. |
| **Fork commits since the fork point** | **21**, all by `NTLDR2 <dnovikov.rd@outlook.com>` (25 Nov – 5 Dec 2026) |
| **Upstream commits the fork does not have** | **0**. The only one, `1ccb3f0`, was cherry-picked as `c54bb5a` on 5 Dec 2026 (see [§10](#10-upstream-sync-status)) |
| **Report generated** | 5 Dec 2026 *(updated 6 Dec 2026 with post-Phase-5 `AvalonDox` identity cutover note)* |

> [!NOTE]
> **Post-Phase-5 `AvalonDox` Identity Cutover (`6 Dec 2026`):** Following the `5 Dec 2026` baseline audit recorded below, Phase 5 of [`ROADMAP.md`](ROADMAP.md) completed the full **`AvalonDock` → `AvalonDox`** identity isolation across the fork:
> - **8 Top-Level `AvalonDox*` Packages & Assemblies:** Dropped the `Dirkster.` prefix and aligned `<PackageId>`, `<AssemblyName>`, and root namespaces 1:1 (`AvalonDox`, `AvalonDox.Core`, `AvalonDox.Mvvm`, `AvalonDox.DependencyInjection`, `AvalonDox.Serializer.Xml`, `AvalonDox.Themes.{Type1Legacy,Type2Hybrid,Type3New}`).
> - **Cryptographic Strong-Name & NGEN Isolation:** Replaced legacy RSA-1024 `sn.snk` copies (`3e4669d2f30244f4`) with one shared RSA-2048 keypair at `source/Components/AvalonDox.snk` (`PublicKeyToken=8450d0a5e6bfe430`), distinct TypeLib `[Guid]`s, `[NeutralResourcesLanguage("en-US")]`, and `.snupkg` + [`ATTRIBUTION.md`](ATTRIBUTION.md) packaging (verified on 32-bit & 64-bit `ngen.exe`).
> - **Exclusive XAML Namespace URI:** Registered `[assembly: XmlnsDefinition]` exclusively onto `https://github.com/NTLDR2/AvalonDox` (`XmlnsPrefix("avalonDox")`) and omitted default WPF `presentation` `xmlns` mappings for 100% side-by-side `AppDomain` isolation, while preserving 100% `<LayoutRoot>` XML layout compatibility.
> - *The quantitative line/file similarity tables below preserve the exact `5 Dec 2026` (`e5e3796` / `c54bb5a`) comparison baseline.*

---

## Table of contents

1. [Executive summary](#1-executive-summary)
2. [Similarity scorecard](#2-similarity-scorecard)
3. [Build, target frameworks and packaging](#3-build-target-frameworks-and-packaging)
4. [Core docking engine (`AvalonDox`, `AvalonDox.Core`)](#4-core-docking-engine-avalondox-avalondoxcore)
5. [Serialization and layout persistence](#5-serialization-and-layout-persistence)
6. [Themes](#6-themes)
7. [MVVM, DI and Caliburn.Micro](#7-mvvm-di-and-caliburnmicro)
8. [Sample applications](#8-sample-applications)
9. [Tests](#9-tests)
10. [Upstream sync status](#10-upstream-sync-status)
11. [Docs, CI and AI tooling](#11-docs-ci-and-ai-tooling)
12. [Timeline of the 21 NTLDR2 commits](#12-timeline-of-the-21-ntldr2-commits)
13. [Methodology](#13-methodology)
14. [Appendix: per-directory statistics](#14-appendix-per-directory-statistics)

---

## 1. Executive summary

> [!IMPORTANT]
> **Overall similarity index: 76.1 %.** This is line-level Dice similarity across all text files. It ignores whitespace-only and CRLF-only changes and follows file renames. If every byte counts, including the CRLF normalization, the figure is 73.8 %.

The fork is **the same docking engine, rebuilt as a slimmer, `net48`-only product with Caliburn.Micro 6 as its MVVM story**. The similarity varies a lot by layer:

- **The runtime engine is almost unchanged.** `DockingManager`, `ToggleDockingManager`, the layout model, controls, drag/drop and windowing (`source/Components/AvalonDox`, excluding themes) are **99.3 %** identical. `AvalonDox.Core`, `Mvvm`, `DependencyInjection` and `Serializer.Xml` are **99.7 %** identical. NTLDR2's engine edits are small, targeted fixes: theme-dictionary tracking, `Freeze()` hygiene, layout garbage-collection and round-trip determinism, `ParkInHidden()`, and UIA peers.
- **The package and theme lineup changed a lot.** Upstream ships 14 NuGet packages; the fork ships 8. Removed: `Serializer.Json`, `Mvvm.CommunityToolkit`, and `Themes.Arc`. The five theme packages (`Aero`, `Expression`, `Metro`, `VS2010`, `VS2013`, plus `VS`) were consolidated into three: `Type1Legacy`, `Type2Hybrid` and `Type3New`. Theme code is still **81.5 %** similar because most files were moved rather than rewritten (161 of 206 theme renames are byte-identical).
- **Target frameworks narrowed.** Upstream builds for `net8.0`–`net11.0-windows` plus `net48`. The fork builds for `net48` plus `netstandard2.0` only, with **zero `System.Text.Json`** and **zero Microsoft out-of-band (OOB) BCL** dependencies. M.E.DI is locked at `[2.1.1]` from a vendored feed.
- **Samples, docs and tooling were largely rewritten.** Samples are **38.6 %** similar. Four legacy samples were deleted, `ExperimentalTestApp` was added, and `AvalonDoxCodeApp`/`CaliburnDockTestApp` were rewritten on Caliburn.Micro 6. The docs site keeps upstream's page structure, but its content is only **2.4 %** line-similar. The fork also adds an AI-agent layer (`AGENTS.md`, 4 skills, `REPO_MAP.md`, `ROADMAP.md`, `KNOWN_ISSUES.md`).
- **The fork has more tests.** Test code is **78.9 %** similar to upstream. The fork has 639 test attributes against upstream's 551, adds 17 new test files, and adds an elevated runner that executes 713 tests.
- **Identity:** the XAML namespace is exclusively `https://github.com/NTLDR2/AvalonDox` (no default WPF `presentation` `xmlns` mapping), and Phase 5 of [`ROADMAP.md`](ROADMAP.md) completed the rebrand from `Dirkster.AvalonDock*` (`3e4669d2f30244f4`) to top-level **`AvalonDox*`** (`5.1.1` on `nuget.org`, RSA-2048 `PublicKeyToken=8450d0a5e6bfe430`).

---

## 2. Similarity scorecard

### 2.1 Headline indices

| Index | Value | What it measures |
| :--- | ---: | :--- |
| **Line similarity, whitespace/EOL-insensitive (HEADLINE)** | **76.1 %** | Shared text lines across all files, following renames |
| Line similarity, raw bytes | 73.8 % | Same, but CRLF and whitespace edits count as differences |
| File-level similarity | 56.1 % | Files whose content is identical (ignoring whitespace) at the same path or after a rename: 495 such files, out of 900 upstream and 865 fork files |

### 2.2 Breakdown by area (whitespace/EOL-insensitive)

| Area | Upstream lines | Fork lines | Lines added | Lines removed | **Similarity** |
| :--- | ---: | ---: | ---: | ---: | ---: |
| **Components (shipped library), total** | 86,299 | 82,120 | 4,325 | 8,506 | **92.4 %** |
| ↳ `AvalonDox` WPF engine (non-theme) | 49,277 | 49,378 | 398 | 297 | **99.3 %** |
| ↳ `Core` / `Mvvm` / `DependencyInjection` / `Serializer.Xml` | 4,037 | 4,058 | 24 | 3 | **99.7 %** |
| ↳ `AvalonDox/Themes` (Generic + `Theme` base classes) | 1,855 | 1,973 | 135 | 17 | **96.0 %** |
| ↳ Theme packages | 30,610 | 25,709 | 2,766 | 7,669 | **81.5 %** |
| ↳ Removed packages (`Mvvm.CommunityToolkit`, `Serializer.Json`) | 520 | 0 | 0 | 520 | 0 % |
| ↳ New Components-root theme docs (changelogs, analyses) | 0 | 1,002 | 1,002 | 0 | n/a (fork only) |
| **Tests** (`source/AutomationTest`) | 17,897 | 23,575 | 7,222 | 1,544 | **78.9 %** |
| **Samples & build** (rest of `source/`) | 22,150 | 18,675 | 10,804 | 14,280 | **38.6 %** |
| **Docs site** (`docs/` → `documentation/`) | 6,502 | 8,679 | 8,494 | 6,317 | **2.4 %** |
| **Root, CI & AI tooling** | 1,035 | 3,168 | 2,614 | 481 | **26.4 %** |
| **TOTAL** | **133,883** | **136,217** | **33,459** | **31,128** | **76.1 %** |

```mermaid
xychart-beta
    title "Similarity to Dirkster99/master by area (%)"
    x-axis ["Engine", "Core libs", "Theme base", "Theme pkgs", "Tests", "Samples", "Root/CI", "Docs", "OVERALL"]
    y-axis "Similarity %" 0 --> 100
    bar [99.3, 99.7, 96.0, 81.5, 78.9, 38.6, 26.4, 2.4, 76.1]
```

### 2.3 File-level change inventory (fork vs. `Dirkster99/master`)

| Status | Files |
| :--- | ---: |
| Untouched (same path, same bytes) | 304 |
| Renamed with identical content (ignoring whitespace) | 172 |
| Modified, whitespace/EOL only | 19 |
| Renamed and edited | 48 |
| Modified content | 101 |
| Added (fork only) | 221 |
| Deleted (upstream only) | 256 |
| **Upstream total / fork total** | **900 / 865** |

---

## 3. Build, target frameworks and packaging

| Aspect | Dirkster99 upstream | NTLDR2 fork | Same? |
| :--- | :--- | :--- | :---: |
| Package version | `5.1.0` | `5.1.1` | ❌ |
| NuGet package-ID & assembly prefix | `Dirkster.AvalonDock*` (`AvalonDock*.dll`, RSA-1024 `3e4669d2f30244f4`) | **`AvalonDox*`** (`AvalonDox*.dll`, RSA-2048 `8450d0a5e6bfe430`) *(was `Dirkster.AvalonDock*` at the `e5e3796` audit snapshot)* | ❌ |
| License | Ms-PL | Ms-PL (`LICENSE` byte-identical) | ✅ |
| Analyzers | StyleCop, Sonar, NetAnalyzers (`10.*` floating), Metrics | Same set; NetAnalyzers pinned to `10.0.404` | ✅ / ≈ |
| WPF component TFMs | `net8.0-windows; net9.0-windows; net10.0-windows; net11.0-windows; net48` | **`net48` only** | ❌ |
| UI-agnostic TFMs | `netstandard2.0` | `netstandard2.0` | ✅ |
| Test TFMs | `net10.0-windows; net11.0-windows; net48` | `net48` | ❌ |
| `LangVersion` | 13 | 12 | ❌ |
| Shipped packages | **14**: AvalonDox, Core, Mvvm, Mvvm.CommunityToolkit, DependencyInjection, Serializer.Xml, Serializer.Json, Themes.Aero, Arc, Expression, Metro, VS, VS2010, VS2013 | **8**: AvalonDox, Core, Mvvm, DependencyInjection, Serializer.Xml, Themes.Type1Legacy, Type2Hybrid, Type3New | ❌ |
| `System.Text.Json` | Used by `Serializer.Json` and `Themes.VS` (`10.0.12`) | **Removed entirely** | ❌ |
| M.E.DI | `10.0.12` (abstractions in library; full package in apps/tests) | **Locked `[2.1.1]`**, vendored signed `.nupkg` in `source/vendor/nuget` plus `packageSourceMapping` | ❌ |
| Solution | `AvalonDock.sln`: 19 projects | `AvalonDox.sln`: 14 projects, plus `AvalonDox.Components.slnf` (8 libraries only) | ❌ |
| Vendoring hygiene | None | `Directory.Build.targets` root stop, `ImportDirectoryPackagesProps=false`, `ManagePackageVersionsCentrally=false`, `root = true` `.editorconfig` | ❌ (fork only) |
| Line endings | Mixed; some bare-CR files | `.gitattributes` `* text=auto eol=crlf`, enforced by a test | ❌ (fork only) |
| Package metadata | Dirkster99 URLs | `RepositoryUrl`/`PackageProjectUrl` → `NTLDR2/AvalonDox`; `.snupkg` symbols + `ATTRIBUTION.md` + `README.md` + `LICENSE` | ❌ |

---

## 4. Core docking engine (`AvalonDox`, `AvalonDox.Core`)

**99.3 % similar.** The architecture is unchanged; the fork only fixes and hardens it.

### Same as upstream
- The three parallel trees: MVVM `IRootDock` ↔ `LayoutRoot` ↔ visual controls.
- `LayoutItem` wrappers and depth-ordered `LogicalChildren`.
- `LayoutGridControl` splitters and `TabControlEx` virtualization.
- `LayoutSyncBridge`, `ILayoutUpdateStrategy`, `ILayoutEngine` (`DefaultLayoutEngine` and `ToggleLayoutEngine`).
- `ToggleDockingManager` 6-zone sidebars and `IToolbox.Shortcut`.
- Both windowing modes: `LayoutFloatingWindowControl` and `DetachedAnchorableWindow`.
- `OverlayWindow` reuse and `DragService`.
- `FocusElementManager` and the `HwndHost` auto-hide window.
- All public engine APIs except the additions listed below.

### Different in NTLDR2 (engine + Core libraries: +422 / −300 lines; theme base classes add +135 / −17)

| Change | Files | Kind |
| :--- | :--- | :--- |
| New `ThemeResourceAttacher`. All 5 theme hosts (`DockingManager`, floating windows, `NavigatorWindow`, `OverlayWindow`, `DetachedAnchorableWindow`) now remove *exactly* the dictionary they merged. Upstream looked dictionaries up by URI, which leaked and duplicated them. | `Themes/ThemeResourceAttacher.cs` (new), `DockingManager.cs`, `OverlayWindow.cs`, `NavigatorWindow.cs`, `LayoutFloatingWindowControl.cs`, `LayoutDocumentFloatingWindowControl.cs`, `DetachedAnchorableWindow.cs` | Bug fix (P1 #1) |
| New `FreezableExtensions.Frozen()`. Geometries, transforms and brushes created at runtime are frozen in drop targets, the auto-hide transform and `ToggleDockingManager` icons. | `Controls/FreezableExtensions.cs` (new), 5 `*DropTarget.cs`, `LayoutAutoHideWindowControl.cs`, `TransformExtentions.cs`, `ToggleDockingManager.cs` | Performance |
| `LayoutRoot.CollectGarbage()` refactored (`TryPruneEmptyPaneGroups`, `TryPruneEmptyFloatingWindowsAndAnchorGroups`). It now also prunes empty `LayoutDocumentPaneGroup` nodes, respects `PreviousContainer` references, and re-homes the last document pane from a floating window into the main window. | `Layout/LayoutRoot.cs` | Bug fix |
| `LayoutRoot.RestoreLastFocusedDocument()` and a stale `LastFocusedDocument` guard | `Layout/LayoutRoot.cs` | Bug fix |
| `LayoutDocumentPane.IndexOf` accepts any `LayoutContent`, not only `LayoutDocument` | `Layout/LayoutDocumentPane.cs` | Bug fix |
| `ISerializableLayoutAnchorable.ParkInHidden()` (new interface member) and its `LayoutAnchorable` implementation | `AvalonDox.Core/Serialization/ISerializableLayout.cs`, `Layout/LayoutAnchorable.cs` | API addition |
| Re-entrancy guard on `LayoutAnchorableItem` visibility initialization; hide only when visible | `Controls/LayoutAnchorableItem.cs` | Bug fix |
| `ToggleDockButtonBar.OnCreateAutomationPeer()`, so `ToggleDockBar_*` rails are visible to UIA3/FlaUI on .NET 4.8 | `Controls/ToggleDockButtonBar.cs` | Accessibility |
| `Theme.Name` is settable (`DefaultName` strips one trailing "Theme"). `ThemeManager` deduplicates themes by name, case-insensitively, and rejects blank names. | `Themes/Theme.cs`, `ThemeManager.cs` | API change |
| `DictionaryTheme` has `protected` constructors, null checks, and a lazy `protected virtual CreateResourceDictionary()` | `Themes/DictionaryTheme.cs` | API change |
| XAML namespace changed from `https://github.com/Dirkster99/AvalonDock` to **`https://github.com/NTLDR2/AvalonDox`**; adds a mapping for `AvalonDox.Themes.Type1Legacy` | `Properties/AssemblyInfo.cs` (+ theme assemblies) | **Breaking** |
| Constant brushes in `generic.xaml` marked `po:Freeze="True"` | `Themes/generic.xaml` | Performance |

---

## 5. Serialization and layout persistence

### Same as upstream
- The DTO model: `LayoutRoot` ↔ 17 DTOs (`AvalonDox.Core.Serialization.Dto`).
- `LayoutSerializerBase` / `XmlLayoutSerializer`, read-compatible with v4 XML.
- `UnresolvedContentHandling.Remove` / `Hide`.
- `ToolTip` is not serialized.
- The upstream #696 `PreviousContainer` relink (it predates the fork point).

### Different in NTLDR2
| Area | Upstream | Fork |
| :--- | :--- | :--- |
| JSON | `Dirkster.AvalonDock.Serializer.Json` (`System.Text.Json`) | **Removed**; XML is the only built-in format |
| Multi-tab selection | Restored `SelectedContentIndex` could disagree with per-item `IsSelected` | `LayoutDtoMapper.ReconcileSelectedContent()` keeps them consistent, so round-trips are deterministic |
| `LayoutAnchorGroup.PreviousContainerId` | Written only when the live container exists | Also preserved when only the ID is known |
| `UnresolvedContentHandling.Hide` | `HideAnchorable(false)`, which could affect focus and window restore | `ParkInHidden()`: clears `IsDetached` with no focus side effects |
| Regression coverage | `SerializerParityTests` (XML ↔ JSON) | `XmlLayoutDtoMapperRoundTripTests` (multi-pass idempotency) |

---

## 6. Themes

### Theme lineup

| Theme family | Upstream package | Fork package | Status |
| :--- | :--- | :--- | :--- |
| `GenericTheme` | `AvalonDox` (built in) | `AvalonDox` (built in; listed under `Type1Legacy`) | ✅ same |
| Aero | `Themes.Aero` | `Themes.Type1Legacy` | 🔀 moved |
| Expression Dark/Light | `Themes.Expression` | `Themes.Type1Legacy` | 🔀 moved + template fixes |
| Metro | `Themes.Metro` | `Themes.Type1Legacy` | 🔀 moved |
| VS2010 (`VS2010Theme`) | `Themes.VS2010` | `Themes.Type1Legacy` as **`VisualStudio2010BlueTheme`** ("VisualStudio2010-Blue", 145 renamed keys) | ❌ hard rename + pane-surface fixes |
| VS2013 Dark/Light/Blue | `Themes.VS2013` | `Themes.Type2Hybrid` (lazy, built from embedded `.vstheme.gz`) | 🔀 renamed + rebuilt |
| VS2015/2022/2026 Dark/Light/Blue + `VsTheme` | `Themes.VS` (`System.Text.Json` parser) | `Themes.Type3New` (pure-C# parser, lazy `EmbeddedVsThemeFactory`) | 🔀 renamed + rebuilt |
| Arc Dark/Light | `Themes.Arc` | — | ❌ **removed** |
| **Total built-in themes** | **20** | **18** | |

### Same as upstream
- The abstract `Theme` / `DictionaryTheme` model and live runtime switching.
- Theme visuals for Aero, Expression and Metro (silhouettes deliberately untouched).
- The `{avalonDox:VsTheme}` markup extension concept.
- The VS2013/VS20xx color palettes.

### Different in NTLDR2
- **All 18 themes are 100 % frozen.** Every brush and geometry is frozen, enforced by `ThemeFreezeComplianceTests`. This is documented as a breaking change in [`breaking-changes.md`](documentation/migration/breaking-changes.md).
- **Square corners and roomier spacing** (`CornerRadius="0"`, more padding) on VisualStudio2010-Blue, VS2013, VS2015, VS2022 and VS2026.
- **Expression fixes:**
  - The auto-hide header context menu works again (`DropDownControlArea`).
  - `Model.ShowHeader` is honored.
- **VisualStudio2010-Blue fixes:**
  - The document pane no longer floods its background with the focus color.
  - Dark stipple no longer bleeds through tool panels in any host mode (docked, floating, auto-hide, toggle).
- **`VsThemeExtension` hardening:**
  - Falls back to the `AppDomain` base directory and returns null in design mode.
  - Accepts `.json` input.
  - Adds `Name` and `BasePalette` properties.
- **Type2Hybrid palette fixes:**
  - Exactly one merged dictionary.
  - `ControlAccentColorKey` and 13 frozen `MenuKeys` brushes.
  - Dead Menu XAML removed.
- **Theme history** is recorded in [`29NOV2026_Themes_Changelog.md`](source/Components/29NOV2026_Themes_Changelog.md) and [`5DEC2026_Themes_Changelog.md`](source/Components/5DEC2026_Themes_Changelog.md).

---

## 7. MVVM, DI and Caliburn.Micro

| Aspect | Upstream | Fork | Same? |
| :--- | :--- | :--- | :---: |
| `AvalonDox.Mvvm` (`IDockLayoutService`, `DockLayout`, `DockableBase`, `ToolboxBase`, `SideToggleManager`) | Present | Present, source unchanged | ✅ |
| `AvalonDox.DependencyInjection` (`AddDockLayoutService(dock => …)`) | Present, M.E.DI.Abstractions `10.0.12` | Same API; M.E.DI and Abstractions locked to `[2.1.1]` | ✅ API / ❌ deps |
| `AvalonDox.Mvvm.CommunityToolkit` | Shipped package (`CommunityToolkit.Mvvm 8.4.0`) | **Removed, and the fork's guidelines forbid reintroducing it** | ❌ |
| Caliburn.Micro | `CaliburnDockTestApp` only (`4.0.136-rc`, not in the solution) | **First-class:** `6.0.15-beta` in `AvalonDoxCodeApp`, `CaliburnDockTestApp` and `ExperimentalTestApp`, all in the solution | ❌ |
| Caliburn.Micro integration library ("BCIL") | n/a | Planned, then **officially cancelled**; apps use small app-owned glue code instead | n/a |

---

## 8. Sample applications

| Sample | Upstream | Fork | Similarity |
| :--- | :--- | :--- | ---: |
| `TestApp` (Xceed-era, target of the FlaUI tests) | `net10/11-windows; net48`, `ArcDarkTheme` | `net48`, `VS2022DarkTheme` | **95.2 %** |
| `AvalonDoxCodeApp` (VS Code-style showcase) | CommunityToolkit.Mvvm + M.E.DI 10, `net10/11-windows` | **Caliburn.Micro 6** (`SimpleContainer`, `ShellViewModel`, convention-paired views), `net48` | 54.9 % |
| `CaliburnDockTestApp` | Caliburn 4.0 rc, `net9.0-windows; net48`, not in the solution | Caliburn 6, `net48`, in the solution, Iterations 1–10 modernization | 36.9 % |
| `MVVMTestApp` → **`FrameWorklessMVVMTestApp`** | Basic MVVM sample | Renamed and rewritten as a pure-BCL, framework-free reference | ≈ 0 % (rewrite) |
| `ExperimentalTestApp` | — | **New** (Caliburn 6 + `DockLayout`) | fork only |
| `MLibTest` (+ components) | Present | **Deleted** | — |
| `VS2013Test` | Present | **Deleted** | — |
| `WinFormsTestApp` | Present | **Deleted** | — |
| `AvalonDocPanelMemoryLeaks` | Present | **Deleted** | — |
| `ThemeSuperTestApp` | — | Added, then moved to the separate [NTLDR2/AvalonDox.Diagnostics](https://github.com/NTLDR2/AvalonDox.Diagnostics) repository | not in either tree |

---

## 9. Tests

| Aspect | Upstream | Fork |
| :--- | :--- | :--- |
| Framework | NUnit **4.6.1** + FlaUI 5 | NUnit **4.3.2** (pinned so the code compiles with C# 12) + FlaUI 5 |
| Test attributes (`[Test]`, `[TestCase]`, …) | 551 | **639** |
| Tests executed in a full run | not measured here | **713** (621 unit/STA + 92 FlaUI) via [`Run-AllTests-Admin.ps1`](Run-AllTests-Admin.ps1) |
| Test files | 88 | 102 (17 added, 3 deleted, 25 modified) |
| Removed suites | — | `CommunityToolkitMvvmTests`, `JsonLayoutSerializerTests`, `SerializerParityTests` |
| New suites | — | `ComponentDependencyAuditTests` (PE manifests, zero OOB, `.nupkg` SHA-256, CRLF, fork URLs, never push to nuget.org), `ThemeFreezeComplianceTests`, `ThemeHostDictionaryTests`, `ThemeNamingTests`, `DictionaryThemeTests`, `VsThemeExtensionTests`, `ExpressionThemeTemplateTests`, `VisualStudio2010Blue*TemplateTests` (pixel-verified), `ThemeXmlnsAndPackResourceTests`, `ToggleDockDragOverlayRenderTests`, `XmlLayoutDtoMapperRoundTripTests`, `MvvmBaseClassTests`, `AvalonDoxCodeAppTests`, `CaliburnDockTestAppTests`, `FrameWorklessMVVMTestAppTests` |
| Test infrastructure | `TestHost` / `ThreadExecutor` | Adds `AssemblyTestHostTearDown` (fixes the NUnit child-`AppDomain` unload timeout); STA threads run as background threads; FlaUI helpers hardened |

---

## 10. Upstream sync status

| Upstream commit | Description | Fork commit | Status |
| :--- | :--- | :--- | :---: |
| `1ccb3f0` (M. Pondo, 1 Dec 2026) | *Fix auto-hide pane staying open at display scales above 100 %.* `IsWin32MouseOver` compared physical pixels with DIPs (`LayoutAutoHideWindowControl.cs`, +9 / −3) | `c54bb5a` (signed `git cherry-pick -x`, 5 Dec 2026) | ✅ Integrated |

> [!NOTE]
> The fork now contains every commit on upstream `master`; `git cherry -v HEAD Dirkster99/master` reports `1ccb3f0` as already applied (`-`).
>
> - The cherry-pick merged automatically with **no conflicts**.
> - `LayoutAutoHideWindowControl.cs` now differs from upstream by only the fork's one `.Frozen()` line.
> - Verification after the commit: `dotnet build source/AvalonDox.sln -c Release --warnaserror` gave 0 warnings and 0 errors, and **621 / 621** `Category!=FlaUI` unit and STA tests passed.

There are also open upstream branches (`feature/custom-navigator`, `librewpf`, and dependabot bumps such as NUnit 5, M.E.DI.Abstractions 11, NetAnalyzers 11 and Sonar 10.37). These are not part of upstream `master`, so the fork's version locks deliberately diverge from them.

---

## 11. Docs, CI and AI tooling

| Aspect | Upstream | Fork |
| :--- | :--- | :--- |
| Docs site | `docs/` (48 files, Jekyll) | `documentation/` (50 files). It mirrors upstream's page layout and adds `api-reference/core-and-mvvm.md`, `api-reference/toggle-docking-manager.md` and `guides/caliburn-micro.md`; drops `themes/arc.md`; renames `themes/vs2010.md` → `visualstudio2010-blue.md`. Content is largely rewritten (2.4 % line similarity) and labels which changes are upstream and which are fork-only. |
| `README.md` | Upstream product readme | Rewritten for the fork's mission (43 % similar) |
| `AGENTS.md` | 66 lines | 205 lines: v4→v5 guardrails, scope gates for samples, STA/FlaUI rules |
| New root documents | — | [`REPO_MAP.md`](REPO_MAP.md), [`ROADMAP.md`](ROADMAP.md) (Phases 2–6), [`KNOWN_ISSUES.md`](KNOWN_ISSUES.md) (KI-001), [`SLOC_Report.md`](SLOC_Report.md), `NuGet.Config`, `.gitattributes`, root `.editorconfig` |
| AI skills (`.agents/skills/`) | — | `avalondox-internals`, `caliburn-micro-internals`, `somaframe-reference`, `theme-super-test-bridge` |
| `ci.yml` | Builds; runs unit tests for all test TFMs, plus FlaUI tests on `net10.0-windows` and `net11.0-windows` | `contents: read`, `--no-build` test and pack steps, validates `dotnet pack` of `Components.slnf` on every push |
| `release.yml` | nuget.org OIDC login, `dotnet nuget push` / `delete` | **All nuget.org steps removed.** Runs only on `v*` tags (assets attached to GitHub Releases) or a dry-run `workflow_dispatch` |
| `dependabot.yml` | Weekly NuGet and GitHub Actions updates | Ignore rules protect the `[2.1.1]` M.E.DI lock |
| `.idea/` | Present | Removed |

---

## 12. Timeline of the 21 NTLDR2 commits

```mermaid
flowchart LR
    A["25 Nov Docs, AGENTS.md, remove System.Text.Json"] --> B["26 Nov README, ROADMAP, net48 consolidation, CaliburnDockTestApp 1-7"]
    B --> C["27 Nov Zero-JSON VS themes, remove Arc, Type1/2/3 split, NTLDR2 xmlns"]
    C --> D["28-29 Nov Freeze all themes, P1 fixes, drop CommunityToolkit, CodeApp on Caliburn 6"]
    D --> E["3 Dec Serializer hardening, M.E.DI 2.1.1 lock, cancel BCIL"]
    E --> F["4-5 Dec CI/NuGet safety, CRLF, 713/713 tests, VS2010-Blue fixes"]
```

| # | Date | Commit | Area | Summary |
| ---: | :--- | :--- | :--- | :--- |
| 1 | 2026-11-25 | `bc194c2` | Docs | Add the v5 docs, `AGENTS.md`, `REPO_MAP.md`, `SLOC_Report.md` |
| 2 | 2026-11-25 | `d0135f0` | Build | Remove `System.Text.Json` modules (`Serializer.Json`, `Themes.VS`, `Themes.VS2013`, `VS2013Test`); add the internals skill |
| 3 | 2026-11-26 | `a5a3d85` | Docs | Rewrite `README.md` for the fork; add `ROADMAP.md` |
| 4 | 2026-11-26 | `61d43c7` | Docs | Rename the docs site to `documentation/`; label fork vs. upstream scope |
| 5 | 2026-11-26 | `78e5157` | Docs | Phase 5 `AvalonDox` rebranding plan |
| 6 | 2026-11-26 | `f50d3bc` | Build | Consolidate TFMs; add `ExperimentalTestApp`; restore `CaliburnDockTestApp` |
| 7 | 2026-11-26 | `ca67838` | Samples | `CaliburnDockTestApp` Iterations 1–7 (Caliburn 6.0.15-beta); repo-wide `net48` |
| 8 | 2026-11-27 | `f0d22db` | Themes | Restore the VS/VS2013 themes without JSON (pure-C# parser); add `ThemeSuperTestApp` |
| 9 | 2026-11-27 | `5276ac6` | Themes | AgentBridge skill and STA bridge tests |
| 10 | 2026-11-27 | `31859d3` | Themes | Remove Arc; split into Type1Legacy/Type2Hybrid/Type3New; switch the XAML namespace to NTLDR2 |
| 11 | 2026-11-28 | `2c4990e` | Samples | `CaliburnDockTestApp` Iterations 8–10 and its STA test suite |
| 12 | 2026-11-28 | `8080300` | Samples | `MVVMTestApp` → `FrameWorklessMVVMTestApp`; delete `WinFormsTestApp` |
| 13 | 2026-11-28 | `c2f2d13` | Themes | Freeze all 18 themes (`ThemeFreezeComplianceTests`) |
| 14 | 2026-11-29 | `00f0a7a` | Themes | Hard-rename `VisualStudio2010-Blue`; fixes P1 #1–#5; square-corner cosmetics |
| 15 | 2026-11-29 | `9cccd0b` | MVVM/Samples | Remove CommunityToolkit; M.E.DI → 2.1.1; `AvalonDoxCodeApp` → Caliburn 6; prune `MLibTest` and `AvalonDocPanelMemoryLeaks` |
| 16 | 2026-12-03 | `238d29d` | Serializer | Deterministic round-trips, `ParkInHidden`, `CollectGarbage` pruning |
| 17 | 2026-12-03 | `9d5466d` | Build/DI | Lock M.E.DI `[2.1.1]` via a vendored feed; `ComponentDependencyAuditTests` |
| 18 | 2026-12-03 | `2325e65` | Docs/Skills | Mark Phase 2 complete; cancel Phase 3 (BCIL); add the Caliburn and SOMAFRAME skills |
| 19 | 2026-12-04 | `918c212` | CI/Build | Remove the nuget.org push steps (so the fork can never publish `Dirkster.AvalonDock*`); vendoring hygiene; `Components.slnf`; CRLF; KI-001 |
| 20 | 2026-12-05 | `2d867a5` | Tests | `Run-AllTests-Admin.ps1`; fix 3 FlaUI failures (713/713 pass); fix the NUnit `AppDomain` unload |
| 21 | 2026-12-05 | `e5e3796` | Themes | VisualStudio2010-Blue pane fixes; move `ThemeSuperTestApp` to `AvalonDox.Diagnostics` |

---

## 13. Methodology

1. **Baseline:** `git fetch Dirkster99`. Upstream is `Dirkster99/master` (`1ccb3f0`). The merge base with the fork is `b706128`, as stated.
2. **Text inventory:** line counts per file come from `git grep -I -c -e '^' <rev>`. Binary files (158 `.png`, 7 `.snk`, 3 `.gz`, 2 `.nupkg` among the changed files) count toward file-level metrics only.
3. **Changed lines:** `git diff --numstat -z -M -w Dirkster99/master HEAD`. `-M` pairs renamed files so that moved code counts as shared. `-w` ignores whitespace and CRLF-only differences, which matters because of the repo-wide CRLF normalization in `918c212`. The raw figure (no `-w`) is reported alongside.
4. **Line similarity (Dice coefficient):**

   $$S = \frac{(U - D) + (F - A)}{U + F}$$

   where *U* and *F* are the upstream and fork line totals, *D* is the number of upstream lines removed, and *A* is the number of fork lines added. Overall: *(133,883 − 31,128) + (136,217 − 33,459) = 205,513* shared, divided by *270,100* total, gives **76.1 %**.
5. **File-level similarity:** 2 × (identical-content files) ÷ (upstream files + fork files) = 2 × 495 ÷ (900 + 865) = **56.1 %**. A file counts as identical if it is untouched, renamed without edits, or changed only in whitespace or line endings.
6. **Limitations:**
   - A file that is moved *and* changed by more than 50 % is counted as delete + add. This is why the docs site (largely rewritten) and `FrameWorklessMVVMTestApp` (rewritten) show close to 0 % similarity.
   - Line similarity ignores semantics. A one-line namespace change, such as the XAML namespace in `AssemblyInfo.cs`, has a large compatibility impact but a tiny line count.

---

## 14. Appendix: per-directory statistics

Share of changed files by directory (`git diff --dirstat=files,2` from the fork point to the fork's `HEAD`):

| Directory | Share of changed files |
| :--- | ---: |
| `source/Components/` (theme moves, root docs) | 9.1 % |
| `source/AutomationTest/AvalonDoxTest/` | 6.9 % |
| `documentation/` | 6.3 % |
| `source/` (other) | 5.8 % |
| `docs/` (removed) | 5.7 % |
| `source/Components/AvalonDox.Themes.Type3New/` | 5.1 % |
| `source/ExperimentalTestApp/` (+ `Views/` 3.1 %) | 4.8 % |
| `source/MLibTest/MLibTest/` (removed; + sub-components ~7 %) | 4.4 % |
| `source/VS2013Test/` (removed) | 4.4 % |
| `source/FrameWorklessMVVMTestApp/` (+ `Services/` 2.0 %) | 4.0 % |
| `source/CaliburnDockTestApp/` | 3.7 % |
| `source/Components/AvalonDox.Themes.Type1Legacy/` | 3.5 % |
| `source/MVVMTestApp/` (renamed away) | 2.9 % |
| `source/AvalonDoxCodeApp/` (+ `Views/` 2.9 %) | 2.6 % |
| `source/Components/AvalonDox.Themes.Type2Hybrid/` | 2.4 % |
| `source/Components/AvalonDox/Controls/` | 2.4 % |
| `source/Components/AvalonDox.Themes.Arc/` (removed) | 2.3 % |
| `source/Components/AvalonDox.Core/Serialization/Dto/` (CRLF/EOL repair) | 2.1 % |
| `source/Components/AvalonDox/` | 2.0 % |

Per-sample line similarity (whitespace-insensitive):

| Path | Upstream lines | Fork lines | Similarity |
| :--- | ---: | ---: | ---: |
| `LICENSE`, `source/CodeMaid.config`, `source/CodeMetricsConfig.txt`, `source/.editorconfig` | — | — | ~100 % |
| `source/TestApp` | 980 | 983 | 95.2 % |
| `.gitignore` | 34 | 43 | 88.3 % |
| `source/AvalonDox.sln` | 319 | 244 | 70.3 % |
| `.github/` | 364 | 272 | 68.2 % |
| `source/Directory.Build.props` | 64 | 88 | 65.8 % |
| `source/CleanAll.bat` | 119 | 111 | 57.4 % |
| `source/AvalonDoxCodeApp` | 2,802 | 3,690 | 54.9 % |
| `README.md` | 489 | 553 | 43.0 % |
| `CONTRIBUTING.md` | 49 | 49 | 40.8 % |
| `source/CaliburnDockTestApp` | 650 | 1,315 | 36.9 % |
| `AGENTS.md` | 66 | 205 | 19.2 % |
| `source/MVVMTestApp` → `FrameWorklessMVVMTestApp` | 1,159 | 4,053 | ≈ 0 % (rewrite) |
| `source/MLibTest`, `VS2013Test`, `WinFormsTestApp`, `AvalonDocPanelMemoryLeaks`, `.idea` | 11,578 | 0 | 0 % (deleted) |
| `source/ExperimentalTestApp`, `source/vendor`, `.agents`, root docs/scripts | 0 | 6,000+ | fork only |
