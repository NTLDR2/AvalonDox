---
name: caliburn-micro-internals
description: >-
  Local-first deep-dive reference and navigation guide for Caliburn.Micro 6.0-beta
  internals (C:\SOFTDEV\Caliburn.Micro, fallback https://github.com/NTLDR2/Caliburn.Micro)
  on .NET Framework 4.8 (net48) WPF. Activate this skill whenever designing,
  implementing, reviewing, or debugging Caliburn.Micro + AvalonDock v5 host or
  sample applications, Screen and Conductor<T> lifecycles, IGuardClose
  (CanCloseAsync), ViewLocator / ViewModelBinder / ConventionManager / BindingScope,
  ActionMessage and Can* guards, SimpleContainer / IoC, EventAggregator, IResult
  coroutines, or WindowManager / WindowConductor behavior.
---

# Caliburn.Micro Internals Skill (`caliburn-micro-internals`)

Use this skill to access verified **Caliburn.Micro `6.0-beta`** (`6.0.15-beta` NuGet, upstream commit `718b6ced`) internals for **`.NET Framework 4.8` (`net48`) WPF** with minimal token overhead and zero legacy 3.x/4.x or thin-library (`CommunityToolkit.Mvvm`) hallucinations.

---

## 1. Local-First Lookup Protocol & Read-Only Rules

1. **Always Read From Local Disk First (Saves Tokens & Zero Web Latency):**
   - **Primary Path:** `C:\SOFTDEV\Caliburn.Micro\`
   - **Fallback URL (only if `C:\SOFTDEV\Caliburn.Micro` is unavailable):** `https://github.com/NTLDR2/Caliburn.Micro`
2. **Strictly Read-Only External Repository (`C:\SOFTDEV\Caliburn.Micro\WARNING.TXT`):**
   - **NEVER** edit any `.cs`, `.csproj`, `.sln`, or script file inside `C:\SOFTDEV\Caliburn.Micro\`. Its `src/` tree is frozen at upstream commit `718b6ced`.
3. **Progressive Disclosure Reading Order (Do Not Bulk-Read `docs/` or `src/`):**
   - **Step 1:** Check Sections 2–4 below first; most `net48` WPF + AvalonDock v5 lifecycle, convention, and threading invariants are already distilled here.
   - **Step 2:** If deeper detail is required, open **only** the 1–2 matching verified guides from Section 5 (`C:\SOFTDEV\Caliburn.Micro\docs\00-overview`..`07-appendix`, 47 guides total).
   - **Step 3:** When verifying exact method bodies or line numbers, read targeted line ranges in `C:\SOFTDEV\Caliburn.Micro\src\Caliburn.Micro.Core\` or `C:\SOFTDEV\Caliburn.Micro\src\Caliburn.Micro.Platform\`.
4. **Philosophical Boundary (Framework vs. Thin Library):**
   - Caliburn.Micro is a **full, opinionated MVVM application framework** owning lifecycle (`IActivate`, `IDeactivate`, `IGuardClose`), composition (`IConductor`), conventions (`ViewLocator`, `ViewModelBinder`, `ActionMessage`), coroutines (`IResult`), pub/sub (`IEventAggregator`), and startup/IoC (`BootstrapperBase`, `SimpleContainer`, `IWindowManager`).
   - **Never** import patterns, naming, or mental models from `CommunityToolkit.Mvvm` (`ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`) or upstream's removed `Dirkster.AvalonDock.Mvvm.CommunityToolkit`.
   - **No Shipped BCIL Package (Phase 3 Cancelled):** Phase 3 (`AvalonDock.Mvvm.CaliburnMicro*` BCIL suite) in `ROADMAP.md` is officially **cancelled** (no BCIL in the upcoming release). Host applications wire a small, transparent glue layer directly over `AvalonDock.Core` and `AvalonDock.Mvvm` (see `source/ExperimentalTestApp` and `documentation/guides/caliburn-micro.md`).

---

## 2. How `.NET Framework 4.8` (`net48`) WPF Consumes Caliburn.Micro

- **Resolved NuGet Assets (`Caliburn.Micro 6.0.15-beta`):**
  - `Caliburn.Micro.Core` -> `lib/netstandard2.0/Caliburn.Micro.Core.dll` (`68` `.cs` files in `src/Caliburn.Micro.Core/`, **zero** external NuGet dependencies, **zero** `#if` branches).
  - `Caliburn.Micro` -> `lib/net462/Caliburn.Micro.Platform.dll` (**note:** `PackageId` is `Caliburn.Micro`, `AssemblyName` is `Caliburn.Micro.Platform.dll`, root namespace is `Caliburn.Micro`) + privately bundled `lib/net462/Caliburn.Micro.Platform.Core.dll` (`6` `.cs` files, `PrivateAssets="all"`) + `Microsoft.Xaml.Behaviors.Wpf` `1.1.135`.
  - **Zero `System.Text.Json` and Zero Microsoft OOB BCL Assemblies** anywhere in the dependency graph on `net48`.
- **CRITICAL Source-Mapping Trap (Orphaned `Platforms/net46/`):**
  - `src/Caliburn.Micro.Platform/Platforms/net46/` (`9` `.cs` files) is **100% dead orphaned code**—not compiled by any target!
  - Active WPF (`net462`, consumed by `net48`) compiles the **19 root files** in `src/Caliburn.Micro.Platform/*.cs` plus the **10 files** in `src/Caliburn.Micro.Platform/Platforms/net46-netcore/*.cs` under `#define NET` (where WPF is the fallback `#else` branch in shared XAML `#if` chains).

---

## 3. `Caliburn.Micro 6.0-beta` Modern API vs. Legacy Hallucinations

| Concern | Legacy / Obsolete Pattern (DO NOT USE) | Verified `6.0-beta` (`6.0.15-beta`) Pattern (USE THIS) |
| :--- | :--- | :--- |
| **Root Startup** | Synchronous `DisplayRootViewFor<TShell>()` | `protected override async void OnStartup(...) => await DisplayRootViewForAsync<TShell>();` |
| **Screen Initialization** | `OnInitialize()` (v3) or `[Obsolete] OnInitializeAsync` (v4) | `protected override Task OnInitializedAsync(CancellationToken cancellationToken)` *(runs at most once; `IsInitialized` is NOT reset after `DeactivateAsync(close: true)`)* |
| **Screen Activation** | `OnActivate()` (v3) or `[Obsolete] OnActivateAsync` (v4) | `protected override Task OnActivatedAsync(CancellationToken cancellationToken)` *(runs every time `IsActive` transitions `false -> true`)* |
| **Screen Deactivation** | `OnDeactivate(bool close)` | `protected override Task OnDeactivateAsync(bool close, CancellationToken cancellationToken)` *(when `close == true`, `Screen` clears `Views.Clear()`)* |
| **Lifecycle Events** | `EventHandler<ActivationEventArgs>` (`void` handler) | `AsyncEventHandler<ActivationEventArgs>` / `AsyncEventHandler<DeactivationEventArgs>` *(handlers must return `Task`; invoked via `Task.WhenAll`)* |
| **Close Guard** | `CanClose(Action<bool> callback)` | `public override Task<bool> CanCloseAsync(CancellationToken cancellationToken = default)` |
| **Property Notification** | `NotifyOfPropertyChange(() => MyProp)` *(allocates expression tree)* or `RelayCommand` | `Set(ref _myProp, value)` or `NotifyOfPropertyChange(nameof(MyProp))` (`[CallerMemberName]`); wire UI commands via `x:Name` or `cal:Message.Attach` actions + `Can*` guards |
| **XAML Behaviors Namespace** | `System.Windows.Interactivity` (`http://schemas.microsoft.com/expression/2010/interactivity`) | `Microsoft.Xaml.Behaviors.Wpf` (`xmlns:i="http://schemas.microsoft.com/xaml/behaviors"`) |
| **EventAggregator** | Synchronous `Publish` / `IHandle<T>.Handle(T)` | `PublishOnUIThreadAsync` / `PublishOnCurrentThreadAsync` + `IHandle<T>.HandleAsync(T message, CancellationToken cancellationToken)` + `SubscribeOnPublishedThread` / `SubscribeOnUIThread` |
| **UI Thread Blocking** | `.Wait()`, `.Result`, or `.GetAwaiter().GetResult()` on `ActivateAsync` / `TryCloseAsync` | **Never block synchronously on the WPF STA thread**—Caliburn internal awaits omit `.ConfigureAwait(false)` and will deadlock `DispatcherSynchronizationContext` |

---

## 4. Critical Caliburn.Micro Gotchas & AvalonDock v5 Seam Invariants

1. **`LogManager.GetLog` Must Be Set *Before* `Initialize()`:**
   - Every Caliburn class caches `static readonly ILog Log = LogManager.GetLog(typeof(Foo));` in its static constructor (`LogManager.cs#L15`). Assign `LogManager.GetLog` in the `Bootstrapper` constructor **before** calling `Initialize()`, or `Bootstrapper`, `AssemblySource`, and `XamlPlatformProvider` permanently cache `NullLogInstance`.
2. **Satellite Assemblies in `SelectAssemblies()`:**
   - `BootstrapperBase.SelectAssemblies()` (`Platforms/net46-netcore/Bootstrapper.cs#L137-L140`) returns only `GetType().Assembly`. Any satellite class library containing Views or ViewModels **must** be returned from `SelectAssemblies()` or added to `AssemblySource.Instance`, otherwise `ViewLocator` renders `"Cannot find view for <Type>."`.
3. **`SimpleContainer.GetAllInstances` Double-Instantiates `PerRequest` `Window` Views:**
   - `ViewLocator.GetOrCreateViewType` (`ViewLocator.cs#L317-L344`) calls `IoC.GetAllInstances(viewType)` (not `GetInstance`) and enumerates the sequence in a way that constructs a `PerRequest`-registered `Window` twice, leaving an invisible orphan `Window` in `Application.Windows` that prevents process exit. Register container-built `Window` views as **Singletons** (or leave Views unregistered so `Activator.CreateInstance` builds them once).
4. **Two Different `IsActive` Properties (`Screen.IsActive` vs. `IDockable.IsActive`):**
   - `Screen.IsActive` (`public bool IsActive { get; private set; }`) is Caliburn's lifecycle state driven by `ActivateAsync` / `DeactivateAsync`.
   - `AvalonDock.Core.IDockable.IsActive` (`bool IsActive { get; set; }`) represents keyboard/pane focus in AvalonDock.
   - Implement `bool IDockable.IsActive` **explicitly** on `Screen` subclasses (exposing a separate property like `IsDockActive` if needed) and **never** bind `LayoutItem.IsActive` to `{Binding Model.IsActive}` in XAML.
5. **Unfiltered `Conductor<T>.Collection.OneActive` + Tool Focus Trap:**
   - `ConductorBase<T>.EnsureItem` (`ConductorBase.cs#L92-L98`) automatically adds any activated item to `Items` and overwrites `IChild.Parent = this`. Never bind `DockingManager.ActiveContent` directly to `Conductor.ActiveItem`, or clicking a tool pane will either fail type conversion or inject tools into document `Items`! Filter focus updates so only open documents call `ActivateItemAsync`, while keeping `ActiveItem` pointing to the active document when a tool receives focus.
6. **`Screen.TryCloseAsync` Dual Action (`Screen.cs#L168-L178`):**
   - `Screen.TryCloseAsync(dialogResult)` first awaits `conductor.CloseItemAsync(this, CancellationToken.None)` if `Parent is IConductor`, **and then still** schedules `PlatformProvider.Current.GetViewCloseAction(this, Views.Values, dialogResult)` on the UI thread (harmless for `UserControl` document/tool views because `XamlPlatformProvider` only closes `Window` / `Popup` views, unless a custom view exposes a `Close()` method).
7. **Synchronous `DocumentClosing` vs. Async `IGuardClose.CanCloseAsync`:**
   - Like Caliburn's own `WindowConductor.Closing` (`Platforms/net46-netcore/WindowConductor.cs#L103-L139`), WPF's `DockingManager.DocumentClosing` is synchronous. Always set `e.Cancel = true` synchronously and serialize `await conductor.CloseItemAsync(child)` through a FIFO queue so *"Close All"* over multiple dirty documents prompts one modal dialog at a time.
8. **Guarded `<cal:ActionMessage>` Directly on `<Window>` Disables the Entire Window:**
   - `ActionMessage.ApplyAvailabilityEffect` (`ActionMessage.cs#L666-L723`) sets `source.IsEnabled = false` when a `Can*` guard returns `false`. If `<i:Interaction.Triggers>` with a guarded `<cal:ActionMessage>` is placed directly on `<Window>`, a `false` guard (e.g., `CanCloseActiveDocument == false` when 0 documents are open) freezes the entire window! Attach shortcut triggers to an inner zero-size leaf `FrameworkElement` instead.
9. **Implicit `DataTemplate` Over `DockingManager.LayoutItemTemplate`:**
   - Register `<DataTemplate DataType="{x:Type MyScreenBase}"><ContentControl cal:View.Model="{Binding}" IsTabStop="False" /></DataTemplate>` in resources and leave `DockingManager.LayoutItemTemplate` / `LayoutItemTemplateSelector` **unset** so `cal:View.Model` receives `DataContext = ViewModel` identically in docked panes, tear-off `LayoutFloatingWindowControl`s, and standalone OS `DetachedAnchorableWindow`s.
10. **Other Verified `6.0-beta` Quirks (`C:\SOFTDEV\Caliburn.Micro\AGENTS.md` Section 11):**
    - **Dead `#if NET45` (`ConventionManager.cs#L188-L193`):** `NET45` is undefined on `net462`, so `ValidatesOnNotifyDataErrors = true` (`INotifyDataErrorInfo`) is skipped unless you wrap `ConventionManager.ApplyValidation`.
    - **`ContentControl` Convention Side Effect (`ConventionManager.cs#L390-L394`):** Calling `GetBindableProperty` on any `ContentControl` re-registers the default `UserControl` convention, overwriting custom `UserControl` conventions.
    - **Action Overload Resolution (`ActionMessage.cs#L550-L565`):** Matches `MethodName` + exact `Parameters.Count == methodParameters.Length` only (C# optional default parameters are ignored unless passed).
    - **`[DataContract]` Deserialization (`PropertyChangedBase.cs#L13-L32`):** `DataContractSerializer` bypasses the constructor, leaving `IsNotifying == false` unless explicitly set to `true`.

---

## 5. Targeted File & Verified-Guide Routing Index (`C:\SOFTDEV\Caliburn.Micro\`)

Open **only** the specific file(s) needed for your current question:

| Topic / Question | Verified Guide (`C:\SOFTDEV\Caliburn.Micro\docs\...`) | Primary Frozen Source (`C:\SOFTDEV\Caliburn.Micro\src\...`) |
| :--- | :--- | :--- |
| **Master overview & repo map** | `AGENTS.md`, `REPO_MAP.md`, `docs\README.md` | `src\Caliburn.Micro.sln` |
| **`.NET Framework 4.8` / `net462` WPF specifics** | `docs\03-platforms\wpf.md`, `docs\00-overview\assemblies-and-packaging.md` | `src\Caliburn.Micro.Platform\Caliburn.Micro.Platform.csproj`, `Platforms\net46-netcore\*` |
| **`PropertyChangedBase` & `BindableCollection<T>`** | `docs\01-core\property-change-notification.md`, `docs\01-core\bindable-collection.md` | `Caliburn.Micro.Core\PropertyChangedBase.cs`, `BindableCollection.cs` |
| **`Screen`, `ViewAware` & `WeakValueDictionary` view cache** | `docs\01-core\screen-lifecycle.md`, `docs\01-core\screen-extensions.md`, `docs\01-core\weak-value-dictionary.md` | `Caliburn.Micro.Core\Screen.cs`, `ViewAware.cs`, `ScreenExtensions.cs` |
| **`Conductor<T>`, `OneActive`, `AllActive` & `ICloseStrategy<T>`** | `docs\01-core\conductors.md`, `docs\04-flows\conductor-activation-trace.md` | `Caliburn.Micro.Core\Conductor*.cs`, `DefaultCloseStrategy.cs` |
| **`BootstrapperBase` & app startup sequence** | `docs\02-platform\bootstrapper.md`, `docs\04-flows\app-startup-trace.md` | `Caliburn.Micro.Platform\Platforms\net46-netcore\Bootstrapper.cs` |
| **`WindowManager`, dialogs, popups & `WindowConductor`** | `docs\04-flows\show-window-trace.md`, `docs\02-platform\xaml-platform-provider.md` | `Caliburn.Micro.Platform\Platforms\net46-netcore\WindowManager.cs`, `WindowConductor.cs`, `XamlPlatformProvider.cs` |
| **`ViewLocator`, `ViewModelLocator`, `AssemblySource` & `View.Context`** | `docs\02-platform\view-locator.md`, `docs\02-platform\view-model-locator.md`, `docs\02-platform\assembly-source-and-name-transformer.md`, `docs\02-platform\view-attached-properties.md` | `Caliburn.Micro.Platform\ViewLocator.cs`, `ViewModelLocator.cs`, `View.cs`, `Bind.cs`, `Caliburn.Micro.Platform.Core\AssemblySource.cs` |
| **`ViewModelBinder`, `ConventionManager` & `BindingScope`** | `docs\02-platform\view-model-binder.md`, `docs\02-platform\convention-manager.md`, `docs\02-platform\binding-scope.md` | `Caliburn.Micro.Platform\ViewModelBinder.cs`, `ConventionManager.cs`, `BindingScope.cs` |
| **`cal:Message.Attach`, `ActionMessage`, `$` tokens & `Can*` guards** | `docs\02-platform\actions-and-messages.md`, `docs\02-platform\message-binder.md`, `docs\04-flows\action-invocation-trace.md` | `Caliburn.Micro.Platform\Message.cs`, `Parser.cs`, `ActionMessage.cs`, `MessageBinder.cs`, `Action.cs` |
| **`SimpleContainer`, `IoC` & custom DI containers** | `docs\01-core\simple-container-and-ioc.md`, `docs\05-extending\custom-containers.md` | `Caliburn.Micro.Core\SimpleContainer.cs`, `ContainerExtensions.cs`, `IoC.cs` |
| **`EventAggregator` & UI/background thread marshaling** | `docs\01-core\event-aggregator.md`, `docs\01-core\platform-provider.md` | `Caliburn.Micro.Core\EventAggregator.cs`, `EventAggregatorExtensions.cs`, `Execute.cs` |
| **`IResult` coroutines & `SequentialResult`** | `docs\01-core\coroutines-and-iresult.md` | `Caliburn.Micro.Core\Coroutine.cs`, `SequentialResult.cs` |
| **Extension hooks & verified framework bugs/oddities** | `docs\05-extending\extension-points-reference.md`, `docs\05-extending\custom-conventions.md`, `docs\07-appendix\known-issues-and-oddities.md` | `docs\07-appendix\source-file-index.md` |