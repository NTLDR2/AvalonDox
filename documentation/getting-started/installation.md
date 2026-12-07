---
title: Installation
layout: default
parent: Getting Started
nav_order: 1
description: "Consume the NTLDR2 AvalonDock fork from source (vendored ProjectReference) or a local NuGet feed in a net48 WPF project, without upstream nuget.org packages."
---

# Installation

<!-- fork-guardrails:start -->

{: .warning }
> **Fork guardrails: NTLDR2/AvalonDock `v5.1.0`.** Read these before copying code from this page.
>
> - **App target:** WPF on `net48` only (`<TargetFramework>net48</TargetFramework>`, `<UseWPF>true</UseWPF>`), built with the .NET SDK 8.0+ and `<LangVersion>12</LangVersion>`. There are no `net8.0-windows`+ builds.
> - **Consume from source, never from nuget.org.** Use a `ProjectReference` to `source/Components/*/*.csproj`, or a local feed packed from this repository. `dotnet add package Dirkster.AvalonDock*` against nuget.org resolves the **upstream** Dirkster99 packages. See `documentation/getting-started/installation.md`.
> - **No `System.Text.Json` and no Microsoft out-of-band (OOB) BCL packages.** Do not add `System.Text.Json`, `System.Memory`, `System.Threading.Tasks.Extensions`, `Microsoft.Bcl.*`, or newer `Microsoft.Extensions.*` packages.
> - **`Microsoft.Extensions.DependencyInjection` and `.Abstractions` are pinned to exactly `[2.1.1]`.** Never float or upgrade them.
> - **XAML namespace:** `xmlns:avalonDock="https://github.com/NTLDR2/AvalonDock"`. The `Dirkster99` URI does not resolve in this fork.
> - **MVVM:** Caliburn.Micro `6.0.15-beta`+ is the application framework, and `AvalonDock.Mvvm` is the primitive layer underneath it. Do not use `CommunityToolkit.Mvvm`.
> - **Removed in this fork:** `Serializer.Json`, `Themes.Arc`, `Mvvm.CommunityToolkit`. `VS2010Theme` is now `VisualStudio2010BlueTheme`.

<!-- fork-guardrails:end -->

**[NTLDR2/AvalonDock](https://github.com/NTLDR2/AvalonDock) `v5.1.0`** ships **8 component libraries**. It is **not published on nuget.org**, so you consume it from source. The package IDs still use the upstream `Dirkster.AvalonDock*` prefix and the same `5.1.0` version (an `AvalonDox` rebrand is planned), so anything that restores those IDs from nuget.org silently gets the **upstream Dirkster99 packages** instead of this fork.

| Path | Use it when | Result |
|:-----|:------------|:-------|
| **1. Vendored `ProjectReference`** *(canonical)* | You can add this repository to your source tree (git submodule, subtree, or copy) | The components build inside your solution from `source/Components/*` |
| **2. Local NuGet feed** *(alternative)* | You need binary packages (shared build agents, many consuming solutions) | Packages packed from this repository as `5.1.0-ntldr2`, restored only from your local feed |

---

## Canonical Consumer Project

Every snippet on this site assumes this application project. It needs the **.NET SDK 8.0 or later** and the **.NET Framework 4.8 Developer Pack** (targeting pack). The application itself always targets `net48`.

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net48</TargetFramework>
    <UseWPF>true</UseWPF>
    <LangVersion>12</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
    <!-- Path to the vendored components (Path 1). Adjust to where you placed the repository. -->
    <AvalonDockComponents>$(MSBuildThisFileDirectory)..\..\vendor\AvalonDock\source\Components\</AvalonDockComponents>
  </PropertyGroup>

  <ItemGroup>
    <!-- Required: WPF docking engine (brings AvalonDock.Core with it). -->
    <ProjectReference Include="$(AvalonDockComponents)AvalonDock\AvalonDock.csproj" />
    <!-- Pick the theme packages you use. -->
    <ProjectReference Include="$(AvalonDockComponents)AvalonDock.Themes.Type3New\AvalonDock.Themes.Type3New.csproj" />
    <!-- Optional libraries. -->
    <ProjectReference Include="$(AvalonDockComponents)AvalonDock.Mvvm\AvalonDock.Mvvm.csproj" />
    <ProjectReference Include="$(AvalonDockComponents)AvalonDock.Serializer.Xml\AvalonDock.Serializer.Xml.csproj" />
  </ItemGroup>

  <ItemGroup>
    <!-- The MVVM application framework this documentation assumes. -->
    <PackageReference Include="Caliburn.Micro" Version="6.0.15-beta" />
  </ItemGroup>

</Project>
```

| Setting | Why |
|:--------|:----|
| `TargetFramework` `net48` | The only target of the fork's WPF assemblies (Windows 7 SP1 64-bit through Windows 11). There are no `net8.0-windows`+ builds. |
| `LangVersion` `12` | The default for `net48` is C# 7.3. C# 12 is the compiler version of the .NET 8 SDK, and the documentation's snippets use C# 12 syntax. |
| `Nullable` `enable` | Snippets use nullable annotations (`string?`). This is compile-time only and works on `net48`. |
| `ImplicitUsings` `disable` | Snippets list their `using` directives explicitly, so they can be copied without hidden global usings. |
| `Caliburn.Micro` `6.0.15-beta` | Brings `Caliburn.Micro.Core` and `Microsoft.Xaml.Behaviors.Wpf` only. It adds no `System.Text.Json` and no OOB BCL assemblies on `net48`. |

{: .note }
C# 12 *syntax* works on `net48`: file-scoped namespaces, primary constructors, collection expressions for arrays and `List<T>`, switch expressions, `using var`, and nullable annotations. Some features need runtime types or runtime support that `net48` lacks, so they do **not** compile without polyfills:

- positional `record`s and `init` accessors (`IsExternalInit`), and `required` members
- the index/range operators `^` and `..` (`System.Index` / `System.Range`)
- default interface members and static abstract interface members
- `IAsyncEnumerable<T>` / `await foreach` and `Span<T>`-targeted collection expressions, which need the banned OOB packages `Microsoft.Bcl.AsyncInterfaces` / `System.Memory`

The documentation avoids all of them. Use a `sealed class` with get-only properties instead of a positional record.

---

## Path 1: Vendored ProjectReference (Recommended)

### Step 1: Add the Repository to Your Source Tree

```powershell
git submodule add https://github.com/NTLDR2/AvalonDock.git vendor/AvalonDock
```

Vendor the **whole `source/` folder**, not only `source/Components/`. The component projects depend on files beside them:

| File or folder | Role |
|:---------------|:-----|
| `source/Directory.Build.props` | Defines `ComponentTargetFrameworks` (`net48`), `LangVersion` 12, the `5.1.0` version, `TreatWarningsAsErrors`, and the analyzers. Without it the WPF component projects have no target framework and do not build. |
| `source/Directory.Build.targets` | Stops MSBuild from importing your repository's `Directory.Build.targets`. |
| `source/vendor/nuget/` | Signed `Microsoft.Extensions.DependencyInjection` / `.Abstractions` `2.1.1` packages, used by `AvalonDock.DependencyInjection`. |
| `source/.editorconfig` | `root = true` code style for the component sources. |

The vendored `Directory.Build.props` is **hermetic**. It does not import your repository's `Directory.Build.props`, and it sets `ImportDirectoryPackagesProps=false` and `ManagePackageVersionsCentrally=false`, so a host `Directory.Packages.props` (Central Package Management) cannot change how the components themselves build.

{: .note }
If **your** repository uses Central Package Management, your *application* still resolves packages through your `Directory.Packages.props`. Do not list `Microsoft.Extensions.DependencyInjection*` there, or list them only as `[2.1.1]`. With `CentralPackageTransitivePinningEnabled`, a newer central version would override the components' pin in your app. Under CPM, move the `Caliburn.Micro` version from the `PackageReference` into a `<PackageVersion>` item (a `Version` on a `PackageReference` is error NU1008).

### Step 2: Reference the Projects You Need

Use the [Canonical Consumer Project](#canonical-consumer-project) above and keep only the references you need. A `ProjectReference` brings the referenced project's own references with it. For example, `AvalonDock.Themes.Type2Hybrid` brings `AvalonDock.Themes.Type3New`, and `AvalonDock.DependencyInjection` brings `AvalonDock.Mvvm`, `AvalonDock.Core`, and the pinned `Microsoft.Extensions.DependencyInjection` packages.

```xml
<ItemGroup>
  <ProjectReference Include="$(AvalonDockComponents)AvalonDock\AvalonDock.csproj" />
  <ProjectReference Include="$(AvalonDockComponents)AvalonDock.Core\AvalonDock.Core.csproj" />
  <ProjectReference Include="$(AvalonDockComponents)AvalonDock.Mvvm\AvalonDock.Mvvm.csproj" />
  <ProjectReference Include="$(AvalonDockComponents)AvalonDock.DependencyInjection\AvalonDock.DependencyInjection.csproj" />
  <ProjectReference Include="$(AvalonDockComponents)AvalonDock.Serializer.Xml\AvalonDock.Serializer.Xml.csproj" />
  <ProjectReference Include="$(AvalonDockComponents)AvalonDock.Themes.Type1Legacy\AvalonDock.Themes.Type1Legacy.csproj" />
  <ProjectReference Include="$(AvalonDockComponents)AvalonDock.Themes.Type2Hybrid\AvalonDock.Themes.Type2Hybrid.csproj" />
  <ProjectReference Include="$(AvalonDockComponents)AvalonDock.Themes.Type3New\AvalonDock.Themes.Type3New.csproj" />
</ItemGroup>
```

Adding the component projects to your `.sln` is optional. It only makes them visible in the IDE.

### Step 3: Restore and Build

```powershell
dotnet build MyDockingApp.csproj -c Release
```

Restore notes:

- **Pinned DI packages (recommended `NuGet.Config`):** `AvalonDock.DependencyInjection.csproj` registers `source/vendor/nuget` through `RestoreAdditionalProjectSources`, but only for its **own** restore. Your application restores the transitive `Microsoft.Extensions.DependencyInjection` / `.Abstractions` `[2.1.1]` packages from the sources in **your** `NuGet.Config`. Without the configuration below, the identical signed `2.1.1` packages come from nuget.org, and an offline restore fails unless they are already in your global packages cache. Add the vendored folder as a source and map the two IDs to it. This also fences them to the vendored version:

  ```xml
  <?xml version="1.0" encoding="utf-8"?>
  <configuration>
    <packageSources>
      <add key="avalondock-vendor" value="vendor/AvalonDock/source/vendor/nuget" />
      <add key="nuget.org" value="https://api.nuget.org/v3/index.json" protocolVersion="3" />
    </packageSources>
    <packageSourceMapping>
      <packageSource key="avalondock-vendor">
        <package pattern="Microsoft.Extensions.DependencyInjection" />
        <package pattern="Microsoft.Extensions.DependencyInjection.Abstractions" />
      </packageSource>
      <packageSource key="nuget.org">
        <package pattern="*" />
      </packageSource>
    </packageSourceMapping>
  </configuration>
  ```

  If you already use `<packageSourceMapping>`, add the `avalondock-vendor` source and its two patterns. Otherwise NuGet resolves the two IDs from whatever source your other patterns map them to (or fails with NU1100 if none matches).

- **Offline / air-gapped builds:** use the `NuGet.Config` above, and pass `-p:EnableAvalonDockAnalyzers=false`. Otherwise the component projects restore their build-time analyzer packages (StyleCop, Sonar, NetAnalyzers, Metrics) from nuget.org. These analyzers are never shipped.
- **Warnings as errors:** the components build with `TreatWarningsAsErrors=true` from their own `Directory.Build.props`. This does not affect your projects. If a newer SDK introduces warnings in the component sources, pin the .NET 8 SDK band with a `global.json` (`"sdk": { "version": "8.0.100", "rollForward": "latestFeature" }`).

---

## Path 2: Local NuGet Feed (Alternative)

### Step 1: Pack With a Fork-Specific Version

```powershell
dotnet pack source/AvalonDock.Components.slnf -c Release -o C:\nuget\avalondock-ntldr2 --version-suffix ntldr2
```

This packs exactly the 8 component libraries (`AvalonDock.Components.slnf`) as `Dirkster.AvalonDock*.5.1.0-ntldr2.nupkg`.

Do **not** put the `.nupkg` assets attached to this repository's GitHub Releases or CI runs into your feed. They are packed without a suffix (plain `5.1.0`), so they collide with upstream as described below. Pack them yourself with `--version-suffix`.

{: .warning }
Always pack with a version suffix. Upstream publishes the same IDs at `5.1.0` on nuget.org. NuGet's global packages folder (`%UserProfile%\.nuget\packages`) is keyed only by ID and version, so a fork package packed as plain `5.1.0` and an upstream `5.1.0` restored earlier collide, and NuGet silently reuses whichever is already cached. If you packed without a suffix before, delete the `dirkster.avalondock*` folders from that cache (find it with `dotnet nuget locals global-packages --list`).

### Step 2: Map the IDs to the Local Feed

Copy the two signed `Microsoft.Extensions.DependencyInjection*` `2.1.1` packages from the repository clone you packed into the same feed, so `AvalonDock.DependencyInjection`'s exact `[2.1.1]` dependency resolves there:

```powershell
Copy-Item source\vendor\nuget\*.nupkg C:\nuget\avalondock-ntldr2
```

Then add a `nuget.config` next to your solution. `<packageSourceMapping>` makes NuGet resolve `Dirkster.AvalonDock*` and the two DI packages **only** from the local feed, so they can never fall back to the upstream packages (or a newer `Microsoft.Extensions.DependencyInjection`) on nuget.org:

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <clear />
    <add key="avalondock-local" value="C:\nuget\avalondock-ntldr2" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" protocolVersion="3" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="avalondock-local">
      <package pattern="Dirkster.AvalonDock*" />
      <package pattern="Microsoft.Extensions.DependencyInjection" />
      <package pattern="Microsoft.Extensions.DependencyInjection.Abstractions" />
    </packageSource>
    <packageSource key="nuget.org">
      <package pattern="*" />
    </packageSource>
  </packageSourceMapping>
</configuration>
```

### Step 3: Reference the Packages With an Exact Version

<!-- docs-lint:allow reason="the documented local-feed PackageReferences" -->

```xml
<ItemGroup>
  <PackageReference Include="Dirkster.AvalonDock" Version="[5.1.0-ntldr2]" />
  <PackageReference Include="Dirkster.AvalonDock.Themes.Type3New" Version="[5.1.0-ntldr2]" />
  <PackageReference Include="Dirkster.AvalonDock.Mvvm" Version="[5.1.0-ntldr2]" />
  <PackageReference Include="Dirkster.AvalonDock.Serializer.Xml" Version="[5.1.0-ntldr2]" />
  <PackageReference Include="Caliburn.Micro" Version="6.0.15-beta" />
</ItemGroup>
```

<!-- docs-lint:end -->

Use the same property group as the [Canonical Consumer Project](#canonical-consumer-project), minus `AvalonDockComponents`.

---

## The 8 Component Libraries

| Library (package ID) | Project (`source/Components/…`) | Target | Depends on | Contents |
|:---------------------|:--------------------------------|:-------|:-----------|:---------|
| `Dirkster.AvalonDock` | `AvalonDock/AvalonDock.csproj` | `net48` | `AvalonDock.Core` | `DockingManager`, `ToggleDockingManager`, layout model, controls, `GenericTheme`, `ThemeManager` |
| `Dirkster.AvalonDock.Core` | `AvalonDock.Core/AvalonDock.Core.csproj` | `netstandard2.0` | *(none)* | UI-agnostic interfaces (`IDockable`, `IToolbox`, `IRootDock`, `IDockLayoutService`), events, serialization DTOs, `LayoutSerializerBase` |
| `Dirkster.AvalonDock.Mvvm` | `AvalonDock.Mvvm/AvalonDock.Mvvm.csproj` | `netstandard2.0` | `AvalonDock.Core` | `DockableBase`, `ToolboxBase`, `DockLayoutService`, `SideToggleManager` |
| `Dirkster.AvalonDock.DependencyInjection` | `AvalonDock.DependencyInjection/AvalonDock.DependencyInjection.csproj` | `netstandard2.0` | `AvalonDock.Core`, `AvalonDock.Mvvm`, `Microsoft.Extensions.DependencyInjection` **`[2.1.1]`**, `Microsoft.Extensions.DependencyInjection.Abstractions` **`[2.1.1]`** | `AddDockLayoutService(...)`, `DockLayoutBuilder`, `DockingOptions`, `ToggleDockOptions` |
| `Dirkster.AvalonDock.Serializer.Xml` | `AvalonDock.Serializer.Xml/AvalonDock.Serializer.Xml.csproj` | `netstandard2.0` | `AvalonDock.Core` | `XmlLayoutSerializer` (reads v4 XML layouts) |
| `Dirkster.AvalonDock.Themes.Type1Legacy` | `AvalonDock.Themes.Type1Legacy/AvalonDock.Themes.Type1Legacy.csproj` | `net48` | `AvalonDock` | `AeroTheme`, `ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, `VisualStudio2010BlueTheme` |
| `Dirkster.AvalonDock.Themes.Type2Hybrid` | `AvalonDock.Themes.Type2Hybrid/AvalonDock.Themes.Type2Hybrid.csproj` | `net48` | `AvalonDock`, **`AvalonDock.Themes.Type3New`** | `Vs2013DarkTheme`, `Vs2013LightTheme`, `Vs2013BlueTheme` |
| `Dirkster.AvalonDock.Themes.Type3New` | `AvalonDock.Themes.Type3New/AvalonDock.Themes.Type3New.csproj` | `net48` | `AvalonDock` | `VsTheme`, `VS2015*Theme`, `VS2022*Theme`, `VS2026*Theme` (Dark, Light, Blue) |

Notes:

- **Assembly names** are `AvalonDock.dll`, `AvalonDock.Core.dll`, `AvalonDock.Themes.Type3New.dll`, and so on. Only the package IDs carry the `Dirkster.` prefix.
- **`GenericTheme` ships in `AvalonDock.dll`**, even though its namespace is `AvalonDock.Themes.Type1Legacy`. That namespace spans two assemblies, so `using AvalonDock.Themes.Type1Legacy;` compiles without the Type1Legacy project, but `ExpressionDarkTheme` and the other Type1Legacy themes still need the `AvalonDock.Themes.Type1Legacy` reference.
- **`AvalonDock.Themes.Type2Hybrid` requires `AvalonDock.Themes.Type3New`** (it reuses the `.vstheme` parser). The reference flows automatically, but both projects must be present in the vendored tree.
- **Never upgrade the DI pin.** `2.1.1` is the newest *non-deprecated* `Microsoft.Extensions.DependencyInjection` release with no OOB BCL dependencies and no binding redirects on `net48` (`2.2.0` is deprecated on nuget.org). An application-level reference to a newer version breaks the exact range (NuGet warning NU1608, an error under `TreatWarningsAsErrors`) and brings in `Microsoft.Bcl.AsyncInterfaces`, `System.Threading.Tasks.Extensions`, and binding redirects.
- The four `netstandard2.0` libraries contain no WPF code. Your ViewModel and service class libraries can reference them without a WPF dependency.

---

## Verify the Setup

Add the AvalonDock XML namespace to a WPF `Window`. The URI `https://github.com/NTLDR2/AvalonDock` maps the CLR namespaces `AvalonDock`, `AvalonDock.Layout`, `AvalonDock.Controls`, `AvalonDock.Converters`, `AvalonDock.Themes`, and the three theme root namespaces `AvalonDock.Themes.Type1Legacy`, `AvalonDock.Themes.Type2Hybrid`, and `AvalonDock.Themes.Type3New`. The same namespaces are also mapped into the default WPF `presentation` namespace. Other namespaces, such as the `*.Themes` namespaces that hold the `ResourceKeys` classes, `AvalonDock.Themes.Type1Legacy.Controls`, and the `AvalonDock.Core` / `AvalonDock.Mvvm` namespaces, need their own `clr-namespace` declaration, for example `xmlns:vsKeys="clr-namespace:AvalonDock.Themes.Type3New.Themes;assembly=AvalonDock.Themes.Type3New"`.

This XAML also uses `VS2026DarkTheme`, so it needs the `AvalonDock.Themes.Type3New` reference:

```xml
<Window x:Class="MyDockingApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDock="https://github.com/NTLDR2/AvalonDock"
        Title="My Docking App" Height="450" Width="800">

    <avalonDock:DockingManager>
        <avalonDock:DockingManager.Theme>
            <avalonDock:VS2026DarkTheme />
        </avalonDock:DockingManager.Theme>
        <avalonDock:LayoutRoot>
            <avalonDock:LayoutPanel>
                <avalonDock:LayoutDocumentPane>
                    <avalonDock:LayoutDocument Title="Welcome" ContentId="welcome" />
                </avalonDock:LayoutDocumentPane>
            </avalonDock:LayoutPanel>
        </avalonDock:LayoutRoot>
    </avalonDock:DockingManager>
</Window>
```

Build the project, then check the output folder for unwanted dependencies:

```powershell
Get-ChildItem bin\Release\net48\*.dll | Select-Object -ExpandProperty Name
```

Expect only `AvalonDock*.dll`, `Caliburn.Micro*.dll`, `Microsoft.Xaml.Behaviors.dll`, and, if you reference `AvalonDock.DependencyInjection`, `Microsoft.Extensions.DependencyInjection*.dll`. The generated `MyDockingApp.exe.config` should contain no `<bindingRedirect>` entries. A `System.Text.Json.dll`, `System.Memory.dll`, `Microsoft.Bcl.*.dll`, or a theme assembly named `AvalonDock.Themes.VS.dll` / `AvalonDock.Themes.VS2013.dll` means upstream packages leaked in.

---

## What Not to Do

<!-- docs-lint:allow reason="the single fenced DO NOT warning required by the docs standards" -->

{: .warning }
> **DO NOT install AvalonDock from nuget.org.** These commands resolve the **upstream** Dirkster99 packages, not this fork:
>
> ```powershell
> # DO NOT RUN
> dotnet add package Dirkster.AvalonDock
> Install-Package Dirkster.AvalonDock
> ```
>
> | What happens | Consequence |
> |:-------------|:------------|
> | `Dirkster.AvalonDock`, `.Core`, `.Mvvm`, `.Serializer.Xml` resolve upstream `5.1.0` | Upstream XAML namespace, so `xmlns:avalonDock="https://github.com/NTLDR2/AvalonDock"` fails with MC3074 |
> | `Dirkster.AvalonDock.DependencyInjection` resolves upstream | Pulls `Microsoft.Extensions.DependencyInjection.Abstractions` `10.0.12`, which brings the OOB packages `Microsoft.Bcl.AsyncInterfaces` and `System.Threading.Tasks.Extensions` plus binding redirects on `net48` |
> | `Dirkster.AvalonDock.Themes.Type1Legacy` / `Type2Hybrid` / `Type3New` | Do not exist on nuget.org (NU1101). Their upstream substitutes `Themes.VS` / `Themes.VS2013` depend on **`System.Text.Json` `10.0.12`** |

<!-- docs-lint:end -->

---

## Target Framework Compatibility

| Target framework | WPF libraries (`AvalonDock`, `Themes.*`) | UI-agnostic libraries (`Core`, `Mvvm`, `DependencyInjection`, `Serializer.Xml`) |
|:-----------------|:----------------------------------------:|:-------------------------------------------------------------------------------:|
| `.NET Framework 4.8` (`net48`) | ✅ Only supported target | ✅ (via `netstandard2.0`) |
| `.NET Standard 2.0` class libraries | — (requires WPF) | ✅ |
| `net8.0-windows` and later | ❌ Not built by this fork (upstream only) | Not a supported host for this fork |

Next, build your first layout in the [Quick Start](quick-start.md).
