---
title: Installation
layout: default
parent: Getting Started
nav_order: 1
description: "Install the NTLDR2 AvalonDox v5.1.1 packages from NuGet.org, consume from vendored source (ProjectReference), or use a local offline NuGet feed in a net48 WPF project."
---

# Installation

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

**[NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox) `v5.1.1`** ships **8 component libraries** with distinct top-level `AvalonDox*` package IDs, assembly names, and `AvalonDox.*` namespaces (eliminating any identity or NuGet global-cache collision with upstream `Dirkster.AvalonDock*`). Consume `AvalonDox` directly from **`nuget.org`** (`AvalonDox*` `5.1.1`), from **vendored source (`ProjectReference`)**, or from packed `.nupkg` artifacts in an offline local feed / GitHub Release. Never install `Dirkster.AvalonDock*` from `nuget.org` (which resolves the upstream Dirkster99 packages instead of `AvalonDox`).

| Path | Use it when | Result |
|:-----|:------------|:-------|
| **NuGet.org `PackageReference`** *(fastest binary setup)* | Your build has standard `nuget.org` access | `AvalonDox*` (`5.1.1`) + `.snupkg` symbols restored directly from `nuget.org` with no custom `NuGet.Config` |
| **1. Vendored `ProjectReference`** *(canonical source integration)* | You want hermetic source-tree integration (git submodule, subtree, or copy) | The components build inside your solution from `source/Components/*` |
| **2. Local NuGet feed** *(air-gapped / offline)* | Build agents have no external internet access | `AvalonDox*.5.1.1.nupkg` + vendored `M.E.DI*` `2.1.1` restored exclusively from your local feed |

---

## Install from NuGet.org

Install the packages your application needs from **`nuget.org`** (targeting `net48` with `<UseWPF>true</UseWPF>` and `<LangVersion>12</LangVersion>`):

```powershell
dotnet add package AvalonDox --version 5.1.1
dotnet add package AvalonDox.Themes.Type3New --version 5.1.1
dotnet add package AvalonDox.Mvvm --version 5.1.1
dotnet add package AvalonDox.Serializer.Xml --version 5.1.1
```

Or add the `<PackageReference>` items directly to your `.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="AvalonDox" Version="5.1.1" />
  <PackageReference Include="AvalonDox.Themes.Type3New" Version="5.1.1" />
  <PackageReference Include="AvalonDox.Mvvm" Version="5.1.1" />
  <PackageReference Include="AvalonDox.Serializer.Xml" Version="5.1.1" />
  <PackageReference Include="Caliburn.Micro" Version="6.0.15-beta" />
</ItemGroup>
```

{: .note }
> **Preserving the `[2.1.1]` DI Lock on `nuget.org`:** If you also reference `AvalonDox.DependencyInjection` (`5.1.1`), NuGet automatically restores `Microsoft.Extensions.DependencyInjection` and `Microsoft.Extensions.DependencyInjection.Abstractions` **`[2.1.1]`** directly from `nuget.org`—no custom `NuGet.Config` or local vendor folder is needed. Do **not** install a newer `Microsoft.Extensions.DependencyInjection*` version in your application or `Directory.Packages.props` (`NU1608`), as versions above `2.1.1` pull out-of-band BCL assemblies and `<bindingRedirect>` entries onto `net48`.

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
    <AvalonDoxComponents>$(MSBuildThisFileDirectory)..\..\vendor\AvalonDox\source\Components\</AvalonDoxComponents>
  </PropertyGroup>

  <ItemGroup>
    <!-- Required: WPF docking engine (brings AvalonDox.Core with it). -->
    <ProjectReference Include="$(AvalonDoxComponents)AvalonDox\AvalonDox.csproj" />
    <!-- Pick the theme packages you use. -->
    <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type3New\AvalonDox.Themes.Type3New.csproj" />
    <!-- Optional libraries. -->
    <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Mvvm\AvalonDox.Mvvm.csproj" />
    <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Serializer.Xml\AvalonDox.Serializer.Xml.csproj" />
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
git submodule add https://github.com/NTLDR2/AvalonDox.git vendor/AvalonDox
```

Vendor the **whole `source/` folder**, not only `source/Components/`. The component projects depend on files beside them:

| File or folder | Role |
|:---------------|:-----|
| `source/Directory.Build.props` | Defines `ComponentTargetFrameworks` (`net48`), `LangVersion` 12, the `5.1.1` version, `TreatWarningsAsErrors`, and the analyzers. Without it the WPF component projects have no target framework and do not build. |
| `source/Directory.Build.targets` | Stops MSBuild from importing your repository's `Directory.Build.targets`. |
| `source/vendor/nuget/` | Signed `Microsoft.Extensions.DependencyInjection` / `.Abstractions` `2.1.1` packages, used by `AvalonDox.DependencyInjection`. |
| `source/.editorconfig` | `root = true` code style for the component sources. |

The vendored `Directory.Build.props` is **hermetic**. It does not import your repository's `Directory.Build.props`, and it sets `ImportDirectoryPackagesProps=false` and `ManagePackageVersionsCentrally=false`, so a host `Directory.Packages.props` (Central Package Management) cannot change how the components themselves build.

{: .note }
If **your** repository uses Central Package Management, your *application* still resolves packages through your `Directory.Packages.props`. Do not list `Microsoft.Extensions.DependencyInjection*` there, or list them only as `[2.1.1]`. With `CentralPackageTransitivePinningEnabled`, a newer central version would override the components' pin in your app. Under CPM, move the `Caliburn.Micro` version from the `PackageReference` into a `<PackageVersion>` item (a `Version` on a `PackageReference` is error NU1008).

### Step 2: Reference the Projects You Need

Use the [Canonical Consumer Project](#canonical-consumer-project) above and keep only the references you need. A `ProjectReference` brings the referenced project's own references with it. For example, `AvalonDox.Themes.Type2Hybrid` brings `AvalonDox.Themes.Type3New`, and `AvalonDox.DependencyInjection` brings `AvalonDox.Mvvm`, `AvalonDox.Core`, and the pinned `Microsoft.Extensions.DependencyInjection` packages.

```xml
<ItemGroup>
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox\AvalonDox.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Core\AvalonDox.Core.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Mvvm\AvalonDox.Mvvm.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.DependencyInjection\AvalonDox.DependencyInjection.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Serializer.Xml\AvalonDox.Serializer.Xml.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type1Legacy\AvalonDox.Themes.Type1Legacy.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type2Hybrid\AvalonDox.Themes.Type2Hybrid.csproj" />
  <ProjectReference Include="$(AvalonDoxComponents)AvalonDox.Themes.Type3New\AvalonDox.Themes.Type3New.csproj" />
</ItemGroup>
```

Adding the component projects to your `.sln` is optional. It only makes them visible in the IDE.

### Step 3: Restore and Build

```powershell
dotnet build MyDockingApp.csproj -c Release
```

Restore notes:

- **Pinned DI packages (recommended `NuGet.Config`):** `AvalonDox.DependencyInjection.csproj` registers `source/vendor/nuget` through `RestoreAdditionalProjectSources`, but only for its **own** restore. Your application restores the transitive `Microsoft.Extensions.DependencyInjection` / `.Abstractions` `[2.1.1]` packages from the sources in **your** `NuGet.Config`. Without the configuration below, the identical signed `2.1.1` packages come from nuget.org, and an offline restore fails unless they are already in your global packages cache. Add the vendored folder as a source and map the two IDs to it. This also fences them to the vendored version:

  ```xml
  <?xml version="1.0" encoding="utf-8"?>
  <configuration>
    <packageSources>
      <add key="avalondox-vendor" value="vendor/AvalonDox/source/vendor/nuget" />
      <add key="nuget.org" value="https://api.nuget.org/v3/index.json" protocolVersion="3" />
    </packageSources>
    <packageSourceMapping>
      <packageSource key="avalondox-vendor">
        <package pattern="Microsoft.Extensions.DependencyInjection" />
        <package pattern="Microsoft.Extensions.DependencyInjection.Abstractions" />
      </packageSource>
      <packageSource key="nuget.org">
        <package pattern="*" />
      </packageSource>
    </packageSourceMapping>
  </configuration>
  ```

  If you already use `<packageSourceMapping>`, add the `avalondox-vendor` source and its two patterns. Otherwise NuGet resolves the two IDs from whatever source your other patterns map them to (or fails with NU1100 if none matches).

- **Offline / air-gapped builds:** use the `NuGet.Config` above, and pass `-p:EnableAvalonDoxAnalyzers=false`. Otherwise the component projects restore their build-time analyzer packages (StyleCop, Sonar, NetAnalyzers, Metrics) from nuget.org. These analyzers are never shipped.
- **Warnings as errors:** the components build with `TreatWarningsAsErrors=true` from their own `Directory.Build.props`. This does not affect your projects. If a newer SDK introduces warnings in the component sources, pin the .NET 8 SDK band with a `global.json` (`"sdk": { "version": "8.0.100", "rollForward": "latestFeature" }`).

---

## Path 2: Local NuGet Feed (Alternative)

### Step 1: Pack `AvalonDox*` Artifacts (or Download From GitHub Releases)

```powershell
dotnet pack source/AvalonDox.Components.slnf -c Release -o C:\nuget\avalondox
```

This packs the 8 component libraries (`AvalonDox.Components.slnf`) into `AvalonDox*.5.1.1.nupkg` and `.snupkg` symbol packages (embedding `LICENSE`, `README.md`, `ATTRIBUTION.md`, and XML IntelliSense docs), or you can copy the pre-built `AvalonDox*.5.1.1.nupkg` assets attached to a GitHub Release of `NTLDR2/AvalonDox`. Because `AvalonDox*` package IDs are completely distinct from upstream `Dirkster.AvalonDock*`, they never collide in `%UserProfile%\.nuget\packages` (you may still pass `--version-suffix ntldr2` if your internal feed uses prerelease stamps).

### Step 2: Map the IDs to the Local Feed

Copy the two signed `Microsoft.Extensions.DependencyInjection*` `2.1.1` packages from the repository clone into the same feed, so `AvalonDox.DependencyInjection`'s exact `[2.1.1]` dependency resolves there:

```powershell
Copy-Item source\vendor\nuget\*.nupkg C:\nuget\avalondox
```

Then add a `nuget.config` next to your solution. `<packageSourceMapping>` makes NuGet resolve `AvalonDox*` and the two DI packages **only** from the local feed, so they never probe `nuget.org`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <clear />
    <add key="avalondox-local" value="C:\nuget\avalondox" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" protocolVersion="3" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="avalondox-local">
      <package pattern="AvalonDox*" />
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

```xml
<ItemGroup>
  <PackageReference Include="AvalonDox" Version="[5.1.1]" />
  <PackageReference Include="AvalonDox.Themes.Type3New" Version="[5.1.1]" />
  <PackageReference Include="AvalonDox.Mvvm" Version="[5.1.1]" />
  <PackageReference Include="AvalonDox.Serializer.Xml" Version="[5.1.1]" />
  <PackageReference Include="Caliburn.Micro" Version="6.0.15-beta" />
</ItemGroup>
```

Use the same property group as the [Canonical Consumer Project](#canonical-consumer-project), minus `AvalonDoxComponents`.

---

## The 8 Component Libraries

| Library (package ID) | Project (`source/Components/…`) | Target | Depends on | Contents |
|:---------------------|:--------------------------------|:-------|:-----------|:---------|
| `AvalonDox` | `AvalonDox/AvalonDox.csproj` | `net48` | `AvalonDox.Core` | `DockingManager`, `ToggleDockingManager`, layout model, controls, `GenericTheme`, `ThemeManager` |
| `AvalonDox.Core` | `AvalonDox.Core/AvalonDox.Core.csproj` | `netstandard2.0` | *(none)* | UI-agnostic interfaces (`IDockable`, `IToolbox`, `IRootDock`, `IDockLayoutService`), events, serialization DTOs, `LayoutSerializerBase` |
| `AvalonDox.Mvvm` | `AvalonDox.Mvvm/AvalonDox.Mvvm.csproj` | `netstandard2.0` | `AvalonDox.Core` | `DockableBase`, `ToolboxBase`, `DockLayoutService`, `SideToggleManager` |
| `AvalonDox.DependencyInjection` | `AvalonDox.DependencyInjection/AvalonDox.DependencyInjection.csproj` | `netstandard2.0` | `AvalonDox.Core`, `AvalonDox.Mvvm`, `Microsoft.Extensions.DependencyInjection` **`[2.1.1]`**, `Microsoft.Extensions.DependencyInjection.Abstractions` **`[2.1.1]`** | `AddDockLayoutService(...)`, `DockLayoutBuilder`, `DockingOptions`, `ToggleDockOptions` |
| `AvalonDox.Serializer.Xml` | `AvalonDox.Serializer.Xml/AvalonDox.Serializer.Xml.csproj` | `netstandard2.0` | `AvalonDox.Core` | `XmlLayoutSerializer` (reads v4 XML layouts) |
| `AvalonDox.Themes.Type1Legacy` | `AvalonDox.Themes.Type1Legacy/AvalonDox.Themes.Type1Legacy.csproj` | `net48` | `AvalonDox` | `AeroTheme`, `ExpressionDarkTheme`, `ExpressionLightTheme`, `MetroTheme`, `VisualStudio2010BlueTheme` |
| `AvalonDox.Themes.Type2Hybrid` | `AvalonDox.Themes.Type2Hybrid/AvalonDox.Themes.Type2Hybrid.csproj` | `net48` | `AvalonDox`, **`AvalonDox.Themes.Type3New`** | `Vs2013DarkTheme`, `Vs2013LightTheme`, `Vs2013BlueTheme` |
| `AvalonDox.Themes.Type3New` | `AvalonDox.Themes.Type3New/AvalonDox.Themes.Type3New.csproj` | `net48` | `AvalonDox` | `VsTheme`, `VS2015*Theme`, `VS2022*Theme`, `VS2026*Theme` (Dark, Light, Blue) |

Notes:

- **Package IDs, assembly names, and root namespaces align 1:1** (`AvalonDox`, `AvalonDox.Core`, `AvalonDox.Themes.Type3New`, and so on), and all 8 assemblies share a dedicated RSA-2048 strong-name keypair (`PublicKeyToken=8450d0a5e6bfe430`, verified for 32-bit and 64-bit `.NET Framework 4.8` `ngen.exe` native image compilation).
- **`GenericTheme` ships in `AvalonDox.dll`**, even though its namespace is `AvalonDox.Themes.Type1Legacy`. That namespace spans two assemblies, so `using AvalonDox.Themes.Type1Legacy;` compiles without the Type1Legacy project, but `ExpressionDarkTheme` and the other Type1Legacy themes still need the `AvalonDox.Themes.Type1Legacy` reference.
- **`AvalonDox.Themes.Type2Hybrid` requires `AvalonDox.Themes.Type3New`** (it reuses the `.vstheme` parser). The reference flows automatically, but both projects must be present in the vendored tree.
- **Never upgrade the DI pin.** `2.1.1` is the newest *non-deprecated* `Microsoft.Extensions.DependencyInjection` release with no OOB BCL dependencies and no binding redirects on `net48` (`2.2.0` is deprecated on nuget.org). An application-level reference to a newer version breaks the exact range (NuGet warning NU1608, an error under `TreatWarningsAsErrors`) and brings in `Microsoft.Bcl.AsyncInterfaces`, `System.Threading.Tasks.Extensions`, and binding redirects.
- The four `netstandard2.0` libraries contain no WPF code. Your ViewModel and service class libraries can reference them without a WPF dependency.

---

## Verify the Setup

Add the AvalonDox XML namespace to a WPF `Window`. The URI `https://github.com/NTLDR2/AvalonDox` (`XmlnsPrefix("avalonDox")`) maps the CLR namespaces `AvalonDox`, `AvalonDox.Layout`, `AvalonDox.Controls`, `AvalonDox.Converters`, `AvalonDox.Themes`, and the three theme root namespaces `AvalonDox.Themes.Type1Legacy`, `AvalonDox.Themes.Type2Hybrid`, and `AvalonDox.Themes.Type3New`. To guarantee 100% side-by-side `AppDomain` isolation if upstream `AvalonDock.dll` is also loaded in the process, `AvalonDox` intentionally does **not** map its types onto the default WPF `presentation` namespace (`http://schemas.microsoft.com/winfx/2006/xaml/presentation`)—always use an explicit `avalonDox:` prefix. Other namespaces, such as the `*.Themes` namespaces that hold the `ResourceKeys` classes, `AvalonDox.Themes.Type1Legacy.Controls`, and the `AvalonDox.Core` / `AvalonDox.Mvvm` namespaces, need their own `clr-namespace` declaration, for example `xmlns:vsKeys="clr-namespace:AvalonDox.Themes.Type3New.Themes;assembly=AvalonDox.Themes.Type3New"`.

This XAML also uses `VS2026DarkTheme`, so it needs the `AvalonDox.Themes.Type3New` reference:

```xml
<Window x:Class="MyDockingApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"
        Title="My Docking App" Height="450" Width="800">

    <avalonDox:DockingManager>
        <avalonDox:DockingManager.Theme>
            <avalonDox:VS2026DarkTheme />
        </avalonDox:DockingManager.Theme>
        <avalonDox:LayoutRoot>
            <avalonDox:LayoutPanel>
                <avalonDox:LayoutDocumentPane>
                    <avalonDox:LayoutDocument Title="Welcome" ContentId="welcome" />
                </avalonDox:LayoutDocumentPane>
            </avalonDox:LayoutPanel>
        </avalonDox:LayoutRoot>
    </avalonDox:DockingManager>
</Window>
```

Build the project, then check the output folder for unwanted dependencies:

```powershell
Get-ChildItem bin\Release\net48\*.dll | Select-Object -ExpandProperty Name
```

Expect only `AvalonDox*.dll`, `Caliburn.Micro*.dll`, `Microsoft.Xaml.Behaviors.dll`, and, if you reference `AvalonDox.DependencyInjection`, `Microsoft.Extensions.DependencyInjection*.dll`. The generated `MyDockingApp.exe.config` should contain no `<bindingRedirect>` entries. Any `AvalonDock*.dll`, `System.Text.Json.dll`, `System.Memory.dll`, `Microsoft.Bcl.*.dll`, or upstream theme assembly named `AvalonDock.Themes.VS.dll` / `AvalonDock.Themes.VS2013.dll` means upstream packages leaked in.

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
> | `Dirkster.AvalonDock`, `.Core`, `.Mvvm`, `.Serializer.Xml` resolve upstream `5.1.0` | Upstream `AvalonDock.*` namespaces and XAML URI, so `using AvalonDox;` and `xmlns:avalonDox="https://github.com/NTLDR2/AvalonDox"` fail to compile (CS0246 / MC3074) |
> | `Dirkster.AvalonDock.DependencyInjection` resolves upstream | Pulls `Microsoft.Extensions.DependencyInjection.Abstractions` `10.0.12`, which brings the OOB packages `Microsoft.Bcl.AsyncInterfaces` and `System.Threading.Tasks.Extensions` plus binding redirects on `net48` |
> | `Dirkster.AvalonDock.Themes.Type1Legacy` / `Type2Hybrid` / `Type3New` | Do not exist on nuget.org (NU1101). Their upstream substitutes `Themes.VS` / `Themes.VS2013` depend on **`System.Text.Json` `10.0.12`** |

<!-- docs-lint:end -->

---

## Target Framework Compatibility

| Target framework | WPF libraries (`AvalonDox`, `Themes.*`) | UI-agnostic libraries (`Core`, `Mvvm`, `DependencyInjection`, `Serializer.Xml`) |
|:-----------------|:----------------------------------------:|:-------------------------------------------------------------------------------:|
| `.NET Framework 4.8` (`net48`) | ✅ Only supported target | ✅ (via `netstandard2.0`) |
| `.NET Standard 2.0` class libraries | — (requires WPF) | ✅ |
| `net8.0-windows` and later | ❌ Not built by this fork (upstream only) | Not a supported host for this fork |

Next, build your first layout in the [Quick Start](quick-start.md).
