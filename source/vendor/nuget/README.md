# Vendored NuGet Packages (`source/vendor/nuget/`)

This local NuGet feed stores immutable, Microsoft Authenticode-signed `.nupkg` archives for `AvalonDock.DependencyInjection` (`[2.1.1]`), mapped via `<packageSourceMapping>` in the repository-root [NuGet.Config](../../../NuGet.Config):

| Package | Version | Size (Bytes) | Official `.nupkg` SHA-256 |
| :--- | :--- | ---: | :--- |
| `microsoft.extensions.dependencyinjection.2.1.1.nupkg` | `2.1.1` | `113,832` | `97F52F0D945793567E6221405CD57E9A701129DB00F6AF8EF0CF6A866E9D87D2` |
| `microsoft.extensions.dependencyinjection.abstractions.2.1.1.nupkg` | `2.1.1` | `47,273` | `04C534D109A686D1F78CFE5C7A9267A13AF1ACF11259E0D4D22E54AC8A48C066` |

## Why `2.1.1` Is Vendored and Frozen

1. **Zero OOB BCL Bloat on `net48`:** `2.1.1` is the highest non-deprecated release of `Microsoft.Extensions.DependencyInjection*` with **zero** Microsoft out-of-band BCL dependencies (`Microsoft.Bcl.AsyncInterfaces`, `System.Threading.Tasks.Extensions`, `System.Runtime.CompilerServices.Unsafe`) and **zero** `.exe.config` `<bindingRedirect>` entries on `.NET Framework 4.8` (Windows 7 SP1 64-bit through Windows 11).
2. **Offline & Outage Resilience:** `dotnet restore` resolves these packages directly from disk without contacting `api.nuget.org`.
3. **Physical Version Fence:** Because `<packageSourceMapping>` routes `Microsoft.Extensions.DependencyInjection` and `Microsoft.Extensions.DependencyInjection.Abstractions` exclusively to this folder, NuGet refuses to download newer versions from `nuget.org`. File existence and SHA-256 digests are enforced by `ComponentDependencyAuditTests`.
4. **Project-Scoped Feed Hint & Host `NuGet.Config` Requirement:** `AvalonDock.DependencyInjection.csproj` registers this directory via `<RestoreAdditionalProjectSources>` for its own project restore. When an external host application references `AvalonDock.DependencyInjection` (via vendored `<ProjectReference>` or a local NuGet feed), add a package source pointing to this `vendor/nuget` directory (plus a `<packageSourceMapping>` entry for `Microsoft.Extensions.DependencyInjection*` when `<packageSourceMapping>` is active) in the host repository's `NuGet.Config` so offline and fenced restores resolve `[2.1.1]` from disk deterministically.
