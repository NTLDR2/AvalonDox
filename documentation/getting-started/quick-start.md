---
title: Quick Start
layout: default
parent: Getting Started
nav_order: 2
description: "Build your first AvalonDox v5 docking layout in 5 minutes."
---

# Quick Start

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

This guide walks you through creating a complete WPF docking layout with tool windows, tabbed documents, an auto-hidden bottom panel, and the Visual Studio 2026 Dark theme in under 5 minutes.

---

## Step 1: Install AvalonDox (NuGet.org or Vendored Source)

You can either install the `AvalonDox*` (`5.1.1`) packages directly from `nuget.org` in Step 2 (see [Installation](installation.md#install-from-nugetorg)) or vendor the repository into your source tree for a `ProjectReference` setup:

```powershell
mkdir MyDockingSolution
cd MyDockingSolution
git init
git submodule add https://github.com/NTLDR2/AvalonDox.git vendor/AvalonDox
```

{: .note }
> If you install from `nuget.org`, skip Step 1 and replace the two `<ProjectReference>` lines in Step 2 with `<PackageReference Include="AvalonDox" Version="5.1.1" />` and `<PackageReference Include="AvalonDox.Themes.Type3New" Version="5.1.1" />` (or follow [Installation, Path 2](installation.md#path-2-local-nuget-feed-alternative) for an air-gapped local feed).

## Step 2: Create a net48 WPF Project

```powershell
dotnet new wpf -n MyDockingApp -o src/MyDockingApp
```

The .NET 8 SDK template targets `net8.0-windows`. Replace the generated `src/MyDockingApp/MyDockingApp.csproj` with the [Canonical Consumer Project](installation.md#canonical-consumer-project), trimmed to the two references this page needs:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net48</TargetFramework>
    <UseWPF>true</UseWPF>
    <LangVersion>12</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
    <AvalonDoxComponents>$(MSBuildThisFileDirectory)..\..\vendor\AvalonDox\source\Components\</AvalonDoxComponents>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="$(AvalonDoxComponents)AvalonDox\AvalonDox.csproj" />
    <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type3New\AvalonDox.Themes.Type3New.csproj" />
  </ItemGroup>

</Project>
```

`LangVersion` 12 keeps the template's C# 12 code (file-scoped namespaces) compiling on `net48`, and `ImplicitUsings` stays off because the template's `.cs` files already list their `using` directives.

## Step 3: Define the Docking Layout in XAML

Replace the contents of `MainWindow.xaml` with:

```xml
<Window x:Class="MyDockingApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        Title="My Docking App" Height="600" Width="900">

    <avalonDox:DockingManager x:Name="dockManager">
        <!-- Apply the VS 2026 Dark theme -->
        <avalonDox:DockingManager.Theme>
            <avalonDox:VS2026DarkTheme />
        </avalonDox:DockingManager.Theme>

        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel Orientation="Horizontal">

                <!-- Left: Tool Window (CanClose defaults to false on LayoutAnchorable; CanHide controls hiding) -->
                <avalonDox:LayoutAnchorablePane DockWidth="220">
                    <avalonDox:LayoutAnchorable Title="Explorer"
                                                  ContentId="explorer">
                        <TreeView>
                            <TreeViewItem Header="Solution" IsExpanded="True">
                                <TreeViewItem Header="MyDockingApp" IsExpanded="True">
                                    <TreeViewItem Header="MainWindow.xaml" />
                                    <TreeViewItem Header="App.xaml" />
                                </TreeViewItem>
                            </TreeViewItem>
                        </TreeView>
                    </avalonDox:LayoutAnchorable>
                </avalonDox:LayoutAnchorablePane>

                <!-- Center: Tabbed Documents -->
                <avalonDox:LayoutDocumentPane>
                    <avalonDox:LayoutDocument Title="Welcome"
                                               ContentId="welcome">
                        <TextBlock Text="Welcome to AvalonDox v5!"
                                   FontSize="24"
                                   HorizontalAlignment="Center"
                                   VerticalAlignment="Center" />
                    </avalonDox:LayoutDocument>
                    <avalonDox:LayoutDocument Title="Document1.txt"
                                               ContentId="doc1">
                        <TextBox AcceptsReturn="True"
                                 Text="Type your content here..."
                                 FontFamily="Consolas" />
                    </avalonDox:LayoutDocument>
                </avalonDox:LayoutDocumentPane>

                <!-- Right: Properties Tool Window -->
                <avalonDox:LayoutAnchorablePane DockWidth="200">
                    <avalonDox:LayoutAnchorable Title="Properties"
                                                  ContentId="properties">
                        <StackPanel Margin="8">
                            <TextBlock Text="Properties Panel"
                                       FontWeight="Bold" Margin="0,0,0,8" />
                            <TextBlock Text="Name:" />
                            <TextBox Margin="0,2,0,8" />
                            <TextBlock Text="Value:" />
                            <TextBox Margin="0,2,0,8" />
                        </StackPanel>
                    </avalonDox:LayoutAnchorable>
                </avalonDox:LayoutAnchorablePane>

            </avalonDox:LayoutPanel>

            <!-- Bottom: Output Panel (auto-hidden on startup) -->
            <avalonDox:LayoutRoot.BottomSide>
                <avalonDox:LayoutAnchorSide>
                    <avalonDox:LayoutAnchorGroup>
                        <avalonDox:LayoutAnchorable Title="Output"
                                                      ContentId="output">
                            <TextBox AcceptsReturn="True"
                                     IsReadOnly="True"
                                     Text="Build started...&#x0a;Build succeeded."
                                     FontFamily="Consolas" />
                        </avalonDox:LayoutAnchorable>
                    </avalonDox:LayoutAnchorGroup>
                </avalonDox:LayoutAnchorSide>
            </avalonDox:LayoutRoot.BottomSide>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</Window>
```

## Step 4: Run the Application

```powershell
dotnet run --project src/MyDockingApp
```

You now have a working Visual Studio-style layout featuring:
- An **Explorer** tool window docked on the left
- **Tabbed documents** in the center workspace
- A **Properties** tool window docked on the right
- An **auto-hidden Output** tool window pinned to the bottom edge

Try dragging tabs to split panes, tearing panels off into floating windows, or detaching a tool window into its own top-level OS window with the **Window** command in the tool window's options menu (next to **Float**, **Dock**, and **Auto Hide**; `AllowDetachedWindows` must stay `true`, its default).

{: .tip }
> Prefer a modern **VS Code / JetBrains Rider-style** interface with compact sidebar toggle buttons instead of classic auto-hide flyouts? Check out the [ToggleDockingManager Guide](../guides/toggle-docking-manager.md) and [Tutorial: Build an MVVM IDE Application](../tutorials/mvvm-ide.md).

---

## Part B: Hello Dock with Caliburn.Micro `6.0.15-beta`

Most production applications drive AvalonDox from ViewModels using **Caliburn.Micro `6.0.15-beta`+** (`BootstrapperBase`, `SimpleContainer`, and `await DisplayRootViewForAsync<ShellViewModel>()`) over `AvalonDox.Mvvm` (`IDockLayoutService`).

### 1. Add `AvalonDox.Mvvm` and `Caliburn.Micro`

Add `AvalonDox.Mvvm` (from source) and `Caliburn.Micro` `6.0.15-beta` (the only package from nuget.org; zero `System.Text.Json` and zero OOB BCL dependencies on `net48`) to `MyDockingApp.csproj`:

```xml
<ItemGroup>
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox\AvalonDox.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Mvvm\AvalonDox.Mvvm.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type3New\AvalonDox.Themes.Type3New.csproj" />
  <PackageReference Include="Caliburn.Micro" Version="6.0.15-beta" />
</ItemGroup>
```

### 2. Add `ShellViewModel.cs` and `Bootstrapper.cs`

Delete `MainWindow.xaml` / `MainWindow.xaml.cs`, remove `StartupUri="MainWindow.xaml"` from `App.xaml`, and add a minimal `ShellViewModel` (`ViewModels/ShellViewModel.cs`) and `Bootstrapper` (`Bootstrapper.cs`):

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using AvalonDox.Core;
using AvalonDox.Mvvm;
using Caliburn.Micro;

namespace MyDockingApp
{
    public sealed class WelcomeDocumentViewModel : Document
    {
        public WelcomeDocumentViewModel()
        {
            Id = "welcome";
            Title = "Welcome";
        }

        public string Message => "Hello from Caliburn.Micro 6.0.15-beta + AvalonDox v5!";
    }

    public sealed class ShellViewModel : Screen
    {
        private readonly IDockLayoutService _dockService;

        public ShellViewModel(IDockLayoutService dockService)
        {
            _dockService = dockService;
            DisplayName = "My Caliburn Docking App";
            _dockService.OpenDocument(new WelcomeDocumentViewModel());
        }

        public IRootDock DockLayout => _dockService.Layout;
    }

    public sealed class Bootstrapper : BootstrapperBase
    {
        private readonly SimpleContainer _container = new SimpleContainer();

        public Bootstrapper() => Initialize();

        protected override void Configure()
        {
            _container.Instance(_container);
            _container
                .Singleton<IWindowManager, WindowManager>()
                .Singleton<IEventAggregator, EventAggregator>()
                .Singleton<ShellViewModel>()
                .Singleton<ShellView>();

            var toolboxes = _container.GetAllInstances(typeof(IToolbox)).Cast<IToolbox>();
            _container.Instance<IDockLayoutService>(new DockLayoutService(toolboxes));
        }

        protected override object GetInstance(Type service, string key) => _container.GetInstance(service, key);
        protected override IEnumerable<object> GetAllInstances(Type service) => _container.GetAllInstances(service);
        protected override void BuildUp(object instance) => _container.BuildUp(instance);

        protected override async void OnStartup(object sender, StartupEventArgs e)
            => await DisplayRootViewForAsync<ShellViewModel>();
    }
}
```

### 3. Wire `App.xaml` and `ShellView.xaml`

Register `Bootstrapper` in `App.xaml` (with `StartupUri` removed) and add `ShellView.xaml` + `ShellView.xaml.cs`:

```xml
<Application x:Class="MyDockingApp.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:local="clr-namespace:MyDockingApp">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ResourceDictionary>
                    <local:Bootstrapper x:Key="Bootstrapper" />
                </ResourceDictionary>
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

```xml
<Window x:Class="MyDockingApp.ShellView"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        xmlns:local="clr-namespace:MyDockingApp"
        Width="900" Height="600">

    <Window.Resources>
        <DataTemplate DataType="{x:Type local:WelcomeDocumentViewModel}">
            <TextBlock Text="{Binding Message}" FontSize="20"
                       HorizontalAlignment="Center" VerticalAlignment="Center" />
        </DataTemplate>
        <Style x:Key="DocItemStyle" TargetType="{x:Type avalonDox:LayoutItem}">
            <Setter Property="Title" Value="{Binding Model.Title}" />
            <Setter Property="ContentId" Value="{Binding Model.Id}" />
        </Style>
    </Window.Resources>

    <avalonDox:DockingManager DockLayout="{Binding DockLayout}"
                               LayoutItemContainerStyle="{StaticResource DocItemStyle}">
        <avalonDox:DockingManager.Theme>
            <avalonDox:VS2026DarkTheme />
        </avalonDox:DockingManager.Theme>

        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel>
                <avalonDox:LayoutDocumentPane />
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</Window>
```

```csharp
using System.Windows;

namespace MyDockingApp
{
    public partial class ShellView : Window
    {
        public ShellView() => InitializeComponent();
    }
}
```

For full multi-document lifecycle management (`Conductor<T>.Collection.OneActive`, `OnInitializedAsync` / `OnActivatedAsync`, async `CanCloseAsync` dirty-document prompts, and `Screen` ↔ `IDockable` base classes), continue to [Caliburn.Micro Integration](../guides/caliburn-micro.md).

---

## What's Next?

- Master async conductors, `CanCloseAsync`, and conventions in [Caliburn.Micro Integration](../guides/caliburn-micro.md) and [Tutorial: Build an MVVM IDE Application](../tutorials/mvvm-ide.md).
- Understand how `LayoutRoot`, `LayoutPanel`, and panes fit together in [Layout Model](../concepts/layout-model.md).
- Compare `DockLayout` vs. `DocumentsSource` / `AnchorablesSource` in [MVVM Integration](../guides/mvvm.md) and secondary `IServiceCollection` wiring in [Dependency Injection](../guides/dependency-injection.md).
- Persist user layouts across sessions with XML in [Layout Serialization](../guides/serialization.md).
- Explore all 3 theme category packages (18 built-in themes) in [Themes](../themes/index.md).
