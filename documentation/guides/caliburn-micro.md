---
title: Caliburn.Micro Integration
layout: default
parent: Guides
nav_order: 1
description: "Reference guide for hosting AvalonDox v5 in a modern async Caliburn.Micro 6.0.15-beta+ WPF application on .NET Framework 4.8."
---

# Caliburn.Micro Integration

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

This guide is the authoritative human and AI coding reference for integrating **AvalonDox v5** (`DockingManager` and [`ToggleDockingManager`](toggle-docking-manager.md), driven via `DockLayout` and `IDockLayoutService`) with **Caliburn.Micro `6.0.15-beta`+** (upstream commit `718b6ced`) on **`.NET Framework 4.8` (`net48`) WPF**.

{: .important }
> **Full MVVM Framework vs. Thin Helper Libraries (and Why No BCIL Package Ships):**
> - **Caliburn.Micro** is a full, opinionated MVVM application framework owning async screen lifecycles (`IActivate`, `IDeactivate`, `IGuardClose`), hierarchical composition (`Conductor<T>`), convention-based View/action binding (`ViewLocator`, `ViewModelBinder`, `ActionMessage`, `Can*` guards), `IViewAware` view caching, `IEventAggregator`, and `BootstrapperBase` / `IoC` startup. Never model a Caliburn.Micro integration after a thin `INotifyPropertyChanged` / `ICommand` helper library.
> - No dedicated `AvalonDox.Mvvm.CaliburnMicro*` integration package (BCIL) ships in this fork (`ROADMAP.md` Phase 3 is cancelled). Instead, host applications drop the four small, transparent seam classes on this page directly over `AvalonDox.Core` and `AvalonDox.Mvvm`. Every snippet below is self-contained and compiles on `net48` with `<LangVersion>12</LangVersion>` and `<Nullable>enable</Nullable>`.

---

## 1. Project Setup & Compiler Enforcement (`CS0612` / `CS0618` / `CS0672`)

Reference the AvalonDox component projects from source (see [Installation](../getting-started/installation.md); never install `Dirkster.AvalonDock*` from nuget.org). **`Caliburn.Micro` (`6.0.15-beta`)** is the only package restored from nuget.org:

- `Caliburn.Micro.Core` targets `netstandard2.0` with **zero** external dependencies.
- `Caliburn.Micro` (`net462` target consumed by `net48`) adds only `Microsoft.Xaml.Behaviors.Wpf` (`1.1.135`), with **zero `System.Text.Json`** and **zero Microsoft out-of-band (OOB) BCL assemblies**.

Promote obsolete-member warnings (`CS0612`, `CS0618`, and obsolete-override warning `CS0672`) to build errors in your `.csproj` or `Directory.Build.props` so neither developers nor AI agents can introduce deprecated Caliburn.Micro hooks:

```xml
<PropertyGroup>
  <WarningsAsErrors>$(WarningsAsErrors);CS0612;CS0618;CS0672</WarningsAsErrors>
</PropertyGroup>

<ItemGroup>
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox\AvalonDox.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Mvvm\AvalonDox.Mvvm.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Serializer.Xml\AvalonDox.Serializer.Xml.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type3New\AvalonDox.Themes.Type3New.csproj" />
  <PackageReference Include="Caliburn.Micro" Version="6.0.15-beta" />
</ItemGroup>
```

| Diagnostic | Meaning |
|:-----------|:--------|
| `CS0612` | Use of an `[Obsolete]` member without a message |
| `CS0618` | Use of an `[Obsolete("...")]` member (catches `EventAggregator.Subscribe(subscriber)`) |
| `CS0619` | Use of an `[Obsolete("...", error: true)]` member |
| `CS0672` | Overriding an `[Obsolete]` virtual member (catches `OnInitializeAsync` / `OnActivateAsync`) |

---

## 2. Modern Async Caliburn.Micro 6+ Rules (`net48` WPF)

### Explicitly `[Obsolete]` Members in Caliburn.Micro 6+

| `[Obsolete]` Member (DO NOT USE) | Verified `6.0.15-beta`+ Replacement | Notes |
|:---------------------------------|:------------------------------------|:------|
| `Screen.OnInitializeAsync(CancellationToken)` | `protected override Task OnInitializedAsync(CancellationToken cancellationToken)` | Runs once, **after** `IsInitialized = true` |
| `Screen.OnActivateAsync(CancellationToken)` | `protected override Task OnActivatedAsync(CancellationToken cancellationToken)` | Runs on every activation, **after** `IsActive = true` |
| `EventAggregatorExtensions.Subscribe(this IEventAggregator, object)` | `SubscribeOnUIThread(subscriber)`, `SubscribeOnPublishedThread(subscriber)`, or `SubscribeOnBackgroundThread(subscriber)` | Choose the marshaling thread explicitly. *(Note: the 2-argument interface method `IEventAggregator.Subscribe(subscriber, marshal)` is **not** obsolete.)* |

### Legacy 3.x Synchronous APIs vs. Modern `*Async` Equivalents

Never emit Caliburn.Micro 3.x synchronous methods, `#if CALIBURN_ASYNC` shims, or synchronous task-blocking calls (`.Wait()`, `.Result`, `.GetAwaiter().GetResult()`—Caliburn internal awaits capture the WPF `DispatcherSynchronizationContext` and will deadlock the UI thread):

| Legacy 3.x Pattern (DO NOT USE) | Modern `6.0.15-beta`+ Async API (USE THIS) |
|:--------------------------------|:-------------------------------------------|
| `DisplayRootViewFor<TShell>()` | `await DisplayRootViewForAsync<TShell>()` *(in `async void OnStartup`)* |
| `OnInitialize()` / `OnActivate()` / `OnDeactivate(bool)` | `OnInitializedAsync(ct)` / `OnActivatedAsync(ct)` / `OnDeactivateAsync(bool close, ct)` |
| `Activate()` / `Deactivate(bool)` | `ActivateAsync(ct)` / `DeactivateAsync(bool close, ct)` |
| `ActivateItem(item)` / `DeactivateItem(item, close)` | `ActivateItemAsync(item, ct)` / `DeactivateItemAsync(item, close, ct)` / `this.CloseItemAsync(item, ct)` |
| `CanClose(Action<bool>)` / `TryClose(bool?)` | `CanCloseAsync(ct)` / `TryCloseAsync(bool? dialogResult = null)` |
| `ShowWindow` / `ShowDialog` / `ShowPopup` | `ShowWindowAsync` / `ShowDialogAsync` / `ShowPopupAsync` |
| `PublishOnUIThread` / `PublishOnCurrentThread` / `PublishOnBackgroundThread` | `PublishOnUIThreadAsync` / `PublishOnCurrentThreadAsync` / `PublishOnBackgroundThreadAsync` |
| `IHandle<T>.Handle(T)` / `IHandleWithTask<T>` / `IHandleWithCoroutine<T>` | `IHandle<T>.HandleAsync(T message, CancellationToken cancellationToken)` |

*(Note: `SimpleContainer`, `BootstrapperBase`, `PropertyChangedBase`, `Screen`, `Conductor<T>`, `BindableCollection<T>`, `Set(ref field, value)` / `NotifyOfPropertyChange()`, `IoC.Get<T>()`, and `Execute.OnUIThreadAsync` are all active, supported APIs—do not confuse longstanding core types with deprecated APIs.)*

### `Screen` Activation & Deactivation Timing

`OnInitializedAsync` and `OnActivatedAsync` execute **after** `IsInitialized` and `IsActive` transition to `true` (unlike the obsolete hooks, which ran beforehand). Account for this when coordinating AvalonDox focus and conductor state:

```text
IActivate.ActivateAsync(cancellationToken)
  ├── If IsActive == true: return
  ├── If !IsInitialized:
  │     ├── IsInitialized = true
  │     └── await OnInitializedAsync(cancellationToken)   [runs at most once; NOT reset on close]
  ├── IsActive = true
  ├── await OnActivatedAsync(cancellationToken)           [runs on every false -> true transition]
  └── await Activated.InvokeAllAsync(...)

IDeactivate.DeactivateAsync(close, cancellationToken)
  ├── If IsActive || (IsInitialized && close):
  │     ├── AttemptingDeactivation?.Invoke(...)               [synchronous EventHandler]
  │     ├── await OnDeactivateAsync(close, cancellationToken) [IsActive is still true here]
  │     ├── IsActive = false
  │     ├── await Deactivated.InvokeAllAsync(...)
  │     └── If close == true: Views.Clear()               [drops cached IViewAware view references]
```

---

## 3. `Bootstrapper` and `SimpleContainer` Composition Root

 Unlike `AvalonDox.DependencyInjection` (which targets `Microsoft.Extensions.DependencyInjection`), a `SimpleContainer` composition root constructs `DockLayoutService` and `SideToggleManager` directly and configures window policy on `IDockLayoutService.Layout`:

```csharp
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using AvalonDox.Core;
using AvalonDox.Mvvm;
using Caliburn.Micro;

namespace MyApp
{
    public sealed class TraceLog : ILog
    {
        private readonly string _category;

        public TraceLog(Type type) => _category = type.Name;

        // Format only when args are supplied so literal '{' or '}' in messages never throw FormatException:
        public void Info(string format, params object[] args)
            => Trace.WriteLine($"[INFO] {_category}: {(args.Length == 0 ? format : string.Format(format, args))}");

        public void Warn(string format, params object[] args)
            => Trace.WriteLine($"[WARN] {_category}: {(args.Length == 0 ? format : string.Format(format, args))}");

        public void Error(Exception exception)
            => Trace.WriteLine($"[ERROR] {_category}: {exception}");
    }

    public class Bootstrapper<TShellViewModel, TShellView> : BootstrapperBase
        where TShellViewModel : class
        where TShellView : Window
    {
        private readonly SimpleContainer _container = new SimpleContainer();

        public Bootstrapper()
        {
            // Assign LogManager.GetLog BEFORE Initialize(): Caliburn caches static ILog fields on first type load.
            LogManager.GetLog = type => new TraceLog(type);
            Initialize();
        }

        protected override void Configure()
        {
            _container.Instance(_container);
            _container
                .Singleton<IWindowManager, WindowManager>()
                .Singleton<IEventAggregator, EventAggregator>()
                .Singleton<TShellViewModel>()
                .Singleton<TShellView>(); // Always Singleton for Window views — see warning below

            // Register each toolbox singleton under both its concrete type and IToolbox:
            RegisterToolbox<Boilerplate.SampleExplorerToolbox>();

            var toolboxes = _container.GetAllInstances(typeof(IToolbox)).Cast<IToolbox>().ToList();
            var layoutService = new DockLayoutService(toolboxes);

            // Both flags default to true on RootDock. Configure non-default policy here on IRootDock
            // (LayoutSyncBridge pushes these one-way onto DockingManager, overwriting XAML attributes):
            layoutService.Layout.AllowFloatingWindows = true;
            layoutService.Layout.AllowDetachedWindows = false; // Example: disable standalone OS "Window" mode

            _container.Instance<IDockLayoutService>(layoutService);
            _container.Instance(new SideToggleManager(layoutService));
        }

        protected void RegisterToolbox<TToolbox>()
            where TToolbox : class, IToolbox
        {
            _container.Singleton<TToolbox>();
            _container.RegisterHandler(typeof(IToolbox), null, c => c.GetInstance(typeof(TToolbox), null));
        }

        protected override object GetInstance(Type service, string key) => _container.GetInstance(service, key);
        protected override IEnumerable<object> GetAllInstances(Type service) => _container.GetAllInstances(service);
        protected override void BuildUp(object instance) => _container.BuildUp(instance);

        protected override async void OnStartup(object sender, StartupEventArgs e)
            => await DisplayRootViewForAsync<TShellViewModel>();

        protected override void OnExit(object sender, EventArgs e)
        {
            foreach (var disposable in _container.GetAllInstances(typeof(IToolbox)).OfType<IDisposable>())
            {
                disposable.Dispose();
            }

            base.OnExit(sender, e);
        }
    }
}
```

{: .warning }
> - **Register container-built `Window` views as singletons (or leave Views unregistered):** `ViewLocator.GetOrCreateViewType` resolves views via `IoC.GetAllInstances(viewType)`, which enumerates a `SimpleContainer` `PerRequest` registration twice—leaving an invisible orphan `Window` in `Application.Windows` that prevents process exit.
> - **Satellite View/ViewModel assemblies:** `BootstrapperBase.SelectAssemblies()` returns only `GetType().Assembly`. Override `SelectAssemblies()` to include any class libraries holding Views or ViewModels, otherwise `ViewLocator` renders `"Cannot find view for <Type>."`.

---

## 4. Seam 1: `DockableScreen`, `DocumentScreen`, and `ToolboxScreen`

Two different properties are named `IsActive` and must never collide:
- **`Screen.IsActive`** (`public bool IsActive { get; private set; }`) is Caliburn.Micro's lifecycle state driven by `ActivateAsync` / `DeactivateAsync`.
- **`IDockable.IsActive`** (`bool IsActive { get; set; }`) represents keyboard/pane focus inside AvalonDox.

Implement `bool IDockable.IsActive` **explicitly** on `Screen` subclasses (exposing `IsDockActive` if bindings need focus state), and share one backing field between `Screen.DisplayName` and `IDockable.Title`:

```csharp
using AvalonDox.Core;
using Caliburn.Micro;

namespace MyApp.Boilerplate
{
    public abstract class DockableScreen : Screen, IDockable
    {
        private string _id = string.Empty;
        private string _title = string.Empty;
        private object? _context;
        private IDockable? _owner;
        private IFactory? _factory;
        private bool _canClose = true;
        private bool _canPin = true;
        private bool _canFloat = true;
        private bool _canDrag = true;
        private bool _canDrop = true;
        private bool _isModified;
        private bool _isDockActive;
        private DockState _dockState = DockState.Docked;

        public string Id
        {
            get => _id;
            set => Set(ref _id, value ?? string.Empty);
        }

        public override string DisplayName
        {
            get => _title;
            set
            {
                if (Set(ref _title, value ?? string.Empty))
                {
                    NotifyOfPropertyChange(nameof(Title));
                }
            }
        }

        public string Title
        {
            get => DisplayName;
            set => DisplayName = value;
        }

        public object? Context { get => _context; set => Set(ref _context, value); }
        public IDockable? Owner { get => _owner; set => Set(ref _owner, value); }
        public IFactory? Factory { get => _factory; set => Set(ref _factory, value); }
        public bool CanClose { get => _canClose; set => Set(ref _canClose, value); }
        public bool CanPin { get => _canPin; set => Set(ref _canPin, value); }
        public bool CanFloat { get => _canFloat; set => Set(ref _canFloat, value); }
        public bool CanDrag { get => _canDrag; set => Set(ref _canDrag, value); }
        public bool CanDrop { get => _canDrop; set => Set(ref _canDrop, value); }
        public bool IsModified { get => _isModified; set => Set(ref _isModified, value); }
        public DockState DockState { get => _dockState; set => Set(ref _dockState, value); }

        public bool IsDockActive
        {
            get => _isDockActive;
            private set => Set(ref _isDockActive, value);
        }

        bool IDockable.IsActive
        {
            get => _isDockActive;
            set => IsDockActive = value;
        }

        public virtual bool OnClose() => CanClose;
        public virtual void OnSelected() { }
    }

    public abstract class DocumentScreen : DockableScreen
    {
        private string _toolTip = string.Empty;

        public string ToolTip
        {
            get => _toolTip;
            set => Set(ref _toolTip, value ?? string.Empty);
        }
    }

    public abstract class ToolboxScreen : DockableScreen, IToolbox
    {
        private string? _toolTipText;
        private DockZone _zone = DockZone.LeftTop;
        private string? _shortcut;
        private bool _isOpenByDefault;
        private bool _isOpen;
        private object? _icon;

        protected ToolboxScreen()
        {
            CanClose = false; // Tool windows hide rather than close
        }

        public string? ToolTipText { get => _toolTipText; set => Set(ref _toolTipText, value); }
        public DockZone Zone { get => _zone; set => Set(ref _zone, value); }
        public string? Shortcut { get => _shortcut; set => Set(ref _shortcut, value); }
        public bool IsOpenByDefault { get => _isOpenByDefault; set => Set(ref _isOpenByDefault, value); }
        public bool IsOpen { get => _isOpen; set => Set(ref _isOpen, value); }
        public object? Icon { get => _icon; set => Set(ref _icon, value); }
    }

    public sealed class SampleExplorerToolbox : ToolboxScreen
    {
        public SampleExplorerToolbox()
        {
            Id = "Explorer";
            Title = "Explorer";
            Zone = DockZone.LeftTop;
            Shortcut = "Ctrl+Shift+E";
            IsOpenByDefault = true;
        }
    }
}
```

{: .warning }
> **Never bind `LayoutItem.IsActive` to `{Binding Model.IsActive}`** on a `Screen` subclass—WPF reflection binds the public `Screen.IsActive` property (which has a private setter) instead of explicit `IDockable.IsActive`. Furthermore, `LayoutSyncBridge` never writes `IDockable.IsActive` and never calls `IDockable.OnClose()` or `OnSelected()` ([KQ-08](../api-reference/known-engine-quirks.md#kq-08)); `DockLayoutConductor<TDocument>` below drives focus tracking and selection hooks explicitly.

---

## 5. Seam 2: Synchronizing `Conductor<T>.Collection.OneActive` with `IDockLayoutService`

When conducting documents in Caliburn.Micro, `Conductor<TDocument>.Collection.OneActive.Items` must be the **single source of truth** for open documents:

- **Open documents (`Items` → `IDocumentDock.VisibleDockables`):** Adding or closing a document through `ActivateItemAsync` / `CloseItemAsync` mirrors the change into `IDocumentDock.VisibleDockables`. Removing an item from `VisibleDockables` detaches its `LayoutDocument` tab **without** raising `DocumentClosing` or `DocumentClosed`. Do **not** call `IDockLayoutService.OpenDocument` or `CloseDocument` directly on conducted shells, and pair the shell with `DocumentCloseBehavior` (Seam 3) so UI tab closes always route through the conductor.
- **Filtered active item (`ActiveItem` ↔ `IDockLayoutService.ActiveDockable`):** Activating a document sets `DockService.ActiveDockable = item` (even when `item` was already `ActiveItem` while a toolbox held keyboard focus). In the reverse direction, when `IRootDock.ActiveDockable` changes in WPF, **only** documents already in `Items` call `ActivateItemAsync`—toolboxes and `null` never enter `Items`, preventing `ConductorBase.EnsureItem` from injecting tool windows into your document collection.
- **Focus flag (`IDockable.IsActive`):** Your conductor updates `IDockable.IsActive` (`false` on the previously focused dockable, `true` + `OnSelected()` on the newly focused dockable) across documents and toolboxes alike.

```csharp
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AvalonDox.Core;
using Caliburn.Micro;

namespace MyApp.Boilerplate
{
    public abstract class DockLayoutConductor<TDocument> : Conductor<TDocument>.Collection.OneActive
        where TDocument : class, IDockable
    {
        private readonly IList<IDockable> _documentDockables;
        private IDockable? _focusedDockable;
        private bool _syncingActive;

        protected DockLayoutConductor(IDockLayoutService dockService)
        {
            DockService = dockService ?? throw new ArgumentNullException(nameof(dockService));

            var docDock = DockService.Layout.VisibleDockables?
                .OfType<IDocumentDock>()
                .FirstOrDefault()
                ?? throw new InvalidOperationException("IDockLayoutService.Layout contains no IDocumentDock.");

            _documentDockables = docDock.VisibleDockables
                ?? throw new InvalidOperationException("IDocumentDock.VisibleDockables is null.");

            Items.CollectionChanged += OnItemsCollectionChanged;

            if (DockService.Layout is INotifyPropertyChanged rootNpc)
            {
                rootNpc.PropertyChanged += OnRootDockPropertyChanged;
            }
        }

        protected IDockLayoutService DockService { get; }

        public IRootDock DockLayout => DockService.Layout;

        /// <summary>
        /// Adds a restored document to <see cref="Conductor{T}.Collection.OneActive.Items"/> during layout
        /// deserialization without changing <see cref="ConductorBaseWithActiveItem{T}.ActiveItem"/>.
        /// </summary>
        public void AdoptDocument(TDocument document)
        {
            if (document != null && !Items.Contains(document))
            {
                Items.Add(document);
            }
        }

        public override async Task ActivateItemAsync(TDocument item, CancellationToken cancellationToken = default)
        {
            await base.ActivateItemAsync(item, cancellationToken);

            // Ensure AvalonDox returns focus to this document even if it was already ActiveItem while a toolbox had focus:
            if (!_syncingActive && item != null && !ReferenceEquals(DockService.ActiveDockable, item))
            {
                _syncingActive = true;
                try
                {
                    DockService.ActiveDockable = item;
                }
                finally
                {
                    _syncingActive = false;
                }
            }
        }

        protected override async Task ChangeActiveItemAsync(
            TDocument newItem,
            bool closePrevious,
            CancellationToken cancellationToken)
        {
            await base.ChangeActiveItemAsync(newItem, closePrevious, cancellationToken);

            if (!_syncingActive && newItem != null)
            {
                _syncingActive = true;
                try
                {
                    DockService.ActiveDockable = newItem;
                }
                finally
                {
                    _syncingActive = false;
                }
            }
        }

        private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add when e.NewItems != null:
                    foreach (TDocument doc in e.NewItems)
                    {
                        if (!_documentDockables.Contains(doc))
                        {
                            _documentDockables.Add(doc);
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Remove when e.OldItems != null:
                    foreach (TDocument doc in e.OldItems)
                    {
                        _documentDockables.Remove(doc);
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    if (e.OldItems != null)
                    {
                        foreach (TDocument doc in e.OldItems)
                        {
                            _documentDockables.Remove(doc);
                        }
                    }
                    if (e.NewItems != null)
                    {
                        foreach (TDocument doc in e.NewItems)
                        {
                            if (!_documentDockables.Contains(doc))
                            {
                                _documentDockables.Add(doc);
                            }
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Reset:
                    _documentDockables.Clear();
                    foreach (var doc in Items)
                    {
                        _documentDockables.Add(doc);
                    }
                    break;
            }
        }

        private async void OnRootDockPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(IRootDock.ActiveDockable))
            {
                return;
            }

            var active = DockService.ActiveDockable;
            if (!ReferenceEquals(_focusedDockable, active))
            {
                if (_focusedDockable != null)
                {
                    _focusedDockable.IsActive = false;
                }

                _focusedDockable = active;

                if (active != null)
                {
                    active.IsActive = true;
                    active.OnSelected();
                }
            }

            // Activate only open documents; ignore toolboxes and null so tools never enter Items:
            if (!_syncingActive && active is TDocument doc && Items.Contains(doc) && !ReferenceEquals(ActiveItem, doc))
            {
                _syncingActive = true;
                try
                {
                    await ActivateItemAsync(doc, CancellationToken.None);
                }
                finally
                {
                    _syncingActive = false;
                }
            }
        }
    }
}
```

{: .warning }
> **With `DockLayout` bound, never bind `DocumentsSource`, `AnchorablesSource`, or `ActiveContent` in XAML.** `LayoutSyncBridge` owns all three ([KQ-11](../api-reference/known-engine-quirks.md#kq-11)). Binding `ActiveContent` directly to `Conductor.ActiveItem` passes tool ViewModels to `ActivateItemAsync`, causing `ConductorBase.EnsureItem` to add tool windows into `Items`.

---

## 6. Seam 3: Routing Synchronous `DocumentClosing` to Async `CanCloseAsync`

WPF's `DockingManager.DocumentClosing` event is synchronous (`CancelEventArgs`), whereas Caliburn.Micro's `IGuardClose.CanCloseAsync(CancellationToken)` is asynchronous and may await `IWindowManager.ShowDialogAsync`. Bridge the two with a `Behavior<DockingManager>` that cancels the synchronous WPF close (`e.Cancel = true`) and queues `conductor.CloseItemAsync(child)` in FIFO order so **"Close All"** over multiple dirty documents prompts **one dialog at a time**:

```csharp
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using AvalonDox;
using Caliburn.Micro;
using Microsoft.Xaml.Behaviors;

namespace MyApp.Docking
{
    public sealed class DocumentCloseBehavior : Behavior<DockingManager>
    {
        private Task _pendingCloseQueue = Task.CompletedTask;

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.DocumentClosing += OnDocumentClosing;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.DocumentClosing -= OnDocumentClosing;
            base.OnDetaching();
        }

        private void OnDocumentClosing(object? sender, DocumentClosingEventArgs e)
        {
            if (e.Document?.Content is not IChild { Parent: IConductor conductor } child)
            {
                return; // Non-conducted content: let AvalonDox close it normally
            }

            e.Cancel = true;
            _pendingCloseQueue = EnqueueCloseAsync(_pendingCloseQueue, conductor, child);
        }

        private static async Task EnqueueCloseAsync(Task previous, IConductor conductor, IChild child)
        {
            try
            {
                await previous;
            }
            catch
            {
                // Keep the close queue alive if an earlier close threw
            }

            await conductor.CloseItemAsync(child, CancellationToken.None);
        }
    }

    public enum SaveChangesChoice
    {
        Cancel,
        Save,
        Discard
    }

    public sealed class SaveChangesPromptViewModel : Screen
    {
        public SaveChangesPromptViewModel(string documentTitle)
        {
            DisplayName = "Unsaved Changes";
            Message = $"Save changes to '{documentTitle}' before closing?";
        }

        public string Message { get; }

        public SaveChangesChoice Choice { get; private set; } = SaveChangesChoice.Cancel;

        public Task Save()
        {
            Choice = SaveChangesChoice.Save;
            return TryCloseAsync(true);
        }

        public Task Discard()
        {
            Choice = SaveChangesChoice.Discard;
            return TryCloseAsync(true);
        }

        public Task Cancel()
        {
            Choice = SaveChangesChoice.Cancel;
            return TryCloseAsync(false);
        }
    }

    public sealed class DirtyDocumentSample : Boilerplate.DocumentScreen
    {
        private readonly IWindowManager _windowManager;

        public DirtyDocumentSample(IWindowManager windowManager)
        {
            _windowManager = windowManager;
        }

        public void SaveToDisk() => IsModified = false;

        public override async Task<bool> CanCloseAsync(CancellationToken cancellationToken = default)
        {
            if (!IsModified)
            {
                return true;
            }

            var prompt = new SaveChangesPromptViewModel(Title);
            var settings = new Dictionary<string, object>
            {
                ["WindowStartupLocation"] = WindowStartupLocation.CenterOwner,
                ["ResizeMode"] = ResizeMode.NoResize,
                ["SizeToContent"] = SizeToContent.WidthAndHeight
            };

            await _windowManager.ShowDialogAsync(prompt, null, settings);

            return prompt.Choice switch
            {
                SaveChangesChoice.Save => SaveAndAllowClose(),
                SaveChangesChoice.Discard => true,
                _ => false
            };
        }

        private bool SaveAndAllowClose()
        {
            SaveToDisk();
            return true;
        }
    }
}
```

---

## 7. Seam 4: XAML View Resolution, `PanesStyleSelector`, and Classic `DockingManager` Helpers

### Single-Instance View Hosting (`Application.Resources` Implicit `DataTemplate`)

{: .warning }
> **Leave `DockingManager.LayoutItemTemplate` and `LayoutItemTemplateSelector` unset.** Built-in `GenericTheme` and every template across all **3 theme category packages** (`Type1Legacy`, `Type2Hybrid`, `Type3New`) display `LayoutItem.View` (`ContentPresenter`) inside an *outer* `ContentPresenter` that also copies `LayoutItem.View.ContentTemplate`. Setting `LayoutItemTemplate` applies the template with `DataContext = LayoutItem.View` in docked/floating panes (`"Cannot find view for ContentPresenter"`), whereas `DetachedAnchorableWindow` applies it with `DataContext = ViewModel`. Placing an implicit `<DataTemplate DataType="{x:Type boilerplate:DockableScreen}">` in `Application.Resources` resolves `DataContext = ViewModel` identically in docked panes, floating windows, and standalone `DetachedAnchorableWindow`s—reusing the single cached view per ViewModel (`IViewAware`).

### Container-Typed `PanesStyleSelector` (Mandatory `ContentId="{Binding Model.Id}"`)

Switch on the **WPF container type** (`LayoutAnchorableItem` vs. `LayoutDocumentItem`) rather than `item is IToolbox`, and **always** bind `ContentId="{Binding Model.Id}"`—only `ToggleDockingManager`'s `ToggleLayoutStrategy` copies `IToolbox.Id` automatically; documents and classic `DockingManager` items receive no `ContentId` unless bound in the container style:

```csharp
using System.Windows;
using System.Windows.Controls;
using AvalonDox.Controls;

namespace MyApp.Docking
{
    public sealed class PanesStyleSelector : StyleSelector
    {
        public Style? ToolboxStyle { get; set; }
        public Style? DocumentStyle { get; set; }

        public override Style? SelectStyle(object item, DependencyObject container)
        {
            return container switch
            {
                LayoutAnchorableItem => ToolboxStyle,
                LayoutDocumentItem => DocumentStyle,
                _ => base.SelectStyle(item, container)
            };
        }
    }
}
```

### Classic `DockingManager` `IToolbox` Helpers (`ToggleDockingManager` vs. `DockingManager`)

[`ToggleDockingManager`](toggle-docking-manager.md) consumes `IToolbox.Zone`, `IsOpen`, `IsOpenByDefault`, and `Shortcut` natively. Classic `DockingManager` consumes only `DockLayout` collection sync (`DockingManager.OnDockLayoutChanged` installs `DockAlignmentStrategy`, fed by `LayoutSyncBridge`'s content-to-side map across `Left`, `Right`, and `Bottom`, when `LayoutUpdateStrategy` is `null`—[KQ-10](../api-reference/known-engine-quirks.md#kq-10)).

If you host `IToolbox` screens inside a **classic `DockingManager`** with named zone panes (`Zone_LeftTop`, etc.), attach these two optional helpers (assigning `LayoutUpdateStrategy` replaces or prevents `DockAlignmentStrategy`; sync `IToolbox.IsOpen` in code because `LayoutAnchorableItem.SetDefaultBindings()` sets `Visibility` as a local value after the container style runs, shadowing style bindings):

```csharp
using System;
using System.ComponentModel;
using System.Linq;
using AvalonDox;
using AvalonDox.Core;
using AvalonDox.Layout;
using Microsoft.Xaml.Behaviors;

namespace MyApp.Docking
{
    public sealed class ZonePlacementStrategy : ILayoutUpdateStrategy
    {
        public bool BeforeInsertAnchorable(
            LayoutRoot layout,
            LayoutAnchorable anchorableToShow,
            ILayoutContainer destinationContainer)
        {
            if (anchorableToShow.Content is not IToolbox toolbox)
            {
                return false;
            }

            anchorableToShow.ContentId = toolbox.Id;
            anchorableToShow.Title = toolbox.Title;

            var targetName = $"Zone_{toolbox.Zone}";
            var targetPane = layout.Descendents()
                .OfType<LayoutAnchorablePane>()
                .FirstOrDefault(p => string.Equals(p.Name, targetName, StringComparison.Ordinal));

            if (targetPane == null)
            {
                return false;
            }

            targetPane.Children.Add(anchorableToShow);
            return true;
        }

        public void AfterInsertAnchorable(LayoutRoot layout, LayoutAnchorable anchorableShown) { }

        public bool BeforeInsertDocument(
            LayoutRoot layout,
            LayoutDocument anchorableToShow,
            ILayoutContainer destinationContainer) => false;

        public void AfterInsertDocument(LayoutRoot layout, LayoutDocument anchorableShown) { }
    }

    public sealed class ToolboxVisibilityBehavior : Behavior<DockingManager>
    {
        private readonly System.Collections.Generic.List<System.Action> _cleanup = new();
        private bool _syncing;

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.Loaded += OnManagerLoaded;
            AssociatedObject.LayoutChanged += OnLayoutChanged;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.Loaded -= OnManagerLoaded;
            AssociatedObject.LayoutChanged -= OnLayoutChanged;
            UnhookAll();
            base.OnDetaching();
        }

        private void OnManagerLoaded(object sender, System.Windows.RoutedEventArgs e)
            => HookLayout(seedInitial: true);

        private void OnLayoutChanged(object? sender, System.EventArgs e)
        {
            UnhookAll();
            HookLayout(seedInitial: false);
        }

        private void UnhookAll()
        {
            foreach (var unhook in _cleanup)
            {
                unhook();
            }

            _cleanup.Clear();
        }

        private void HookLayout(bool seedInitial)
        {
            if (AssociatedObject?.Layout == null)
            {
                return;
            }

            var seen = new System.Collections.Generic.HashSet<LayoutAnchorable>();
            foreach (var anchorable in AssociatedObject.Layout.Descendents().OfType<LayoutAnchorable>())
            {
                if (anchorable.Content is not IToolbox toolbox || !seen.Add(anchorable))
                {
                    continue;
                }

                bool IsEffectivelyOpen()
                    => anchorable.IsVisible || anchorable.IsDetached || AssociatedObject.IsDetached(anchorable);

                _syncing = true;
                try
                {
                    if (seedInitial && !toolbox.IsOpen && !toolbox.IsOpenByDefault
                        && !anchorable.IsDetached && !AssociatedObject.IsDetached(anchorable))
                    {
                        anchorable.Hide();
                    }
                    else
                    {
                        toolbox.IsOpen = IsEffectivelyOpen();
                    }
                }
                finally
                {
                    _syncing = false;
                }

                System.EventHandler onVisibleChanged = (_, _) =>
                {
                    if (_syncing) return;
                    _syncing = true;
                    try { toolbox.IsOpen = IsEffectivelyOpen(); }
                    finally { _syncing = false; }
                };

                PropertyChangedEventHandler onAnchorablePropertyChanged = (_, args) =>
                {
                    if (_syncing || args.PropertyName != nameof(LayoutAnchorable.IsDetached)) return;
                    _syncing = true;
                    try { toolbox.IsOpen = IsEffectivelyOpen(); }
                    finally { _syncing = false; }
                };

                anchorable.IsVisibleChanged += onVisibleChanged;
                anchorable.PropertyChanged += onAnchorablePropertyChanged;
                _cleanup.Add(() =>
                {
                    anchorable.IsVisibleChanged -= onVisibleChanged;
                    anchorable.PropertyChanged -= onAnchorablePropertyChanged;
                });

                if (toolbox is INotifyPropertyChanged npc)
                {
                    PropertyChangedEventHandler onToolboxPropertyChanged = (_, args) =>
                    {
                        if (_syncing || args.PropertyName != nameof(IToolbox.IsOpen)) return;
                        _syncing = true;
                        try
                        {
                            if (AssociatedObject.IsDetached(anchorable))
                            {
                                if (!toolbox.IsOpen)
                                {
                                    AssociatedObject.ReattachAnchorable(anchorable);
                                    anchorable.Hide();
                                }
                            }
                            else if (toolbox.IsOpen)
                            {
                                anchorable.Show();
                            }
                            else
                            {
                                anchorable.Hide();
                            }
                        }
                        finally
                        {
                            _syncing = false;
                        }
                    };

                    npc.PropertyChanged += onToolboxPropertyChanged;
                    _cleanup.Add(() => npc.PropertyChanged -= onToolboxPropertyChanged);
                }
            }
        }
    }
}
```

### Complete `App.xaml` and `ShellView.xaml` Wiring

```xml
<!-- App.xaml excerpt: place the implicit DataTemplate in Application.Resources -->
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:boilerplate="clr-namespace:MyApp.Boilerplate"
                    xmlns:cal="http://caliburnmicro.com">

    <DataTemplate DataType="{x:Type boilerplate:DockableScreen}">
        <ContentControl cal:View.Model="{Binding}" IsTabStop="False" />
    </DataTemplate>
</ResourceDictionary>
```

```xml
<!-- ShellView.xaml -->
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        xmlns:cal="http://caliburnmicro.com"
        xmlns:docking="clr-namespace:MyApp.Docking"
        xmlns:i="http://schemas.microsoft.com/xaml/behaviors">

    <Window.Resources>
        <docking:PanesStyleSelector x:Key="PanesStyleSelector">
            <docking:PanesStyleSelector.ToolboxStyle>
                <Style TargetType="{x:Type avalonDox:LayoutAnchorableItem}">
                    <Setter Property="Title" Value="{Binding Model.Title}" />
                    <Setter Property="ContentId" Value="{Binding Model.Id}" />
                    <Setter Property="ToolTip" Value="{Binding Model.ToolTipText}" />
                    <Setter Property="CanClose" Value="{Binding Model.CanClose}" />
                    <Setter Property="CanFloat" Value="{Binding Model.CanFloat}" />
                </Style>
            </docking:PanesStyleSelector.ToolboxStyle>
            <docking:PanesStyleSelector.DocumentStyle>
                <Style TargetType="{x:Type avalonDox:LayoutDocumentItem}">
                    <Setter Property="Title" Value="{Binding Model.Title}" />
                    <Setter Property="ContentId" Value="{Binding Model.Id}" />
                    <Setter Property="ToolTip" Value="{Binding Model.ToolTip}" />
                    <Setter Property="CanClose" Value="{Binding Model.CanClose}" />
                    <Setter Property="CanFloat" Value="{Binding Model.CanFloat}" />
                </Style>
            </docking:PanesStyleSelector.DocumentStyle>
        </docking:PanesStyleSelector>
    </Window.Resources>

    <DockPanel>
        <!-- Zero-size leaf element for guarded shortcuts (see Section 8) -->
        <FrameworkElement Width="0" Height="0" DockPanel.Dock="Top"
                          Focusable="False" IsHitTestVisible="False">
            <i:Interaction.Triggers>
                <i:KeyTrigger Key="S" Modifiers="Control">
                    <cal:ActionMessage MethodName="SaveActiveDocument" />
                </i:KeyTrigger>
            </i:Interaction.Triggers>
        </FrameworkElement>

        <avalonDox:DockingManager x:Name="dockManager"
                                   DockLayout="{Binding DockLayout}"
                                   LayoutItemContainerStyleSelector="{StaticResource PanesStyleSelector}">
            <avalonDox:DockingManager.Theme>
                <avalonDox:VS2026DarkTheme />
            </avalonDox:DockingManager.Theme>
            <i:Interaction.Behaviors>
                <docking:DocumentCloseBehavior />
                <docking:ToolboxVisibilityBehavior />
            </i:Interaction.Behaviors>
            <avalonDox:DockingManager.LayoutUpdateStrategy>
                <docking:ZonePlacementStrategy />
            </avalonDox:DockingManager.LayoutUpdateStrategy>

            <avalonDox:LayoutRoot>
                <avalonDox:LayoutPanel Orientation="Horizontal">
                    <!-- Use Name (not x:Name): LayoutElement has no [RuntimeNameProperty], so x:Name leaves pane.Name null -->
                    <avalonDox:LayoutAnchorablePane Name="Zone_LeftTop" DockWidth="240" />
                    <avalonDox:LayoutDocumentPane />
                </avalonDox:LayoutPanel>
            </avalonDox:LayoutRoot>
        </avalonDox:DockingManager>
    </DockPanel>
</Window>
```

---

## 8. Actions, `Can*` Guards, and the Leaf `FrameworkElement` Shortcut Rule

Caliburn.Micro binds UI actions directly to `public` or `async Task` ViewModel methods without `ICommand` wrappers:

- **Menus:** `<MenuItem Header="_Save" cal:Message.Attach="SaveActiveDocument" />` automatically observes `public bool CanSaveActiveDocument`.
- **Buttons & selectors:** `<Button x:Name="OpenSelectedFile" />`, `<ListBox x:Name="Files" />` (`SelectedFile`), and `<ComboBox x:Name="Themes" />` (`SelectedTheme`) bind by `x:Name` convention.
- **Keyboard shortcuts:** Always attach `<i:KeyTrigger>` + `<cal:ActionMessage>` to a **zero-size leaf `FrameworkElement`** (as shown in Section 7 above).

{: .warning }
> **Never attach a guarded `<cal:ActionMessage>` directly to `<Window>` or a layout panel.** `ActionMessage.ApplyAvailabilityEffect` sets `source.IsEnabled = false` whenever `Can<Method>` returns `false`. On `<Window>`, a `false` guard (such as `CanSaveActiveDocument == false` when no document is dirty) sets `Window.IsEnabled = false` and freezes mouse and keyboard input across the entire window! On a zero-size leaf `FrameworkElement`, `KeyTrigger` (`ActiveOnFocus="False"` by default) still listens at the root `Window` while `ActionMessage` only toggles that leaf element's `IsEnabled`. Because `ActionMessage.EnforceGuardsDuringInvocation` defaults to `false`, re-check preconditions at the top of shortcut-invoked action methods.

---

## 9. Layout Persistence and `IEventAggregator` Lifecycle

### Restoring and Auto-Saving Conducted Layouts

- **`args.Content` pre-seeding:** During `XmlLayoutSerializer.Deserialize`, `args.Content` already holds any pre-existing content in the current layout matching `args.Model.ContentId`; resolve only items where `args.Content == null`.
- **Adopting restored documents:** When re-creating a document inside `LayoutSerializationCallback`, call `shell.AdoptDocument(doc)` (adding it to `Conductor.Items` without activating it). When `DockingManager` re-attaches `DocumentsSource` after the layout swap, items whose `Content` is already in the deserialized `LayoutRoot` are skipped—so no duplicate tab is created, while any open document missing from the XML is re-imported automatically.
- **Unresolved items:** `UnresolvedContentHandling.Remove` (default) calls `RemoveFromLayout()` on unresolved anchorables (set `UnresolvedContentHandling.Hide` globally or per `args` to park lazy plugin toolboxes via `ParkInHidden()`). Unresolved documents are **always** closed (`Close()`), regardless of `UnresolvedContentHandling`.
- **Save before base deactivation:** Auto-save the XML layout in the shell's `OnDeactivateAsync(bool close, CancellationToken cancellationToken)` when `close == true` **before** calling `await base.OnDeactivateAsync(close, cancellationToken)`—because deactivating a `Conductor` with `close: true` closes and removes every conducted document from `Items`!

```csharp
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AvalonDox.Core;
using AvalonDox.Serializer.Xml;

namespace MyApp.Boilerplate
{
    public static class ConductedLayoutPersistence
    {
        public static void RestoreLayout<TDocument>(
            IDockingManager dockingManager,
            DockLayoutConductor<TDocument> shell,
            IDockLayoutService layoutService,
            string layoutFilePath,
            Func<string, TDocument?> recreateDocument)
            where TDocument : class, IDockable
        {
            if (!File.Exists(layoutFilePath))
            {
                return;
            }

            var serializer = new XmlLayoutSerializer(dockingManager);
            serializer.LayoutSerializationCallback += (_, args) =>
            {
                if (args.Content != null || string.IsNullOrEmpty(args.Model.ContentId))
                {
                    return;
                }

                var toolbox = layoutService.Anchorables
                    .FirstOrDefault(t => t.Id == args.Model.ContentId);
                if (toolbox != null)
                {
                    args.Content = toolbox;
                    return;
                }

                var openDoc = shell.Items
                    .FirstOrDefault(d => d.Id == args.Model.ContentId);
                if (openDoc != null)
                {
                    args.Content = openDoc;
                    return;
                }

                var recreated = recreateDocument(args.Model.ContentId);
                if (recreated != null)
                {
                    shell.AdoptDocument(recreated);
                    args.Content = recreated;
                }
            };

            serializer.Deserialize(layoutFilePath);
        }
    }

    public abstract class PersistentShellConductor<TDocument> : DockLayoutConductor<TDocument>
        where TDocument : class, IDockable
    {
        protected PersistentShellConductor(IDockLayoutService dockService)
            : base(dockService)
        {
        }

        protected abstract void SaveDockLayout();

        protected override async Task OnDeactivateAsync(bool close, CancellationToken cancellationToken)
        {
            if (close)
            {
                // Save BEFORE base.OnDeactivateAsync closes and removes conducted documents from Items:
                SaveDockLayout();
            }

            await base.OnDeactivateAsync(close, cancellationToken);
        }
    }
}
```

### Caliburn.Micro Runtime Behavior Inside `DockingManager`

| Topic | Verified `6.0.15-beta` + AvalonDox v5 Behavior |
|:------|:------------------------------------------------|
| **View caching (`IViewAware`)** | `cal:View.Model` reuses the view cached in `Screen.Views` (`WeakValueDictionary`). The view moves intact inside the single `LayoutItem.View` presenter across docked panes, tear-off `LayoutFloatingWindowControl`s, and standalone `DetachedAnchorableWindow`s. `OnViewLoaded` runs once per view instance; `Views.Clear()` runs when `DeactivateAsync(close: true, ct)` completes. |
| **Dialog ownership (`WindowManager`)** | `WindowManager.ShowDialogAsync` chooses the currently active `Application.Windows` entry as `Owner`, which may be a floating or detached tool window. |
| **Convention `ItemsControl`s** | Name-bound `ItemsControl` / `ListBox` elements over custom model types use Caliburn's `cal:View.Model` item template unless you provide an explicit `ItemTemplate` or `DisplayMemberPath`. |
| **`IEventAggregator` subscriptions** | Call `_events.SubscribeOnUIThread(this)` (or `SubscribeOnPublishedThread(this)`) in `OnActivatedAsync(ct)` and `_events.Unsubscribe(this)` in `OnDeactivateAsync(close, ct)`, implementing `IHandle<T>.HandleAsync(T message, CancellationToken ct)`—never the obsolete single-argument `Subscribe(this)` extension. |

---

## See Also

- [Tutorial: Build an MVVM IDE Application](../tutorials/mvvm-ide.md) — End-to-end `ToggleDockingManager` + Caliburn.Micro `6.0.15-beta` IDE walkthrough with conducted documents and `CanCloseAsync`.
- [MVVM Integration](mvvm.md) — Overview of `IDockLayoutService`, `DockLayout`, and `AvalonDox.Mvvm` primitives.
- [Layout Serialization](serialization.md) and [Theming](theming.md).
- Companion repository references *(optional)*: `source/ExperimentalTestApp` (classic `DockingManager` + Caliburn.Micro), `source/AvalonDoxCodeApp` (`ToggleDockingManager` + Caliburn.Micro), and [NTLDR2/Caliburn.Micro](https://github.com/NTLDR2/Caliburn.Micro).
