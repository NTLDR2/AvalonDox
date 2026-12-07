# AGENTS.md — AvalonDock v5 Guide for Humans & AI Coding Agents

Authoritative orientation for **AvalonDock v5** (`v5.1.0` on `master`, NuGet prefix `Dirkster.AvalonDock*`, planned rebrand to **`AvalonDox`**).

> [!IMPORTANT]
> **Sources of Truth:**
> - **Fork Docs (`documentation/`):** **43-page** site validated by `.github/scripts/Test-Docs.ps1 -Strict` and deployed by `.github/workflows/docs.yml` (includes `api-reference/known-engine-quirks.md` [`KQ-01`..`KQ-17`], `concepts/source-code-map.md`, and `fork-differences.md`).
> - **Engine Internals Skill (`.agents/skills/avalondock-internals/SKILL.md`):** 9-part internal architecture reference—always read before editing `source/Components/*`.
> - **Caliburn.Micro Internals Skill (`.agents/skills/caliburn-micro-internals/SKILL.md`):** Local-first (`C:\SOFTDEV\Caliburn.Micro`, fallback [NTLDR2/Caliburn.Micro](https://github.com/NTLDR2/Caliburn.Micro)) guide to `Caliburn.Micro 6.0.15-beta` on `net48` WPF—always read before Caliburn.Micro work.
> - **SOMAFRAME Reference Skill (`.agents/skills/somaframe-reference/SKILL.md`):** Read-only `C:\SOFTDEV\SomaFrameQD-research` (*Gemini*) reference with translation firewall against Caliburn 3.x/4.x `.Wait()` deadlocks and thin-library notes.
> - **Roadmap, Issues & Fork Delta:** `ROADMAP.md` (cancelled Phase 3 BCIL, **`AvalonDox`** rebrand, `SomaFrameQD` vendoring), `KNOWN_ISSUES.md` (`KI-001`), and `Dirkster99_vs_NTLDR2-fork_differences.md`.

---

## 1. What Is AvalonDock v5?

WPF document and tool-window docking system (`https://github.com/NTLDR2/AvalonDock` XAML namespace, Ms-PL license) built around six pillars:

1. **Strict `netstandard2.0` / `net48` Split, Zero `System.Text.Json` & Zero OOB Bloat:** `Core`, `Mvvm`, `DependencyInjection` (`M.E.DI*` pinned to exact `[2.1.1]` via `source/vendor/nuget`), and `Serializer.Xml` target **`netstandard2.0`** (0 WPF deps); WPF libraries, samples, and tests target **`net48`** (Win7 SP1 x64–Win11, **0 `System.Text.Json`, 0 OOB BCL DLLs**).
2. **Two Root Controls:** **`DockingManager`** (classic VS 4-edge auto-hide flyouts, splits, `DocumentsSource`/`AnchorablesSource`, `DockLayout`) and **`ToggleDockingManager`** *(subclasses `DockingManager`)* (VS Code / Rider 6-zone sidebars, `DockLayoutPriority`, `IToolbox.Shortcut`, 6-zone drag overlay).
3. **Caliburn.Micro First, MVVM & Secondary DI:** Primary **Caliburn.Micro `6.0.15-beta`** (`SimpleContainer`) hosting (`AvalonDockCodeApp`, `ExperimentalTestApp`, `CaliburnDockTestApp`, `AvalonDox.Diagnostics` `ThemeSuperTestApp`), zero-dep `AvalonDock.Mvvm` (`IDockLayoutService` + `SideToggleManager`), and secondary `IServiceCollection` (`services.AddDockLayoutService(dock => ...)`).
4. **DTO XML Persistence:** `LayoutRoot` ↔ 17 plain DTOs (`AvalonDock.Core.Serialization.Dto`), powering `XmlLayoutSerializer` (v4 XML compatible) and custom `LayoutSerializerBase` subclasses.
5. **Dual Multi-Window Modes:** Owned borderless floating windows (`LayoutFloatingWindowControl`, `AllowFloatingWindows = true`) **plus** unowned OS tool windows (`DetachedAnchorableWindow` / **"Window"** mode, `AllowDetachedWindows = true`).
6. **3-Tier Theme Engine:** `Type1Legacy` (Aero, Expression, Metro, VisualStudio2010-Blue + core `GenericTheme`), `Type2Hybrid` (VS2013; depends on `Type3New`), and `Type3New` (VS2015/2022/2026 + `VsTheme`); *`Themes.Arc` removed* (`18` built-in themes + `VsTheme`, 5-host live switching).

---

## 2. v4 → v5 Differences & LLM Anti-Hallucination Guardrails

| Area | Wrong / Legacy Pattern (DO NOT USE) | NTLDR2 Fork v5 Pattern (USE THIS) |
| :--- | :--- | :--- |
| **Consumption & `nuget.org`** | `dotnet add package Dirkster.AvalonDock*`, `Install-Package`, or bare `nuget.org` `<PackageReference>` *(pulls upstream `5.1.0` / `Dirkster99` xmlns / `M.E.DI 10.x` OOB / `System.Text.Json`)* | **Not on `nuget.org`.** Use vendored `<ProjectReference>` to `source/Components/*/*.csproj` (keep `source/Directory.Build.*`, `.editorconfig`, `vendor/nuget/`), or local feed packed with `--version-suffix ntldr2` + `<packageSourceMapping>` (`M.E.DI*` `[2.1.1]`) |
| **TFMs & `System.Text.Json`** | `net40`/`net452`/`netcoreapp3.1`/`net5.0+`/`net8.0-windows`, `System.Text.Json`, or `Serializer.Json` | **`net48` only** (WPF/samples/tests) & **`netstandard2.0`** (Core/MVVM/DI/Xml). `System.Text.Json` banned; use `Dirkster.AvalonDock.Serializer.Xml` (`AvalonDock.Serializer.Xml` + `AvalonDock.Core`) |
| **Serialization & Unresolved Items** | `IXmlSerializable` on layout nodes; `args.Model` typed `LayoutContent`; XML `ToolTip`; `Hide` for documents | Subclass `LayoutSerializerBase` (`LayoutRootDto`); `args.Model` is `ISerializableLayoutContent`. Anchorables default to `Remove` (`RemoveFromLayout()`) or opt-in `Hide` (`ParkInHidden()`); unresolved documents always `Close()`. Restore `ToggleDockButton` tooltips via `ToggleDock.SetToolTip((DependencyObject)args.Model, ...)` |
| **XAML URI & Themes** | `https://github.com/Dirkster99/AvalonDock`, `Themes.Arc`, `VS2010Theme`, `/AvalonDock.Themes.VS2013;...`, or standalone merge of `Themes/VS2022/Generic.xaml` *(0 brushes!)* | **`xmlns:avalonDock="https://github.com/NTLDR2/AvalonDock"`**. Base types in `AvalonDock.Themes`; concrete in `Type1Legacy` (`VisualStudio2010BlueTheme` / `"VisualStudio2010-Blue"`), `Type2Hybrid` (`Vs2013*`, also ref `Type3New`), `Type3New` (`VS2015*`/`2022*`/`2026*`/`VsTheme`). Layer custom VS2022 themes over `new VS2022DarkTheme().ThemeResourceDictionary` or `{avalonDock:VsTheme BasePalette=...}`; in `Expression`, `BaseColor10` = accent (`BaseColor8` = pane fill) |
| **`TabControlEx` (`KQ-02`)** | Assuming `IsVirtualizingDocument="True"` / `IsVirtualizingAnchorable="True"` caches tab visuals | **`true` *(default)* = stock `TabControl` tears down visuals on switch.** Set `false` (before pane creation) to cache presenters in `PART_ItemsHolder` |
| **Named XAML Panes** | `<avalonDock:LayoutAnchorablePane x:Name="Zone_LeftTop" />` for `pane.Name` matching | `LayoutElement` lacks `[RuntimeNameProperty]`, so `x:Name` leaves `pane.Name == null`. Always use **`Name="Zone_LeftTop"`** |
| **Styles & `ToggleDock` DPs** | Omitting `ContentId` setter; switching `StyleSelector` on `item is IDockable`; binding `CanPin`/`CanDrag`/`CanDrop`, broken `CanMove` (`KQ-01`), or non-existent `ToggleDock.Zone`/`Order`/`Shortcut`/`IsOpenByDefault` | Bind `Title="{Binding Model.Title}"` & **`ContentId="{Binding Model.Id}"`**; switch `PanesStyleSelector` on **`container`** (`LayoutAnchorableItem` vs `LayoutDocumentItem`); bind only `CanClose`/`CanFloat` (`LayoutAnchorableItem` adds `CanHide`). `ToggleDock` has only `Icon`, `ToolTip`, `IconTemplate`; `DockingManager.DocumentTemplate` does not exist |
| **Anchorable Lifecycle** | `Show()` on unparented anchorable, or `AddToLayout` right after `RemoveFromLayout()` | `AddToLayout` requires `Parent == null`; `Show()` restores `IsHidden == true`; `RemoveFromLayout()` leaves `Parent == PreviousContainer` (set `Parent = null` before re-adding). `Suspend*SourceBinding` are `bool` properties |
| **Secondary DI (`[2.1.1]`)** | `M.E.DI` `2.1.1+`/`8.x`/`10.x`, or assuming `ConfigureToggleDock(...)` auto-applies `ButtonSize`/`LayoutPriority` | Secondary path; pins `M.E.DI*` to `[2.1.1]`. `AddDockLayoutService` only pushes `AllowFloatingWindows`/`AllowDetachedWindows` onto `IRootDock`; copy `ToggleDockOptions` (`LayoutPriority` is `string`) onto `ToggleDockingManager` manually (guard `IDisposable` `AddToolbox<T>()` double-dispose — `KQ-16`) |
| **`CommunityToolkit.Mvvm` Ban** | `CommunityToolkit.Mvvm` (`ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`) or `Mvvm.CommunityToolkit` | **Permanently banned.** **Caliburn.Micro (`6.0.15-beta`)** is a full MVVM framework (`Screen`, `Conductor<T>`, `IGuardClose`, conventions, `IEventAggregator`, `SimpleContainer`) |
| **Caliburn.Micro `6.0.15-beta`+** | Caliburn `4.0.x`, `DisplayRootViewFor<T>()`, `[Obsolete]` `OnInitializeAsync`/`OnActivateAsync`, `.Wait()`/`.Result`, `RelayCommand`, unfiltered `ActiveContent` ↔ `ActiveItem`, guarded `<cal:ActionMessage>` on `<Window>`, or assuming a BCIL exists *(Phase 3 cancelled)* | Enforce `WarningsAsErrors` `CS0612;CS0618;CS0672`. Use `await DisplayRootViewForAsync<T>()`, `OnInitializedAsync`/`OnActivatedAsync`/`OnDeactivateAsync`/`CanCloseAsync`, explicit `bool IDockable.IsActive`, `cal:Message.Attach`/`x:Name`, leaf `FrameworkElement` `KeyTrigger`, FIFO `DocumentClosing` → `IConductor.CloseItemAsync`, and `dockManager.Loaded` for layout snapshot/restore (`guides/caliburn-micro.md`) |
| **View Hosting** | `DockingManager.LayoutItemTemplate` with `cal:View.Model="{Binding}"` | Use implicit `<DataTemplate DataType="{x:Type MyDockableBase}">` in `Application.Resources` (`LayoutItemTemplate` gets `DataContext = LayoutItem.View` in docked/floating panes vs `ViewModel` in `DetachedAnchorableWindow`; implicit templates & type-matched `DataTemplateSelector`s returning `null` for `ContentPresenter` get `DataContext = ViewModel` everywhere) |
| **Sample Scope Gates** | Consulting `source/FrameWorklessMVVMTestApp/` or `source/TestApp/` during normal v5 / Caliburn.Micro work | **`FrameWorklessMVVMTestApp`:** **ONLY** on explicit user prompt to **(1) go FrameWorkless** **OR (2) circumvent `Caliburn.Micro`**. **`TestApp`:** ~2012 Xceed + `WindowsFormsHost` target coupled solely to `FlaUITestBase` (`Category=FlaUI`)—exclude from MVVM context |

---

## 3. Package & Layer Architecture (8 NuGet Packages)

```text
Host App
  ├── AvalonDock.DependencyInjection (netstandard2.0, M.E.DI & Abstractions [2.1.1], 0 OOB deps) ──► AvalonDock.Mvvm + AvalonDock.Core
  ├── AvalonDock.Mvvm (netstandard2.0, 0 deps) & AvalonDock.Serializer.Xml (netstandard2.0, 0 deps) ──► AvalonDock.Core
  ├── AvalonDock.Themes.Type2Hybrid (net48, 0 NuGet deps) ──► AvalonDock + AvalonDock.Themes.Type3New
  ├── AvalonDock.Themes.{Type1Legacy,Type3New} (net48, 0 NuGet deps) ──► AvalonDock
  └── AvalonDock (net48 WPF: DockingManager, ToggleDockingManager, Layout*, Controls*) ──► AvalonDock.Core
```

| Project (`source/Components/…`) | NuGet Package | TFM | Public Namespace(s) |
| :--- | :--- | :--- | :--- |
| `AvalonDock.Core` | `Dirkster.AvalonDock.Core` | `netstandard2.0` | `AvalonDock.Core`, `.Events`, `.Serialization`, `.Serialization.Dto`, `AvalonDock.Controls` *(overlay rules)* |
| `AvalonDock` | `Dirkster.AvalonDock` | `net48` | `AvalonDock`, `.Layout`, `.Controls`, `.Themes`, `.Themes.Type1Legacy` *(`GenericTheme`)*, `.Converters`, `.Serialization`, `Microsoft.Windows.Shell` *(`AvalonDock.Commands` & `Standard` are internal)* |
| `AvalonDock.Mvvm` | `Dirkster.AvalonDock.Mvvm` | `netstandard2.0` | `AvalonDock.Mvvm` |
| `AvalonDock.DependencyInjection` | `Dirkster.AvalonDock.DependencyInjection` | `netstandard2.0` | `AvalonDock.DependencyInjection` |
| `AvalonDock.Serializer.Xml` | `Dirkster.AvalonDock.Serializer.Xml` | `netstandard2.0` | `AvalonDock.Serializer.Xml` |
| `AvalonDock.Themes.Type1Legacy` | `Dirkster.AvalonDock.Themes.Type1Legacy` | `net48` | `AvalonDock.Themes.Type1Legacy`, `AvalonDock.Themes.Type1Legacy.Controls` |
| `AvalonDock.Themes.Type2Hybrid` | `Dirkster.AvalonDock.Themes.Type2Hybrid` | `net48` | `AvalonDock.Themes.Type2Hybrid`, `AvalonDock.Themes.Type2Hybrid.Themes` |
| `AvalonDock.Themes.Type3New` | `Dirkster.AvalonDock.Themes.Type3New` | `net48` | `AvalonDock.Themes.Type3New`, `AvalonDock.Themes.Type3New.Themes` |

---

## 4. Core Engine Invariants (Read `avalondock-internals` + `known-engine-quirks.md` First)

1. **Three Parallel Trees:** MVVM `IRootDock` ↔ logical `LayoutRoot` (7 branches; `LayoutRoot` & `LayoutFloatingWindow` inherit `LayoutElement`, **not** `LayoutGroup<T>`) ↔ visual `ILayoutControl`s.
2. **`LayoutItem` & Depth-Sorted `LogicalChildren`:** `LayoutItem` (`DataContext = this`, `Model = Content`, single `View` presenter, `SetCurrentValue` seeding except local `IsSelected`/`IsActive`/`Visibility` in `SetDefaultBindings()`); `DockingManager.LogicalChildren` sorts by **descending visual depth**.
3. **Grids & `TabControlEx`:** `LayoutGridControl<T>` + `LayoutGridResizerControl` (`OnFixChildrenDockLengths` coerces `*PaneGroup` split axes to `1*`; `ResizableAbsoluteDock*` handles shrink-to-fit); `TabControlEx` caches presenters in `PART_ItemsHolder` only when `IsVirtualizing* = false` (`KQ-02`).
4. **MVVM Sync:** `LayoutSyncBridge` records `_contentToSide` *before* `_anchorableModels.Add`, pushes `IRootDock` window policy one-way, and ignores `IToolbox.IsOpen`/`Shortcut` on classic `DockingManager` (`KQ-10`). `OnDockLayoutChanged` installs `DockAlignmentStrategy` *after* initial `Attach()`.
5. **`ToggleDockingManager`:** 2 vertical rails with 6 `ToggleDockButtonBar`s (`ToggleDockBar_LeftTop`..`BottomRight`, `net48` UIA peers), exclusive-per-zone / simultaneous-across-zones toggling, saved-layout-safe `IToolbox.IsOpen` sync (`MoveAnchorableToZone` does not update `IToolbox.Zone` — `KQ-12`), and window `IToolbox.Shortcut` `KeyBinding`s.
6. **Windowing & Airspace:** Tear-off `LayoutFloatingWindowControl` (clone frozen `WindowChrome` before mutating `ResizeBorderThickness` — `KQ-17`) vs unowned `DetachedAnchorableWindow` (`View` transfer + screen clamping; see `KNOWN_ISSUES.md` `KI-001`); single reused `OverlayWindow` per host (`ContentDocking` fires on drag-drop/commands only, not direct `Dock()` — `KQ-04`); `LayoutAutoHideWindowControl : HwndHost`.
7. **DTO XML & Themes:** `LayoutDtoMapper` (`SelectedContentIndex` reconciliation & internal `RestoreLastFocusedDocument()`), `XmlLayoutSerializer` (v4 UTF-8/16 & bool normalization), `FixupLayout` (`PreviousContainerId` relinking, `RemoveFromLayout()` vs `ParkInHidden()`, `CollectGarbage()`), and 5-host `ThemeResourceAttacher` (`88` `Type3New` vs `92` `Type2Hybrid` `ResourceKeys`, 100% frozen Freezables; `Type1Legacy` renders tab `IconSource` by default, `VS2013`–`VS2026` text-only).

---

## 5. Build, Test, Pack & Docs Lint Commands

Prerequisites: Windows (`UseWPF=true`), `.NET 8.0` SDK (`LangVersion` 12; NUnit 4.3.x) + `.NET Framework 4.8` Developer Pack. `source/AvalonDock.Components.slnf` builds only the 8 hermetically isolated component libraries (`TreatWarningsAsErrors=true`, `ImportDirectoryPackagesProps=false`, `ManagePackageVersionsCentrally=false`, `source/Directory.Build.targets`, `root = true` `source/.editorconfig`). **Always pass `-m:1` to `dotnet test`**:

```powershell
dotnet restore source/AvalonDock.sln
dotnet build source/AvalonDock.sln --configuration Release --no-restore --warnaserror
dotnet build source/AvalonDock.Components.slnf --configuration Release --warnaserror
dotnet pack source/AvalonDock.Components.slnf --configuration Release --no-build --version-suffix ntldr2 -o ./artifacts/nupkgs

# Unit/STA tests, single fixture, FlaUI UIA3 tests & full 713-test Admin runner:
dotnet test source/AvalonDock.sln --configuration Release --no-build --filter "Category!=FlaUI" -m:1
dotnet test source/AutomationTest/AvalonDockTest/AvalonDockTest.csproj --configuration Release --no-build --framework net48 --filter "FullyQualifiedName~LayoutSyncBridgeTests" -m:1
dotnet test source/AvalonDock.sln --configuration Release --no-build --filter "Category=FlaUI" --framework net48 -m:1
.\Run-AllTests-Admin.ps1 -NoBuild -RetryFailed

# Strict documentation CI gate (run after ANY edit to documentation/** or file move in source/Components/**):
powershell -NoProfile -ExecutionPolicy Bypass -File .github/scripts/Test-Docs.ps1 -Strict
powershell -NoProfile -ExecutionPolicy Bypass -File .github/scripts/Test-Docs.ps1 -FixGuardrails
```

---

## 6. Testing Architecture & Critical STA / FlaUI Rules

Tests live in `source/AutomationTest/AvalonDockTest/` (**NUnit 4**):
1. **Unit / `[Apartment(ApartmentState.STA)]` Tests (`Category!=FlaUI`):** Direct model, DTO/XML, MVVM, DI, and theme tests.
2. **Hosted Window STA Tests (`AutomationTestBase` in `TestHelpers/`):** Live WPF windows via `TestHost` + `ThreadExecutor.RunCodeAsSTA(...)` on a shared `TestApp` `Application`.
   - **CRITICAL — NEVER CALL `Application.Current.Shutdown()` IN FIXTURES OR TESTS:** `IsShuttingDown` permanently breaks `pack://application:,,,` loading (`Themes/generic.xaml`) for all subsequent fixtures in the `AppDomain`. Close individual `Window`s in `[TearDown]`; assembly-end teardown runs once via `AssemblyTestHostTearDown` → `TestHost.ShutdownOnAppDomainUnload()`.
3. **FlaUI UIA3 Tests (`FlaUI/*.cs`, `[Category("FlaUI")]`):** `FlaUITestBase` launches `TestApp.exe`; `ToggleDockFlaUITestBase` (`[Category("ToggleDock")]`) launches `AvalonDockCodeApp.exe`.

---

## 7. Code Style, Static Analysis, Docs Standards & Commits

- **C# (`source/.editorconfig`):** **Tabs**, UTF-8 no-BOM, CRLF (`.gitattributes`), no final newline (`SA1518`), Allman braces, `using` outside `namespace`, `<LangVersion>12</LangVersion>`, XML docs required on `public`/`protected` (`CS1591`/`SA1600`), `StyleCop.Analyzers` (host escape hatch `EnableAvalonDockAnalyzers=false`) + `NetAnalyzers` + `SonarAnalyzer.CSharp` + `Metrics`.
- **Docs (`documentation/`):** UTF-8 no-BOM + CRLF; relative Markdown links only (no `{% link %}` / `{{ site.baseurl }}`); inlined `fork-guardrails.md` block; disk-verified `**Source:** \`source/Components/...\`` pointers under engine/API/theme/concept H2s; blockquoted Just-the-Docs callouts; `0` errors / `0` warnings under `Test-Docs.ps1 -Strict`.
- **Commits:** `[Fix|Feature] #<TicketID> - [<Topic>] <What was done>` (or `[Fix|Feature] [<Topic>] <What was done>` when unticketed).

---

## 8. Repository & Documentation Lookup Map

| Topic | Source (`source/…`) | Docs (`documentation/…` & root) |
| :--- | :--- | :--- |
| **Engine atlas & quirks (`KQ-01`..`17`, `KI-001`)** | `Components/*` | `concepts/source-code-map.md`, `concepts/architecture.md`, `api-reference/known-engine-quirks.md`, root `KNOWN_ISSUES.md` |
| **Fork delta, packaging & installation** | `Directory.Build.*`, `AvalonDock.Components.slnf`, `vendor/nuget/` | `fork-differences.md`, `getting-started/installation.md`, root `Dirkster99_vs_NTLDR2-fork_differences.md` |
| **Root `DockingManager` & events** | `Components/AvalonDock/DockingManager.cs`, `*EventArgs.cs` | `api-reference/docking-manager.md`, `api-reference/events.md` |
| **`ToggleDockingManager` & 6-zone bars** | `Components/AvalonDock/Toggle*.cs`, `Controls/Toggle*.cs`, `AvalonDockCodeApp/` | `guides/toggle-docking-manager.md`, `api-reference/toggle-docking-manager.md` |
| **Layout tree, proportions & `CollectGarbage`** | `Components/AvalonDock/Layout/*.cs`, `DefaultLayoutEngine.cs` | `concepts/layout-model.md`, `concepts/documents-and-anchorables.md`, `api-reference/layout-classes.md` |
| **Controls, `TabControlEx`, `LayoutItem`** | `Components/AvalonDock/Controls/*.cs`, `Converters/*.cs` | `api-reference/controls.md`, `api-reference/known-engine-quirks.md` |
| **Floating, `DetachedAnchorableWindow`, drag** | `Components/AvalonDock/Controls/*Floating*.cs`, `DetachedAnchorableWindow.cs`, `DragService.cs`, `OverlayWindow.cs` | `concepts/floating-windows.md`, `api-reference/controls.md`, root `KNOWN_ISSUES.md` |
| **Caliburn.Micro `6.0.15-beta`+ *(primary)*** | `AvalonDockCodeApp/`, `ExperimentalTestApp/`, `CaliburnDockTestApp/`, `Components/AvalonDock.Mvvm/*.cs` | `guides/caliburn-micro.md`, `tutorials/mvvm-ide.md`, `getting-started/quick-start.md`, `.agents/skills/{caliburn-micro-internals,somaframe-reference}/SKILL.md` |
| **Core contracts, `AvalonDock.Mvvm`, sync** | `Components/AvalonDock.Core/*`, `AvalonDock.Mvvm/*`, `AvalonDock/LayoutSyncBridge.cs` | `guides/mvvm.md`, `api-reference/core-and-mvvm.md` |
| **Secondary DI (`[2.1.1]` pin)** | `Components/AvalonDock.DependencyInjection/*`, `AvalonDock/ThemeManager.cs`, `vendor/nuget/` | `guides/dependency-injection.md`, `tutorials/dependency-injection-app.md` |
| **DTO XML Serialization** | `Components/AvalonDock.Core/Serialization/*`, `AvalonDock/Serialization/LayoutDtoMapper.cs`, `AvalonDock.Serializer.Xml/*` | `guides/serialization.md`, `tutorials/layout-persistence.md` |
| **Themes (`Type1Legacy`/`2Hybrid`/`3New`)** | `Components/AvalonDock/Themes/*`, `AvalonDock.Themes.*`, sibling `C:\SOFTDEV\AvalonDox.Diagnostics` | `guides/{theming,custom-themes}.md`, `tutorials/styling-and-theming.md`, `themes/*.md`, `.agents/skills/theme-super-test-bridge/SKILL.md` |
| **Migration (v4 & Caliburn 4.x)** | — | `migration/index.md`, `migration/breaking-changes.md`, `fork-differences.md` |
| **FrameWorkless Mode B *(explicit gate ONLY)*** | `FrameWorklessMVVMTestApp/`, `AutomationTest/.../FrameWorklessMVVMTestAppTests.cs` | `source/FrameWorklessMVVMTestApp/{README.md,AGENTS.md}` *(excluded from `documentation/`)* |
| **Tests & docs CI lint** | `AutomationTest/AvalonDockTest/**`, `.github/scripts/Test-Docs.ps1`, `.github/workflows/*.yml` | `getting-started/building-from-source.md`, `contributing.md` |

---

## 9. Vibecoding Pitfalls Checklist

- [ ] **No `nuget.org` `Dirkster.AvalonDock*` installs, `System.Text.Json`, or OOB BCL DLLs:** Use vendored `ProjectReference` (`source/Components/*`) or `--version-suffix ntldr2` local feed + `<packageSourceMapping>`; keep `M.E.DI*` at exact `[2.1.1]` and zero `System.Text.Json` / `System.Memory` on `net48`.
- [ ] **No `netstandard2.0` boundary leaks:** `Core`, `Mvvm`, `DependencyInjection`, and `Serializer.Xml` must never reference `System.Windows.*`.
- [ ] **Caliburn.Micro `6.0.15-beta`+ purity (`CS0612;CS0618;CS0672` as errors):** Zero `CommunityToolkit.Mvvm`; zero `.Wait()`/`.Result` on async Caliburn methods; zero `[Obsolete]` `OnInitializeAsync`/`OnActivateAsync`; leaf `FrameworkElement` for guarded `KeyTrigger`s.
- [ ] **Container-typed styles & `Id` ↔ `ContentId`:** Switch `PanesStyleSelector` on `container` (`LayoutAnchorableItem` vs `LayoutDocumentItem`), bind `Title="{Binding Model.Title}"` and `ContentId="{Binding Model.Id}"`, use `Name="..."` (not `x:Name`) on `LayoutAnchorablePane`, and set `IsVirtualizing* = false` when `TabControlEx` presenter caching is needed (`KQ-02`).
- [ ] **Window policy, view hosting & anchorable parentage:** Set `AllowFloatingWindows`/`AllowDetachedWindows` on `IRootDock` when `DockLayout` is bound; use implicit `<DataTemplate DataType=...>` over `LayoutItemTemplate`; guard classic `DockingManager` `Show()`/`Hide()` against `IsDetached` (`KI-001`); set `Parent = null` after `RemoveFromLayout()` before `AddToLayout`.
- [ ] **Valid custom themes & 100% frozen `Freezable`s:** Never merge `VS2022/Generic.xaml` standalone without `VS2022*Theme` or `VsTheme`; use `AvalonDock_Expression_BaseColor10` (not `BaseColor8` pane fill) for `Expression` accents; freeze all constant XAML/C# Freezables (`po:Freeze="True"` / `.Freeze()`), and clone frozen theme `WindowChrome` before mutating `ResizeBorderThickness` (`KQ-17`).
- [ ] **Scope gates & strict verification:** Honor `FrameWorklessMVVMTestApp` and `TestApp` scope gates; pass `dotnet build --warnaserror`, `dotnet test ... -m:1` (never `Application.Current.Shutdown()`), and `.github/scripts/Test-Docs.ps1 -Strict` (`0` errors, `0` warnings).
