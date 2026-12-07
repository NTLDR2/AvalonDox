# Attribution, Lineage & Open-Source Credits (`AvalonDox`)

**AvalonDox** ([https://github.com/NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox)) is an independent, specialized fork of **[Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock)** (`v5.1.0`), engineered for `.NET Framework 4.8` (`net48`) WPF and `.NET Standard 2.0` (`netstandard2.0`) desktop applications with zero `System.Text.Json` or out-of-band BCL dependencies, deterministic XML layout persistence, 100% frozen 3-tier theming, NGEN readiness, and distinct assembly/NuGet identity isolation.

This software is distributed under the **Microsoft Public License (`Ms-PL`)** (see [LICENSE](LICENSE)). Pursuant to Section 3(C) of the `Ms-PL`, all historical copyright, patent, trademark, and attribution notices from upstream contributors are retained and documented below.

---

## 1. Project Lineage

1. **Original Creation (`2007–2012`, CodePlex — `AvalonDock` v1.x–early v2.0):**
   - Created and originally authored by **Adolfo Marinucci** as an open-source WPF document and tool-window docking library.
2. **Xceed Stewardship (`2012–2017` — `Xceed.Wpf.AvalonDock` v2.0–v3.x):**
   - Maintained and evolved by **Xceed Software Inc.** (`Copyright (C) 2007-2013 Xceed Software Inc.`), establishing the v2/v3 layout model and classic WPF theme templates.
3. **Community Continuation & v4/v5 Modernization (`2017–2026` — [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock) v4.x–v5.1.0):**
   - Led and maintained by **Dirk Bahle (`Dirkster99`)** alongside the open-source WPF community, delivering bug fixes, high-DPI/multi-monitor improvements, `DetachedAnchorableWindow`, `ToggleDockingManager`, UI-agnostic `Core`/`Mvvm`/`DependencyInjection` modules, DTO serialization, and Visual Studio 2015–2026 theming.
4. **`AvalonDox` Fork (`2026–present` — [NTLDR2/AvalonDox](https://github.com/NTLDR2/AvalonDox) `v5.1.0+`):**
   - Created and maintained by **NTLDR2**, rebranding and hardening the engine under the `AvalonDox` namespace, assembly, XAML URI, and RSA-2048 strong-name identity so `.NET Framework 4.8` hosts never experience NuGet package collisions, CLR Fusion / GAC conflicts, XAML default-namespace ambiguity, or `System.Text.Json` / OOB BCL binding-redirect failures.

---

## 2. Major Upstream Contributors (`Dirkster99/AvalonDock`)

`AvalonDox` gratefully acknowledges the engineering contributions of the upstream **[Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock)** maintainers and contributors recorded in the repository's `.git` commit history:

- **Dirk Bahle (`Dirkster99`)** — Creator and lead maintainer of `Dirkster99/AvalonDock` (`734` commits across v4.x and v5.x architecture, releases, themes, and sample applications).
- **Stefan Kneidl (`sharpSteff`)** — Principal v5.0–v5.1 contributor (`284` commits), architecting `ToggleDockingManager` 6-zone sidebars, `LayoutSyncBridge` and `DockAlignmentStrategy` MVVM synchronization, DTO layout serializer relinking (`#696`), Win32 floating-window sizing fixes, and modern theme integration.
- **Lex Li (`lextm`)** — Build system modernization, SDK-style MSBuild project structure, and NuGet packaging infrastructure (`142` commits).
- **Liu Xiaoqing (`LyonJack`)** — Floating-window interaction, `NavigatorWindow`, `AutoWindowSizeWhenOpened`, and layout memory-leak fixes (`43` commits).
- **Noisrev** — Floating-window activation timestamping (`LastActivationTimeStamp`), `OverlayWindow` z-ordering, and `NavigatorWindow` focus handling (`24` commits).
- **Dmitry Vodich** (`17` commits), **Marco Konijnenburg** (`15` commits), **Benny Bürger** (`10` commits), **Erik Ovegard (`eriove`)** (`10` commits), **Jochen Kühner (`jkuehner`)** (`9` commits), **Oleg Trushkov** (`8` commits), and **Boris Dachev** (`7` commits).
- **Benjamin Buchfink (`Khaos` / `Khaos66`)** — Duplicate floating-window prevention, `ActiveContent` retention across `RootPanel` switches, unloaded-control mouse guards, and null-reference fixes (`8` commits).
- **Michele Pondo (`mpondo`)** — High-DPI `LayoutAutoHideWindowControl` physical-to-DIP cursor bounds fix and windowing improvements (`6` commits).
- **Andrey Makoldin** — `WindowChrome` rounded-region ellipse diameter geometry and theme caption/tab glyph centering (`2` commits).
- **All Open-Source Contributors** listed in the `git log` history of [Dirkster99/AvalonDock](https://github.com/Dirkster99/AvalonDock).

---

## 3. Copyright & No-Trademark-Endorsement Notice (`Ms-PL` §3(A) & §3(C))

- Portions Copyright (C) 2007–2012 Adolfo Marinucci.
- Portions Copyright (C) 2007–2013 Xceed Software Inc.
- Portions Copyright (C) 2017–2026 Dirk Bahle (`Dirkster99`) and `AvalonDock` Open-Source Contributors.
- Portions Copyright (C) 2026 NTLDR2 (`AvalonDox` Fork).

Per Section 3(A) of the Microsoft Public License (`Ms-PL`), this attribution notice credits upstream authorship and provenance only and does not claim trademark rights in, or official endorsement by, Xceed Software Inc., Dirk Bahle (`Dirkster99`), or any upstream contributor.
