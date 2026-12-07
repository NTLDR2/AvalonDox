# AvalonDox Repository Map

**Repository Root:** `C:\SOFTDEV\AvalonDox`  
**Solution Files:** `source/AvalonDox.sln` *(full 14-project solution)* & `source/AvalonDox.Components.slnf` *(8 component libraries only)*  
**Current Version Prefix:** `5.1.0` (`source/Directory.Build.props`)  
**Authoritative Documentation:** `documentation/` *(43-page Jekyll `just-the-docs` site for the `NTLDR2/AvalonDox` `v5.1.0` fork, gated by `.github/scripts/Test-Docs.ps1 -Strict`)*

> [!NOTE]
> **Documentation & Scope Attribution:** `documentation/` is the single source of truth deployed by `.github/workflows/docs.yml` (`source: ./documentation`). Migration and architecture pages explicitly distinguish upstream `Dirkster99/AvalonDock` (`v5.0.0`–`v5.1.0`) changes from `NTLDR2/AvalonDox` (`v5.1.0` fork) changes.

---

## 1. Top-Level Directory Layout

```text
AvalonDox/
├── .agents/
│   └── skills/
│       ├── avalondox-internals/
│       │   └── SKILL.md               # On-demand deep dive into AvalonDox v5 engine internals
│       ├── caliburn-micro-internals/
│       │   └── SKILL.md               # Local-first Caliburn.Micro 6.0-beta internals & net48 WPF seam guide
│       ├── somaframe-reference/
│       │   └── SKILL.md               # Read-only SOMAFRAME (Gemini fork) IDE reference & legacy-API firewall
│       └── theme-super-test-bridge/
│           └── SKILL.md               # Antigravity multimodal inspection & XML AgentBridge skill for ThemeSuperTestApp
├── .github/
│   ├── dependabot.yml                 # Automated dependency updates
│   ├── scripts/
│   │   ├── Invoke-AvalonDoxRebrand.ps1 # Deterministic 4-case rebrand & repo-wide zero-leak residual token audit (-Stage AuditResiduals)
│   │   ├── Test-Docs.ps1              # Strict 43-page documentation linter (-Strict & -FixGuardrails)
│   │   └── Test-NgenReadiness.ps1     # Strong-name, NeutralResourcesLanguage & 32/64-bit .NET Framework 4.8 ngen.exe verifier
│   └── workflows/
│       ├── ci.yml                     # Push (master/release/**) & PR build (--warnaserror) + Unit + FlaUI tests + dotnet pack validation
│       ├── release.yml                # Tag-only (v*) & dry-run release workflow: build, test, pack 8 .nupkg + 8 .snupkg artifacts & GitHub Release (zero nuget.org push)
│       └── docs.yml                   # GitHub Pages workflow: runs Test-Docs.ps1 -Strict (on documentation/** & source/Components/** PRs) + Jekyll deploy
├── documentation/                     # AUTHORITATIVE v5.1.0 fork documentation site (43 pages + screenshots)
│   ├── _config.yml                    # Jekyll / just-the-docs@v0.10.0 + Mermaid 10.9.1 + jekyll-relative-links configuration
│   ├── _includes/
│   │   └── mermaid_config.js          # Dark-mode Mermaid configuration
│   ├── _snippets/
│   │   └── fork-guardrails.md         # Canonical inlined Fork Guardrails block propagated via Test-Docs.ps1 -FixGuardrails
│   ├── Gemfile                        # github-pages Ruby gem bundle
│   ├── index.md                       # Home (nav_order: 1)
│   ├── getting-started/               # Installation, Quick Start, Building from Source (nav_order: 2)
│   ├── concepts/                      # Architecture, Layout Model, Docs/Anchorables, Floating Windows, Source Code Map (nav_order: 3)
│   ├── guides/                        # Caliburn.Micro, MVVM, ToggleDockingManager, Serialization, Theming, Custom Themes, DI (nav_order: 4)
│   ├── tutorials/                     # MVVM IDE, Layout Persistence, Styling & Theming, DI App (nav_order: 5)
│   ├── themes/                        # Gallery + VS, VS2013, VisualStudio2010-Blue, Expression, Metro, Aero (nav_order: 6)
│   ├── api-reference/                 # DockingManager, ToggleDockingManager, Layout, Controls, Events, Core/MVVM, Known Engine Quirks (nav_order: 7)
│   ├── migration/                     # v4 / Caliburn 4.x -> v5 Migration Checklist & Breaking Changes (nav_order: 8)
│   ├── fork-differences.md            # Consumer-scoped 8-library fork differences vs upstream Dirkster99/AvalonDock (nav_order: 9)
│   ├── contributing.md                # Contributor workflow, snippet compile rules & Test-Docs.ps1 gates (nav_order: 10)
│   └── images/                        # AvalonDoxCodeApp Dark/Light PNG screenshots
├── source/
│   ├── AvalonDox.sln                 # Master Visual Studio solution (14 projects; AvalonDox.Mvvm.CommunityToolkit, WinFormsTestApp deleted; ThemeSuperTestApp moved to NTLDR2/AvalonDox.Diagnostics)
│   ├── AvalonDox.Components.slnf     # Components-only solution filter (8 shipped library projects; zero samples or FlaUI/NUnit test deps)
│   ├── Directory.Build.props          # Centralized TFMs, VersionPrefix (5.1.0), hermetic CPM isolation, analyzers, TreatWarningsAsErrors
│   ├── Directory.Build.targets        # Root-stopping MSBuild targets barrier for vendored builds
│   ├── .editorconfig                  # Hermetic (root = true) code formatting & analyzer rules
│   ├── Components/                    # 8 shipped AvalonDox* NuGet library & theme category projects + shared RSA-2048 AvalonDox.snk
│   │   ├── THEMES-ANALYSIS-AND-BEST-PRACTICES.md # 3-tier Theme taxonomy chronology & net48 WPF best practices
│   │   ├── 29NOV2026_Themes_Changelog.md # Consolidated 28–29 Nov 2026 theme fixes, rename & cosmetic changelog
│   │   └── 5DEC2026_Themes_Changelog.md  # Separate 29 Nov – 5 Dec 2026 VisualStudio2010-Blue fixes & theme updates changelog
│   ├── AutomationTest/
│   │   └── AvalonDoxTest/            # NUnit unit/STA tests + FlaUI UI automation suite
│   ├── AvalonDoxCodeApp/             # Flagship v5 sample app (ToggleDockingManager + Caliburn.Micro 6.0.15-beta + AvalonDox.Mvvm + Type3New)
│   ├── FrameWorklessMVVMTestApp/      # Pure-BCL frameworkless Mode-B MVVM + 18-theme + XmlLayoutSerializer sample (explicit frameworkless / edge-case use only)
│   ├── TestApp/                       # Legacy Xceed-era code-behind & HwndHost target coupled to FlaUITestBase
│   ├── CaliburnDockTestApp/           # Caliburn.Micro 6 + classic DockingManager (DocumentsSource vs TabControl) sync harness
│   ├── ExperimentalTestApp/           # Caliburn.Micro 6 + classic DockingManager (DockLayout) reference sample (ThemeSuperTestApp moved to NTLDR2/AvalonDox.Diagnostics; WinFormsTestApp, MLibTest & AvalonDocPanelMemoryLeaks deleted)
│   └── vendor/nuget/                  # Vendored immutable M.E.DI & Abstractions 2.1.1 .nupkg local feed (SHA-256 verified)
├── .editorconfig                      # Root UTF-8 + Windows CRLF editor rules for docs, workflows & root files
├── .gitattributes                     # Enforces Windows CRLF working-tree checkout and binary asset rules
├── NuGet.Config                       # Package source mapping routing M.E.DI* exclusively to source/vendor/nuget
├── AGENTS.md                          # Build, test, code-style, and anti-hallucination instructions for AI agents
├── ATTRIBUTION.md                     # Upstream lineage & contributor credits (packed into all 8 NuGet packages)
├── AvalonDox.code-workspace           # VS Code workspace definition
├── AvalonDoxIcon.design               # Vector icon design source
├── CONTRIBUTING.md                    # Root contributor guidelines
├── Dirkster99_vs_NTLDR2-fork_differences.md # Detailed source-level similarity & commit comparison vs Dirkster99/master
├── KNOWN_ISSUES.md                    # Documented known engine limitations & host workarounds (e.g., KI-001 DetachedAnchorableWindow)
├── LICENSE                            # Open-source license packed into all 8 NuGet packages
├── README.md                          # Repository landing page & fork Quick Start
├── REPO_MAP.md                        # This repository map
├── ROADMAP.md                         # net48 hardening, cancelled Phase 3 BCIL note, sample audit, AvalonDox rebrand & SomaFrameQD vendoring
├── Run-AllTests-Admin.ps1             # Elevated Windows PowerShell runner for all 713 tests (Unit/STA + FlaUI UIA3 + TRX dashboard)
└── SLOC_Report.md                     # Detailed SLOC metrics
```

---

## 2. Architectural Layering & Dependency Flow

AvalonDox v5 separates **UI-agnostic abstractions, MVVM base classes, DI registration, and DTO XML serialization (`netstandard2.0`)** from **WPF visual controls and themes (`net48`, zero `System.Text.Json`)**:

```mermaid
flowchart TD
    subgraph UI_Agnostic["UI-Agnostic Layer (netstandard2.0 — Zero WPF References)"]
        Core["AvalonDox.Core\n(IDockable, IDock, IFactory,\nILayoutSerializer, LayoutRootDto)"]
        Mvvm["AvalonDox.Mvvm\n(DockableBase, ToolboxBase,\nDockLayoutService)"]
        DI["AvalonDox.DependencyInjection\n(AddDockLayoutService, DockLayoutBuilder,\nM.E.DI 2.1.1 — Zero OOB BCL)"]
        Xml["AvalonDox.Serializer.Xml\n(XmlLayoutSerializer)"]
    end

    subgraph WPF_Layer["WPF Docking & Theme Layer (net48)"]
        AD["AvalonDox\n(DockingManager, ToggleDockingManager,\nLayoutSyncBridge, LayoutDtoMapper,\nLayout*, Controls*)"]
        Themes["AvalonDox.Themes.{Type1Legacy,\nType2Hybrid, Type3New}"]
    end

    Mvvm --> Core
    DI --> Core
    DI --> Mvvm
    Xml --> Core

    AD --> Core
    Themes --> AD
```

### Key Runtime Bridges Inside `source/Components/AvalonDox/`
- **`LayoutSyncBridge`** (`LayoutSyncBridge.cs`) — Synchronizes `AvalonDox.Core` `IRootDock` / `IDockable` ViewModels two-way with the WPF `LayoutRoot` tree (`DockingManager.DockLayout` property).
- **`LayoutDtoMapper`** (`Serialization/LayoutDtoMapper.cs`) — Implements `ILayoutDtoMapper` on `DockingManager` (`ISerializableLayout`), converting between WPF `LayoutRoot` elements and UI-agnostic `LayoutRootDto` graphs consumed by `XmlLayoutSerializer` and custom `LayoutSerializerBase` subclasses.
- **`ILayoutEngine`** (`ILayoutEngine.cs`) — Strategy interface implemented by `DefaultLayoutEngine` (classic `DockingManager` auto-hide strips) and `ToggleLayoutEngine` (`ToggleDockingManager` VS Code / Rider toggle sidebars and detached windows).
- **`ThemeManager`** (`ThemeManager.cs`) — Implements `AvalonDox.Core.IThemeManager` so ViewModels/services can switch WPF `Theme` instances by name without referencing WPF types.

---

## 3. Shipped NuGet Packages (`source/Components/*` — 8 Packages)

All 8 component projects are pack-validated on every push/PR by `.github/workflows/ci.yml` and attached to GitHub Releases on `v*` tags by `.github/workflows/release.yml` (zero `nuget.org` push):

| Project Folder (`source/Components/…`) | NuGet Package ID | Target Framework(s) | Primary Namespace(s) | Primary Documentation (`documentation/…`) |
|:---|:---|:---|:---|:---|
| `AvalonDox` | `AvalonDox` | `net48` | `AvalonDox`, `AvalonDox.Layout`, `AvalonDox.Controls`, `AvalonDox.Themes`, `AvalonDox.Themes.Type1Legacy` *(`GenericTheme`)*, `AvalonDox.Converters`, `AvalonDox.Serialization`, `Microsoft.Windows.Shell` *(`AvalonDox.Commands` & `Standard` are internal)* | `api-reference/docking-manager.md`, `api-reference/toggle-docking-manager.md`, `api-reference/layout-classes.md`, `api-reference/controls.md`, `api-reference/events.md`, `api-reference/known-engine-quirks.md` |
| `AvalonDox.Core` | `AvalonDox.Core` | `netstandard2.0` | `AvalonDox.Core`, `AvalonDox.Core.Events`, `AvalonDox.Controls` *(overlay rules)*, `AvalonDox.Core.Serialization`, `AvalonDox.Core.Serialization.Dto` | `concepts/architecture.md`, `concepts/source-code-map.md`, `api-reference/core-and-mvvm.md` |
| `AvalonDox.Mvvm` | `AvalonDox.Mvvm` | `netstandard2.0` | `AvalonDox.Mvvm` | `guides/mvvm.md`, `tutorials/mvvm-ide.md`, `api-reference/core-and-mvvm.md` |
| `AvalonDox.DependencyInjection` | `AvalonDox.DependencyInjection` | `netstandard2.0` | `AvalonDox.DependencyInjection` | `guides/dependency-injection.md`, `tutorials/dependency-injection-app.md`, `api-reference/core-and-mvvm.md` |
| `AvalonDox.Serializer.Xml` | `AvalonDox.Serializer.Xml` | `netstandard2.0` | `AvalonDox.Serializer.Xml` | `guides/serialization.md`, `tutorials/layout-persistence.md` |
| `AvalonDox.Themes.Type1Legacy` | `AvalonDox.Themes.Type1Legacy` | `net48` | `AvalonDox.Themes.Type1Legacy`, `AvalonDox.Themes.Type1Legacy.Controls` | `themes/visualstudio2010-blue.md`, `themes/expression.md`, `themes/metro.md`, `themes/aero.md` |
| `AvalonDox.Themes.Type2Hybrid` | `AvalonDox.Themes.Type2Hybrid` | `net48` | `AvalonDox.Themes.Type2Hybrid`, `AvalonDox.Themes.Type2Hybrid.Themes` | `themes/vs2013.md`, `guides/theming.md` |
| `AvalonDox.Themes.Type3New` | `AvalonDox.Themes.Type3New` | `net48` | `AvalonDox.Themes.Type3New`, `AvalonDox.Themes.Type3New.Themes` | `themes/vs.md`, `guides/theming.md`, `guides/custom-themes.md` |

---

## 4. Component Source Directory Breakdown

### 4.1 `source/Components/AvalonDox.Core/`
UI-agnostic contracts and DTOs (`GenerateDocumentationFile=true`, `#nullable enable`):
- **`Enums.cs`** — `DockMode`, `DockOperation`, `Alignment`, `DockSide`, `DockZone`.
- **`Interfaces/`** — `IDockable`, `IDock`, `IDocumentDock`, `IRootDock`, `IToolbox`, `IDockState`, `IFactory`, `IDockingManager`, `IDockLayoutService`, `IAutoHideManager`, `IFloatingWindowService`, `IDragDropHandler`, `IThemeManager`, `IThemeInfo`, `ILayoutSerializer`.
- **`FactoryBase.cs` & `FactoryBase.Events.cs`** — Base dock factory implementation and lifecycle event raising.
- **`Events/DockEventArgs.cs`** — Strongly typed event args for `IFactory` / `IDockingManager` events.
- **`Controls/`** — Pure-logic drag-drop target rules (`DropTargetType`, `OverlayPreviewRules`, `OverlayTabTargetRules`).
- **`Serialization/`** — `ISerializableLayout`, `ILayoutDtoMapper`, `LayoutSerializerBase`, `LayoutSerializerExtensions`, `LayoutSerializationCallbackEventArgs`, and 17 DTO classes in `Serialization/Dto/`.

### 4.2 `source/Components/AvalonDox/`
Main WPF docking engine (`https://github.com/NTLDR2/AvalonDox` XAML namespace):
- **Project Root (`*.cs`)** — `DockingManager.cs`, `ToggleDockingManager.cs`, `ILayoutEngine.cs`, `DefaultLayoutEngine.cs`, `ToggleLayoutEngine.cs`, `ToggleLayoutStrategy.cs`, `DockAlignmentStrategy.cs`, `LayoutSyncBridge.cs`, `ThemeManager.cs`, Win32/window helpers, and lifecycle `*EventArgs.cs`.
- **`Layout/`** — Logical docking tree models (`ILayoutElement` hierarchy: `LayoutRoot`, `LayoutPanel`, `LayoutDocumentPaneGroup`, `LayoutDocumentPane`, `LayoutAnchorablePaneGroup`, `LayoutAnchorablePane`, `LayoutDocument`, `LayoutAnchorable`, `LayoutAnchorSide`, `LayoutAnchorGroup`, `LayoutDocumentFloatingWindow`, `LayoutAnchorableFloatingWindow`, `AnchorSide`, `ILayoutUpdateStrategy`).
- **`Controls/`** — Visual WPF controls, chrome, floating & detached windows (`DetachedAnchorableWindow`), toggle sidebar controls (`ToggleDockButton`, `ToggleDockButtonBar`), drag/drop overlays (`OverlayWindow`, `DragService`), and `NavigatorWindow`.
- **`Serialization/LayoutDtoMapper.cs`** — Bidirectional `LayoutRoot` <-> `LayoutRootDto` mapper.
- **`Themes/`** — `Theme` (abstract pack-URI base), `DictionaryTheme` (abstract runtime `ResourceDictionary` base), `GenericTheme`, and default `Themes/generic.xaml`.
- **`Commands/` & `Converters/`** — `RelayCommand` and XAML value converters.
- **`Properties/`** — `AssemblyInfo.cs` (`XmlnsDefinition` mappings) and localized `Resources.*.resx` string tables.

### 4.3 MVVM, DI & Serializer Extensions
- **`AvalonDox.Mvvm/`** — Zero-dependency MVVM base classes (`DockableBase`, `ToolboxBase`, `DockBase`, `Document`, `Tool`, `DockLayoutService`, `SideToggleManager`, `RootDock`, `DocumentDock`, `ToolDock`).
- **`AvalonDox.DependencyInjection/`** — `ServiceCollectionExtensions.AddDockLayoutService(Action<DockLayoutBuilder>)` and `AddAvalonDox` extensions (`Microsoft.Extensions.DependencyInjection.Abstractions` `2.1.1` — zero OOB BCL packages on `net48`).
- **`AvalonDox.Serializer.Xml/`** — `XmlLayoutSerializer` (`System.Xml.Serialization`), inheriting `LayoutSerializerBase` and implementing `ILayoutSerializer`.

### 4.4 Theme Category Packages (`source/Components/AvalonDox.Themes.*` — 3 Packages)
All 3 theme category packages target `net48` exclusively with **zero external NuGet dependencies** and map onto `https://github.com/NTLDR2/AvalonDox` via `[XmlnsDefinition]` (see `source/Components/THEMES-ANALYSIS-AND-BEST-PRACTICES.md` and `documentation/themes/index.md` for full architecture details):

1. **`AvalonDox.Themes.Type1Legacy` (`Theme` URI Base, `namespace AvalonDox.Themes.Type1Legacy`):**
   - Consolidates `AeroTheme` (`AeroColors`, `AeroSplineBorder`), `ExpressionDarkTheme` & `ExpressionLightTheme` (`ExpressionSplineBorder`), `MetroTheme`, and `VisualStudio2010BlueTheme` under `Themes/{Aero,Expression,Metro,VisualStudio2010-Blue}/` (paired with core `GenericTheme` in `AvalonDox.dll`).
2. **`AvalonDox.Themes.Type2Hybrid` (`DictionaryTheme` Base, `namespace AvalonDox.Themes.Type2Hybrid`):**
   - `Vs2013BlueTheme`, `Vs2013DarkTheme`, `Vs2013LightTheme` (`VsThemePaletteFactory` decompresses embedded `vs2013*.vstheme.gz` streams into frozen `SolidColorBrush` dictionaries keyed by `AvalonDox.Themes.Type2Hybrid.Themes.ResourceKeys` & `MenuKeys`, merged with `Themes/Generic.xaml`).
3. **`AvalonDox.Themes.Type3New` (`VsTheme : DictionaryTheme` Base, `namespace AvalonDox.Themes.Type3New`):**
   - `VS2015{Blue,Dark,Light}Theme`, `VS2022{Blue,Dark,Light}Theme`, `VS2026{Blue,Dark,Light}Theme`, plus `VsTheme` (`{avalonDox:VsTheme Path=..., Name=..., BasePalette=...}` XAML extension). Lazily parses XML `.vstheme` / `.vstheme.gz` (`VsThemeParser`) and pure-C# VS2026 `.json` color overrides (`VsJsonThemeParser`, zero `System.Text.Json`) into frozen brushes on `AvalonDox.Themes.Type3New.Themes.ResourceKeys` & `MenuKeys`, merging classic (`Themes/Generic.xaml`) or modern VS2022 (`Themes/VS2022/Generic.xaml`) square-cornered templates.

---

## 5. Sample Applications & Automated Test Suite (`source/*`)

| Path | Role & Key Details |
|:---|:---|
| `source/AvalonDoxCodeApp/` | **Primary v5 `ToggleDockingManager` Reference App.** Demonstrates `ToggleDockingManager` 6-zone sidebars, `Caliburn.Micro 6.0.15-beta` (`SimpleContainer` + `BootstrapperBase` + sample-internal `Boilerplate/`), `AvalonDox.Mvvm` (`DockLayoutService`, `SideToggleManager`), detached windows, and `VS2026DarkTheme` / `VS2026LightTheme` (`Type3New`) with zero Microsoft OOB BCL packages on `net48`. Covered by `AvalonDoxCodeAppTests` and serves as the target executable for the FlaUI ToggleDock UI automation suite. |
| `source/FrameWorklessMVVMTestApp/` | *(NTLDR2 Fork — Modernized & Renamed)* **100% Frameworkless Pure-BCL Mode-B Reference** (`net48`, zero NuGet packages): `DocumentsSource` + 2-tool `AnchorablesSource` (`FileStatsViewModel`, `RecentFilesToolViewModel`), 3-way lockstep sync (`Open Documents` active-blue `ListBox` ↔ `AvalonDox` tabs ↔ dynamic `0..N` `_Window` single-checkmark menu), `LayoutInitializer`, `ActiveDocumentConverter`, pure-WPF `DocumentCloseSynchronizer`, `DocumentActivationSynchronizer` & `AnchorableVisibilitySynchronizer`, `%LOCALAPPDATA%` `XmlLayoutSerializer` (`Save`/`Load`/`Reset`), and all 18 themes (`VisualStudio2010-Blue` default). **Scope-gated:** for bold frameworkless engineers only, and consulted by AI agents **only** when explicitly instructed to go frameworkless or circumvent `Caliburn.Micro` for a unique feature or peculiar edge case. See its `README.md` and `AGENTS.md`. |
| `source/TestApp/` | **Legacy `FlaUI` & `HwndHost` Airspace Harness (~2012 Xceed code-behind + `WindowsFormsHost` WinForms `UserControl`).** Retained **solely** because `FlaUITestBase` (`Category=FlaUI`) launches `TestApp.exe` and asserts on `"WinForms Window"` and sibling tabs. **Exclude from context** when building Caliburn.Micro or modern MVVM applications — see `source/TestApp/README.md` and `source/TestApp/AGENTS.md`. |
| `source/ExperimentalTestApp/` | *(NTLDR2 Fork)* Reference sample: Caliburn.Micro 6.0.15-beta (`SimpleContainer`, conductor, actions, `IEventAggregator`) hosting the classic `DockingManager` through `DockLayout` + `IDockLayoutService`. Sample-internal `IDockable`/`IToolbox` boilerplate (`Boilerplate/`) and WPF glue (`Docking/`). Targets `net48`, in `AvalonDox.sln`. See its `README.md`. |
| `source/CaliburnDockTestApp/` | *(NTLDR2 Fork — Modernized)* Side-by-side Caliburn.Micro 6.0.15-beta (`SimpleContainer`, pure `x:Name` conventions, `DocumentCloseBehavior`, system-default async `ConfirmCloseView`) diagnostic harness comparing `DockingManager.DocumentsSource` against WPF `TabControl.ItemsSource` (`cal:View.Context="TabControl"` isolation). Targets `net48` with zero `System.Text.Json`, in `AvalonDox.sln`. See its `README.md`. *(Note: legacy `source/WinFormsTestApp`, `source/MLibTest`, and `source/AvalonDocPanelMemoryLeaks` were **completely deleted** in the NTLDR2 fork; `ThemeSuperTestApp` was extracted to [NTLDR2/AvalonDox.Diagnostics](https://github.com/NTLDR2/AvalonDox.Diagnostics).)* |
| `source/AutomationTest/AvalonDoxTest/` | Automated test suite (`net48`):<br>• **Unit & STA Tests (`Category!=FlaUI`):** Layout tree manipulation, XML serialization & `LayoutDtoMapper` round-trips (`XmlLayoutDtoMapperRoundTripTests`), `LayoutSyncBridge`, MVVM/DI & dependency audits (`MvvmTests`, `MvvmBaseClassTests`, `DependencyInjectionTests`, `ComponentDependencyAuditTests`), theme & parser verification (`VsJsonThemeParserTests`, `VsThemeParserTests`, `VsThemeToggleDockingManagerTests`, `ThemeFreezeComplianceTests`, `ThemeHostDictionaryTests`, `ExpressionThemeTemplateTests`, `DictionaryThemeTests`, `ThemeNamingTests`, `VsThemeExtensionTests`, `ThemeXmlnsAndPackResourceTests`, `VisualStudio2010BlueThemeTemplateTests`, `VisualStudio2010BlueAnchorableTemplateTests`), `AvalonDoxCodeApp` Caliburn.Micro + `ToggleDockingManager` verification (`AvalonDoxCodeAppTests`), `CaliburnDockTestApp` synchronization & async close verification (`CaliburnDockTestAppTests`), `FrameWorklessMVVMTestApp` pure-BCL ViewModel & STA lifecycle verification (`FrameWorklessMVVMTestAppTests`), and memory/unload tests.<br>• **FlaUI UI Tests (`FlaUI/`, `Category=FlaUI`):** End-to-end Windows UI Automation driving real WPF windows (`TestApp` and `AvalonDoxCodeApp`). |

---

## 6. Authoritative v5 Documentation Map (`documentation/` — 43 Pages)

All internal links and image paths in `documentation/` use standard relative Markdown paths (`jekyll-relative-links`, enforced with zero `{% link %}` or `{{ site.baseurl }}` tags by `.github/scripts/Test-Docs.ps1 -Strict`).

| Top-Level Nav (`nav_order`) | Index / Landing Page | Child Pages (`nav_order`) |
|:---|:---|:---|
| **1. Home** | `documentation/index.md` | — |
| **2. Getting Started** | `documentation/getting-started/index.md` | `1` `getting-started/installation.md` — Vendored `ProjectReference` & local `AvalonDox*` feed<br>`2` `getting-started/quick-start.md` — Pure XAML + Caliburn.Micro `6.0.15-beta` startup<br>`3` `getting-started/building-from-source.md` — SDKs, `--warnaserror`, unit & FlaUI tests |
| **3. Concepts** | `documentation/concepts/index.md` | `1` `concepts/architecture.md` — v5 `Core` vs WPF split, `LayoutSyncBridge`, engines<br>`2` `concepts/layout-model.md` — `LayoutRoot`, panels, groups, panes, proportions<br>`3` `concepts/documents-and-anchorables.md` — Lifecycle, closing vs hiding, `ContentId`<br>`4` `concepts/floating-windows.md` — Floating vs `DetachedAnchorableWindow`, `OverlayWindow`<br>`5` `concepts/source-code-map.md` — 9-subsystem Engine Source Atlas & call-flows |
| **4. Guides** | `documentation/guides/index.md` | `1` `guides/caliburn-micro.md` — Primary Caliburn.Micro `6.0.15-beta`+ seam reference<br>`2` `guides/mvvm.md` — `IDockLayoutService` + `DockLayout` vs `DocumentsSource`/`AnchorablesSource`<br>`3` `guides/toggle-docking-manager.md` — 6-zone sidebars, shortcuts, detached windows<br>`4` `guides/serialization.md` — `XmlLayoutSerializer`, `LayoutSerializationCallback`, custom DTO serializers<br>`5` `guides/theming.md` — Applying & switching all 3 theme category packages + `GenericTheme`<br>`6` `guides/custom-themes.md` — `DictionaryTheme`, `VsTheme` & `ResourceKeys`<br>`7` `guides/dependency-injection.md` — Secondary `IServiceCollection` (`AddDockLayoutService`, `[2.1.1]`) |
| **5. Tutorials** | `documentation/tutorials/index.md` | `1` `tutorials/mvvm-ide.md` — Multi-document IDE with Caliburn.Micro `6.0.15-beta` & `ToggleDockingManager`<br>`2` `tutorials/layout-persistence.md` — End-to-end XML workspace save/restore continuing `MvvmIdeApp`<br>`3` `tutorials/styling-and-theming.md` — Live theme switcher, persisted settings, custom `DictionaryTheme` & XAML themes<br>`4` `tutorials/dependency-injection-app.md` — Secondary `IServiceCollection` multi-pane application |
| **6. Themes** | `documentation/themes/index.md` | `1` `themes/vs.md` — `VS2015*`, `VS2022*`, `VS2026*` & `VsTheme` (`Type3New`, `.vstheme` / pure-C# VS2026 JSON)<br>`2` `themes/vs2013.md` — `Vs2013BlueTheme` / `Vs2013DarkTheme` / `Vs2013LightTheme` (`Type2Hybrid`)<br>`3` `themes/visualstudio2010-blue.md` — `VisualStudio2010BlueTheme` (`Type1Legacy`)<br>`4` `themes/expression.md` — `ExpressionDarkTheme` / `ExpressionLightTheme` (`Type1Legacy`)<br>`5` `themes/metro.md` — `MetroTheme` (`Type1Legacy`)<br>`6` `themes/aero.md` — `AeroTheme` & `AeroColors` (`Type1Legacy`) |
| **7. API Reference** | `documentation/api-reference/index.md` | `1` `api-reference/docking-manager.md`<br>`2` `api-reference/toggle-docking-manager.md`<br>`3` `api-reference/layout-classes.md`<br>`4` `api-reference/controls.md`<br>`5` `api-reference/events.md`<br>`6` `api-reference/core-and-mvvm.md`<br>`7` `api-reference/known-engine-quirks.md` (`KQ-01`..`KQ-17`) |
| **8. Migration** | `documentation/migration/index.md` | `1` `migration/breaking-changes.md` — Detailed v4 / Caliburn 4.x -> v5 breaking changes & code fixes |
| **9. Fork Differences** | `documentation/fork-differences.md` | — |
| **10. Contributing** | `documentation/contributing.md` | — |

---

## 7. Build, Test & Quality Gates Quick Reference

```powershell
# 1. Restore & Build (warnings treated as errors; use AvalonDox.Components.slnf for components-only builds)
dotnet restore source/AvalonDox.sln
dotnet build source/AvalonDox.sln --configuration Release --no-restore --warnaserror

# 2. Run Unit Tests (single-threaded -m:1 required for .NET Framework test targets)
dotnet test source/AvalonDox.sln --configuration Release --no-build --filter "Category!=FlaUI" -m:1

# 3. Run FlaUI UI Automation Tests (.NET Framework 4.8)
dotnet test source/AvalonDox.sln --configuration Release --no-build --filter "Category=FlaUI" --framework net48 -m:1

# 4. Run Strict Documentation Linter (43 pages, 0 errors, 0 warnings)
powershell -NoProfile -ExecutionPolicy Bypass -File .github/scripts/Test-Docs.ps1 -Strict
```

- **Commit Message Format:** `[Fix|Feature] #<TicketID> - [<Topic>] <What was done>`

---

## 8. "Where Do I Look To…?" Task Lookup

| Task | Source Files (`source/…`) | Documentation (`documentation/…`) |
|:---|:---|:---|
| Add or modify a `DockingManager` dependency property, template, or event | `Components/AvalonDox/DockingManager.cs`, `*EventArgs.cs` | `api-reference/docking-manager.md`, `api-reference/events.md` |
| Work on `ToggleDockingManager`, edge sidebars, or detached windows | `Components/AvalonDox/ToggleDockingManager.cs`, `ToggleLayoutEngine.cs`, `Controls/Toggle*.cs`, `Controls/DetachedAnchorableWindow.cs`, `AvalonDoxCodeApp/` | `guides/toggle-docking-manager.md`, `api-reference/toggle-docking-manager.md`, `concepts/floating-windows.md` |
| Modify the logical layout tree or pane proportions | `Components/AvalonDox/Layout/*.cs`, `DefaultLayoutEngine.cs` | `concepts/layout-model.md`, `concepts/documents-and-anchorables.md`, `api-reference/layout-classes.md` |
| Change UI-agnostic MVVM contracts or `RootDock` sync | `Components/AvalonDox.Core/Interfaces/*.cs`, `FactoryBase*.cs`, `Components/AvalonDox.Mvvm/*.cs`, `Components/AvalonDox/LayoutSyncBridge.cs` | `concepts/architecture.md`, `guides/mvvm.md`, `api-reference/core-and-mvvm.md` |
| Update DI service registration (`AddDockLayoutService`) | `Components/AvalonDox.DependencyInjection/*.cs`, `Components/AvalonDox/ThemeManager.cs` | `guides/dependency-injection.md`, `tutorials/dependency-injection-app.md` |
| Add a serialized layout property (XML & DTOs) | `Components/AvalonDox.Core/Serialization/Dto/*.cs`, `Components/AvalonDox/Serialization/LayoutDtoMapper.cs`, `Components/AvalonDox.Serializer.Xml/` | `guides/serialization.md`, `tutorials/layout-persistence.md` |
| Modify drag-drop docking targets or `Ctrl+Tab` navigator | `Components/AvalonDox/Controls/OverlayWindow.cs`, `*DropTarget.cs`, `DragService.cs`, `NavigatorWindow.cs`, `Components/AvalonDox.Core/Controls/Overlay*.cs` | `concepts/floating-windows.md`, `api-reference/controls.md` |
| Add, debug, profile, or fix a theme or brush key | `Components/AvalonDox/Themes/*.cs`, `Components/AvalonDox.Themes.*`, `Components/THEMES-ANALYSIS-AND-BEST-PRACTICES.md`, sibling `C:\SOFTDEV\AvalonDox.Diagnostics` (`ThemeSuperTestApp`) | `themes/index.md`, `themes/vs.md`, `themes/vs2013.md`, `guides/theming.md`, `guides/custom-themes.md`, `.agents/skills/theme-super-test-bridge/SKILL.md` |
| Add unit tests or FlaUI UI automation tests | `AutomationTest/AvalonDoxTest/*.cs` (`AssemblyIdentityAndNgenReadinessTests.cs`, `XmlLayoutDtoMapperRoundTripTests.cs`, `ComponentDependencyAuditTests.cs`, `MvvmBaseClassTests.cs`, `AvalonDoxCodeAppTests.cs`, `VsJsonThemeParserTests.cs`, `VsThemeParserTests.cs`, `VsThemeToggleDockingManagerTests.cs`, `CaliburnDockTestAppTests.cs`, `FrameWorklessMVVMTestAppTests.cs`), `AutomationTest/AvalonDoxTest/FlaUI/*.cs` | `getting-started/building-from-source.md`, `contributing.md` |
| Host AvalonDox in a Caliburn.Micro 6.0.15-beta application *(no separate BCIL ships — Phase 3 cancelled)* | `AvalonDoxCodeApp/` (`Boilerplate/`, `Bootstrapper.cs`), `ExperimentalTestApp/` (`Boilerplate/`, `Docking/`, `README.md`), `CaliburnDockTestApp/`, `Components/AvalonDox.Mvvm/*.cs` | `documentation/guides/caliburn-micro.md`, root `ROADMAP.md` + AI-ready Caliburn.Micro internals repo (`https://github.com/NTLDR2/Caliburn.Micro`) |
