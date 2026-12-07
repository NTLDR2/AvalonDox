# AGENTS.md — AvalonDox v5 Guide for Humans & AI Coding Agents

Authoritative orientation for **AvalonDox v5** (`v5.1.1` on `master` — top-level `AvalonDox*` packages/assemblies on `nuget.org`, `AvalonDox.*` namespaces, RSA-2048 `PublicKeyToken=8450d0a5e6bfe430`, fork of `Dirkster99/AvalonDock`).

> [!IMPORTANT]
> **Sources of Truth:**
> - **Fork Docs (`documentation/`):** **43-page** site gated by `.github/scripts/Test-Docs.ps1 -Strict` and deployed by `.github/workflows/docs.yml` (`api-reference/known-engine-quirks.md` [`KQ-01`..`17`], `concepts/source-code-map.md`, `fork-differences.md`).
> - **Engine Internals (`.agents/skills/avalondox-internals/SKILL.md`):** 9-part architecture reference—read before editing `source/Components/*`.
> - **Caliburn.Micro Internals (`.agents/skills/caliburn-micro-internals/SKILL.md`):** Local-first (`C:\SOFTDEV\Caliburn.Micro`, fallback [NTLDR2/Caliburn.Micro](https://github.com/NTLDR2/Caliburn.Micro)) guide to `Caliburn.Micro 6.0.15-beta` on `net48` WPF—read before Caliburn.Micro work.
> - **SOMAFRAME Reference (`.agents/skills/somaframe-reference/SKILL.md`):** Read-only `C:\SOFTDEV\SomaFrameQD-research` (*Gemini*) reference + firewall against Caliburn 3.x/4.x `.Wait()` deadlocks and thin-library notes.
> - **Roadmap, Attribution, Issues & Fork Delta:** `ROADMAP.md` (cancelled Phase 3 BCIL, completed **`AvalonDox`** rebrand, `SomaFrameQD` vendoring), `ATTRIBUTION.md`, `KNOWN_ISSUES.md` (`KI-001`), `Dirkster99_vs_NTLDR2-fork_differences.md`.

---

## 1. What Is AvalonDox v5?

WPF document and tool-window docking system (`https://github.com/NTLDR2/AvalonDox` XAML namespace, Ms-PL license) built around six pillars:

1. **`netstandard2.0` / `net48` Split & Zero OOB Bloat:** `Core`, `Mvvm`, `DependencyInjection` (`M.E.DI*` `[2.1.1]` via `source/vendor/nuget`), and `Serializer.Xml` target **`netstandard2.0`** (0 WPF deps); WPF libraries, samples, and tests target **`net48`** (Win7 SP1 x64–Win11, **0 `System.Text.Json`, 0 OOB BCL DLLs**).
2. **Primary `DockingManager` + Opt-In `ToggleDockingManager`:** **Default to classic `DockingManager`** (time-tested, proven, more stable VS 4-edge auto-hide flyouts, splits, `DocumentsSource`/`AnchorablesSource`, `DockLayout`); use **`ToggleDockingManager`** *(subclasses `DockingManager`)* **only** when a VS Code / Rider 6-zone sidebar UI is explicitly requested.
3. **Caliburn.Micro First, MVVM & Secondary DI:** Primary **Caliburn.Micro `6.0.15-beta`** (`SimpleContainer`) hosting (`ExperimentalTestApp`, `CaliburnDockTestApp`, & `AvalonDox.Diagnostics` `ThemeSuperTestApp` on classic `DockingManager`; `AvalonDoxCodeApp` for opt-in `ToggleDockingManager`), zero-dep `AvalonDox.Mvvm` (`IDockLayoutService` + `SideToggleManager`), secondary `IServiceCollection` (`AddDockLayoutService`).
4. **DTO XML Persistence:** `LayoutRoot` ↔ 17 plain DTOs (`AvalonDox.Core.Serialization.Dto`), powering `XmlLayoutSerializer` (v4 XML compatible) and `LayoutSerializerBase` subclasses.
5. **Dual Multi-Window Modes:** Owned borderless floating windows (`LayoutFloatingWindowControl`, `AllowFloatingWindows = true`) + unowned OS tool windows (`DetachedAnchorableWindow` / **"Window"** mode, `AllowDetachedWindows = true`).
6. **3-Tier Theme Engine:** `Type1Legacy` (Aero, Expression, Metro, VisualStudio2010-Blue + core `GenericTheme`), `Type2Hybrid` (VS2013; depends on `Type3New`), and `Type3New` (VS2015/2022/2026 + `VsTheme`); *`Themes.Arc` removed* (`18` themes + `VsTheme`, 5-host live switching).

---

## 2. v4 / Upstream → `AvalonDox` Differences & LLM Anti-Hallucination Guardrails

| Area | Wrong / Legacy Pattern (DO NOT USE) | `NTLDR2/AvalonDox` v5 Pattern (USE THIS) |
| :--- | :--- | :--- |
| **Identity, Consumption & `nuget.org`** | `using AvalonDock*`, `dotnet add package Dirkster.AvalonDock*`, `Install-Package Dirkster.AvalonDock*`, or `<PackageReference Include="Dirkster.AvalonDock*" />` *(pulls upstream `5.1.0` / `AvalonDock.*` / `M.E.DI 10.x` OOB / `System.Text.Json`)* | **Published on `nuget.org` as `AvalonDox*` (`5.1.1`).** Use `using AvalonDox*` + `<PackageReference Include="AvalonDox*" Version="5.1.1" />` (keeping `M.E.DI*` at `[2.1.1]`), vendored `<ProjectReference>` to `source/Components/*/*.csproj` (keep `source/Directory.Build.*`, `.editorconfig`, `vendor/nuget/`), or an offline local feed + `<packageSourceMapping>` |
| **Root Control Default** | Picking `ToggleDockingManager` by default in new apps/samples just because `IDockLayoutService` / `IToolbox` is used | **Always default to classic `DockingManager`** unless the user explicitly specifies a VS Code / Rider 6-zone sidebar UI. Classic `DockingManager` is battle-tested and more stable—pair it with `ZonePlacementStrategy` + `ToolboxVisibilityBehavior` (`guides/caliburn-micro.md` / `ExperimentalTestApp`) when using `IToolbox` |
| **TFMs & `System.Text.Json`** | `net40`/`net452`/`netcoreapp3.1`/`net5.0+`/`net8.0-windows`, `System.Text.Json`, or `Serializer.Json` | **`net48` only** (WPF/samples/tests) & **`netstandard2.0`** (Core/MVVM/DI/Xml). `System.Text.Json` banned; use `AvalonDox.Serializer.Xml` (`AvalonDox.Serializer.Xml` + `AvalonDox.Core`) |
| **Serialization & Unresolved Items** | `IXmlSerializable` on layout nodes; `args.Model` typed `LayoutContent`; XML `ToolTip`; `Hide` for documents | Subclass `LayoutSerializerBase` (`LayoutRootDto`); `args.Model` is `ISerializableLayoutContent`. Anchorables default to `Remove` (`RemoveFromLayout()`) or opt-in `Hide` (`ParkInHidden()`); unresolved documents always `Close()`. Restore `ToggleDockButton` tooltips via `ToggleDock.SetToolTip((DependencyObject)args.Model, ...)` |
| **XAML URI & Themes** | `https://github.com/Dirkster99/AvalonDock`, `NTLDR2/AvalonDock`, unprefixed `<DockingManager>` / `<ToggleDockingManager>` tags, `Themes.Arc`, `VS2010Theme`, `/AvalonDock...;component`, or standalone merge of `Themes/VS2022/Generic.xaml` *(0 brushes!)* | **Exclusive `xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"`** (default WPF `presentation` `xmlns` is intentionally unmapped for side-by-side `AppDomain` isolation—always use `avalonDox:`). Base types in `AvalonDox.Themes`; concrete in `Type1Legacy` (`VisualStudio2010BlueTheme` / `"VisualStudio2010-Blue"`), `Type2Hybrid` (`Vs2013*`, also ref `Type3New`), `Type3New` (`VS2015*`/`2022*`/`2026*`/`VsTheme`). Layer custom VS2022 themes over `new VS2022DarkTheme().ThemeResourceDictionary` or `{avalonDox:VsTheme BasePalette=...}`; `Expression` `BaseColor10` = accent (`BaseColor8` = pane fill) |
| **`TabControlEx` (`KQ-02`)** | Assuming `IsVirtualizingDocument` / `IsVirtualizingAnchorable` `true` caches tab visuals | **`true` *(default)* = stock `TabControl` tears down visuals on switch.** Set `false` (before pane creation) to cache presenters in `PART_ItemsHolder` |
| **Named XAML Panes** | `<avalonDox:LayoutAnchorablePane x:Name="Zone_LeftTop" />` for `pane.Name` | `LayoutElement` lacks `[RuntimeNameProperty]` (`x:Name` leaves `pane.Name == null`). Always use **`Name="Zone_LeftTop"`** |
| **Styles & `ToggleDock` DPs** | Omitting `ContentId`; switching `StyleSelector` on `item is IDockable`; binding `CanPin`/`CanDrag`/`CanDrop`, broken `CanMove` (`KQ-01`), or non-existent `ToggleDock.Zone`/`Order`/`Shortcut`/`IsOpenByDefault` | Bind `Title="{Binding Model.Title}"` & **`ContentId="{Binding Model.Id}"`**; switch `PanesStyleSelector` on **`container`** (`LayoutAnchorableItem` vs `LayoutDocumentItem`); bind only `CanClose`/`CanFloat` (`LayoutAnchorableItem` adds `CanHide`). `ToggleDock` has only `Icon`, `ToolTip`, `IconTemplate`; no `DocumentTemplate` DP |
| **Anchorable Lifecycle** | `Show()` on unparented anchorable, or `AddToLayout` right after `RemoveFromLayout()` | `AddToLayout` needs `Parent == null`; `Show()` restores `IsHidden == true`; `RemoveFromLayout()` leaves `Parent == PreviousContainer` (set `Parent = null` first). `Suspend*SourceBinding` are `bool` properties |
| **Secondary DI (`[2.1.1]`)** | `M.E.DI` `2.1.1+`/`8.x`/`10.x`, or assuming `ConfigureToggleDock(...)` auto-applies `ButtonSize`/`LayoutPriority` | Secondary path; pins `M.E.DI*` `[2.1.1]`. `AddDockLayoutService` only pushes `AllowFloatingWindows`/`AllowDetachedWindows` to `IRootDock`; copy `ToggleDockOptions` (`LayoutPriority` is `string`) manually (guard `IDisposable` `AddToolbox<T>()` double-dispose — `KQ-16`) |
| **`CommunityToolkit.Mvvm` Ban** | `CommunityToolkit.Mvvm` (`ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`) or `Mvvm.CommunityToolkit` | **Permanently banned.** **Caliburn.Micro (`6.0.15-beta`)** is a full MVVM framework (`Screen`, `Conductor<T>`, `IGuardClose`, conventions, `IEventAggregator`, `SimpleContainer`) |
| **Caliburn.Micro `6.0.15-beta`+** | Caliburn `4.0.x`, `DisplayRootViewFor<T>()`, `[Obsolete]` `OnInitializeAsync`/`OnActivateAsync`, `.Wait()`/`.Result`, `RelayCommand`, unfiltered `ActiveContent` ↔ `ActiveItem`, guarded `<cal:ActionMessage>` on `<Window>`, or assuming a BCIL exists *(Phase 3 cancelled)* | Enforce `WarningsAsErrors` `CS0612;CS0618;CS0672`. Use `await DisplayRootViewForAsync<T>()`, `OnInitializedAsync`/`OnActivatedAsync`/`OnDeactivateAsync`/`CanCloseAsync`, explicit `bool IDockable.IsActive`, `cal:Message.Attach`/`x:Name`, leaf `FrameworkElement` `KeyTrigger`, FIFO `DocumentClosing` → `IConductor.CloseItemAsync`, and `dockManager.Loaded` (`guides/caliburn-micro.md`) |
| **View Hosting** | `DockingManager.LayoutItemTemplate` with `cal:View.Model="{Binding}"` | Use implicit `<DataTemplate DataType="{x:Type MyDockableBase}">` in `Application.Resources` (`LayoutItemTemplate` gets `DataContext = LayoutItem.View` in docked/floating vs `ViewModel` in `DetachedAnchorableWindow`; implicit templates & type-matched `DataTemplateSelector`s returning `null` for `ContentPresenter` get `DataContext = ViewModel` everywhere) |
| **Sample Scope Gates** | Consulting `source/FrameWorklessMVVMTestApp/` or `source/TestApp/` during normal v5 / Caliburn.Micro work | **`FrameWorklessMVVMTestApp`:** **ONLY** on explicit user prompt to **(1) go FrameWorkless** **OR (2) circumvent `Caliburn.Micro`**. **`TestApp`:** ~2012 Xceed + `WindowsFormsHost` target coupled solely to `FlaUITestBase` (`Category=FlaUI`)—exclude from MVVM context |

---

## 3. Package & Layer Architecture (8 NuGet Packages)

```text
Host App
  ├── AvalonDox.DependencyInjection (netstandard2.0, M.E.DI & Abstractions [2.1.1], 0 OOB deps) ──► AvalonDox.Mvvm + AvalonDox.Core
  ├── AvalonDox.Mvvm (netstandard2.0, 0 deps) & AvalonDox.Serializer.Xml (netstandard2.0, 0 deps) ──► AvalonDox.Core
  ├── AvalonDox.Themes.Type2Hybrid (net48, 0 NuGet deps) ──► AvalonDox + AvalonDox.Themes.Type3New
  ├── AvalonDox.Themes.{Type1Legacy,Type3New} (net48, 0 NuGet deps) ──► AvalonDox
  └── AvalonDox (net48 WPF: DockingManager, ToggleDockingManager, Layout*, Controls*) ──► AvalonDox.Core
```

| Project (`source/Components/…`) | NuGet Package | TFM | Public Namespace(s) |
| :--- | :--- | :--- | :--- |
| `AvalonDox.Core` | `AvalonDox.Core` | `netstandard2.0` | `AvalonDox.Core`, `.Events`, `.Serialization`, `.Serialization.Dto`, `AvalonDox.Controls` *(overlay rules)* |
| `AvalonDox` | `AvalonDox` | `net48` | `AvalonDox`, `.Layout`, `.Controls`, `.Themes`, `.Themes.Type1Legacy` *(`GenericTheme`)*, `.Converters`, `.Serialization`, `Microsoft.Windows.Shell` *(`Commands` & `Standard` internal)* |
| `AvalonDox.Mvvm` | `AvalonDox.Mvvm` | `netstandard2.0` | `AvalonDox.Mvvm` |
| `AvalonDox.DependencyInjection` | `AvalonDox.DependencyInjection` | `netstandard2.0` | `AvalonDox.DependencyInjection` |
| `AvalonDox.Serializer.Xml` | `AvalonDox.Serializer.Xml` | `netstandard2.0` | `AvalonDox.Serializer.Xml` |
| `AvalonDox.Themes.{Type1Legacy,Type2Hybrid,Type3New}` | `AvalonDox.Themes.{Type1Legacy,Type2Hybrid,Type3New}` | `net48` | `AvalonDox.Themes.Type1Legacy` (+ `.Controls`), `AvalonDox.Themes.Type2Hybrid` (+ `.Themes`), `AvalonDox.Themes.Type3New` (+ `.Themes`) |

---

## 4. Core Engine Invariants (Read `avalondox-internals` + `known-engine-quirks.md` First)

1. **Three Parallel Trees:** MVVM `IRootDock` ↔ logical `LayoutRoot` (7 branches; `LayoutRoot` & `LayoutFloatingWindow` inherit `LayoutElement`, **not** `LayoutGroup<T>`) ↔ visual `ILayoutControl`s.
2. **`LayoutItem` & Depth-Sorted `LogicalChildren`:** `LayoutItem` (`DataContext = this`, `Model = Content`, single `View` presenter, `SetCurrentValue` seeding except local `IsSelected`/`IsActive`/`Visibility` in `SetDefaultBindings()`); `DockingManager.LogicalChildren` sorts by **descending visual depth**.
3. **Grids & `TabControlEx`:** `LayoutGridControl<T>` + `LayoutGridResizerControl` (`OnFixChildrenDockLengths` coerces `*PaneGroup` split axes to `1*`; `ResizableAbsoluteDock*` handles shrink-to-fit); `TabControlEx` caches presenters in `PART_ItemsHolder` only when `IsVirtualizing* = false` (`KQ-02`).
4. **MVVM Sync (Classic `DockingManager` Default):** `LayoutSyncBridge` records `_contentToSide` *before* `_anchorableModels.Add`, pushes `IRootDock` window policy one-way, and ignores `IToolbox.IsOpen`/`Shortcut` on classic `DockingManager` (`KQ-10`; attach `ZonePlacementStrategy` + `ToolboxVisibilityBehavior` per `guides/caliburn-micro.md`—`DockAlignmentStrategy` installs *after* initial `Attach()`).
5. **`ToggleDockingManager` *(Opt-In VS Code / Rider UI)*:** 2 vertical rails with 6 `ToggleDockButtonBar`s (`ToggleDockBar_LeftTop`..`BottomRight`, `net48` UIA peers), exclusive-per-zone / simultaneous-across-zones toggling, saved-layout-safe `IToolbox.IsOpen` sync (`MoveAnchorableToZone` does not update `IToolbox.Zone` — `KQ-12`), and window `IToolbox.Shortcut` `KeyBinding`s.
6. **Windowing & Airspace:** Tear-off `LayoutFloatingWindowControl` (clone frozen `WindowChrome` before mutating `ResizeBorderThickness` — `KQ-17`) vs unowned `DetachedAnchorableWindow` (`View` transfer + screen clamping; see `KNOWN_ISSUES.md` `KI-001`); single reused `OverlayWindow` per host (`ContentDocking` fires on drag-drop/commands only, not direct `Dock()` — `KQ-04`); `LayoutAutoHideWindowControl : HwndHost`.
7. **DTO XML & Themes:** `LayoutDtoMapper` (`SelectedContentIndex` reconciliation & internal `RestoreLastFocusedDocument()`), `XmlLayoutSerializer` (v4 UTF-8/16 & bool normalization), `FixupLayout` (`PreviousContainerId` relinking, `RemoveFromLayout()` vs `ParkInHidden()`, `CollectGarbage()`), and 5-host `ThemeResourceAttacher` (`88` `Type3New` vs `92` `Type2Hybrid` `ResourceKeys`, 100% frozen Freezables; `Type1Legacy` renders tab `IconSource` by default, `VS2013`–`VS2026` text-only).

---

## 5. Build, Test, Pack & Docs Lint Commands

Prerequisites: Windows (`UseWPF=true`), `.NET 8.0` SDK (`LangVersion` 12; NUnit 4.3.x) + `.NET Framework 4.8` Dev Pack. `source/AvalonDox.Components.slnf` builds only the 8 hermetic libraries (`TreatWarningsAsErrors=true`, `ImportDirectoryPackagesProps=false`, `ManagePackageVersionsCentrally=false`, `source/Directory.Build.targets`, `root = true` `source/.editorconfig`). **Always pass `-m:1` to `dotnet test`**:

```powershell
dotnet restore source/AvalonDox.sln
dotnet build source/AvalonDox.sln -c Release --no-restore --warnaserror
dotnet build source/AvalonDox.Components.slnf -c Release --warnaserror
dotnet pack source/AvalonDox.Components.slnf -c Release --no-build -o ./artifacts/nupkgs

# Unit/STA tests, single fixture, FlaUI UIA3 tests, NGEN readiness & full 713+-test Admin runner:
dotnet test source/AvalonDox.sln -c Release --no-build --filter "Category!=FlaUI" -m:1
dotnet test source/AutomationTest/AvalonDoxTest/AvalonDoxTest.csproj -c Release --no-build -f net48 --filter "FullyQualifiedName~LayoutSyncBridgeTests" -m:1
dotnet test source/AvalonDox.sln -c Release --no-build --filter "Category=FlaUI" -f net48 -m:1
.\Run-AllTests-Admin.ps1 -NoBuild -RetryFailed
powershell -NoProfile -ExecutionPolicy Bypass -File .github/scripts/Test-NgenReadiness.ps1 -Configuration Release

# Strict docs CI gate & zero-leak residual token audit:
powershell -NoProfile -ExecutionPolicy Bypass -File .github/scripts/Test-Docs.ps1 -Strict
powershell -NoProfile -ExecutionPolicy Bypass -File .github/scripts/Test-Docs.ps1 -FixGuardrails
powershell -NoProfile -ExecutionPolicy Bypass -File .github/scripts/Invoke-AvalonDoxRebrand.ps1 -Stage AuditResiduals
```

---

## 6. Testing Architecture & Critical STA / FlaUI Rules

Tests live in `source/AutomationTest/AvalonDoxTest/` (**NUnit 4**):
1. **Unit / `[Apartment(ApartmentState.STA)]` (`Category!=FlaUI`):** Model, DTO/XML, MVVM, DI, and theme tests.
2. **Hosted Window STA (`AutomationTestBase` in `TestHelpers/`):** Live WPF windows via `TestHost` + `ThreadExecutor.RunCodeAsSTA(...)` on a shared `TestApp` `Application`.
   - **CRITICAL — NEVER CALL `Application.Current.Shutdown()` IN FIXTURES OR TESTS:** `IsShuttingDown` permanently breaks `pack://application:,,,` loading (`Themes/generic.xaml`) for all subsequent fixtures in the `AppDomain`. Close individual `Window`s in `[TearDown]`; assembly-end teardown runs once via `AssemblyTestHostTearDown` → `TestHost.ShutdownOnAppDomainUnload()`.
3. **FlaUI UIA3 (`FlaUI/*.cs`, `[Category("FlaUI")]`):** `FlaUITestBase` → `TestApp.exe`; `ToggleDockFlaUITestBase` (`[Category("ToggleDock")]`) → `AvalonDoxCodeApp.exe`.

---

## 7. Code Style, Static Analysis, Docs Standards & Commits

- **C# (`source/.editorconfig`):** **Tabs**, UTF-8 no-BOM, CRLF (`.gitattributes`), no final newline (`SA1518`), Allman braces, `using` outside `namespace`, `LangVersion` 12, XML docs on `public`/`protected` (`CS1591`/`SA1600`), `StyleCop` (`EnableAvalonDoxAnalyzers=false` escape hatch) + `NetAnalyzers` + `SonarAnalyzer` + `Metrics`.
- **Docs (`documentation/`):** UTF-8 no-BOM + CRLF; relative links only (no `{% link %}` / `{{ site.baseurl }}`); inlined `fork-guardrails.md`; disk-verified `**Source:** \`source/Components/...\`` under engine/API/theme/concept H2s; blockquoted callouts; `0` errors / `0` warnings under `Test-Docs.ps1 -Strict`.
- **Commits:** `[Fix|Feature] #<TicketID> - [<Topic>] <What was done>` (or `[Fix|Feature] [<Topic>] <What was done>`).

---

## 8. Repository & Documentation Lookup Map

| Topic | Source (`source/…`) | Docs (`documentation/…` & root) |
| :--- | :--- | :--- |
| **Engine atlas & quirks (`KQ-01`..`17`, `KI-001`)** | `Components/*` | `concepts/{source-code-map,architecture}.md`, `api-reference/known-engine-quirks.md`, root `KNOWN_ISSUES.md` |
| **Fork delta, packaging & installation** | `Directory.Build.*`, `AvalonDox.Components.slnf`, `vendor/nuget/` | `fork-differences.md`, `getting-started/installation.md`, root `Dirkster99_vs_NTLDR2-fork_differences.md` |
| **Root `DockingManager` *(default)* & events** | `Components/AvalonDox/DockingManager.cs`, `*EventArgs.cs` | `api-reference/{docking-manager,events}.md` |
| **`ToggleDockingManager` *(opt-in 6-zone UI)*** | `Components/AvalonDox/Toggle*.cs`, `Controls/Toggle*.cs`, `AvalonDoxCodeApp/` | `{guides,api-reference}/toggle-docking-manager.md` |
| **Layout tree, proportions & `CollectGarbage`** | `Components/AvalonDox/Layout/*.cs`, `DefaultLayoutEngine.cs` | `concepts/{layout-model,documents-and-anchorables}.md`, `api-reference/layout-classes.md` |
| **Controls, `TabControlEx`, `LayoutItem`** | `Components/AvalonDox/Controls/*.cs`, `Converters/*.cs` | `api-reference/{controls,known-engine-quirks}.md` |
| **Floating, `DetachedAnchorableWindow`, drag** | `Components/AvalonDox/Controls/{*Floating*,DetachedAnchorableWindow,DragService,OverlayWindow}.cs` | `concepts/floating-windows.md`, `api-reference/controls.md`, root `KNOWN_ISSUES.md` |
| **Caliburn.Micro `6.0.15-beta`+ *(primary)*** | `ExperimentalTestApp/`, `CaliburnDockTestApp/` *(classic default)*, `AvalonDoxCodeApp/` *(opt-in toggle)*, `Components/AvalonDox.Mvvm/*.cs` | `guides/caliburn-micro.md` *(classic default)*, `getting-started/quick-start.md`, `tutorials/mvvm-ide.md` *(opt-in toggle)*, `.agents/skills/{caliburn-micro-internals,somaframe-reference}/SKILL.md` |
| **Core contracts, `AvalonDox.Mvvm`, sync** | `Components/{AvalonDox.Core,AvalonDox.Mvvm}/*`, `Components/AvalonDox/LayoutSyncBridge.cs` | `guides/mvvm.md`, `api-reference/core-and-mvvm.md` |
| **Secondary DI (`[2.1.1]` pin)** | `Components/AvalonDox.DependencyInjection/*`, `Components/AvalonDox/ThemeManager.cs`, `vendor/nuget/` | `guides/dependency-injection.md`, `tutorials/dependency-injection-app.md` |
| **DTO XML Serialization** | `Components/AvalonDox.Core/Serialization/*`, `Components/AvalonDox/Serialization/LayoutDtoMapper.cs`, `Components/AvalonDox.Serializer.Xml/*` | `guides/serialization.md`, `tutorials/layout-persistence.md` |
| **Themes (`Type1Legacy`/`2Hybrid`/`3New`)** | `Components/AvalonDox/Themes/*`, `Components/AvalonDox.Themes.*`, sibling `C:\SOFTDEV\AvalonDox.Diagnostics` | `guides/{theming,custom-themes}.md`, `tutorials/styling-and-theming.md`, `themes/*.md`, `.agents/skills/theme-super-test-bridge/SKILL.md` |
| **Migration (v4 & Caliburn 4.x)** | — | `migration/{index,breaking-changes}.md`, `fork-differences.md` |
| **FrameWorkless Mode B *(explicit gate ONLY)*** | `FrameWorklessMVVMTestApp/`, `AutomationTest/.../FrameWorklessMVVMTestAppTests.cs` | `source/FrameWorklessMVVMTestApp/{README,AGENTS}.md` *(excluded from `documentation/`)* |
| **Tests & docs CI lint** | `AutomationTest/AvalonDoxTest/**`, `.github/scripts/Test-Docs.ps1`, `.github/workflows/*.yml` | `getting-started/building-from-source.md`, `contributing.md` |

---

## 9. Vibecoding Pitfalls Checklist

- [ ] **Default to classic `DockingManager`:** Choose battle-tested classic `DockingManager` (`ZonePlacementStrategy` + `ToolboxVisibilityBehavior` per `guides/caliburn-micro.md` for `IToolbox`) unless a VS Code / Rider 6-zone `ToggleDockingManager` UI is explicitly requested.
- [ ] **No `nuget.org` `Dirkster.AvalonDock*`, legacy `AvalonDock.*` / unprefixed XAML, `System.Text.Json`, or OOB DLLs:** Use `AvalonDox*` (`ProjectReference` to `source/Components/*` or packed local feed + `<packageSourceMapping>`), explicit `xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"`, `M.E.DI*` `[2.1.1]`, and zero `System.Text.Json` / `System.Memory` on `net48`.
- [ ] **No `netstandard2.0` boundary leaks:** `Core`, `Mvvm`, `DependencyInjection`, and `Serializer.Xml` must never reference `System.Windows.*`.
- [ ] **Caliburn.Micro `6.0.15-beta`+ purity (`CS0612;CS0618;CS0672` as errors):** Zero `CommunityToolkit.Mvvm`, `.Wait()`/`.Result`, or `[Obsolete]` `OnInitializeAsync`/`OnActivateAsync`; leaf `FrameworkElement` for guarded `KeyTrigger`s.
- [ ] **Container-typed styles & `Id` ↔ `ContentId`:** Switch `PanesStyleSelector` on `container`, bind `Title="{Binding Model.Title}"` & `ContentId="{Binding Model.Id}"`, use `Name="..."` (not `x:Name`) on `LayoutAnchorablePane`, and set `IsVirtualizing* = false` for `TabControlEx` caching (`KQ-02`).
- [ ] **Window policy, view hosting & parentage:** Set `AllowFloatingWindows`/`AllowDetachedWindows` on `IRootDock` when `DockLayout` is bound; use implicit `<DataTemplate DataType=...>` over `LayoutItemTemplate`; guard classic `DockingManager` `Show()`/`Hide()` against `IsDetached` (`KI-001`); set `Parent = null` after `RemoveFromLayout()` before `AddToLayout`.
- [ ] **Valid custom themes & frozen `Freezable`s:** Never merge `VS2022/Generic.xaml` standalone without `VS2022*Theme` or `VsTheme`; use `AvalonDox_Expression_BaseColor10` (not `BaseColor8`) for `Expression` accents; freeze constant Freezables (`po:Freeze="True"` / `.Freeze()`); clone frozen `WindowChrome` (`KQ-17`).
- [ ] **Scope gates & strict verification:** Honor `FrameWorklessMVVMTestApp` & `TestApp` scope gates; pass `dotnet build --warnaserror`, `dotnet test ... -m:1` (never `Application.Current.Shutdown()`), and `Test-Docs.ps1 -Strict` (`0` errors, `0` warnings).
