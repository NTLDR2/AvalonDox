# Contributing to AvalonDox

Thank you for contributing to **[NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox)** (an opinionated `v5.1.0` fork of [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock) prioritizing `.NET Framework 4.8` + WPF and zero `System.Text.Json` dependencies).

## Prerequisites

- **OS:** Windows (`UseWPF=true` requires Windows)
- **.NET SDKs:** the **.NET 8.0 SDK** (the only SDK needed), plus the **.NET Framework 4.8 Developer Pack**
- **IDE:** Visual Studio 2022 / 2026, JetBrains Rider, or VS Code with .NET CLI support

## Building (`--warnaserror`)

`TreatWarningsAsErrors` is enabled globally in `source/Directory.Build.props`, and public APIs require XML documentation comments:

```powershell
dotnet restore source/AvalonDox.sln
dotnet build source/AvalonDox.sln --configuration Release --no-restore --warnaserror
```

## Running Tests (`-m:1`)

Always execute tests single-threaded (`-m:1`) because WPF STA dispatchers on `net48` cannot run safely in parallel:

```powershell
# Fast unit, XML DTO serialization, MVVM, DI, and STA layout regression tests
dotnet test source/AvalonDox.sln --configuration Release --no-restore --filter "Category!=FlaUI" -m:1

# Desktop UI automation tests (FlaUI)
dotnet test source/AvalonDox.sln --configuration Release --no-restore --filter "Category=FlaUI" --framework net48 -m:1

# Dedicated Admin-only full 713-test runner (Unit/STA + ToggleDock FlaUI + Classic FlaUI + TRX dashboard):
.\Run-AllTests-Admin.ps1
```

## Fork Guardrails & Pull Request Expectations

- **Zero `System.Text.Json`:** Never add `System.Text.Json` package references or imports to any library, sample, or test project.
- **`.NET Framework 4.8` & `netstandard2.0` Boundaries:** Verify changes compile and pass tests on `net48`, and never reference `System.Windows.*` inside `netstandard2.0` projects (`Core`, `Mvvm`, `DependencyInjection`, `Serializer.Xml`).
- **Code Style:** Follow `source/.editorconfig` (tabs for indentation, UTF-8, CRLF line endings, Allman braces, `using` directives outside `namespace`).
- **Documentation (`documentation/`):** The **43-page** Jekyll documentation site lives in `documentation/` (validated by `.github/scripts/Test-Docs.ps1 -Strict` and deployed automatically via `.github/workflows/docs.yml`; see [documentation/contributing.md](documentation/contributing.md) for snippet, relative-link, `**Source:**`, and `fork-guardrails.md` conventions). When updating migration or version notes, explicitly distinguish **Upstream `v5.0.0`–`v5.1.0`** changes from **`NTLDR2 Fork v5.1.0`** changes. Also keep [AGENTS.md](AGENTS.md), [.agents/skills/avalondox-internals/SKILL.md](.agents/skills/avalondox-internals/SKILL.md), and [ROADMAP.md](ROADMAP.md) aligned when modifying architectural behavior.

## Reporting Issues

- Report fork-specific issues or roadmap proposals on [NTLDR2/AvalonDox Issues](https://github.com/NTLDR2/AvalonDox/issues).
- For upstream `Dirkster99/AvalonDock` discussions and upstream NuGet releases, see [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock) (and see [ATTRIBUTION.md](ATTRIBUTION.md) for full upstream lineage and contributor credits).

## License

By contributing, you agree that your contributions will be licensed under the [Microsoft Public License (Ms-PL)](LICENSE) that covers the project.
