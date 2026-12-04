---
name: somaframe-reference
description: >-
  Read-only architectural reference and legacy-API translation guide for SOMAFRAME
  (C:\SOFTDEV\SomaFrameQD-research, the net48 WPF Gemini IDE/workbench fork built on
  Caliburn.Micro and AvalonDock v5). Activate this skill whenever researching or
  designing enterprise IDE, workbench, shell, document/tool lifecycle, dirty-tab
  save/close, contextual command/menu/toolbar routing, Undo/Redo, or workspace
  persistence features for Caliburn.Micro + AvalonDock v5 host or sample
  applications so useful Gemini clues
  are mined cleanly without importing legacy Caliburn 3.x/4.x functions or
  CommunityToolkit.Mvvm context pollution.
---

# SOMAFRAME / Gemini Workbench Reference Skill (`somaframe-reference`)

Use this skill to mine real-world enterprise IDE and productivity-workbench patterns from **`C:\SOFTDEV\SomaFrameQD-research`** (the `.NET Framework 4.8` fork of Tim Jones's *Gemini* WPF IDE framework) while enforcing a strict **Legacy-Gemini Translation & Anti-Pollution Firewall** for **Caliburn.Micro `6.0.15-beta`** + **`NTLDR2/AvalonDock` `v5.1.0`**.

---

## 1. Read-Only & Token-Saving Navigation Rules (`C:\SOFTDEV\SomaFrameQD-research`)

1. **Strictly Read-Only External Reference:**
   - **NEVER** modify, create, or delete files inside `C:\SOFTDEV\SomaFrameQD-research\`.
2. **Targeted Reading Only (Skip High-Token Noise):**
   - **Skip** `.resx` and `.Designer.cs` localization files under `Properties\` (`de`, `ko`, `ru`, `zh-Hans`).
   - **Skip** bulk control styles in `C:\SOFTDEV\SomaFrameQD-research\src\Gemini\Themes\VS2013\Controls\*.xaml` unless inspecting a specific control template.
   - **Skip** `C:\SOFTDEV\SomaFrameQD-research\src\scratch_folder_from_prior\`, `Dependences\Caliburn.Micro\` (empty unused submodule), and `src\VendoredPackage\AvalonDockV5\` (older vendored `5.0.2` snapshot—always use the active `c:\SOFTDEV\AvalonDock-V5-NEW` workspace for AvalonDock v5 engine truths).
   - For original *Gemini* conceptual overview (menus, toolbars, commands, modules), read targeted sections of `C:\SOFTDEV\SomaFrameQD-research\OLD_README.md`.

---

## 2. `C:\SOFTDEV\SomaFrameQD-research` Architecture & File Lookup Map

All core IDE workbench abstractions live under `C:\SOFTDEV\SomaFrameQD-research\src\` (`Gemini.*` namespaces):

| Subsystem | Key Files (`C:\SOFTDEV\SomaFrameQD-research\src\...`) | Architectural Clue / Pattern Worth Studying |
| :--- | :--- | :--- |
| **Core Layout Item, Document & Tool Contracts** | `Gemini\Framework\ILayoutItem.cs`, `LayoutItemBase.cs`, `IDocument.cs`, `Document.cs`, `IPersistedDocument.cs`, `PersistedDocument.cs`, `ITool.cs`, `Tool.cs` | Separation between `IDocument` (conducted tabs with `UndoRedoManager`, `IsDirty`, `IsNew`, `FileName`/`FilePath`, `Save`/`DoLoad`/`DoNew`) and `ITool` (`PreferredLocation`, `PreferredWidth`/`PreferredHeight`, `IsVisible`, `ShouldReopenOnStart = true`). |
| **Shell Conductor & Shutdown Edge Cases** | `Gemini\Modules\Shell\ViewModels\ShellViewModel.cs`, `Views\ShellView.xaml`, `Views\ShellView.xaml.cs`, `Controls\LayoutInitializer.cs`, `Controls\PanesStyleSelector.cs` | `Conductor<IDocument>.Collection.OneActive` paired with separate `BindableCollection<ITool> Tools`, `ActiveDocumentChanging`/`ActiveDocumentChanged` events, `_closing` shutdown bounce-back explanation (`#L241-L270`), and real-world AvalonDock v5 `DetachedAnchorableWindow` notes (`ShellView.xaml.cs#L67-L102`). |
| **3-Tier Contextual Command Routing** | `Gemini\Framework\Commands\CommandRouter.cs`, `CommandDefinition.cs`, `CommandListDefinition.cs`, `ICommandHandler.cs`, `ICommandRerouter.cs`, `CommandKeyGestureService.cs` | Routes command `Update` and `Run` in 3 tiers (`#L64-L90`): (1) `shell.ActiveLayoutItem` (focused tool or doc) -> (2) `shell.ActiveItem` (active document fallback when a tool has focus!) -> (3) global `ICommandHandler`s ordered so host app `PriorityAssemblies` override defaults. |
| **Declarative Menus & Toolbars** | `Gemini\Framework\Menus\*`, `Gemini\Framework\ToolBars\*`, `Gemini\Modules\MainMenu\*`, `Gemini\Modules\ToolBars\*` | Composable `MenuBarDefinition` -> `MenuDefinition` -> `MenuItemGroupDefinition` -> `CommandMenuItemDefinition` (plus `Exclude*` overrides and dynamic `CommandListDefinition` lists like `File -> New` and `Window -> 1..N` open documents), plus per-pane `Tool.ToolBar` / `Document.ToolBar`. |
| **Coroutines (`Show.*` `IResult`s)** | `Gemini\Framework\Results\Show.cs`, `OpenDocumentResult.cs`, `ShowToolResult.cs`, `LambdaResult.cs` | Fluent Caliburn.Micro `IResult` factories (`yield return Show.Document(doc);`, `yield return Show.Tool<IOutput>();`) resolving editors and opening/activating items cleanly inside action coroutines. |
| **Workspace + Item Binary Persistence** | `Gemini\Modules\Shell\Services\LayoutItemStatePersister.cs`, `Views\LayoutUtility.cs` | Combines per-ViewModel custom state (`ShouldReopenOnStart`, `SaveState(BinaryWriter)`, `LoadState(BinaryReader)`) keyed by `ContentId` in one stream ahead of `XmlLayoutSerializer`'s XML layout payload (`ApplicationState.bin`). |
| **Built-In Core Workbench Modules** | `Gemini\Modules\{MainWindow,StatusBar,Toolbox,UndoRedo,Settings}\*` | Multi-column `IStatusBar`, document-type-scoped `[ToolboxItem]` drag-and-drop `Toolbox`, per-document `IUndoRedoManager` action stack + `HistoryViewModel`, and tree-structured `Tools -> Options` `ISettingsEditor` dialog. |
| **7 Standalone IDE Modules & Demo** | `Gemini.Modules.{CodeCompiler,CodeEditor,ErrorList,GraphEditor,Inspector,Output,PropertyGrid}\*`, `Gemini.Demo\*` | Concrete examples of Roslyn compilation, AvalonEdit text editors, error-list navigation, property inspection, and output logging built on top of `IDocument` / `ITool`. |

---

## 3. High-Value Lessons to Extract for `Caliburn.Micro` + `AvalonDock` v5 Applications

1. **Keep `Tools` Separate from `Conductor<IDocument>.Items`:**
   - `ShellViewModel` conducts only `IDocument` in `Items` (`ActiveItem` = active document) while storing `ITool` instances in a separate `Tools` collection and tracking overall pane focus in `ActiveLayoutItem`. Consequently, clicking a tool window updates `ActiveLayoutItem` without clearing `ActiveItem` or injecting tools into `Items`.
2. **Contextual Fallback (`ActiveLayoutItem` -> `ActiveItem`):**
   - In an enterprise app, clicking *Save* or *Undo* on the main toolbar while *Output* or *PropertyGrid* has keyboard focus must still act on `ActiveItem` (the active document) whenever the focused tool does not handle that command.
3. **AvalonDock v5 `DetachedAnchorableWindow` ("Window" Mode) Pitfalls (`ShellView.xaml.cs#L67-L102`):**
   - `SOMAFRAME` documented three real bugs encountered when upgrading Gemini to AvalonDock v5's standalone `"Window"` mode (`AllowDetachedWindows = true`):
     - **Bug A (`IsVisible == false` while detached):** Because AvalonDock parks a detached anchorable in `LayoutRoot.Hidden` and moves `LayoutItem.View` into `DetachedAnchorableWindow`, a naive two-way `Visibility <-> IsVisible` binding reports `IsVisible == false` even though the standalone window is open on screen!
     - **Bug B (`InvalidOperationException` / Visual parent crash on `IsVisible = true`):** Setting `IsVisible = true` directly on a detached tool forces AvalonDock to re-dock the anchorable while its `View` is still parented inside `DetachedAnchorableWindow` (`"Must disconnect specified child from current parent Visual"`). Always check for an open `DetachedAnchorableWindow` first and `.Activate()` / restore it (or call `DockingManager.ReattachAnchorable`), and track detached state explicitly!
     - **Bug C (Programmatic hide/close no-op on detached tools):** Setting `IsVisible = false` alone does nothing when the tool is already in `LayoutRoot.Hidden` (`IsDetached == true`), leaving `DetachedAnchorableWindow` open unless reattached/closed through the manager.
4. **Shutdown Bounce-Back Protection (`ShellViewModel.cs#L241-L270`):**
   - During window close, `Conductor` clears `Items`, causing AvalonDock to remove tabs one by one and shift `ActiveContent` to remaining tabs—which bounces back through two-way bindings and mutates `Items` mid-`CollectionChanged`! Latch a closing flag and persist layout **only when `close == true`** (fixing `SOMAFRAME`'s bug at `#L265` where `_closing = true` was set unconditionally even when `close == false`), and reset the latch if close is vetoed.

---

## 4. MANDATORY Legacy-Gemini & Anti-Pollution Firewall (7 Rules)

`SOMAFRAME` runs on **`Caliburn.Micro 4.0.212`** and carries technical debt from 2013–2021 *Gemini*. **NEVER** copy the following patterns into `AvalonDock-V5-NEW`:

| # | Hazard Found in `C:\SOFTDEV\SomaFrameQD-research` | Mandatory Rule for `AvalonDock-V5-NEW` |
| :--- | :--- | :--- |
| **1** | **Abandoned `CommunityToolkit.Mvvm` notes** in `SomaFrameQD-research\README.md#L25-L26` and `TODO.md#L24-L28` claiming Caliburn.Micro would be replaced | **IGNORE COMPLETELY.** Those notes are obsolete. `CommunityToolkit.Mvvm` is a thin helper library and is permanently banned; we are 100% **Caliburn.Micro (`6.0.15-beta`)** all the way *(note: Phase 3 BCIL in `ROADMAP.md` is officially cancelled—host apps integrate directly without a separate BCIL package)*. |
| **2** | **Sync-over-async `.Wait()` UI-thread deadlocks** in `ShellViewModel.cs` (`ActivateItemAsync(...).Wait()` at `#L68`, `ActivateAsync(...).Wait()` in ctor `#L98`, `model.ActivateAsync(...).Wait()` in `ShowTool` `#L171`) | **NEVER call `.Wait()`, `.Result`, or `.GetAwaiter().GetResult()`** on Caliburn `Task` methods—`6.0.15-beta` awaits capture `DispatcherSynchronizationContext` and will deadlock WPF. Use `async Task` APIs and a serialized FIFO async transition queue. |
| **3** | **Legacy Caliburn 3.x / 4.x hooks & expression lambdas:** `OnInitializeAsync` / `OnActivateAsync` (`[Obsolete]`), `EventHandler<ActivationEventArgs>`, `NotifyOfPropertyChange(() => Prop)`, and synchronous `IShell.ShowTool` | Translate to **`Caliburn.Micro 6.0.15-beta`**: `OnInitializedAsync`, `OnActivatedAsync`, `OnDeactivateAsync(bool close, CancellationToken)`, `CanCloseAsync(CancellationToken)`, `AsyncEventHandler<T>`, and `[CallerMemberName]` `Set(ref _field, value)` / `NotifyOfPropertyChange(nameof(Prop))`. |
| **4** | **Hardcoded UI dialogs inside ViewModels:** `MessageBox.Show(...)` inside `PersistedDocument.CanCloseAsync` (`PersistedDocument.cs#L71`) and `new SaveFileDialog()` inside `Document.DoSaveAs` (`Document.cs#L137`) | **Avoid `MessageBox.Show` inside ViewModels.** Route save/dirty-close prompts through `IWindowManager.ShowDialogAsync` or a UI-agnostic dialog service. |
| **5** | **Hardcoded MEF (`System.ComponentModel.Composition`)** `[Export]`, `[Import]`, `[ImportingConstructor]` on every framework type (`AppBootstrapper.cs`, `ShellViewModel.cs`, `CommandRouter.cs`) | Keep Caliburn.Micro ViewModels and services **IoC-container-agnostic** (plain constructors + `SimpleContainer` / `IoC` registration in `BootstrapperBase`, zero forced MEF attributes). |
| **6** | **`PanesTemplateSelector` (`DockingManager.LayoutItemTemplateSelector`)** in `ShellView.xaml` + `Controls\PanesTemplateSelector.cs` | In AvalonDock v5, `LayoutItemTemplate` / `LayoutItemTemplateSelector` receives `DataContext = LayoutItem.View` (`ContentPresenter`) in docked/floating panes, breaking `DetachedAnchorableWindow` (`DataContext = ViewModel`). Use **implicit `<DataTemplate DataType="{x:Type ...}">`** resources instead (or explicitly unwrap `ContentPresenter.Content ?? DataContext` if hosting per-pane chrome). |
| **7** | **`MahApps.Metro 2.4.11`**, dead `xmlns:xcad="http://schemas.xceed.com/wpf/xaml/avalondock"`, and vendored upstream `AvalonDock.Themes.VS2013` (`5.0.2`, pulling `System.Text.Json 10`) | Use pure native OS WPF `<Window>`, canonical `xmlns:avalonDock="https://github.com/NTLDR2/AvalonDock"`, `AvalonDock.Themes.{Type1Legacy,Type2Hybrid,Type3New}`, and **zero `System.Text.Json` / zero OOB BCL packages**. |