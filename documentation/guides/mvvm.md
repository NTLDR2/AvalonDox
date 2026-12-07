---
title: MVVM Integration
layout: default
parent: Guides
nav_order: 2
description: "How to build decoupled MVVM docking applications with Caliburn.Micro 6.0.15-beta+, AvalonDox.Mvvm, and IDockLayoutService."
---

# MVVM Integration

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

AvalonDox v5 decouples docking ViewModels from WPF through two `netstandard2.0` libraries—`AvalonDox.Core` and `AvalonDox.Mvvm` (zero external dependencies)—designed to pair directly with **Caliburn.Micro `6.0.15-beta`+** as the primary application framework on `.NET Framework 4.8`.

This guide covers:
1. **Recommended v5 Architecture (`DockLayout` + `IDockLayoutService`):** Driven from a **Caliburn.Micro `6.0.15-beta`+** shell (`Screen` / `Conductor<T>.Collection.OneActive` + `SimpleContainer`; see [Caliburn.Micro Integration](caliburn-micro.md)) or from the zero-dependency `AvalonDox.Mvvm` primitives (`ToolboxBase`, `Document`, `DockLayoutService`, `SideToggleManager`).
2. **Classic v4/v5 Architecture:** Direct `DocumentsSource` + `AnchorablesSource` collection bindings.

---

## Install

Reference the AvalonDox projects from source (see [Installation](../getting-started/installation.md); never install `Dirkster.AvalonDock*` from nuget.org).

For **Caliburn.Micro `6.0.15-beta`+** (recommended primary path; `Caliburn.Micro` is the only package restored from nuget.org and adds zero `System.Text.Json` or Microsoft OOB BCL dependencies on `net48`):

```xml
<ProjectReference Include="$(AvalonDoxComponents)AvalonDox\AvalonDox.csproj" />
<ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Mvvm\AvalonDox.Mvvm.csproj" />
<PackageReference Include="Caliburn.Micro" Version="6.0.15-beta" />
```

For UI-agnostic ViewModel class libraries using only the zero-dependency `AvalonDox.Mvvm` primitives (`DockableBase`, `ToolboxBase`, `Document`, `Tool`, `DockLayoutService`, `SideToggleManager`):

```xml
<ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Mvvm\AvalonDox.Mvvm.csproj" />
```

If your application uses `Microsoft.Extensions.DependencyInjection` instead of Caliburn.Micro's `SimpleContainer` (secondary path; see [Dependency Injection](dependency-injection.md)), reference `AvalonDox.DependencyInjection`, which brings `Microsoft.Extensions.DependencyInjection` and `.Abstractions` pinned to exactly `[2.1.1]`:

```xml
<ProjectReference Include="$(AvalonDoxComponents)AvalonDox.DependencyInjection\AvalonDox.DependencyInjection.csproj" />
```

### Choosing Your MVVM Layer in This Fork

This fork standardizes on two complementary MVVM tiers—**Caliburn.Micro (`6.0.15-beta`+)** as the full MVVM application framework (owning async `OnInitializedAsync` / `OnActivatedAsync` / `OnDeactivateAsync` lifecycles, `Conductor<T>`, async `CanCloseAsync` guards, conventions, `IEventAggregator`, and `BootstrapperBase` / `SimpleContainer`) and **`AvalonDox.Mvvm`** as the zero-dependency primitive layer underneath it:

| Role | `Caliburn.Micro` *(App-Owned Seam Classes — see [Caliburn.Micro Guide](caliburn-micro.md))* | `AvalonDox.Mvvm` *(Shipped Primitives)* | Core Interface |
|:-----|:--------------------------------------------------------------------------------------------|:-----------------------------------------|:---------------|
| Abstract dockable base | `DockableScreen : Screen, IDockable` *(explicit `bool IDockable.IsActive`, shared `Title` ↔ `DisplayName`)* | `DockableBase` | `IDockable` |
| Abstract toolbox base | `ToolboxScreen : DockableScreen, IToolbox` | `ToolboxBase` | `IToolbox` |
| Document conductor | `DockLayoutConductor<T> : Conductor<T>.Collection.OneActive` | `DockBase` | `IDock` |
| Concrete leaf document | App subclass of `DocumentScreen` | `Document` | `IDockable` |
| Concrete leaf tool | App subclass of `ToolboxScreen` | `Tool` *(implements `IDockable`, not `IToolbox`)* | `IDockable` / `IToolbox` |
| Layout container VMs | `RootDock`, `DocumentDock`, `ToolDock` *(built by `DockLayoutService`)* | `RootDock`, `DocumentDock`, `ToolDock` | `IRootDock`, `IDocumentDock`, `IToolDock` |

---

## Recommended v5 Pattern: `IDockLayoutService` + `DockLayout`

**Source:** `source/Components/AvalonDox/LayoutSyncBridge.cs`, `source/Components/AvalonDox.Mvvm/DockLayoutService.cs`, `source/Components/AvalonDox.Mvvm/SideToggleManager.cs`

`DockLayoutService` constructs an `IRootDock` tree (`DocumentDock` + side-grouped `ToolDock`s) from all registered `IToolbox` singletons.

{: .important }
> **`ToggleDockingManager` vs. Classic `DockingManager` (`IToolbox` Support — [KQ-10](../api-reference/known-engine-quirks.md#kq-10)):**
> - **[`ToggleDockingManager`](toggle-docking-manager.md)** reads **all** `IToolbox` members natively: 6-zone placement (`Zone`), two-way open/collapsed state (`IsOpen`, `IsOpenByDefault`), `SideToggleManager.Toggle(...)`, `ShowAnchorable` / `HideAnchorable`, and host-window `Shortcut` `KeyBinding`s.
> - **Classic `DockingManager`** syncs document/anchorable collections, `ActiveDockable`, and `AllowFloatingWindows`/`AllowDetachedWindows`, and installs `DockAlignmentStrategy` for **subsequent** dynamic tool insertions when `LayoutUpdateStrategy` is `null` *(because `OnDockLayoutChanged` runs `LayoutSyncBridge.Attach()` before installing `DockAlignmentStrategy`, pre-registered multi-side toolboxes require assigning a custom `ILayoutUpdateStrategy` such as `ZonePlacementStrategy` before `DockLayout` binds)*. It **ignores** `IToolbox.IsOpen`, `IsOpenByDefault`, `Shortcut`, and `SideToggleManager` unless you attach custom behaviors (see [Caliburn.Micro Integration, Section 7](caliburn-micro.md#classic-dockingmanager-itoolbox-helpers-toggledockingmanager-vs-dockingmanager)).

### 1. Define Toolbox and Document ViewModels

With **Caliburn.Micro `6.0.15-beta`+**, inherit from your app's `ToolboxScreen` / `DocumentScreen` base classes ([complete code in Caliburn.Micro Integration, Section 4](caliburn-micro.md#4-seam-1-dockablescreen-documentscreen-and-toolboxscreen))—or use `ToolboxBase` and `Document` from `AvalonDox.Mvvm` when building a framework-agnostic library:

```csharp
using System.IO;
using AvalonDox.Core;
using AvalonDox.Mvvm;

namespace MyMvvmApp.ViewModels
{
    public sealed class ExplorerToolbox : ToolboxBase
    {
        public ExplorerToolbox()
        {
            Id = "Explorer";
            Title = "Explorer";
            CanClose = false;            // DockableBase defaults CanClose = true; toolboxes hide rather than close
            Zone = DockZone.LeftTop;
            Shortcut = "Ctrl+Shift+E";   // Honored by ToggleDockingManager (KeyBinding + tooltip suffix)
            ToolTipText = "Solution Explorer";
            IsOpenByDefault = true;      // Honored by ToggleDockingManager on fresh layouts
        }
    }

    public sealed class EditorTabViewModel : Document
    {
        private string _content = string.Empty;
        private string _filePath = string.Empty;
        private string _toolTip = string.Empty;

        public string Content
        {
            get => _content;
            set => SetProperty(ref _content, value);
        }

        public string FilePath
        {
            get => _filePath;
            set => SetProperty(ref _filePath, value);
        }

        public string ToolTip
        {
            get => _toolTip;
            set => SetProperty(ref _toolTip, value);
        }

        public void LoadFile(string path)
        {
            FilePath = path;
            Id = path;
            Title = Path.GetFileName(path);
            ToolTip = path;
            Content = File.Exists(path) ? File.ReadAllText(path) : string.Empty;
            IsModified = false;
        }
    }
}
```

### 2. Drive the Layout from a Caliburn.Micro `ShellViewModel`

Inject `IDockLayoutService` and `SideToggleManager` (registered in `SimpleContainer`; see [Caliburn.Micro Integration, Section 3](caliburn-micro.md#3-bootstrapper-and-simplecontainer-composition-root)). Public methods bind directly to XAML menus and buttons via `cal:Message.Attach` or `x:Name` conventions with zero `ICommand` boilerplate:

```csharp
using AvalonDox.Core;
using AvalonDox.Mvvm;
using Caliburn.Micro;

namespace MyMvvmApp.ViewModels
{
    public sealed class ShellViewModel : Screen
    {
        private readonly IDockLayoutService _dockService;
        private readonly SideToggleManager _sideToggle;

        public ShellViewModel(IDockLayoutService dockService, SideToggleManager sideToggle)
        {
            _dockService = dockService;
            _sideToggle = sideToggle;
            DisplayName = "AvalonDox v5 — Caliburn.Micro Shell";
        }

        // Bind to ToggleDockingManager.DockLayout or DockingManager.DockLayout:
        public IRootDock DockLayout => _dockService.Layout;

        // Typed lookup of any registered toolbox:
        public ExplorerToolbox? Explorer => _dockService.GetAnchorable<ExplorerToolbox>();

        public void OpenFile(string path)
        {
            _dockService.OpenOrActivateDocument(
                existing => existing.FilePath == path,
                () =>
                {
                    var tab = new EditorTabViewModel();
                    tab.LoadFile(path);
                    return tab;
                });
        }

        // ToggleDockingManager sidebar actions (wired via cal:Message.Attach or x:Name):
        public void TogglePrimarySideBar() => _sideToggle.Toggle(ToolboxSide.Left);
        public void ToggleBottomPanel() => _sideToggle.Toggle(ToolboxSide.Bottom);
        public void ToggleSecondarySideBar() => _sideToggle.Toggle(ToolboxSide.Right);
    }
}
```

*(Note: when your documents need Caliburn.Micro `OnInitializedAsync`, `OnActivatedAsync`, `OnDeactivateAsync`, or async `CanCloseAsync` dirty-close guards, inherit `ShellViewModel` from `DockLayoutConductor<TDocument>` instead of `Screen`—see [Caliburn.Micro Integration, Sections 5–6](caliburn-micro.md#5-seam-2-synchronizing-conductortcollectiononeactive-with-idocklayoutservice).)*

### 3. Bind `DockLayout` in XAML

For **`ToggleDockingManager`** (VS Code / JetBrains Rider 6-zone sidebars):

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:ToggleDockingManager x:Name="dockManager"
        DockLayout="{Binding DockLayout}"
        LayoutItemContainerStyleSelector="{StaticResource PanesStyleSelector}">
        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel Orientation="Horizontal">
                <avalonDox:LayoutDocumentPaneGroup>
                    <avalonDox:LayoutDocumentPane />
                </avalonDox:LayoutDocumentPaneGroup>
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:ToggleDockingManager>
</Window>
```

For classic **`DockingManager`** (Visual Studio 4-edge auto-hide flyouts), bind the **same** `DockLayout` property (not `Layout`, which holds the WPF `LayoutRoot`):

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox">

    <avalonDox:DockingManager x:Name="dockManager"
        DockLayout="{Binding DockLayout}"
        LayoutItemContainerStyleSelector="{StaticResource PanesStyleSelector}">
        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel Orientation="Horizontal">
                <avalonDox:LayoutAnchorablePane DockWidth="220" />
                <avalonDox:LayoutDocumentPane />
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</Window>
```

{: .warning }
> - **`DockLayout` and `DocumentsSource` / `AnchorablesSource` are mutually exclusive ([KQ-11](../api-reference/known-engine-quirks.md#kq-11)):** `LayoutSyncBridge.Attach` overwrites both `DocumentsSource` and `AnchorablesSource` with its own internal collections. Never bind both on the same manager.
> - **`DockAlignmentStrategy` installation order:** On classic `DockingManager`, `OnDockLayoutChanged` calls `_syncBridge.Attach()` *before* installing `DockAlignmentStrategy` (when `LayoutUpdateStrategy` is `null`). Consequently, toolboxes already present in `DockLayout` when bound use default anchorable insertion unless you assign a custom `LayoutUpdateStrategy` (such as [`ZonePlacementStrategy`](caliburn-micro.md#classic-dockingmanager-itoolbox-helpers-toggledockingmanager-vs-dockingmanager)) before `DockLayout` evaluates, whereas tools added to `IToolDock.VisibleDockables` later at runtime route through `DockAlignmentStrategy`.

### 4. Controlling Window Policy from ViewModels

`IRootDock` exposes manager-wide window policy properties (`true` by default) that `LayoutSyncBridge` pushes **one-way** onto `DockingManager` (overwriting XAML `AllowFloatingWindows` / `AllowDetachedWindows` attributes while `DockLayout` is bound):

```csharp
using AvalonDox.Core;

namespace MyMvvmApp
{
    public static class WindowPolicyConfig
    {
        public static void LockDownWindows(IDockLayoutService dockService)
        {
            dockService.Layout.AllowFloatingWindows = false; // Disables tear-off floating windows
            dockService.Layout.AllowDetachedWindows = false; // Disables standalone "Window" view mode
        }
    }
}
```

See [Floating Windows](../concepts/floating-windows.md) and [Dependency Injection](dependency-injection.md) for details.

---

## Bridging ViewModel Properties with `LayoutItemContainerStyleSelector`

**Source:** `source/Components/AvalonDox/Controls/LayoutItem.cs`, `source/Components/AvalonDox/Controls/LayoutAnchorableItem.cs`, `source/Components/AvalonDox/Controls/LayoutDocumentItem.cs`

WPF `LayoutAnchorableItem` and `LayoutDocumentItem` containers wrap your ViewModels (`LayoutItem.Model`). Always switch on the **WPF `container` type** (`LayoutAnchorableItem` vs. `LayoutDocumentItem`) rather than `item is IToolbox`—because `AvalonDox.Mvvm.Tool` implements `IDockable` (not `IToolbox`), an `item is IDockable` fallback would return a `LayoutDocumentItem` `Style` for a `LayoutAnchorableItem` container and throw `InvalidOperationException` at runtime!

```csharp
using System.Windows;
using System.Windows.Controls;
using AvalonDox.Controls;

namespace MyMvvmApp.Views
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

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
                    xmlns:views="clr-namespace:MyMvvmApp.Views">

    <views:PanesStyleSelector x:Key="PanesStyleSelector">
        <views:PanesStyleSelector.ToolboxStyle>
            <Style TargetType="{x:Type avalonDox:LayoutAnchorableItem}">
                <Setter Property="Title" Value="{Binding Model.Title}" />
                <Setter Property="ContentId" Value="{Binding Model.Id}" />
                <Setter Property="CanClose" Value="{Binding Model.CanClose}" />
                <Setter Property="CanFloat" Value="{Binding Model.CanFloat}" />
            </Style>
        </views:PanesStyleSelector.ToolboxStyle>
        <views:PanesStyleSelector.DocumentStyle>
            <Style TargetType="{x:Type avalonDox:LayoutDocumentItem}">
                <Setter Property="Title" Value="{Binding Model.Title}" />
                <Setter Property="ContentId" Value="{Binding Model.Id}" />
                <Setter Property="ToolTip" Value="{Binding Model.ToolTip}" />
                <Setter Property="CanClose" Value="{Binding Model.CanClose}" />
                <Setter Property="CanFloat" Value="{Binding Model.CanFloat}" />
            </Style>
        </views:PanesStyleSelector.DocumentStyle>
    </views:PanesStyleSelector>
</ResourceDictionary>
```

{: .important }
> - **Mandatory `ContentId="{Binding Model.Id}"`:** `IDockable`, `DockableBase`, and `ToolboxBase` name their identifier **`Id`**, whereas WPF `LayoutItem` names its dependency property **`ContentId`**. Without `<Setter Property="ContentId" Value="{Binding Model.Id}" />`, documents (and all classic `DockingManager` items) serialize with an empty `ContentId` and cannot be matched on layout restore.
> - **`IconSource` type:** If you also bind `<Setter Property="IconSource" Value="{Binding Model.IconSource}" />`, expose that property on your ViewModel as `System.Windows.Media.ImageSource` (`IToolbox.Icon` is typed `object` and is routed separately by `ToggleDockingManager`).

---

## Classic Approach: `DocumentsSource` + `AnchorablesSource`

**Source:** `source/Components/AvalonDox/DockingManager.cs`

Applications that manage `ObservableCollection<T>` properties directly without `IDockLayoutService` can bind `DocumentsSource` and `AnchorablesSource` on `DockingManager`.

{: .warning }
> **Filter `ActiveContent` in Two-Way Bindings:** `DockingManager.ActiveContent` updates whenever **any** pane—document or tool window—receives focus. If you bind `ActiveContent` directly to a typed `DocumentViewModel? ActiveDocument` property without a converter, clicking a tool window fails type conversion (or, on an untyped `Conductor`, injects tools into `Items`). Use an `IValueConverter` returning `Binding.DoNothing` for non-document focus changes:

```csharp
using System;
using System.Globalization;
using System.Windows.Data;
using AvalonDox.Mvvm;

namespace MyMvvmApp.Classic
{
    public sealed class DocumentViewModel : Document
    {
        private string _text = string.Empty;

        public DocumentViewModel(string id, string title)
        {
            Id = id;
            Title = title;
        }

        public string Text
        {
            get => _text;
            set => SetProperty(ref _text, value);
        }
    }

    public sealed class ToolViewModel : Tool
    {
        public ToolViewModel(string id, string title)
        {
            Id = id;
            Title = title;
            CanClose = false;
        }
    }

    public sealed class ActiveDocumentConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is DocumentViewModel ? value : Binding.DoNothing;

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is DocumentViewModel ? value : Binding.DoNothing;
    }
}
```

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        xmlns:classic="clr-namespace:MyMvvmApp.Classic"
        xmlns:views="clr-namespace:MyMvvmApp.Views">

    <Window.Resources>
        <classic:ActiveDocumentConverter x:Key="ActiveDocumentConverter" />
        <views:PanesStyleSelector x:Key="PanesStyleSelector">
            <views:PanesStyleSelector.ToolboxStyle>
                <Style TargetType="{x:Type avalonDox:LayoutAnchorableItem}">
                    <Setter Property="Title" Value="{Binding Model.Title}" />
                    <Setter Property="ContentId" Value="{Binding Model.Id}" />
                </Style>
            </views:PanesStyleSelector.ToolboxStyle>
            <views:PanesStyleSelector.DocumentStyle>
                <Style TargetType="{x:Type avalonDox:LayoutDocumentItem}">
                    <Setter Property="Title" Value="{Binding Model.Title}" />
                    <Setter Property="ContentId" Value="{Binding Model.Id}" />
                </Style>
            </views:PanesStyleSelector.DocumentStyle>
        </views:PanesStyleSelector>
    </Window.Resources>

    <avalonDox:DockingManager DocumentsSource="{Binding Documents}"
                               AnchorablesSource="{Binding Tools}"
                               ActiveContent="{Binding ActiveDocument, Mode=TwoWay, Converter={StaticResource ActiveDocumentConverter}}"
                               LayoutItemContainerStyleSelector="{StaticResource PanesStyleSelector}">

        <avalonDox:DockingManager.Resources>
            <DataTemplate DataType="{x:Type classic:DocumentViewModel}">
                <TextBox Text="{Binding Text, UpdateSourceTrigger=PropertyChanged}"
                         AcceptsReturn="True" />
            </DataTemplate>
            <DataTemplate DataType="{x:Type classic:ToolViewModel}">
                <TextBlock Text="{Binding Title}" Margin="8" />
            </DataTemplate>
        </avalonDox:DockingManager.Resources>

        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel Orientation="Horizontal">
                <avalonDox:LayoutAnchorablePane DockWidth="200" />
                <avalonDox:LayoutDocumentPane />
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</Window>
```

---

## Selecting Content Templates (`LayoutItemTemplateSelector`)

**Source:** `source/Components/AvalonDox/DockingManager.cs`, `source/Components/AvalonDox/Controls/LayoutItem.cs`

{: .note }
> In **Caliburn.Micro** applications, leave `LayoutItemTemplate` and `LayoutItemTemplateSelector` **unset** and register an implicit `<DataTemplate DataType="{x:Type boilerplate:DockableScreen}">` in `Application.Resources` so `cal:View.Model="{Binding}"` receives `DataContext = ViewModel` across docked panes, floating windows, and standalone `DetachedAnchorableWindow`s (see [Caliburn.Micro Integration, Section 7](caliburn-micro.md#single-instance-view-hosting-applicationresources-implicit-datatemplate)).

In non-Caliburn `AvalonDox.Mvvm` applications that prefer explicit `DataTemplateSelector` dispatch with `DockingManager.LayoutItemTemplate` left `null`, subclass `DataTemplateSelector` and match **only** your ViewModel types. Because the outer pane `ContentPresenter` passes `item = LayoutItem.View` (`ContentPresenter`) when evaluating `LayoutItemTemplateSelector`, returning `null` (`base.SelectTemplate`) for unknown items causes the outer presenter to mount `LayoutItem.View` directly, and `LayoutItem.View` then resolves the ViewModel template with `DataContext = ViewModel` across docked panes, floating windows, and `DetachedAnchorableWindow`s *(never return a non-null fallback `DataTemplate` when `item is ContentPresenter`; the `DataContext = LayoutItem.View` quirk applies to `DockingManager.LayoutItemTemplate`)*:

```csharp
using System.Windows;
using System.Windows.Controls;
using MyMvvmApp.ViewModels;

namespace MyMvvmApp.Views
{
    public sealed class DockTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? EditorTemplate { get; set; }
        public DataTemplate? ExplorerTemplate { get; set; }

        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            return item switch
            {
                EditorTabViewModel => EditorTemplate,
                ExplorerToolbox => ExplorerTemplate,
                _ => base.SelectTemplate(item, container)
            };
        }
    }
}
```

---

## `IDockLayoutService` & Extension Methods Summary

**Source:** `source/Components/AvalonDox.Core/Interfaces/IDockLayoutService.cs`, `source/Components/AvalonDox.Core/DockLayoutServiceExtensions.cs`

Core members on `IDockLayoutService` and extension methods in `AvalonDox.Core.DockLayoutServiceExtensions`:

| Member | Kind | Description |
|:-------|:-----|:------------|
| `Layout` | Property (`IRootDock`) | Root MVVM layout tree — bind to `DockLayout` on `DockingManager` or `ToggleDockingManager`. |
| `ActiveDockable` | Property (`IDockable?`) | Gets or sets the currently active dockable. |
| `Documents` | Property (`IEnumerable<IDockable>`) | Currently open document ViewModels. |
| `Anchorables` | Property (`IEnumerable<IDockable>`) | Registered toolbox / anchorable ViewModels. |
| `AnchorableStateChanged` | Event (`EventHandler?`) | Raised whenever `IToolbox.IsOpen` changes on any toolbox passed to `DockLayoutService` at construction. |
| `OpenDocument(IDockable)` | Method | Adds a document (if not already open) and makes it active. |
| `CloseDocument(IDockable)` | Method | Removes a document and, **if it was the active dockable**, activates the last remaining document. |
| `FindDocument<T>(Func<T, bool>)` | Extension | Returns the first open document of type `T` matching the predicate, or `null`. |
| `OpenOrActivateDocument<T>(predicate, factory)` | Extension | Activates an existing matching document of type `T`, or creates and opens a new one via `factory`. |
| `GetAnchorable<T>()` | Extension | Returns the registered `IToolbox` instance of type `T`, or `null`. |
| `ShowAnchorable(IDockable)` | Extension | Sets `IToolbox.IsOpen = true` *(visually honored by `ToggleDockingManager` only)*. |
| `HideAnchorable(IDockable)` | Extension | Sets `IToolbox.IsOpen = false` *(visually honored by `ToggleDockingManager` only)*. |
| `IsAnchorableOpen(IDockable)` | Extension | Returns `true` when the dockable is an `IToolbox` with `IsOpen == true`. |
| `IsSideOpen(ToolboxSide)` | Extension | Returns `true` when any `IToolbox` on `Left`, `Right`, or `Bottom` currently has `IsOpen == true`. |

---

## See Also

- [Caliburn.Micro Integration](caliburn-micro.md) — Complete Caliburn.Micro `6.0.15-beta`+ seam reference (`DockableScreen`, `DockLayoutConductor<T>`, `DocumentCloseBehavior`, `CanCloseAsync`).
- [Tutorial: Build an MVVM IDE Application](../tutorials/mvvm-ide.md) — Step-by-step `ToggleDockingManager` + Caliburn.Micro IDE walkthrough.
- [Core, MVVM & DI Reference](../api-reference/core-and-mvvm.md) — Complete member tables of all interfaces and classes.
- Companion repository samples *(optional)*: `source/AvalonDoxCodeApp` (`ToggleDockingManager` + Caliburn.Micro) and `source/ExperimentalTestApp` (classic `DockingManager` + Caliburn.Micro).
