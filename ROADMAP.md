# Roadmap — NTLDR2/AvalonDox Fork

This document tracks the engineering roadmap for **[NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox)** (forked from [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock)), covering completed foundation work, `.NET Framework 4.8` transitive-dependency hardening, the **officially cancelled** Phase 3 **Caliburn.Micro** Base Class & Integration Library (BCIL) evaluation, sample application modernization, completed fork rebranding from **`AvalonDock` to `AvalonDox`** to eliminate NuGet, CLR Fusion, and NGEN naming collisions, and final release-time vendoring into **[NTLDR2/SomaFrameQD](https://github.com/NTLDR2/SomaFrameQD)**.

---

## Milestone Overview

```mermaid
flowchart LR
    M1["Phase 1: Zero System.Text.Json & v5 Docs (Completed)"] --> M2["Phase 2: net48 Hardening & Dependency Lock (Completed)"]
    M2 --> M3["Phase 3: Caliburn.Micro BCIL Suite (Cancelled)"]
    M3 --> M4["Phase 4: Sample Modernization (Completed)"]
    M4 --> M5["Phase 5: Rebrand to AvalonDox (Completed)"]
    M5 --> M6["Phase 6: SomaFrameQD Vendoring (Release Time)"]
```

| Phase | Focus Area | Status |
|:------|:-----------|:-------|
| **Phase 1** | Elimination of `System.Text.Json` (`Serializer.Json` removed; `Themes.VS` & `Themes.VS2013` refactored to pure zero-dependency C#), **43-page** `documentation/` site (`Test-Docs.ps1 -Strict`), `AGENTS.md`, and `avalondox-internals` AI skill | **Completed** |
| **Phase 2** | `.NET Framework 4.8` transitive-dependency audit, zero-OOB PE manifest/csproj guardrails, and deterministic XML DTO layout persistence verification | **Completed** (`CommunityToolkit` removed; `AvalonDox.DependencyInjection` locked at `2.1.1` + `ComponentDependencyAuditTests`; deterministic DTO/XML round-trip fixes + `XmlLayoutDtoMapperRoundTripTests`) |
| **Phase 3** | Design & implementation of the **Caliburn.Micro** Base Class & Integration Library (BCIL) suite (`AvalonDox.Mvvm.CaliburnMicro*`) | **CANCELLED** (Too complex at this time and therefore too risky to implement — **no BCIL in upcoming release**) |
| **Phase 4** | Modernize dated sample applications—starting with `source/ExperimentalTestApp`, `ThemeSuperTestApp` *(now extracted to [NTLDR2/AvalonDox.Diagnostics](https://github.com/NTLDR2/AvalonDox.Diagnostics))*, and extending across `source/*Test*` / `AvalonDoxCodeApp` | **Completed** (`ExperimentalTestApp`, `CaliburnDockTestApp`, `FrameWorklessMVVMTestApp`, `AvalonDoxCodeApp`, & `ThemeSuperTestApp` → `AvalonDox.Diagnostics` — done; legacy samples pruned) |
| **Phase 5** | Full fork rebranding (**`AvalonDock` → `AvalonDox`**) across NuGet `<PackageId>`s, assembly names, RSA-2048 strong-name key, NGEN readiness, WPF `pack://` URIs, namespaces, `.snupkg`/`ATTRIBUTION.md` packaging, docs, skills, and CI workflows | **Completed** (`AvalonDox*` 1:1 identity, `AvalonDox.snk` `PublicKeyToken=8450d0a5e6bfe430`, 32/64-bit `ngen.exe` verified, exclusive `NTLDR2/AvalonDox` XAML URI, `.nupkg` + `.snupkg` + `ATTRIBUTION.md`) |
| **Phase 6** | Post-rebrand vendored integration into [NTLDR2/SomaFrameQD](https://github.com/NTLDR2/SomaFrameQD) *(hermetic MSBuild/CPM/EditorConfig isolation & `AvalonDox.Components.slnf` pre-staged; host cutover circa release time)* | **Prep Done / Release Time** |

---

## Non-Negotiable Architectural Guardrails

Every roadmap item in this fork is governed by five permanent constraints:

1. **Zero `System.Text.Json` (Permanent Ban):** No library, bridge package, sample, or test project may directly or transitively reference `System.Text.Json`. Any candidate third-party NuGet dependency must have its `net48` and `netstandard2.0` dependency graph audited before adoption to prevent `System.Memory` / `System.Buffers` / `System.Runtime.CompilerServices.Unsafe` / `Microsoft.Bcl.AsyncInterfaces` DLL hell.
2. **Strict `.NET Framework 4.8` & WPF Desktop Target:** Every WPF feature, theme dictionary, multi-window mode (`LayoutFloatingWindowControl` and `DetachedAnchorableWindow`), sample application, and STA/FlaUI regression test targets `net48` exclusively (Windows 7 SP1 64-bit through Windows 11) and must compile cleanly (`--warnaserror`), paired with `netstandard2.0` UI-agnostic libraries.
3. **Strict `netstandard2.0` UI-Agnostic Boundary:** UI-free ViewModel and service libraries (`AvalonDox.Core`, `AvalonDox.Mvvm`, `AvalonDox.DependencyInjection`, and `AvalonDox.Serializer.Xml`) must remain pure `netstandard2.0` with zero `System.Windows.*` references.
4. **Framework-First Caliburn.Micro Philosophy & Zero `CommunityToolkit.Mvvm` Pollution:** `Caliburn.Micro` (`6.0.15-beta`) is a full-featured, opinionated MVVM application framework owning screen lifecycles (`IActivate`, `IDeactivate`, `IGuardClose`), hierarchical composition (`Conductor<T>`), conventions (`ViewLocator`, `ViewModelBinder`, `ActionMessage`, `Can*` guards), `IViewAware`, `IResult` coroutines, `IEventAggregator`, and `BootstrapperBase`/`IoC`. By contrast, `CommunityToolkit.Mvvm` is a thin, unopinionated property/command helper library. Upstream's `AvalonDox.Mvvm.CommunityToolkit` is permanently removed for **both** architectural divergence and `net48` OOB dependency hygiene—never consult, imitate, or import `CommunityToolkit.Mvvm` concepts when designing or implementing Caliburn.Micro integrations.
5. **Inside-Out AI-Readable Documentation & Skills:** Architectural changes must keep `documentation/`, [AGENTS.md](AGENTS.md), and the workspace skills under `.agents/skills/` ([avalondox-internals](.agents/skills/avalondox-internals/SKILL.md), [caliburn-micro-internals](.agents/skills/caliburn-micro-internals/SKILL.md), [somaframe-reference](.agents/skills/somaframe-reference/SKILL.md), and [theme-super-test-bridge](.agents/skills/theme-super-test-bridge/SKILL.md)) synchronized so AI coding agents always operate from ground-truth invariants.

---

## Phase 2: `net48` Hardening & Transitive-Dependency Lock

Hardens all shipped `source/Components/*` libraries and automated tests on `.NET Framework 4.8` (Windows 7 SP1 64-bit through Windows 11) with zero transitive out-of-band BCL bloat and deterministic XML layout persistence.

### Planned Tasks
- **`net48` Zero-Transitive-Bloat Audit & `2.1.1` Lock *(Completed)*:**
  - `AvalonDox`, `AvalonDox.Core`, `AvalonDox.Mvvm`, `AvalonDox.Serializer.Xml`, and all 3 `AvalonDox.Themes.*` category libraries (`Type1Legacy`, `Type2Hybrid`, `Type3New`) compile on `net48` with **zero** external NuGet runtime dependencies (only inbox `.NET Framework 4.8` BCL + WPF assemblies).
  - Upstream's `AvalonDox.Mvvm.CommunityToolkit` has been **surgically removed**, and `AvalonDox.DependencyInjection` is strictly locked (`[2.1.1]`) on both `Microsoft.Extensions.DependencyInjection` and `Microsoft.Extensions.DependencyInjection.Abstractions` — backed by vendored immutable `.nupkg` archives in `source/vendor/nuget/`, `<packageSourceMapping>` in root `NuGet.Config`, SHA-256 verification in `ComponentDependencyAuditTests`, and `.github/dependabot.yml` — guaranteeing **zero** Microsoft out-of-band BCL packages (`System.Memory`, `System.Buffers`, `System.Runtime.CompilerServices.Unsafe`, `Microsoft.Bcl.AsyncInterfaces`) and **zero** `.exe.config` `<bindingRedirect>` entries across all 8 component packages and all sample applications on `net48`.
- **Deterministic Layout Persistence Verification *(Completed)*:**
  - Hardened `LayoutDtoMapper`, `LayoutDocumentPane.IndexOf`, `LayoutRoot.RestoreLastFocusedDocument`, `LayoutRoot.CollectGarbage` (empty `LayoutDocumentPaneGroup` & zombie `LayoutDocumentFloatingWindow` pruning), and `ISerializableLayoutAnchorable.ParkInHidden` (`UnresolvedContentHandling.Hide`), locked down by 3-pass XML idempotency, multi-tab selection, floating/detached window policy, culture-invariance, and `ToggleDockingManager` 6-zone round-trip suites in `XmlLayoutDtoMapperRoundTripTests`.

---

## Phase 3: Caliburn.Micro Base Class & Integration Library Suite — CANCELLED

> [!IMPORTANT]
> **Status: Officially CANCELLED — No BCIL Will Be Implemented in the Upcoming Release.**
>
> Design and implementation of the proposed **Caliburn.Micro** Base Class & Integration Library (BCIL) suite (`AvalonDox.Mvvm.CaliburnMicro*`) is **officially cancelled**. Attempting to package a general-purpose BCIL suite across strict `netstandard2.0` / `net48` WPF / IDE boundaries proved too complicated at this time—and if an abstraction layer is too complicated to understand cleanly, it is too risky to implement and ship. Earlier spec-planning notes have been moved outside this repository.

### How Applications Integrate Caliburn.Micro Without a BCIL

This fork continues to treat **[Caliburn.Micro](https://github.com/NTLDR2/Caliburn.Micro) (`6.0.15-beta`)** as its first-class MVVM application framework on `.NET Framework 4.8` + WPF alongside zero-dependency **`AvalonDox.Mvvm`** (`DockableBase`, `ToolboxBase`, `DockBase`, `Document`, `Tool`, `DockLayoutService`, `SideToggleManager`). Rather than depending on a complex intermediate BCIL package, host applications wire a small, transparent, application-owned glue layer directly—proven and documented in:

- **[Caliburn.Micro Integration Guide](documentation/guides/caliburn-micro.md)** — Step-by-step guide covering `BootstrapperBase` + `SimpleContainer`, `IDockable.Title` ↔ `Screen.DisplayName`, explicit `bool IDockable.IsActive`, tool-filtered `Conductor<T>.Collection.OneActive` focus, FIFO async `DocumentClosing` → `IConductor.CloseItemAsync` (`CanCloseAsync`), implicit `<DataTemplate>` view resolution across `DetachedAnchorableWindow`, and `XmlLayoutSerializer` persistence.
- **Reference Sample Applications:** `source/ExperimentalTestApp` (`Boilerplate/` + `Docking/`), `source/CaliburnDockTestApp`, `source/AvalonDoxCodeApp`, and standalone `ThemeSuperTestApp` ([NTLDR2/AvalonDox.Diagnostics](https://github.com/NTLDR2/AvalonDox.Diagnostics)).
- **Workspace AI Skills:** [caliburn-micro-internals](.agents/skills/caliburn-micro-internals/SKILL.md) (`C:\SOFTDEV\Caliburn.Micro`) and [somaframe-reference](.agents/skills/somaframe-reference/SKILL.md) (`C:\SOFTDEV\SomaFrameQD-research` read-only workbench patterns).

---

## Phase 4: Sample Applications Audit & Modernization (`ExperimentalTestApp` & Sibling Samples)

> [!IMPORTANT]
> **Audit Note:** Several sample applications under `source/` predate the full AvalonDox v5 architecture and carry dated target frameworks, pre-release packages, or legacy v4 binding boilerplate. Updating them—starting with **`source/ExperimentalTestApp`**—is an explicit roadmap priority.

### 1. Add `source/ExperimentalTestApp` & Modernize `source/CaliburnDockTestApp` *(Completed — NTLDR2 Fork v5.1.0)*
Two complementary **Caliburn.Micro 6.0.15-beta** (`SimpleContainer`, zero `System.Text.Json`) + **AvalonDox v5.1.0** (`net48`) samples now live in `source/AvalonDox.sln`:
- **`source/ExperimentalTestApp` (Mode-A `DockLayout` + `IDockLayoutService` Reference):**
  - **Stack:** classic `DockingManager` driven by `DockLayout` + `IDockLayoutService` (`AvalonDox.Mvvm`), Caliburn.Micro **6.0.15-beta** (NuGet build of upstream commit `83e93b34`, part of the [NTLDR2/Caliburn.Micro](https://github.com/NTLDR2/Caliburn.Micro) history — zero `System.Text.Json`), `SimpleContainer`, `net48`, VisualStudio2010-Blue default theme with runtime switching across all 3 theme category packages (18 built-in themes).
  - **Patterns:** sample-internal `IDockable`/`IToolbox` boilerplate on Caliburn.Micro `Screen`s, a conductor synchronized with the layout service, every AvalonDox document close routed through `CanCloseAsync` (serialized Save/Discard/Cancel prompts), 6-zone tool placement on the classic manager, `IToolbox.IsOpen`/`Shortcut` honoured, `IEventAggregator` decoupling, Caliburn.Micro actions instead of `ICommand`, `XmlLayoutSerializer` save/load/reset with auto-save on exit.
  - **Docs:** `source/ExperimentalTestApp/README.md` and `documentation/guides/caliburn-micro.md`.
- **`source/CaliburnDockTestApp` (Mode-B `DocumentsSource` vs. `TabControl` Side-by-Side Sync Harness):**
  - **Modernized across Iterations `1`–`10`** (tracked in `source/CaliburnDockTestApp/README.md` and `source/CaliburnDockTestApp/99_CaliburnDockTestApp-Updated-Technicals-and-Applied-Fixes.md`): singular `net48` (`Microsoft.NET.Sdk`), upgraded from `4.0.136-rc` to **Caliburn.Micro 6.0.15-beta**, `SimpleContainer` (`Singleton` shell/services + `PerRequest` ViewModels with auto-synthesized `Func<T>` factories), pure `x:Name` conventions (`*Async` suffix stripping + automatic `Window.Title` ↔ `DisplayName` binding), radio-exclusive `_Window` menu checkmark (`ActiveDocumentConverter`), `cal:View.Context="TabControl"` dual-host `ViewAware` isolation, `DocumentCloseBehavior` + system-default modal `ConfirmCloseView` (`ShowDialogAsync`, `0` `RelayCommand`/`ICommand` or `MessageBox.Show`), canonical `https://github.com/NTLDR2/AvalonDox` XAML namespace, `Model.Id` → `ContentId` + teardown-safe `{Binding Title}`, added to `source/AvalonDox.sln` and covered by `CaliburnDockTestAppTests` in `AvalonDoxTest`.

### 2. `ThemeSuperTestApp` — Extracted to [NTLDR2/AvalonDox.Diagnostics](https://github.com/NTLDR2/AvalonDox.Diagnostics) *(Completed — NTLDR2 Fork v5.1.0)*
Built on the same modernized `.NET Framework 4.8` (`net48`) + **Caliburn.Micro 6.0.15-beta** (`SimpleContainer`, `Conductor`, actions, `IEventAggregator`) + classic `DockingManager` (`DockLayout` + `IDockLayoutService`) foundation with **zero `System.Text.Json`** (moved out of `source/` into the dedicated sibling repository `C:\SOFTDEV\AvalonDox.Diagnostics` / [NTLDR2/AvalonDox.Diagnostics](https://github.com/NTLDR2/AvalonDox.Diagnostics)):
- **18-Theme Live Switcher & OS/DWM Detector:** Switches live across all 18 built-in themes (`Type3New` [VS 2015/2022/2026], `Type2Hybrid` [VS 2013], and `Type1Legacy` [VisualStudio2010-Blue, Expression, Metro, Aero, `GenericTheme`]) plus custom `.vstheme` / `.vstheme.gz` / pure-C# VS2026 `.json` overrides, paired with a pinned two-row header tracking Windows OS Dark/Light app & system modes, High-Contrast (`SystemParameters.HighContrast`), OS accent color, and Win32 DWM immersive dark title bars (`DWMWA_USE_IMMERSIVE_DARK_MODE`).
- **6 Diagnostic Toolboxes:** `1. Theme Architecture & Profiler` (`ThemeProfilerViewModel`, `Ctrl+Alt+P` — cold `.ctor` & 18-theme apply/render profiler + `[XmlnsDefinition]` audit), `2. Resource & Freezable Auditor` (`ResourceAuditorViewModel`, `Ctrl+Alt+R` — `ResourceDictionary` precedence inspector, unfrozen `Freezable` `!IsFrozen` detector & cross-theme `ResourceKeys` parity diff), `3. Multi-Window Dict Sharing` (`WindowSharingTrackerViewModel`, `Ctrl+Alt+W` — `RuntimeHelpers.GetHashCode` multi-window `ResourceDictionary` object-identity sharing tracker), `4. WPF XAML Binding & Resource Trace` (`WpfTraceListenerViewModel`, `Ctrl+Alt+T` — `PresentationTraceSources` listener), `5. Runtime .vstheme / JSON Loader` (`RuntimeThemeLoaderViewModel`, `Ctrl+Alt+L` — external `.vstheme`/`.vstheme.gz`/VS2026 `.json` loader & inline JSON override sandbox), and `6. Antigravity Live Bridge` (`AgentBridgeToolboxViewModel`, `Ctrl+Alt+A`).
- **Dual-Mode Screenshot Stitcher & Pure-XML Antigravity `AgentBridge`:** Captures both WPF `RenderTargetBitmap` and Win32 `PrintWindow` (`PW_RENDERFULLCONTENT`) DWM frames into stitched `latest-composite.png` + `latest-context.md` on `F12` or via a file-based XML `inbox/` → `outbox/` command loop (`heartbeat.xml` + 16 allow-listed verbs, documented in `.agents/skills/theme-super-test-bridge/SKILL.md` and tested in `ThemeSuperTestApp.Tests` inside `AvalonDox.Diagnostics`).

### 3. Modernize & Rename `source/FrameWorklessMVVMTestApp` — Pure-BCL Frameworkless Mode-B Reference *(Completed — NTLDR2 Fork v5.1.0)*
Modernized across Iterations `1`–`11.2` and renamed from `source/MVVMTestApp` to **`source/FrameWorklessMVVMTestApp`** (`AvalonDox.FrameWorklessMVVMTestApp`, singular `net48`, zero NuGet packages, zero `System.Text.Json`):
- **100% Frameworkless Pure-BCL Mode-B Architecture:** Demonstrates `DocumentsSource` + multi-tool `AnchorablesSource` (`FileStatsViewModel` + `RecentFilesToolViewModel`), 3-way lockstep synchronization (`Open Documents` active-blue `ListBox` ↔ `AvalonDox` tabs ↔ dynamic `0..N` `_Window` single-checkmark menu), `LayoutInitializer` 2-pane routing, `ActiveDocumentConverter` tool-focus filtering, pure-WPF `DocumentCloseSynchronizer` (`DocumentClosing` + `MainWindow.Closing`), `DocumentActivationSynchronizer`, and `AnchorableVisibilitySynchronizer` (`Hide()`/`Show()`/`DetachedAnchorableWindow`), `%LOCALAPPDATA%` `XmlLayoutSerializer` `Save`/`Load`/`Reset` with `ReattachMissingOpenDocuments()`, live switching across all 18 built-in themes (`VisualStudio2010-Blue` default), and strict OS/WPF system-default modal dialogs (`SaveChangesWindow`, `AboutWindow`).
- **Explicit Scope Gate & STA Regression Suite:** Guarded by `FrameWorklessMVVMTestAppTests` (`13` unit + off-screen STA tests in `AvalonDoxTest`) and explicit `[!CAUTION]` / AI scope-gate rules in `source/FrameWorklessMVVMTestApp/{README.md,AGENTS.md}` and root `AGENTS.md` (used **only** when explicitly going frameworkless or circumventing `Caliburn.Micro` for a unique feature or peculiar edge case).

### 4. Audit & Refresh Remaining Sample Projects in `source/`

| Sample Project | Current State Found in Audit | Planned Cleanup |
|:---------------|:-----------------------------|:----------------|
| **`AvalonDoxCodeApp`** | Flagship v5 `ToggleDockingManager` 6-zone IDE demo migrated to **`Caliburn.Micro 6.0.15-beta`** (`SimpleContainer` + `AvalonDox.Mvvm`, zero OOB BCL packages on `net48`) *(completed)* | Keep `AvalonDoxCodeAppTests` (`net48`) and `ToggleDock` FlaUI automation suite green |
| **`FrameWorklessMVVMTestApp`** | Pure-BCL frameworkless Mode-B `DocumentsSource` / `AnchorablesSource` + 18-theme + `XmlLayoutSerializer` reference on `net48` *(completed)* | Keep `FrameWorklessMVVMTestAppTests` (`net48`) green |
| **`WinFormsTestApp`** | Legacy WinForms `ElementHost` / `WindowsFormsHost` sample *(completely deleted)* | **Deleted** |
| **`MLibTest`** | Legacy 2018 `Dirkster.MLib` (`net40` / `packages.config`) theming harness *(completely deleted)* | **Deleted** (superseded by `ThemeSuperTestApp` in `AvalonDox.Diagnostics` & `ExperimentalTestApp`) |
| **`AvalonDocPanelMemoryLeaks`** | Legacy 2020 `Dirkster.AvalonDock 4.30.0` (`packages.config`) Issue `#171` repro harness *(completely deleted)* | **Deleted** (superseded by automated STA lifecycle & unload tests in `AvalonDoxTest`) |

---

## Phase 5: Rebranding & Identity Isolation (`AvalonDock` → `AvalonDox`) — Completed

### Why Rebranding Was Necessary

As this repository diverged architecturally from upstream [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock) (permanent `System.Text.Json` and `CommunityToolkit.Mvvm` elimination, 8-package component topology with 3-tier theme categories, `https://github.com/NTLDR2/AvalonDox` XAML namespace URI, and strict `.NET Framework 4.8` prioritization), retaining the legacy `AvalonDock` / `Dirkster.AvalonDock*` identity created three concrete technical conflicts:

<!-- docs-lint:allow reason="historical pre-cutover package identity" -->

1. **NuGet Package ID & Global Cache Collision:** Reusing `<PackageId>Dirkster.AvalonDock*</PackageId>` at `5.1.0` collided with upstream `5.1.0` in `%UserProfile%\.nuget\packages` and prevented standalone package identity isolation.
2. **`.NET Framework 4.8` CLR Assembly Fusion, GAC & NGEN Collision:** On `net48`, loading upstream `AvalonDock.dll` (`PublicKeyToken=3e4669d2f30244f4`) in the same `AppDomain` or Native Image Cache as a diverged fork compiled under the same assembly name and strong-name key collided at runtime.
3. **Global Default WPF XAML Namespace Ambiguity:** Mapping fork namespaces onto `http://schemas.microsoft.com/winfx/2006/xaml/presentation` caused `MC3004` / `XamlParseException` type-ambiguity crashes whenever upstream `AvalonDock.dll` was present in the same process.

<!-- docs-lint:end -->

### Shipped Brand & Package Identity: `AvalonDox` *(Completed)*

All 8 component libraries are rebranded to **`AvalonDox`** (with full `Ms-PL` §3(C) attribution and contributor credit in [ATTRIBUTION.md](ATTRIBUTION.md), [README.md](README.md), and every packed `.nupkg`):

<!-- docs-lint:allow reason="historical pre-cutover package identity" -->

| Legacy Pre-Cutover Identity | Shipped `AvalonDox` Identity (`v5.1.0`) |
|:----------------------------|:----------------------------------------|
| `Dirkster.AvalonDock` (`AvalonDock.dll`) | **`AvalonDox`** (`AvalonDox.dll`) |
| `Dirkster.AvalonDock.Core` | **`AvalonDox.Core`** (`AvalonDox.Core.dll`) |
| `Dirkster.AvalonDock.Mvvm` | **`AvalonDox.Mvvm`** (`AvalonDox.Mvvm.dll`) |
| `Dirkster.AvalonDock.DependencyInjection` | **`AvalonDox.DependencyInjection`** (`AvalonDox.DependencyInjection.dll`) |
| `Dirkster.AvalonDock.Serializer.Xml` | **`AvalonDox.Serializer.Xml`** (`AvalonDox.Serializer.Xml.dll`) |
| `Dirkster.AvalonDock.Themes.{Type1Legacy,Type2Hybrid,Type3New}` | **`AvalonDox.Themes.{Type1Legacy,Type2Hybrid,Type3New}`** |

<!-- docs-lint:end -->

### Completed Technical Cutover Summary (`IP-01`–`IP-04`)

1. **Solution, Project Directories & NuGet/Symbol Packaging (`source/Directory.Build.props`):**
   - Renamed `source/AvalonDox.sln`, `source/AvalonDox.Components.slnf`, `source/Components/AvalonDox*`, `source/AvalonDoxCodeApp`, and `source/AutomationTest/AvalonDoxTest` via `git mv`, regenerated all 19 `.sln`/project/TypeLib `[Guid]`s, and enabled `.snupkg` symbols + embedded `LICENSE`, `README.md`, and `ATTRIBUTION.md` (with standalone-vendoring path fallbacks).
2. **WPF `pack://application:,,,` Resource URIs & Embedded Manifest Prefixes:**
   - Updated all pack URIs to `/AvalonDox;component/...` and `/AvalonDox.Themes.*;component/...`, resource keys to `AvalonDox_*` / `AvalonDoxTheme*`, and embedded `.vstheme` / `.vstheme.gz` / `.json` manifest stream prefixes to `AvalonDox.Themes.Type3New.Resources.*` and `AvalonDox.Themes.Type2Hybrid.Resources.*`.
3. **C# Root Namespaces & Exclusive XAML `[XmlnsDefinition]` Isolation:**
   - Cut over C# namespaces to `AvalonDox.*` (`AddAvalonDox*` in `AvalonDox.DependencyInjection`) and registered `[assembly: XmlnsDefinition]` **exclusively** onto `https://github.com/NTLDR2/AvalonDox` (`[assembly: XmlnsPrefix(..., "avalonDox")]`), omitting both `NTLDR2/AvalonDock` and default WPF `presentation` `xmlns` mappings for 100% side-by-side `AppDomain` isolation.
4. **RSA-2048 Strong-Name Signing, `NeutralResourcesLanguage` & 32/64-bit NGEN Verification:**
   - Replaced legacy RSA-1024 `sn.snk` copies with one shared RSA-2048 keypair at `source/Components/AvalonDox.snk` (`PublicKeyToken=8450d0a5e6bfe430`), added `[assembly: NeutralResourcesLanguage("en-US", UltimateResourceFallbackLocation.MainAssembly)]` on `AvalonDox`, and verified zero-warning 32-bit and 64-bit `.NET Framework 4.8` `ngen.exe` native image compilation (`AssemblyIdentityAndNgenReadinessTests` + `.github/scripts/Test-NgenReadiness.ps1`).
5. **Zero-Breakage XML Layout Compatibility (`XmlLayoutSerializer`):**
   - Retained `[XmlRoot("LayoutRoot")]` and all 17 DTO XML element/attribute names in `AvalonDox.Core.Serialization.Dto` unchanged so saved `.xml` user layouts from `AvalonDock` v4.x and v5.x deserialize seamlessly in `AvalonDox`.
6. **CI/CD & GitHub Release Workflows (`.github/workflows/ci.yml`, `release.yml` & `docs.yml`):**
   - Updated workflow paths (`source/AvalonDox.sln`, `source/AvalonDox.Components.slnf`), `.nupkg` + `.snupkg` artifact validation (keeping automatic `nuget.org` publishing disabled), and GitHub Pages metadata (`baseurl: "/AvalonDox"` in `documentation/_config.yml`).
7. **Documentation, Strict Lint Gate, AI Skills & Zero-Residual Audit:**
   - Updated all **43** pages in `documentation/` (`Test-Docs.ps1 -Strict` `0` errors / `0` warnings), root Markdown docs, all 4 workspace skills (`.agents/skills/avalondox-internals`), and verified zero unapproved `AvalonDock` tokens via `.github/scripts/Invoke-AvalonDoxRebrand.ps1 -Stage AuditResiduals`.

---

## Phase 6: Downstream Consumer Cutover & Vendoring into `NTLDR2/SomaFrameQD` (Release Time)

With sample modernization (Phase 4) and the full **`AvalonDock` → `AvalonDox`** identity cutover (Phase 5) complete, two external sibling repositories consume the finalized 8-package `AvalonDox` suite:

### Planned & Completed External Consumer Updates
- **1. Sibling Diagnostics Repository (`C:\SOFTDEV\AvalonDox.Diagnostics` / `ThemeSuperTestApp`) *(Completed)*:**
  - Updated its component `<ProjectReference>`s to `$(AvalonDoxRepoRoot)source\Components\AvalonDox*` (`C:\SOFTDEV\AvalonDox\`), C# imports to `using AvalonDox*`, resource keys to `AvalonDox_*`, `DwmTitleBarMode.MatchActiveAvalonDoxTheme`, and XAML declarations/audits to exclusive `xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"`.
- **2. Host Workbench Vendoring (`NTLDR2/SomaFrameQD` — Release Time):**
  - Vendor `source/Components/AvalonDox*` (`source/AvalonDox.Components.slnf`, `source/Directory.Build.*`, `source/.editorconfig`, and `source/vendor/nuget/`).
- **Vendoring Topology & Parent-Directory MSBuild Isolation *(Completed Ahead of Release)*:**
  - `source/Directory.Build.props` sets `<ImportDirectoryPackagesProps>false</ImportDirectoryPackagesProps>` and `<ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>` (plus optional `<EnableAvalonDoxAnalyzers>` host opt-out and standalone-safe `LICENSE`/`README.md`/`ATTRIBUTION.md` fallbacks), paired with root-stopping `source/Directory.Build.targets`, `root = true` in `source/.editorconfig`, and project-scoped `<RestoreAdditionalProjectSources>` in `AvalonDox.DependencyInjection.csproj`, guarded by `ComponentDependencyAuditTests`.
- **Components-Only Build Surface *(Completed Ahead of Release)*:**
  - `source/AvalonDox.Components.slnf` filters `source/AvalonDox.sln` down to the 8 shipped `source/Components/*` projects (excluding sample applications and `FlaUI`/NUnit test harnesses) and is continuously exercised by `.github/workflows/ci.yml` and `.github/workflows/release.yml`.
- **Host Integration & Release Verification *(Release Time)*:**
  - Verify `AvalonDox` + all 18 themes, both multi-window modes (`LayoutFloatingWindowControl` and `DetachedAnchorableWindow`), XML layout persistence, and zero-`<bindingRedirect>` startup end-to-end inside `SomaFrameQD` on `.NET Framework 4.8`.
