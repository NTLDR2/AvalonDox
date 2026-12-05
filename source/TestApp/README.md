# `TestApp` — Legacy FlaUI & `HwndHost` Airspace Regression Target

> [!CAUTION]
> **DO NOT USE AS AN ARCHITECTURAL REFERENCE OR INCLUDE IN CALIBURN.MICRO / MVVM DESIGN CONTEXT:**  
> 1. **Coupled to the `FlaUI` Test Suite:** `TestApp.exe` exists solely as the target executable for the classic `DockingManager` UIA3 automation suite (`FlaUITestBase` in `../AutomationTest/AvalonDockTest/FlaUI/FlaUITestBase.cs`). Deleting, renaming, or changing its window/tab/menu names will break `Category=FlaUI` tests.  
> 2. **Exclude from `Caliburn.Micro` & Modern MVVM Design Context:** `TestApp` dates back to the AvalonDock 2.0 / Xceed era (~2012), uses legacy XAML code-behind (`DataContext = this`, `<TreatWarningsAsErrors>false</TreatWarningsAsErrors>`), and embeds legacy **WinForms** interop (`<UseWindowsForms>true</UseWindowsForms>`, `WindowsFormsHost`, `System.Windows.Forms.UserControl`). **Never load or consult `source/TestApp/` when designing, prompting, or implementing Caliburn.Micro or modern MVVM docking applications.**

---

## 1. Why `TestApp` Still Exists (Test Suite Coupling)

`TestApp` is retained in `source/AvalonDock.sln` exclusively for automated desktop UI regression testing:

- **Launched by `FlaUITestBase`:** `source/AutomationTest/AvalonDockTest/FlaUI/FlaUITestBase.cs` resolves and launches `TestApp.exe` (`Category=FlaUI`).
- **Hardcoded UIA3 Element Contracts:** Multiple FlaUI fixtures (`SmokeTests`, `ToolWindowTests`, `ToolWindowVisibilityTests`, `DocumentLifecycleTests`, `ContextMenuTests`, `LayoutSerializationExtendedTests`) assert directly against its XAML titles, `ContentId`s, and menu headers—including:
  - `"WinForms Window"` (`ContentId="WinFormsWindow"`, `CanClose="False"`, `CanHide="False"`, plus menu path `Tools` → `WinForms Window`)
  - `"Tool Window 1"`, `"Tool Window 2"`, `"Document 1"`, `"Document 2"`, `"AutoHide1 Content"`, `"AutoHide2 Content"`
  - `Layout` → `Save` / `Load` (`Layout_1`..`Layout_4`)
- **Win32 `HwndHost` Airspace Check:** `UserControl1` (`System.Windows.Forms.UserControl`) inside `WindowsFormsHost` exercises Win32 child-`HWND` airspace and focus tracking (`FocusElementManager` + `LayoutAutoHideWindowControl : HwndHost`).

---

## 2. What to Use Instead for `Caliburn.Micro` & Modern MVVM Work

When building or debugging **`Caliburn.Micro`** + **`AvalonDock` v5** applications or modern WPF docking apps, **exclude `source/TestApp/` from the AI context window** and use only:

- **`../ExperimentalTestApp/`** — Classic `DockingManager` + `Caliburn.Micro 6.0.15-beta` (`Boilerplate/` + `Docking/`)
- **`../AvalonDockCodeApp/`** — `ToggleDockingManager` + `Caliburn.Micro 6.0.15-beta` (`Boilerplate/`)
- **[`AvalonDox.Diagnostics` (`ThemeSuperTestApp`)](https://github.com/NTLDR2/AvalonDox.Diagnostics)** — 18-theme diagnostic suite on `Caliburn.Micro 6.0.15-beta` (`Boilerplate/` + `Docking/`)
- **`../Components/AvalonDock.Core/`** & **`../Components/AvalonDock.Mvvm/`** — Pure `netstandard2.0` UI-agnostic contracts and zero-dependency MVVM base classes
- **[../../documentation/guides/caliburn-micro.md](../../documentation/guides/caliburn-micro.md)** & **[../../ROADMAP.md](../../ROADMAP.md)**
