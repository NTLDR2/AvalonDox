# AvalonDock v5 Themes Changelog: 29 Nov – 5 Dec 2026

This separate changelog documents all theme bug fixes, theme test suites, theme diagnostic tooling changes, and theme-related sample/documentation updates in the NTLDR2 fork (`v5.1.0`, `net48`) made **after** [29NOV2026_Themes_Changelog.md](29NOV2026_Themes_Changelog.md) (`00f0a7a`, 29 Nov 2026) through 5 Dec 2026.

| # | Work item | Status |
| :--- | :--- | :--- |
| 1 | [`VisualStudio2010-Blue` document pane background flood bugfix](#1-visualstudio2010-blue-document-pane-background-flood-bugfix) | Done, not committed |
| 2 | [`VisualStudio2010-Blue` tool-panel / anchorable dark-stipple bleed-through bugfix](#2-visualstudio2010-blue-tool-panel--anchorable-dark-stipple-bleed-through-bugfix) | Done, not committed |
| 3 | [`TestApp` default theme restored to `VS2022DarkTheme` (`Type3New`) for FlaUI parity](#3-testapp-default-theme-restored-to-vs2022darktheme-type3new) | Done, committed in `2d867a5` |
| 4 | [`ThemeSuperTestApp` extraction to `AvalonDox.Diagnostics` & standalone `ThemeXmlnsAndPackResourceTests`](#4-themesupertestapp-extraction-to-avalondoxdiagnostics--standalone-themexmlnsandpackresourcetests) | Done, not committed (companion repo `f5534d4`) |
| 5 | [Theme-related sample, sidebar UIA, packaging & documentation updates](#5-theme-related-sample-sidebar-uia-packaging--documentation-updates) | Done, committed in `9cccd0b` & `918c212` |

**Verification status (5 Dec 2026):**
- **Build:** `dotnet build source/AvalonDock.sln --configuration Release --no-restore --warnaserror` gives `0` warnings and `0` errors.
- **Unit and STA tests:** `621` of `621` pass with `--filter "Category!=FlaUI" -m:1` (including `0` unfrozen `Freezable`s across all 18 built-in themes in `ThemeFreezeComplianceTests` and `0` line-ending violations in `ComponentDependencyAuditTests`).
- **FlaUI desktop UI-automation suite:** all `3` classic `FlaUI` failures resolved via `Run-AllTests-Admin.ps1` (`2d867a5`, `92 / 92` `FlaUI` tests — `24` `ToggleDock` + `68` classic `FlaUI`, `713 / 713` total at `2d867a5` prior to extracting `ThemeSuperTestApp`).

---

## 1. `VisualStudio2010-Blue` document pane background flood bugfix

**Assembly / File:** `AvalonDock.Themes.Type1Legacy` — [Theme.xaml](AvalonDock.Themes.Type1Legacy/Themes/VisualStudio2010-Blue/Theme.xaml) (`AvalonDock_ThemeVisualStudio2010Blue_DocumentPaneControlStyle`).

### Bug (2012 Xceed template shortcut)
- `LayoutDocumentPaneControl.Background` defaulted to `BaseColor33` (`#3D5277` slate-blue), and focus `MultiDataTrigger`s overwrote `LayoutDocumentPaneControl.Background` with `BaseColor31` (`#FFE8A6` bright gold/yellow) when active and `BaseColor30` (`#CED4DF` silver-blue) when inactive last-focused.
- `ContentPanel` (`Grid.Row="1"`) bound `Background="{TemplateBinding Background}"` with `Padding="0,1,0,2"` and `PART_SelectedContentHost` `Margin="0,2,0,2"`. Whenever a hosted document `UserControl` or view left `Background` unset/`Transparent`, the entire document client area flooded bright yellow (`#FFE8A6`), silver-blue (`#CED4DF`), or slate-blue (`#3D5277`).
- Secondary defects in the same style:
  - Floated documents inside `LayoutDocumentFloatingWindowControl` inherited `White` `Foreground` (`BaseColor10`) from the floating window's dark title bar, causing white-on-white unreadable text once the document surface was white.
  - When all document tabs were closed (`Model.ChildrenCount == 0`), `ContentPanel` remained visible as an opaque slab hiding `DockingManager.Background` (`BaseColor1` diagonal navy stipple).
  - When `Model.ShowHeader == False`, `ContentPanel` kept `BorderThickness="1,0,1,1"` instead of framing all four sides.

### Fix (`VS2013`-style `Row 0` `HeaderAccentBorder` + state-invariant white `ContentPanel`)
- **Style setters:** set `LayoutDocumentPaneControl` defaults to `Background = BaseColor28` (`#FFFFFFFF` White), `Foreground = BaseColor3` (`#FF000000` Black), `BorderBrush = BaseColor33` (`#3D5277`), `BorderThickness = "1,0,1,1"`, and `Padding = "0"`.
- **Dedicated `3 px` header accent strip in `Grid.Row="0"`:** added `<Border x:Name="HeaderAccentBorder" Grid.ColumnSpan="2" Height="3" Margin="1,0,1,0" VerticalAlignment="Bottom" Background="{DynamicResource AvalonDock_ThemeVisualStudio2010Blue_BaseColor33}" />` inside the existing Header `Grid` — preserving `TabControlEx.OnApplyTemplate()`'s non-virtualizing child-index contract (`topGrid.Children[1]` = Header `Grid`, `topGrid.Children[2]` = `ContentPanel` `Border` when `IsVirtualizingDocument="False"`).
- **Tab & padding alignment:** set `HeaderPanel` `Margin="2,0,2,3"`, `MenuDropDownButton` `Margin="0,0,0,3"`, selected `TabItem` `Margin="-1,0,-1,-3"` (with `Content` `Margin="0,0,0,3"`), `ContentPanel` `Padding="0"`, and `PART_SelectedContentHost` `Margin="{TemplateBinding Padding}"`. Unselected tabs sit cleanly on top of the `3 px` strip while the selected tab overlaps `HeaderAccentBorder` flush to the bottom of `Row 0` with zero overhang into `ContentPanel` and zero vertical text jump.
- **Retargeted triggers (`FallbackValue=False`):**
  - `Model.SelectedContent.IsActive == True` sets `TargetName="HeaderAccentBorder" Property="Background"` to `BaseColor31` (`#FFE8A6` gold).
  - `Model.SelectedContent.IsActive == False` and `Model.SelectedContent.IsLastFocusedDocument == True` sets `TargetName="HeaderAccentBorder" Property="Background"` to `BaseColor30` (`#CED4DF` silver-blue).
  - Unfocused split panes retain `HeaderAccentBorder` `Background = BaseColor33` (`#3D5277`).
  - `Model.ChildrenCount == 0` collapses `HeaderAccentBorder` and `ContentPanel` alongside `MenuDropDownButton`, revealing `DockingManager.Background` (`BaseColor1` navy stipple).
  - `Model.ShowHeader == False` sets `ContentPanel.BorderThickness = "1"`.
- **Frozen brushes:** uses existing `po:Freeze="True"` brushes in [Brushes.xaml](AvalonDock.Themes.Type1Legacy/Themes/VisualStudio2010-Blue/Brushes.xaml) (`0` unfrozen `Freezable`s).
- **Tests:** [VisualStudio2010BlueThemeTemplateTests.cs](../AutomationTest/AvalonDockTest/VisualStudio2010BlueThemeTemplateTests.cs) (`6` STA tests including `RenderTargetBitmap` pixel sampling across active, inactive last-focused, and split states; `IsVirtualizingDocument = false`; `ChildrenCount == 0`; `ShowHeader = false`; sub-pixel tab/accent geometry; and floated document `Foreground = Black`).

---

## 2. `VisualStudio2010-Blue` tool-panel / anchorable dark-stipple bleed-through bugfix

**Assembly / File:** `AvalonDock.Themes.Type1Legacy` — [Theme.xaml](AvalonDock.Themes.Type1Legacy/Themes/VisualStudio2010-Blue/Theme.xaml) (`AvalonDock_ThemeVisualStudio2010Blue_AnchorablePaneControlStyle`, `DockingManager`, `LayoutAnchorableControl`, `LayoutAutoHideWindowControl`, `ToggleAnchorablePaneControlStyle`).

### Bug (2012 Xceed copy-paste across tool-panel host modes)
- `AnchorablePaneControlStyle` copied `Background="{Binding Model.Root.Manager.Background, RelativeSource={RelativeSource Self}}"` and `Foreground="{Binding Model.Root.Manager.Foreground, RelativeSource={RelativeSource Self}}"` from light-workspace themes (`Generic`, `Metro`, `Aero`). Because `VisualStudio2010-Blue` sets `DockingManager.Background` to `BaseColor1` (the dark navy diagonal stipple `DrawingBrush`: `#2C3D5A` / `#35496A` / `#293955`), transparent tool views in both **docked** and **undocked/floating** `LayoutAnchorablePaneControl`s painted dark text over dark navy stipple.
- `LayoutAutoHideWindowControl` set `Background` to `BaseColor5` (`#293955` solid dark navy) with no `AnchorableStyle` foreground or border; `ToggleAnchorablePaneControlStyle` (`ToggleDockingManager`) also bound `LayoutAnchorableControl.Background` to `Model.Root.Manager.Background`; and `DockingManager` lacked an explicit `Foreground` setter to insulate content from a dark outer shell `Window.Foreground`.

### Fix (consistent `SystemColors.ControlBrushKey` surface + `1 px` `#3D5277` frame across all tool hosts)

| Host mode | Control / Style updated | Change applied |
| :--- | :--- | :--- |
| **Docked tool pane** | `AvalonDock_ThemeVisualStudio2010Blue_AnchorablePaneControlStyle` | Set `Background = SystemColors.ControlBrushKey` (`ContentPanel` in `Grid.Row="0"`) and `Foreground = SystemColors.ControlTextBrushKey`; kept `Grid.Row="1"` bottom tab strip transparent over dark navy so white-text unselected bottom tabs remain readable. Updated selected bottom tab (`Selector.IsSelected == true`) `Background` to `SystemColors.ControlBrushKey`, `Foreground` to `SystemColors.ControlTextBrushKey`, and `BorderBrush` from `BaseColor8` (`White`) to `BaseColor33` (`#3D5277`). Compatible with `IsVirtualizingAnchorable = false`. |
| **Undocked / Floating (`Float()`)** | `AnchorablePaneControlStyle` + `LayoutAnchorableControl` | Floating `LayoutAnchorablePaneControl` inherits the same `SystemColors.ControlBrushKey` / `ControlTextBrushKey` surface (`Grid.Row="1"` multi-tab strip keeps `#293955` dark navy backdrop). `LayoutAnchorableControl` sets `BorderBrush = BaseColor33` (`#3D5277`) and `BorderThickness = "1,0,1,1"`, collapsing `Bd.BorderThickness` to `"0"` when `IsFloating && IsDirectlyHostedInFloatingWindow` to prevent double-framing inside `WindowBorder`. |
| **Auto-hide slide-out flyout** | `LayoutAutoHideWindowControl` | Replaced `BaseColor5` (`#293955`) `Background` with `SystemColors.ControlBrushKey`, and added `AnchorableStyle` (`BasedOn` `LayoutAnchorableControl`) setting `Foreground = SystemColors.ControlTextBrushKey`, `BorderBrush = BaseColor33` (`#3D5277`), and `BorderThickness = "1"`. |
| **`ToggleDockingManager` 6-zone sidebar** | `ToggleAnchorablePaneControlStyle` | Replaced `Model.Root.Manager.Background` on `LayoutAnchorableControl` with `Background = SystemColors.ControlBrushKey`, `Foreground = SystemColors.ControlTextBrushKey`, `BorderBrush = BaseColor33` (`#3D5277`), and `BorderThickness = "1"`. |
| **Outer `DockingManager` shell insulation** | `DockingManager` style | Added `<Setter Property="Foreground" Value="{DynamicResource {x:Static SystemColors.ControlTextBrushKey}}" />` (while `DetachedAnchorableWindow` and `DockAsDocument` already used light surfaces). |

- **Tests:** [VisualStudio2010BlueAnchorableTemplateTests.cs](../AutomationTest/AvalonDockTest/VisualStudio2010BlueAnchorableTemplateTests.cs) (`4` test methods / `5` STA test cases covering `IsVirtualizingAnchorable` `true` and `false`, dark outer `Window.Foreground = White` insulation, 2-tab bottom strip contrast, single-pane floating inner border collapse, `LayoutAutoHideWindowControl` flyout styling, and `ToggleDockingManager` opened toolbox surface).

---

## 3. `TestApp` default theme restored to `VS2022DarkTheme` (`Type3New`)

*Committed in `2d867a5`.*

- **Files:** `source/TestApp/TestApp.csproj`, `source/TestApp/MainWindow.xaml`, `source/TestApp/MainWindow.xaml.cs`.
- **Bug:** Following the earlier removal of `Themes.Arc` (`<ArcDarkTheme />` in `31859d3`), `TestApp` fell back to `<ExpressionDarkTheme />` (`Type1Legacy`), whose legacy template chrome dimensions broke two `Category=FlaUI` desktop tests (`FloatingWindow_HasReasonableSize_Issue174` and `SaveAndLoadLayout_RestoresDetachedWindow`).
- **Fix:** Added a `<ProjectReference>` to `AvalonDock.Themes.Type3New` in `TestApp.csproj`, restored `<avalonDock:VS2022DarkTheme />` as both the XAML startup theme and `OnSwitchTheme` fallback, and added a checked `"VS 2022 Dark"` item to `TestApp`'s `Theme` menu — resolving the classic `FlaUI` theme regressions and closing the `FlaUI` follow-up noted in `29NOV2026_Themes_Changelog.md` (`713 / 713` tests passing across Unit/STA + `FlaUI` via `Run-AllTests-Admin.ps1` at `2d867a5`).

---

## 4. `ThemeSuperTestApp` extraction to `AvalonDox.Diagnostics` & standalone `ThemeXmlnsAndPackResourceTests`

- **Companion extraction (companion repo commit `f5534d4`, working tree cleanup in this repo):** extracted `source/ThemeSuperTestApp` (the 18-theme visual debugger, Freezable/dictionary auditor, constructor profiler, and XML `AgentBridge`) along with its app-coupled STA test files (`ThemeSuperTestAppDiagnosticsTests.cs`, `ThemeSuperTestAppAgentBridgeTests.cs`) out of `source/AvalonDock.sln` into the standalone sibling repository `C:\SOFTDEV\AvalonDox.Diagnostics` ([NTLDR2/AvalonDox.Diagnostics](https://github.com/NTLDR2/AvalonDox.Diagnostics)). Updated [SKILL.md](../../.agents/skills/theme-super-test-bridge/SKILL.md), `.gitignore`, `AvalonDockTest.csproj`, `ComponentDependencyAuditTests.cs`, and repository documentation to point to the standalone repository.
- **Standalone in-repo replacement tests:** added [ThemeXmlnsAndPackResourceTests.cs](../AutomationTest/AvalonDockTest/ThemeXmlnsAndPackResourceTests.cs) (`2` STA tests) so `AvalonDock.sln` retains direct regression coverage without `ThemeSuperTestApp`:
  - `XmlnsDefinitions_ResolveAllFourThemeAssemblies_AndRejectLegacyUri`: verifies all 4 WPF core/theme assemblies (`AvalonDock`, `AvalonDock.Themes.Type1Legacy`, `AvalonDock.Themes.Type2Hybrid`, `AvalonDock.Themes.Type3New`) omit legacy `https://github.com/Dirkster99/AvalonDock` `[XmlnsDefinition]` mappings, reject legacy `XamlReader.Parse` URIs, and resolve `GenericTheme`, `ExpressionDarkTheme`, `Vs2013DarkTheme`, `VS2026DarkTheme`, `VS2015LightTheme`, unprefixed `VS2022BlueTheme`, and `{avalonDock:VsTheme Path=...}` / `{vs:VsTheme Path=...}` under `https://github.com/NTLDR2/AvalonDock`.
  - `Type1Legacy_PackImageResources_DecodeCleanly`: verifies `pack://application:,,,/AvalonDock.Themes.Type1Legacy;component/...` PNG resources decode cleanly via `BitmapImage` across `Aero`, `Expression`, `Metro`, and `VisualStudio2010-Blue`.

---

## 5. Theme-related sample, sidebar UIA, packaging & documentation updates

*Committed in `9cccd0b` (29 Nov 2026) and `918c212` (4 Dec 2026).*

- **Theming docs decoupled from `CommunityToolkit.Mvvm` (`9cccd0b`):** updated [theming.md](../../documentation/guides/theming.md) and [styling-and-theming.md](../../documentation/tutorials/styling-and-theming.md) to replace `ObservableObject` / `[ObservableProperty]` theme-switcher ViewModels with zero-dependency `INotifyPropertyChanged`, and removed the obsolete third-party theme sample `source/MLibTest`.
- **`AvalonDockCodeApp` live `VS2026` palette sync & `ToggleDockButtonBar` UIA peers (`9cccd0b`):** migrated `AvalonDockCodeApp` (`VS2026DarkTheme` / `VS2026LightTheme` on `ToggleDockingManager`) to `Caliburn.Micro 6.0.15-beta` with application-scoped `Views/AppResources.xaml` and `ShellView.ApplyAppThemePalette(bool isDark)` so `DetachedAnchorableWindow` and floating windows stay in sync during live dark/light switching (`AvalonDockCodeAppTests`), and overrode `ToggleDockButtonBar.OnCreateAutomationPeer()` ([ToggleDockButtonBar.cs](AvalonDock/Controls/ToggleDockButtonBar.cs)) so themed 6-zone sidebar bars and buttons expose UIA3 `List` / `DataItem` (`PatternInterface.Toggle`) automation peers on `net48`.
- **Hermetic theme package builds & `CR+LF` line-ending enforcement (`918c212`):** added [AvalonDock.Components.slnf](../AvalonDock.Components.slnf) (covering the 8 shipped libraries including `AvalonDock.Themes.Type1Legacy`, `AvalonDock.Themes.Type2Hybrid`, and `AvalonDock.Themes.Type3New`) with CI `dotnet pack --no-build` validation (and removed `nuget.org` push secrets from `release.yml`), and added `ComponentDependencyAuditTests.RepositoryLineEndings_EnforceWindowsCrLf_WithZeroBareLfOrBareCr` to enforce Windows `CR+LF` across all theme XAML and C# files.

---

## 6. Behavioral and visual impact summary

Zero public API breaking changes were introduced after 29 Nov 2026. Behavior and visual changes are limited to:

| Change | Scope | Impact |
| :--- | :--- | :--- |
| `VisualStudio2010-Blue` document pane `ContentPanel` stays `#FFFFFFFF` White with `3 px` `HeaderAccentBorder` (`#FFE8A6` / `#CED4DF` / `#3D5277`) | `AvalonDock.Themes.Type1Legacy` | Visual bugfix only; transparent document views no longer flood yellow, silver-blue, or slate-blue, and floated documents keep black text |
| `VisualStudio2010-Blue` tool panels use `SystemColors.ControlBrushKey` + `ControlTextBrushKey` + `1 px` `#3D5277` border across docked, floating, auto-hide, and `ToggleDockingManager` hosts | `AvalonDock.Themes.Type1Legacy` | Visual bugfix only; eliminates dark-navy stipple bleed-through behind transparent tool controls while preserving dark-navy multi-tab bottom strips |
| `TestApp` startup & fallback theme switched from `ExpressionDarkTheme` to `VS2022DarkTheme` | `source/TestApp` (FlaUI target) | Restores VS-style template metrics expected by classic `FlaUI` floating/detached window tests |

---

## 7. Tests added or updated

| Fixture / Test | Covers |
| :--- | :--- |
| `VisualStudio2010BlueThemeTemplateTests` (`6` tests) | `VisualStudio2010-Blue` `#FFFFFFFF` `ContentPanel` + `3 px` `HeaderAccentBorder` across active, inactive last-focused, and split states (`RenderTargetBitmap` pixel checks), `IsVirtualizingDocument = false`, `ChildrenCount == 0` stipple reveal, `ShowHeader = false` 4-sided border, tab/accent sub-pixel alignment, and floated document `Black` foreground |
| `VisualStudio2010BlueAnchorableTemplateTests` (`4` methods / `5` cases) | `VisualStudio2010-Blue` tool panels in `IsVirtualizingAnchorable` `true`/`false`, dark outer `Window.Foreground = White` insulation, 2-tab bottom strip contrast, single-pane floating inner border collapse, `LayoutAutoHideWindowControl` flyout, and `ToggleDockingManager` opened toolbox |
| `ThemeXmlnsAndPackResourceTests` (`2` tests) | `https://github.com/NTLDR2/AvalonDock` `[XmlnsDefinition]` resolution across all 4 WPF assemblies, legacy URI rejection, `{avalonDock:VsTheme}` XAML parsing, and `Type1Legacy` `pack://` PNG decoding |
| `AvalonDockCodeAppTests` | `ToggleDockingManager` 6-zone UIA3 peers (`ToggleDockButtonBar`) and live `VS2026` dark/light `Application.Current.Resources` synchronization across `DetachedAnchorableWindow` |
| `ComponentDependencyAuditTests` (`RepositoryLineEndings_EnforceWindowsCrLf_WithZeroBareLfOrBareCr`, `SourceTreeAndComponentsSlnf_AreHermeticallyIsolatedForVendoring`) | Theme/component `CR+LF` hygiene and 8-package `.slnf` vendoring isolation |
| Classic `FlaUI` tests (`FloatingWindow_HasReasonableSize_Issue174`, `SaveAndLoadLayout_RestoresDetachedWindow`) | Restored `TestApp` default `VS2022DarkTheme` metrics verified under `Run-AllTests-Admin.ps1` (`2d867a5`) |

---

## 8. Suggested commit messages (for uncommitted theme work)

1. `[Fix] #<id> - [Themes] Fix VisualStudio2010-Blue document pane yellow background flood via Row 0 HeaderAccentBorder`
2. `[Fix] #<id> - [Themes] Fix VisualStudio2010-Blue tool-panel dark-stipple bleed-through across docked, floating, auto-hide, and ToggleDockingManager hosts`
3. `[Test] #<id> - [Themes] Extract ThemeSuperTestApp to AvalonDox.Diagnostics and add standalone ThemeXmlnsAndPackResourceTests`
4. `[Docs] #<id> - [Themes] Add 5DEC2026_Themes_Changelog.md`
