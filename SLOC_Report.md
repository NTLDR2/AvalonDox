# AvalonDox Source Lines of Code (SLOC) Report

**Updated:** 2026-12-06  
**Repository Path:** `C:\SOFTDEV\AvalonDox`  
**Scope:** Source code and configuration files across the **8** shipped `AvalonDox*` NuGet packages, sample applications, and automated test suites (`Mvvm.CommunityToolkit`, `Serializer.Json`, `Themes.Arc`, `VS2013Test`, `WinFormsTestApp`, and `MLibTest` are permanently omitted; all 18 built-in themes ship consolidated across `AvalonDox` and `AvalonDox.Themes.{Type1Legacy,Type2Hybrid,Type3New}` on `net48` with zero `System.Text.Json` and zero Microsoft OOB BCL packages).

---

## 1. Breakdown of Shipped Component Projects (`source/Components/*` — 8 Packages)

These 8 projects produce the shipped `AvalonDox*` NuGet packages:

| Component Project | Files | Total SLOC | C# SLOC | XAML SLOC | Other SLOC | Total Lines |
|:---|---:|---:|---:|---:|---:|---:|
| `AvalonDox` | 194 | **31,144** | 26,201 | 1,700 | 3,243 | 51,254 |
| `AvalonDox.Themes.Type3New` | 36 | **8,632** | 1,568 | 7,020 | 44 | 10,097 |
| `AvalonDox.Themes.Type1Legacy` | 23 | **8,339** | 366 | 7,954 | 19 | 8,994 |
| `AvalonDox.Themes.Type2Hybrid` | 16 | **4,088** | 396 | 3,667 | 25 | 4,962 |
| `AvalonDox.Core` | 42 | **1,332** | 1,316 | 0 | 16 | 2,683 |
| `AvalonDox.Mvvm` | 8 | **510** | 492 | 0 | 18 | 819 |
| `AvalonDox.DependencyInjection` | 5 | **208** | 186 | 0 | 22 | 443 |
| `AvalonDox.Serializer.Xml` | 2 | **56** | 38 | 0 | 18 | 92 |
| **Components Subtotal** | **326** | **54,309** | **30,563** | **20,341** | **3,405** | **79,344** |

---

## 2. Subfolder Breakdown of `source/Components/AvalonDox`

| Subfolder | Files |
|:---|---:|
| `Controls/` (pane controls, floating/detached windows, `OverlayWindow`, `NavigatorWindow`, `ToggleDockButtonBar`, `FreezableExtensions`) | 76 |
| `(Project Root)` (`DockingManager.cs`, `ToggleDockingManager.cs`, `LayoutSyncBridge.cs`, `ThemeManager.cs`, engines, events) | 26 |
| `Layout/` (`LayoutRoot`, `LayoutPanel`, `LayoutDocument`, `LayoutAnchorable`, panes, floating window models) | 43 |
| `Properties/` (localized `Resources.*.resx` + `AssemblyInfo`) | 20 |
| `Themes/` (`generic.xaml`, `Theme.cs`, `DictionaryTheme.cs`, `GenericTheme.cs`, `ThemeResourceAttacher.cs`, `NamespaceDoc.cs`) | 6 |
| `Commands/` | 8 |
| `Serialization/` (`LayoutDtoMapper.cs`) | 1 |
| `Converters/` | 14 |
| **`AvalonDox` Subtotal** | **194** |

---

## 3. Sample Projects & Test Suites (`source/*`)

| Folder | Role |
|:---|:---|
| `AvalonDoxCodeApp/` | Primary v5 `Caliburn.Micro 6.0.15-beta` + `AvalonDox.Mvvm` + `ToggleDockingManager` + `VS2026DarkTheme` / `VS2026LightTheme` (`Type3New`) reference app |
| `FrameWorklessMVVMTestApp/` | 100% frameworkless pure-BCL Mode-B (`DocumentsSource` / `AnchorablesSource`) + 18-theme (`VisualStudio2010-Blue` default) + `XmlLayoutSerializer` sample |
| `TestApp/` | Legacy XAML code-behind & `WindowsFormsHost` airspace harness coupled to `FlaUITestBase` |
| `CaliburnDockTestApp/` | Modernized Caliburn.Micro 6.0.15-beta (`SimpleContainer`) Mode-B vs. `TabControl` synchronization harness |
| `ExperimentalTestApp/` | Caliburn.Micro 6.0.15-beta + `DockLayout` + `IDockLayoutService` Mode-A reference sample (`VisualStudio2010-Blue` default) *(note: `ThemeSuperTestApp/` was extracted to `NTLDR2/AvalonDox.Diagnostics`)* |
| `AutomationTest/AvalonDoxTest/` | NUnit 4 unit & STA test suite + FlaUI desktop UIA3 automation suite |
