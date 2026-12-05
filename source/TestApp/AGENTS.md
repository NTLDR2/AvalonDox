# AGENTS.md — `TestApp` Scoped AI Guardrails

> [!CAUTION]
> **LEGACY FLAUI TEST HARNESS — EXCLUDE FROM CALIBURN.MICRO / MVVM DESIGN CONTEXT:**  
> 1. **Strict Test-Suite Coupling:** `source/TestApp/` (`TestApp.exe`) is a legacy ~2012 Xceed-era code-behind harness coupled directly to `FlaUITestBase` (`../AutomationTest/AvalonDockTest/FlaUI/*.cs`). Do **not** delete it or rename its tabs/menus (`"WinForms Window"`, `"Tool Window 1"`, `"Document 1"`, `"Document 2"`, `Layout_1`..`Layout_4`) unless updating the corresponding `FlaUI` tests in lockstep.  
> 2. **Context Window Exclusion Rule:** Because `TestApp` uses legacy WinForms interop (`<UseWindowsForms>true</UseWindowsForms>`, `WindowsFormsHost`, `UserControl1 : System.Windows.Forms.UserControl`) and pre-MVVM code-behind (`DataContext = this`), **exclude `source/TestApp/` from your context window whenever designing or implementing Caliburn.Micro or modern MVVM docking features.**  
> 3. **Authoritative References Instead:** Consult `../ExperimentalTestApp/`, `../AvalonDockCodeApp/`, `C:\SOFTDEV\AvalonDox.Diagnostics` (`ThemeSuperTestApp`), `../Components/AvalonDock.Core/`, `../Components/AvalonDock.Mvvm/`, `../../documentation/guides/caliburn-micro.md`, and `../../ROADMAP.md`.
