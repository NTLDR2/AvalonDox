# Known Issues — NTLDR2/AvalonDock (`v5.1.0`)

This document catalogs known engine-level behavioral limitations in **NTLDR2/AvalonDock `v5.1.0`**, their exact root causes in the source tree, unaffected configurations, and verified host-application workarounds.

---

## KI-001: Classic `DockingManager` + `DetachedAnchorableWindow` ("Window" Mode) Visibility & Lifecycle Quirks

- **Affected Component:** `AvalonDock` (`DockingManager`, `LayoutAnchorable`, `LayoutAnchorableItem`)
- **Trigger Condition:** Leaving `DockingManager.AllowDetachedWindows = true` *(its default metadata value in `DockingManager.cs`; set `false` on `DockingManager` or `IRootDock.AllowDetachedWindows` to disable standalone `"Window"` mode)* on the **classic `DockingManager`** while synchronizing tool visibility via `LayoutAnchorableItem.Visibility`, `LayoutAnchorable.IsVisible`, or `LayoutAnchorable.Show()` / `HideAnchorable()`.
- **Unaffected Configurations:**
  - **Classic `DockingManager` with `AllowDetachedWindows = false`:** Unaffected. Standard tear-off floating tool windows (`LayoutFloatingWindowControl`, gated by `AllowFloatingWindows = true`) keep `Parent` inside `LayoutAnchorableFloatingWindow`, so `IsVisible` remains `true`.
  - **`ToggleDockingManager` (`AllowDetachedWindows = true` or `false`):** Unaffected. `ToggleDockingManager` overrides `DetachFromLayout` (`source/Components/AvalonDock/ToggleDockingManager.cs`) to collapse detached anchorables onto their sidebar stripe (`LayoutAnchorGroup`) rather than `LayoutRoot.Hidden`, and explicitly folds `IsDetached(anchorable)` into `IToolbox.IsOpen` and `ToggleAnchorable` (activating the standalone `DetachedAnchorableWindow` when clicked).

---

### Background: How Classic `DockingManager` Implements `"Window"` Mode

Unlike `LayoutFloatingWindowControl` (an owned, borderless tear-off window participating in drag-docking), `DetachedAnchorableWindow` (`source/Components/AvalonDock/Controls/DetachedAnchorableWindow.cs`) is an unowned top-level OS `Window` with standard window chrome and its own taskbar button. Because a WPF `UIElement` can only belong to a single visual/logical parent at a time, `DockingManager.DetachAnchorableToWindow(LayoutAnchorable)` (`source/Components/AvalonDock/DockingManager.cs`) performs the following sequence:

1. Resolves `LayoutAnchorableItem.View` (`ContentPresenter`).
2. Calls `DetachFromLayout(anchorable)`, whose default implementation on `DockingManager` calls `anchorable.HideAnchorable(false)`—recording `PreviousContainer` and `PreviousContainerIndex` and moving `anchorable` into `LayoutRoot.Hidden` (`Parent == LayoutRoot`).
3. Disconnects `LayoutAnchorableItem.View` from its docked visual/logical parent and places that single `ContentPresenter` inside `DetachedAnchorableWindow`.
4. Registers the window in `_detachedAnchorables[anchorable]`, sets `anchorable.IsDetached = true`, and calls `window.Show()`.

Parking the detached model in `LayoutRoot.Hidden` allows `ReturnToLayout` (when the user closes `DetachedAnchorableWindow`) and `XmlLayoutSerializer` (`IsDetached="True"` on `<LayoutAnchorable>` under `<Hidden>`) to remember the anchorable's prior docked pane and tab index, but introduces five subtle interactions for host applications:

---

### Detailed Sub-Issues

#### KI-001A: `LayoutAnchorable.IsVisible` Reports `false` (and `LayoutAnchorableItem.Visibility` Becomes `Hidden`) While Open in a Standalone Window
- **Root Cause:** `LayoutAnchorable.IsVisible` (`source/Components/AvalonDock/Layout/LayoutAnchorable.cs`) is computed purely from layout-tree parentage:
  ```csharp
  public bool IsVisible
  {
      get => Parent != null && !(Parent is LayoutRoot);
      set { if (value) Show(); else Hide(); }
  }
  ```
  When `DetachAnchorableToWindow` calls `HideAnchorable(false)`, `Parent` becomes `LayoutRoot` (`IsHidden == true`), so `IsVisible` immediately transitions to `false` and raises `IsVisibleChanged` **one statement before** `_detachedAnchorables[anchorable]` is populated and `anchorable.IsDetached = true` is set. `LayoutAnchorableItem._anchorable_IsVisibleChanged` (`source/Components/AvalonDock/Controls/LayoutAnchorableItem.cs`) then sets `LayoutAnchorableItem.Visibility = Visibility.Hidden`.
- **Symptom:** Host applications binding a `View -> Tools` menu checkmark or `ITool.IsVisible` property to `LayoutAnchorable.IsVisible` or `LayoutAnchorableItem.Visibility` report the tool as hidden/unchecked even though its standalone `DetachedAnchorableWindow` is open on screen.

#### KI-001B: Calling `Show()`, Setting `IsVisible = true`, or Setting `LayoutAnchorableItem.Visibility = Visible` Crashes While Detached
- **Root Cause:** `LayoutAnchorableItem.OnVisibilityChanged()` (on `Visibility.Visible`) and `LayoutAnchorable.IsVisible = true` call `LayoutAnchorable.Show()` directly without calling `DockingManager.ReattachAnchorable(anchorable)` first. Because `IsHidden == true` and `IsVisible == false`, `Show()` inserts the `LayoutAnchorable` back into a docked `LayoutAnchorablePane` while `LayoutItem.View` (`ContentPresenter`) is **still parented inside the live `DetachedAnchorableWindow`** (`DetachedAnchorableWindow.ReleaseView()` was never called).
- **Symptom:** When WPF measures the newly created docked `LayoutAnchorableControl`, it attempts to attach `LayoutItem.View` to a second visual tree and throws `System.InvalidOperationException` (`"Specified Visual is already a child of another Visual or the root of a CompositionTarget"` / `"Must disconnect specified child from current parent Visual"`).

#### KI-001C: Setting `LayoutAnchorableItem.Visibility = Hidden` / `Collapsed` or Calling `HideAnchorable()` Is a Silent No-Op While Detached
- **Root Cause:** `LayoutAnchorableItem.OnVisibilityChanged()` handles `Visibility.Hidden` and `Visibility.Collapsed` via:
  ```csharp
  if (_anchorable.IsVisible) _anchorable.HideAnchorable(false);
  ```
  Because `_anchorable.IsVisible` is already `false` while detached in `LayoutRoot.Hidden`, setting `LayoutAnchorableItem.Visibility` to `Hidden` or `Collapsed` (or calling `HideAnchorable` directly) returns immediately without closing `DetachedAnchorableWindow`.
- **Contrast with `Hide()` / `HideCommand`:** Calling `anchorable.Hide()` or executing `LayoutAnchorableItem.HideCommand` routes through `DockingManager.ExecuteHideCommand(anchorable)`, which **does** call `ReattachAnchorable(anchorable)` first and then hides the tool cleanly.

#### KI-001D: `LayoutAnchorableItem.DockCommand.CanExecute` Returns `false` While Detached, and Local `Visibility` Assignment Shadows `Style` Setters
- **Root Cause 1 (`DockCommand`):** `LayoutAnchorableItem.CanExecuteDockCommand` checks `LayoutElement?.FindParent<LayoutAnchorableFloatingWindow>() != null` (tear-off floating window only) and returns `false` when `manager.IsDetached(_anchorable)` is `true`, even though `DockingManager.ExecuteDockCommand` already calls `ReattachAnchorable`. *(Note: `LayoutAnchorableItem.DetachToWindowCommand` acts as a toggle and reattaches when executed on a detached anchorable.)*
- **Root Cause 2 (Local DP Precedence):** `LayoutAnchorableItem.SetDefaultBindings()` assigns `Visibility = _anchorable.IsVisible ? Visibility.Visible : Visibility.Hidden;` as a **local DependencyProperty value**, which takes higher precedence in WPF than `<Style TargetType="{x:Type LayoutAnchorableItem}"><Setter Property="Visibility" Value="{Binding ...}"/></Style>`.

#### KI-001E: Deferred `DispatcherPriority.Loaded` Window Creation After XML Layout Deserialization
- **Root Cause:** During `XmlLayoutSerializer.Deserialize`, `DockingManager.RestoreDetachedAnchorables` clears `anchorable.IsDetached = false` synchronously and schedules `DetachAnchorableToWindow(anchorable)` at `DispatcherPriority.Loaded` so docked visual containers generate `LayoutAnchorableItem.View` first.
- **Symptom:** Code inspecting `anchorable.IsVisible` or `anchorable.IsDetached` synchronously right after `Deserialize(...)` sees both `IsVisible == false` and `IsDetached == false` until the `DispatcherPriority.Loaded` continuation executes.

---

### Why Engine-Level Refactoring Is Deferred From This Release

Changing `LayoutAnchorable.IsVisible` to return `true` when `IsDetached == true` (or moving detached classic-`DockingManager` items out of `LayoutRoot.Hidden`) touches coupled engine invariants across `LayoutAnchorable.Show()`, `HideAnchorable()`, `AddToLayout()`, `DockingManager.ReturnToLayout()`, `XmlLayoutSerializer` / `LayoutDtoMapper` `<Hidden>` persistence, and `ToggleDockingManager`. Keeping the core layout state machine untouched avoids destabilizing serialization and multi-window behavior close to release while host applications apply the deterministic synchronizer pattern below.

---

### Recommended Host-Application Workaround (Classic `DockingManager` + `AllowDetachedWindows = true`)

Instead of binding `LayoutAnchorableItem.Visibility` in a `Style`, synchronize tool ViewModel visibility in a small host-owned helper/behavior attached to `DockingManager` (see `source/ExperimentalTestApp/Docking/ToolboxVisibilityBehavior.cs` for the baseline Mode-A pattern, extended with the detached guards below):

1. **Compute Effective Visibility Using Both `IsVisible` and Detached State:**
   ```csharp
   bool isEffectivelyVisible =
       anchorable.IsVisible
       || anchorable.IsDetached
       || dockingManager.IsDetached(anchorable);
   ```
2. **Subscribe to Both `IsVisibleChanged` and `PropertyChanged` (`IsDetached`):**
   - When `anchorable.IsVisibleChanged` fires with `anchorable.IsVisible == false`, defer pushing `false` to the ViewModel via `Dispatcher.BeginInvoke(DispatcherPriority.Normal, ...)` so `DetachAnchorableToWindow` has finished setting `anchorable.IsDetached = true` on the next line before effective visibility is evaluated.
   - Listen to `anchorable.PropertyChanged` for `nameof(LayoutAnchorable.IsDetached)` to update the ViewModel whenever an anchorable enters or leaves `"Window"` mode.
3. **Show / Activate Safely From Host Commands or ViewModels:**
   - If `dockingManager.IsDetached(anchorable)` is `true`, bring the existing `DetachedAnchorableWindow` forward (`Application.Current.Windows.OfType<DetachedAnchorableWindow>().FirstOrDefault(w => ReferenceEquals(w.Model, anchorable))?.Activate()`)—or call `dockingManager.ReattachAnchorable(anchorable)` if you want to re-dock it. **Never** call `anchorable.Show()` directly while `dockingManager.IsDetached(anchorable)` is `true`.
   - Otherwise, if `anchorable.IsHidden` is `true`, call `anchorable.Show()`.
4. **Hide Safely While Detached:**
   - When hiding a detached tool programmatically, call:
     ```csharp
     dockingManager.ReattachAnchorable(anchorable);
     if (!anchorable.IsHidden)
     {
         anchorable.Hide();
     }
     ```
   - Afterwards, re-check `anchorable.IsHidden`: if `CanHide == false` or an `AnchorableHiding` handler set `e.Cancel = true`, write `true` back to the ViewModel's visibility property so UI checkmarks stay truthful.
   - *(Optional)* Record whether the tool was detached prior to hiding so that re-showing it later calls `anchorable.Show()` followed by `dockingManager.DetachAnchorableToWindow(anchorable)` (deferred to `DispatcherPriority.Loaded` if `LayoutAnchorableItem.View` has not been generated yet).
5. **Account for Layout Deserialization (`DispatcherPriority.Loaded`):**
   - Before `XmlLayoutSerializer.Deserialize`, capture any `<Hidden>` entries persisted with `IsDetached="True"` (or queue a `DispatcherPriority.Loaded` callback right after `Deserialize`) before reconciling ViewModel visibility flags against the restored layout.
