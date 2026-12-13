<div align="center">

# ⚡ RyzenQuiet PRO (v4.19)
**Sleek, lightweight hardware HUD & power-plan optimizer for Windows with a router-style per-process Network Traffic Monitor tab (v4.19), local LLM integration & smart VRAM cleanup (v4.18), floating quick translation window with in-place editing (v4.18), multi-monitor desktop icon layout manager, Punto Switcher in-place layout switcher, multi-stopwatch per-app process profiling with per-counter scaling, automated HDD awake schedule & keep-alive, enhanced multi-disk telemetry, modular fan monitoring, collapsible sections, seamless Windows Task Manager startup integration, start-minimized boot mode, and ServerSync exchange progress monitoring.**

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011%20(64--bit)-blue.svg)](#)
[![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Release](https://img.shields.io/badge/Release-v4.19-orange.svg)](https://github.com/SaidAuita/RyzenQuietPro/releases)
[![Telemetry](https://img.shields.io/badge/Telemetry-Zero%20%2F%20100%25%20Offline-brightgreen.svg)](#)

<br/>

<p align="center">
  <img src="images/RyzenQuietPro-v4_19.png" alt="RyzenQuiet PRO v4.19 Router-Style Per-Process Network Traffic Monitor Tab" width="420" />
</p>
<p align="center">
  <img src="images/RyzenQuietPro-v4_18_1.png" alt="RyzenQuiet PRO v4.18 Translation Module, LLM Integration & Smart VRAM Cleanup HUD" width="370" />
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="images/RyzenQuietPro-v4_18_2.png" alt="RyzenQuiet PRO v4.18 Quick Translation Floating Window with Language Toggles" width="370" />
</p>
<p align="center">
  <img src="images/RyzenQuietPro-v4_5.png" alt="RyzenQuiet PRO v4.04 Multi-Stopwatch & Per-App Process Profiling HUD" width="370" />
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="images/RyzenQuietPro-v4_1.png" alt="RyzenQuiet PRO Main Desktop HUD & Real-Time Telemetry" width="370" />
</p>
<p align="center">
  <img src="images/RyzenQuietPro-v4_4.png" alt="Multi-Disk Mode with Interactive Legend & Top I/O Processes Drill-Down" width="360" />
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="images/RyzenQuietPro-v4_1pl.png" alt="GPU Power Limit & Real-Time Fan Tachometer Telemetry" width="360" />
</p>
<p align="center">
  <img src="images/RyzenQuietPro-v4_2.png" alt="GPU Acoustic & Power Tuning Settings Dialog with Background Dimming" width="340" />
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="images/RyzenQuietPro-v4_3.png" alt="Hardware Specifications & System Diagnostics" width="380" />
</p>
<p align="center">
  <img src="images/RyzenQuietPro-v4_15-1.png" alt="RyzenQuiet PRO v4.15 Enhanced Stopwatch Settings with No Horizontal Scrollbar" width="370" />
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="images/RyzenQuietPro-v4_15-2.png" alt="RyzenQuiet PRO v4.15 Clean Tray Menu & Smart Auto-Dock to Tray" width="370" />
</p>
<p align="center">
  <img src="images/RyzenQuietPro-v4_09.png" alt="RyzenQuiet PRO v4.09 Collapsible Sections into Compact Single-Line Strips" width="370" />
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="images/RyzenQuietPro-v4_13.png" alt="RyzenQuiet PRO v4.14 ServerSync Live Exchange Progress HUD" width="370" />
</p>
<p align="center">
  <img src="images/RyzenQuietPro-v4_17.png" alt="RyzenQuiet PRO v4.17 Desktop Icon Layout Manager with Save Date in Tray Menu" width="460" />
</p>

<br/>

[**Download Standalone (~73 MB)**](https://ph-cu-s.com/tools/ryzenquietpro) &bull; [**Download Lite (~1.8 MB)**](https://ph-cu-s.com/tools/ryzenquietpro) &bull; [**Official Website**](https://ph-cu-s.com/tools/ryzenquietpro)

<br/>

*[English](#english) &bull; [Русский](#русский)*

</div>

---

<a name="english"></a>
## 📖 Overview

**RyzenQuiet PRO** is a zero-dependency, ultra-low-overhead Windows utility combining an acoustic silencer for AMD Ryzen processors and graphics cards with a synchronized 60-second hardware telemetry HUD. It gives creators, audio engineers, developers, and gamers instant control over CPU & GPU thermals without sacrificing peak multi-core performance when needed.

Aggressive Precision Boost / CPB algorithms on modern AMD Ryzen CPUs frequently cause high voltage spikes and sudden temperature jumps during mundane background tasks, triggering loud fan ramp-ups. **RyzenQuiet PRO** fixes this with a single hotkey (`Ctrl + Alt + Q`) or one-click toggle, capping the Windows power profile to 99% to lock base clock speeds, dropping temperatures by 15–25°C and immediately silencing fans. In version 4.0, GPU acoustic and power limit tuning brings the same quiet efficiency to your graphics card.

---

## ✨ Highlights & Key Features

### 1. 🔇 AMD Ryzen CPB & Precision Boost Toggle
* **Quiet Mode (99%):** Disables Core Performance Boost (CPB), locking clocks to base frequency (~3.4 GHz), slashing voltages and thermals, and silencing fans immediately.
* **Normal / Boost Mode (100%):** Restores full multi-core boost up to 4.9+ GHz for intensive 3D rendering, video encoding, and high-FPS gaming.
* **Global Hotkey (`Ctrl + Alt + Q`):** Seamlessly toggle modes from any full-screen app or game without opening the UI.
* **Auto-Quiet on Idle:** Automatically switches to Quiet Mode when no keyboard or mouse activity is detected for > 5 minutes.

### 2. ⚡ GPU Power Limiting & Acoustic Tuning (Afterburner Alternative)
* **Real-time Watt Power Limiter:** Limit maximum GPU power consumption (W) directly in Silent Mode to reduce fan speed under load while keeping gaming or rendering stable.
* **Acoustic Fan Speed Target:** Set maximum fan RPM limit for ultra-quiet operation.
* **Separate CPU & GPU Silent Control:** Independent one-click toggle rows for CPU (Quiet 99% / Boost 100%) and GPU (Quiet / Stock Watts) with real-time HUD status indicators.
* **Thermal Fail-Safe Guard:** Automatic power restore if GPU temperature reaches 83°C to prevent thermal throttling or overheating.

### 3. 📊 Synchronized 60-Second Real-Time Performance Graphs
All subsystem graphs share a synchronized 60-second historical canvas rendered with crisp anti-aliased vector curves and gradient fills:
* 🟢 **CPU Monitor:** CPU model name, dynamic core clock frequency, thread count (e.g., `AMD Ryzen 7 6800H | 4.25 GHz | 16 threads`), thread heatmap matrix (16/32 threads), and live **Top-5 Process** resource consumers.
* 🔵 **RAM Monitor:** Instant Win32 SMBIOS memory type & speed with Used / Total physical memory (e.g., `DDR5/4800 | 18.5 / 64.0 GB`) with 0% CPU overhead.
* 🟣 **GPU Monitor:** High-precision GPU core load %, chip temperature (°C) with dashed curve, live **Power Limit & Fan RPM telemetry**, and real-time **Power Consumption in Watts** (`⚡ 136W`) via official signed NVIDIA NVML (`nvmlDeviceGetPowerUsage`). Supports AMD Radeon (ADL) and Windows GPU Engine fallbacks.
* 🌸 **VRAM Monitor:** Dedicated video memory type, load %, and live usage (e.g., `GDDR6 | 1.5 / 6.0 GB`).
* 🩵 **DISK Monitor (Smart Auto-Focus, Multi-Disk Mode & Process Drill-Down v4.03):** Unified storage activity graph with Read / Write throughput in MB/s (`R:12.4 W:45.0 MB/s`) and dynamic auto-focus on the heaviest loaded drive. When **Enhanced Multi-Disk Mode** is enabled, the graph renders each physical storage drive (NVMe SSD, SATA, HDD) with an individual vibrant color, maps all logical partitions (`C:, D: [Samsung 980 PRO 1TB]`), provides an interactive expand/collapse legend with one-click toggles, and allows clicking any drive to inspect the **Top Active Disk I/O Processes** (Read/Write MB/s, icons, path matching, and instant Resmon shortcut).
* ❄️ **FAN Speed Monitor (Modular Addon with 3 Visualization Modes & Hardware Spin Test):**
  * **3 Switchable Modes in Settings:**
    * **Multi-trace Graph (`📈`):** Synchronized real-time RPM history curves.
    * **1-Row Aerodynamic Icons (`🌀`):** Dynamic impeller cards with speed-tiered blade counts, smooth rotational animation, and horizontal mouse scrolling.
    * **Multi-Row Adaptive Grid (`▦`):** Compact multi-row card grid to view all active chassis, CPU, and GPU coolers simultaneously.
  * **Live Fan RPM in Subsystems:**
    * **CPU Header:** Direct live CPU fan tachometer display (e.g., `AMD Ryzen 9 5950X | 16C 32T | 🌀 1,010 RPM`).
    * **GPU Header:** Real-time GPU fan speed or silent `💤 0 RPM (0dB)` indicator when running in zero-RPM passive mode.
  * **⚡ GPU Fan Spin Test (10s):** One-click hardware diagnostic test in the fan selection dialog that spins GPU fans up to 50% PWM via LibreHardwareMonitor driver controls, validating tachometer readout and physical airflow.
  * **Custom Fan Selection Dialog (`⚙ Fans`):** Select exactly which coolers to display. Hide disconnected headers while keeping semi-passive fans visible.
  * **Full 3-Fan GPU Support:** Native mapping for 3-fan graphics cards (RTX 3090, 3080, 4090, 4080, MSI Trio, Asus TUF/Strix) where PCBs share 2 tachometer channels.
  * **Demo Mode:** Built-in fan simulation preview for systems with vendor-locked EC controllers.
  * **Isolated Plugin Architecture:** Communicates via local Named Pipes with `RyzenQuiet.FanService` to ensure 100% clean antivirus safety.
  * **💡 Motherboard & CPU Fans on Windows 11 (PawnIO Driver):**
    Windows 11 restricts legacy kernel drivers (such as WinRing0) via Core Isolation & Vulnerable Driver Blocklist. LibreHardwareMonitor 0.9.6 utilizes the modern, secure, and WHQL-compliant open-source kernel driver **[PawnIO](https://pawnio.eu/)** to access motherboard Super I/O chips (Nuvoton, ITE, Fintek).
    * To read CPU Cooler, AIO Pump, and Chassis fans, download and install PawnIO once: [**pawnio.eu**](https://pawnio.eu/) (or direct installer [**PawnIO_setup.exe**](https://github.com/namazso/PawnIO.Setup/releases/latest/download/PawnIO_setup.exe)).
    * GPU fans (NVIDIA NVAPI / AMD ADL) work out-of-the-box without requiring any kernel drivers.

### 4. ⏱️ Multi-Stopwatch, Per-App Profiling & Per-Counter Scaling (v4.04)
* **Multi-Instance Independent Timers:** Add unlimited concurrent stopwatch counters via the `[+]` button with custom titles, personalized palette colors, and individual application bindings.
* **Per-App Process Association & Smart Aggregation:** Bind a stopwatch directly to any application (Adobe Photoshop, Illustrator, InDesign, Blender, Visual Studio, DaVinci Resolve, etc.). The engine automatically aggregates and sums CPU % and RAM across all child and background helper processes belonging to that application suite.
* **Targeted App Power Auto-Start (`⚡`):** Automatic workload trigger arms the stopwatch to count only active execution time when the target app performs intensive computations, exports, or rendering (target app CPU ≥ 0.5% or system power exceeds threshold), seamlessly pausing during user idle.
* **Interactive Process Selector & Profile Editor:** Search and select running tasks with smart grouping (`ProcessSelectDialog`) and customize display name, bound executable, and HUD accent color (`StopwatchEditDialog`).
* **Per-Counter GUI Scaling (`[⊞ Auto]`, `[⊞ x2]` ... `[⊞ x16]`):** Dedicated scale toggles located right inside each stopwatch row in the HUD. Magnify low-usage processes (such as Adobe Illustrator at 3.5%) by up to 16x for crisp visual curve analysis without altering the main CPU timeline scale.
* **Synchronized Process Curve Overlay with Live Badges:** Color-matched process load curves are drawn directly over the synchronized 60-second CPU graph, complete with real-time percentage badges (`● 46.0%`, `● 3.5%`) on the leading edge.
* **High-Concurrency Engine:** Hardened with thread-safe re-entrancy guards (`Interlocked.CompareExchange`), non-blocking lock patterns, and `ConcurrentDictionary` to ensure silky smooth performance, zero GUI freezes, and lock-free dictionary access even under intense multi-core loads.
* **Multi-Source Criteria Switcher:** Select whether power triggers listen to `Target App`, `CPU`, `GPU`, `CPU + GPU` (combined load), or `Any (Max)` (whichever component spikes first).
* **Anti-Fluctuation Hysteresis Filter:** Configurable delay (1–10 seconds) prevents premature stopping during brief momentary dips in load (such as game level loading or render pass transitions).

### 5. 💽 Automated HDD Awake Schedule & Anti-Spin-Down Keep-Alive (v4.05)
* **Working Hours Schedule:** Configure working hours (e.g. 07:00–17:00, Monday–Friday) where Windows power plan disk sleep timeout is automatically set to `0` (never sleep), keeping all spindle motors spinning without blocking user workflows or program exits.
* **Off-Hours Acoustic Silence:** Reverts disk idle timeout back to user preset (10, 15, 20, 30, 60 minutes) during evenings and weekends so secondary storage drives spin down silently.
* **Firmware APM Keep-Alive Pulse:** Sends a lightweight non-destructive query to physical volume roots every 90 seconds during work hours to prevent aggressive hardware APM firmware from parking heads or spinning down motors.
* **Instant Spin-Up Action (`⚡ Wake Now`):** Parallel non-blocking spin-up of all connected hard disk drives in background threads with real-time UI status indicator.
* **HUD Indicator & Tooltips:** Live status icon (`⚡` Awake / `🌙` Standby Allowed) right on the DISK header in the main HUD with detailed status tooltip.

### 6. 📌 Detachable Floating HUD / Desktop Widget
* **Docked Mode:** Anchored next to the Windows system tray; smoothly slides out when clicking the tray icon and auto-hides when clicking away.
* **Detached Widget (`⤢`):** Undock into an independent desktop widget with free mouse dragging, **Always-On-Top** (`📌`), adjustable opacity slider (40% to 100%), and persistent position/size memory across reboots.

### 7. ⚙ Dynamic Tray Badge, Resizable Settings & Fan Management
* **Dynamic Tray Icon:** Live percentage badge rendered directly onto the system tray icon (choose between CPU %, GPU %, or RAM %).
* **Smart Tooltip:** Multi-line status tooltip showing current power mode and all subsystem stats at a glance.
* **Resizable Settings Dialog:** Smooth interactive edge/corner resizing and bottom-right `◢` grip handle, widened to 500px to eliminate horizontal scrollbars, auto-saving your preferred dialog width to `settings.json`.
* **Fan Service Status & Controls:** Restored `• Active` green badge with hover-to-stop interaction, clean service toggling, and isolated test/demo mode.
* **Single Centered Vector Gear:** Clean 6-tooth vector settings cog centered right between CPU and GPU controls.
* **Zero Telemetry & Portable:** Pure Win32 / NVML / PDH APIs, no third-party kernel drivers, no background network calls. Preferences stored in `%LOCALAPPDATA%\RyzenQuietPro\settings.json`.

### 8. 🌐 Full Multilingual Support & High-DPI UI Polish (v4.05)
* **8 Native Languages:** Instant runtime language switching between English (`en`), Russian (`ru`), German (`de`), Spanish (`es`), French (`fr`), Japanese (`ja`), Portuguese (`pt`), and Chinese (`zh`) with full coverage across all modules, dialogs, and tooltips.
* **PerMonitorV2 High-DPI Typography:** Enhanced GDI+ text rendering with custom OwnerDraw controls, generous button clearances, and proportional card layouts, ensuring digits and localized text labels never clip on 125%/150%/200% Windows scaling.
* **Single-Instance IPC Activation:** Built-in mutex guard and Windows broadcast message (`RyzenQuietPro_ShowDashboard`) smoothly restores and foregrounds the existing dashboard when launching the app shortcut while already running in the background.
* **Multi-Monitor Safe Positioning:** Dynamic screen boundary clamping automatically recovers and repositions the HUD within visible working areas if a secondary monitor is disconnected or resolution changes.

### 9. 🔍 Dynamic UI Scaling & Multi-Monitor Adaptation (v4.08)
* **Auto (Per-Monitor Resolution & DPI):** Automatically calculates optimal UI scaling (80% on 1080p FHD, 85% on FHD+, 90% on QHD, 100% on 2K/WQHD, up to 125% on 4K UHD), preventing the HUD from occupying excessive screen height on lower resolution displays.
* **Manual Slider & Quick Presets:** Customize UI scale anywhere from 70% to 140% with instant presets (75%, 85%, 100%, 115%, 125%) directly in the Settings dialog.
* **Seamless Screen Switching:** Moving the dashboard between monitors instantly recalibrates fonts, sizes, and layout with zero blurriness.

### 10. 📑 Collapsible Sections into Compact Strips (v4.09)
<p align="center">
  <img src="images/RyzenQuietPro-v4_09.png" alt="RyzenQuiet PRO v4.09 Collapsible Sections" width="370" />
</p>

* **One-Click Section Minimizing:** Clicking on any subsystem header (CPU, RAM, GPU, VRAM, DISK, FANS, Stopwatch) or its accent separator strip instantly collapses the entire section into a sleek, compact single-line bar showing the title, dynamic indicators (`▸` / `▾`), and all vital telemetry next to it.
* **Smart UI Auto-Fit:** Collapsing sections automatically shrinks the HUD height (down to 160px min height), while expanding restores full graphs and adjusts positioning upward if near the bottom taskbar boundary.
* **Persistent States:** Every section's collapse state is saved in `settings.json` and remembered across sessions.

### 11. 🚀 Windows Task Manager Startup Integration & Auto-Healing (v4.10)
* **Automatic Approval (`StartupApproved\Run`):** Seamlessly synchronizes the Windows Explorer binary approval keys (`02 00 00 00...`), ensuring the startup item is immediately recognized as **"Enabled"** in Windows Task Manager without requiring manual toggling.
* **Path Auto-Healing (`SyncExecutablePathIfEnabled`):** Automatically detects if the application was moved or launched from a newer release folder, updating the registry startup path and re-approving activation on launch.
* **Precise Status Detection:** Accurately reflects enabled/disabled state in settings by validating both the standard `Run` key and the binary flags in `StartupApproved\Run`.

### 12. 🗕 Start Minimized on Boot & In-Tray Execution (v4.11)
* **Start Minimized Checkbox:** Easily configure RyzenQuiet PRO to boot silently directly into the system tray via a dedicated checkbox in the System Settings card or the tray context menu.
* **CLI Parameter Support (`--minimized`):** When auto-start is enabled with minimized mode, the registry `Run` key is registered with `--minimized` (`"path\RyzenQuietPro.exe" --minimized`), preventing HUD popups even if floating desktop mode was active.
* **Instant Activation:** The main HUD remains one click away via the tray icon or by launching the application shortcut again.

### 13. 🔄 ServerSync Exchange Monitor (v4.14)
* **What is ServerSync:** A dedicated, lightweight module designed to monitor real-time file synchronization between private servers (e.g. Work and Home network nodes) powered by the **[ServerSync](https://github.com/SaidAuita/ServerSync)** bidirectional daemon.
* **Dual Progress Bars:** 
  * *Current File:* Live transfer progress (filename, transferred/total MB, %, current MB/s speed, and transfer direction: ⬆ Upload or ⬇ Download).
  * *Queue:* Total remaining files in queue, cumulative transfer volume (MB/GB), overall completion percentage, and estimated time remaining (ETA).

<p align="center">
  <img src="images/RyzenQuietPro-v4_13.png" alt="ServerSync Live Progress Monitor with Dual Per-File and Overall Queue Tracking in RyzenQuiet PRO v4.14" width="370" />
</p>
* **How to Connect:**
  * Open Settings (`⚙`) and enable the **ServerSync** card.
  * Enter the IP address of the ServerSync server running on your **current local network**:
    * When at work: specify your local work server IP (e.g. `192.168.1.100`, port `19888`).
    * When at home: specify your local home server IP (e.g. `192.168.1.200`, port `19888`).
  * Click **[ Test ]** to verify real-time connectivity (`✓ Connected ↔ peer-node`).
* **Adaptive Polling & Zero Overhead:** Completely idle with 0 threads and 0 network requests when disabled. Automatically switches between fast updates (550ms) during active transfers and relaxed heartbeat (2.5s) when fully synchronized.

### 14. ⏱ Enhanced Stopwatch Manager & Auto-Dock to Tray (v4.15)
* **Zero Horizontal Scrollbar in Settings:** Dynamic row layout calculation accounts for the vertical scrollbar width (`SystemInformation.VerticalScrollBarWidth`), with single-line labels, automatic ellipsis (`AutoEllipsis`), and full tooltip on hover (`ToolTip`).
* **Foreground Modal Dialogs:** Fixed Z-order stacking for `StopwatchEditDialog` and `ProcessSelectDialog` (`TopMost = true`, working area boundary clamping, and instant activation) — edit windows now always appear reliably in front of the dashboard and never hide behind it.
* **Always-Visible Target App Assignment & Disk Browse:** Specific application selection is now visible and active by default for all new stopwatches, plus a new **📁 Browse...** button allows choosing any `.exe` from disk via native `OpenFileDialog`.
* **Clean System Tray Menu:** Removed duplicate title item from the tray context menu, leaving a single bold interactive title that opens the dashboard.
* **Smart Auto-Dock to Tray on Collapse:** In Dock to Tray mode, collapsing any section or stopwatch list automatically shifts the window down and docks it flush against the taskbar boundary (`workingArea.Bottom - 6`), eliminating manual un-dock and re-dock adjustments.

<p align="center">
  <img src="images/RyzenQuietPro-v4_15-1.png" alt="RyzenQuiet PRO v4.15 Stopwatch Settings Without Horizontal Scrollbar" width="370" />
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="images/RyzenQuietPro-v4_15-2.png" alt="RyzenQuiet PRO v4.15 Clean Tray Menu & Docked HUD" width="370" />
</p>

### 15. 🔤 In-Place Keyboard Layout Switcher (Punto Switcher Mode, v4.16)
* **Global Low-Level Hook (`WH_KEYBOARD_LL`):** High-performance keyboard hook (`SetWindowsHookEx`) intercepts <kbd>Pause</kbd> / <kbd>Break</kbd> (including Windows `VK_CANCEL` when <kbd>Ctrl</kbd> is held), <kbd>Scroll Lock</kbd>, <kbd>Insert</kbd>, <kbd>~</kbd>, and custom hotkeys across all applications with zero latency.
* **Smart Auto-Select (`Ctrl+A` Fallback):** If no text is selected when pressing the hotkey or clicking the tray item, RyzenQuiet PRO automatically selects the entire text field (<kbd>Ctrl</kbd> + <kbd>A</kbd>), reads and converts the layout, and pastes the fixed text back (<kbd>Ctrl</kbd> + <kbd>V</kbd>).
* **Two-Way RU ↔ EN Layout Conversion:** Instantly fixes accidentally mistyped words ("ghbdtn" → "привет", "руддщ" → "hello") including uppercase/lowercase characters, punctuation marks, digits, and special symbols.
* **Quick Tray Access (2 Separate Items):** Direct context menu items without cumbersome submenus:
  * `🔤 Switch Text Layout`: Instant conversion in the active window.
  * `[✓] Layout Switch (Ctrl+Pause)`: One-click background hotkey toggle.
* **Adaptive Settings UI:** Clean `FlowLayoutPanel` with non-overlapping modifier checkboxes, compact key selectors, and reset buttons.

### 16. 🖥️ Desktop Icon Layout Manager for Multi-Monitors (v4.17)
<p align="center">
  <img src="images/RyzenQuietPro-v4_17.png" alt="RyzenQuiet PRO v4.17 Desktop Icon Layout Manager in Tray Menu" width="460" />
</p>

* **Full Multi-Monitor & Negative Coordinate Compatibility (2, 3+ displays):** Accurately saves and restores desktop icon positions across multi-display setups, including negative virtual screen coordinates (e.g., secondary monitors positioned to the left of the primary display with $X < 0$: `-3840..0`).
* **Win32 `LVM_SETITEMPOSITION32` (`0x1031`):** Uses 32-bit signed integer `POINT` coordinate marshalling across Explorer process boundaries via `VirtualAllocEx` and `WriteProcessMemory`, completely eliminating the 16-bit position truncation of legacy APIs.
* **Dynamic Last Saved Date Indication:** The tray context menu dynamically displays the date of the last saved snapshot directly in parentheses: `💾 Save Layout (2026-11-23)`.
* **Smart Enablement of Restore Item:** The `↺ Restore Layout` item is automatically enabled only when a valid saved snapshot exists.
* **Auto-Restore on Display Resolution Change:** Optional automatic icon repositioning triggered upon `SystemEvents.DisplaySettingsChanged` with an intelligent 1500ms debounce.
* **Settings Form Integration:** Includes a dedicated card in Settings with manual Save/Restore buttons, Auto-Restore toggle, live status display (icon count, monitor count, timestamp), and responsive UI scaling.

### 17. 🌐 Instant Translation, LLM Integration & Smart VRAM Cleanup (v4.18)
<p align="center">
  <img src="images/RyzenQuietPro-v4_18_1.png" alt="RyzenQuiet PRO v4.18 Translation Module & VRAM Controls" width="370" />
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="images/RyzenQuietPro-v4_18_2.png" alt="RyzenQuiet PRO v4.18 Quick Translation Window" width="370" />
</p>

* **Local LLM Backend Integration:** Seamless zero-cloud, 100% offline text translation and inference via local OpenAI-compatible backends (LM Studio at `:1234`, Ollama at `:11434`, or custom API endpoints) with instant connectivity check.
* **Dedicated VRAM Purge & Anti-OOM Protection (`⚡ VRAM`):** Instant manual VRAM purge button (`/ VRAM`) right in the HUD header, paired with configurable auto-release timeouts (15s, 30s, 1m, 5m). Automatically clears cached weights and frees VRAM to prevent GPU memory starvation, UI freezes, and CUDA OOM crashes when running alongside heavy generative workflows (such as ComfyUI, Stable Diffusion, or 3D rendering).
* **Floating Quick Translation Window:** Reusable single-instance translation window with in-place text editing (cursor repositioning, typing, pasting, and deleting), quick language direction toggles (e.g., `[RU]`, `[EN]`) directly in the header, and clipboard copy without closing the window.
* **Screen OCR Integration (`📷 OCR`):** Integrated optical character recognition to instantly capture screen regions, extract printed text, and translate it with one click.
* **Compact Settings Dialog Layout:** Split CPU Graph Scale options into 2 distinct rows to maintain clean aesthetics down to 320px width, permanently eliminating horizontal scrollbars, paired with quick expand/collapse buttons.

### 18. 🌐 Router-Style Per-Process Network Traffic Monitor Tab (v4.19)
<p align="center">
  <img src="images/RyzenQuietPro-v4_19.png" alt="RyzenQuiet PRO v4.19 Network Traffic Monitor Tab" width="420" />
</p>

* **Dedicated Dashboard Tab (`📊 Monitor` | `🌐 Network`):** Integrated tab strip under the HUD header with a live download speed badge, completely toggleable via Settings, Tray menu, or `ShowNetworkTab` in `settings.json` (stops all network/ETW sampling when disabled).
* **Internet Card:** Displays active network adapter, local IPv4, link speed, connection status badge, real-time `↓`/`↑` speeds, clickable `MB/s` ↔ `Mbps` unit switch, and a 3-minute area throughput chart with dynamic scale lines.
* **Traffic Monitor Card:** Router-inspired antialiased **Donut Chart** + top-5 process breakdown (plus *Other processes*) showing app icons, live download/upload speeds, rolling-window traffic (`1 / 3 / 5 / 15 min`), speed vs. volume sorting, and active TCP/UDP connection count badges `(N)`.
* **Zero-Dependency Kernel ETW + Elevated Service Relay:** Uses native `Microsoft-Windows-Kernel-Network` ETW in-process when running elevated or seamlessly relays per-PID TCP/UDP deltas via `RyzenQuiet.FanService` over Named Pipe when the main HUD runs as a standard user.

---

## ⌨️ Controls & Shortcuts

| Shortcut / Button | Action |
|---|---|
| <kbd>Ctrl</kbd> + <kbd>Alt</kbd> + <kbd>Q</kbd> | Toggle **Quiet Mode (99%)** / **Boost Mode (100%)** |
| <kbd>Ctrl</kbd> + <kbd>Pause</kbd> *(customizable)* | **In-place keyboard layout switcher (RU ↔ EN)** in Punto Switcher style in any app |
| `Tray Menu` → **Desktop Icons** | **Save & restore desktop icon layout** across resolution changes with save date and auto-restore |
| `Click Title / Bar` | **Collapse or expand section** (CPU, RAM, GPU, VRAM, DISK, FANS, ServerSync, Stopwatch) into a single compact status strip |
| `⏱` **Stopwatch** | Start (`▶`), pause (`⏸`), reset (`↺`), or arm auto-start (`⚡`) by CPU/GPU power load or target app |
| `[+]` **Header** | Add a new independent stopwatch counter with custom app binding & color |
| `[⊞ Scale]` **Button** | Cycle individual counter curve zoom (`Auto`, `x2`, `x4`, `x8`, `x16`, `1x`, `Off`) |
| **Right-Click Timer** | Edit stopwatch profile (change app target, name, color) or remove counter |
| `⤢` / `⤡` | Detach into floating desktop widget / Dock to tray flyout |
| `📌` | Toggle **Always-On-Top** over full-screen games & windows |
| `⚙` | Open visibility menu to show/hide individual modules & graphs |
| `ℹ` | Inspect hardware specs, multi-GPU detection, and compatibility |
| **Opacity Slider** | Adjust widget transparency from 40% to 100% |

---

## 📦 Downloads & Editions

| Edition | Size | Description |
|---|---|---|
| **Standalone** *(Recommended)* | ~73 MB | Single executable with embedded .NET 8 runtime. Runs out-of-the-box on any Windows 10/11 x64 PC with zero dependencies. |
| **Lite Edition** | ~1.8 MB | Ultra-compact single binary. Requires Microsoft .NET 8 Desktop Runtime installed. |
| **Fan Service Addon** | ~5 MB | Optional background service (`plugins\FanService\RyzenQuiet.FanService.exe`) for motherboard & CPU fan RPM monitoring with zero AV false positives. |

> Downloads are available directly on [**ph-cu-s.com/tools/ryzenquietpro**](https://ph-cu-s.com/tools/ryzenquietpro) or on the [**GitHub Releases**](https://github.com/SaidAuita/RyzenQuietPro/releases) page.

---

## 🛠️ How to Build

### Prerequisites
* Windows 10 or 11 (64-bit)
* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Build Commands
Run `build.bat` from the project root:
```cmd
build.bat
```

Or build manually via .NET CLI:
```cmd
# Standalone Edition (~70 MB)
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -o build\

# Lite Edition (~1.2 MB)
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o build\
```

---

## 🛠️ Other Projects

**[Free Automation Tools & Utilities](https://ph-cu-s.com/tools)**
* Free open-source scripts, extensions, and desktop utilities for Adobe Illustrator, InDesign, Photoshop, and Windows performance optimization.

**[ComfyUI Photoshop Plugin (PH-CU-S)](https://github.com/SaidAuita/ComfyUI_PH-CU-S)**
* A powerful Photoshop plugin powered by ComfyUI, providing direct integration with local generative models.

**[ServerSync](https://github.com/SaidAuita/ServerSync)**
* Ultra-fast, lightweight bi-directional real-time file synchronization daemon over WebSockets with inotify, SQLite journal, chunked streaming, and embedded HTTP telemetry.

**[AI Dimension](https://github.com/SaidAuita/AI-Dimension)**
* Automatic technical dimensioning, bounds, leader lines, and drafting scales extension for Adobe Illustrator.

**[ID Dimension](https://github.com/SaidAuita/ID-Dimension)**
* Automatic technical dimensioning, bounds, leader lines, and drafting scales for Adobe InDesign.

### 💎 QR Code with Custom Shape Logo

<table>
  <tr>
    <td align="center" width="50%">
      <a href="https://ph-cu-s.com/ai-code-pro">
        <img src="images/ai_code_pro.png" width="130" alt="AI Code PRO - Custom Shape Logo QR Code" /><br/>
        <b>AI Code PRO</b>
      </a><br/>
      <sub>Vector Barcodes (18 Standards) & Designer QR Codes for <b>Adobe Illustrator</b></sub><br/><br/>
      <a href="https://ph-cu-s.com/ai-code-pro"><img src="https://img.shields.io/badge/PRO-Illustrator%20Extension-orange.svg" alt="AI Code PRO" /></a>
    </td>
    <td align="center" width="50%">
      <a href="https://ph-cu-s.com/id-code-pro">
        <img src="images/id_code_pro.png" width="130" alt="ID Code PRO - Custom Shape Logo QR Code" /><br/>
        <b>ID Code PRO</b>
      </a><br/>
      <sub>Vector Barcodes (18 Standards) & Designer QR Codes for <b>Adobe InDesign</b></sub><br/><br/>
      <a href="https://ph-cu-s.com/id-code-pro"><img src="https://img.shields.io/badge/PRO-InDesign%20Extension-purple.svg" alt="ID Code PRO" /></a>
    </td>
  </tr>
</table>

---
---

<a name="русский"></a>
<div align="center">

# ⚡ RyzenQuiet PRO (v4.19) — Описание на русском
**Стильный, легковесный аппаратный HUD-монитор и менеджер профилей питания для Windows с вкладкой анализа сетевого трафика по процессам в стиле роутера (v4.19), интеграцией локальных LLM и умной очисткой VRAM (v4.18), плавающим окном быстрого перевода со свободным редактированием текста (v4.18), менеджером расположения иконок рабочего стола для 3+ мониторов (v4.17), быстрой сменой раскладки выделенного текста (режим Punto Switcher, v4.16), мгновенным отключением CPB у процессоров AMD Ryzen, акустическим контролем и ограничением мощности видеокарт (GPU Power Limiting), мульти-секундомером с привязкой к приложениям и независимым масштабом графиков, автоматическим расписанием работы HDD без сна и защитой от остановки шпинделей, расширенным мониторингом накопителей с раскрытием процессов I/O, модульным мониторингом вентиляторов, компактным сворачиванием блоков, интеграцией с Диспетчером задач Windows, автостартом в трей и мониторингом сервера обмена ServerSync.**

</div>

## 📖 Описание проекта

**RyzenQuiet PRO** решает одну из самых наболевших проблем современных процессоров AMD Ryzen и мощных видеокарт — внезапные резкие скачки температур и назойливый вой вентиляторов кулера при банальном серфинге в браузере, офисной работе, написании кода, играх или работе со звуком. 

Утилита объединяет в себе акустический глушитель процессора и видеокарты с высокоточным оверлеем аппаратного мониторинга на синхронизированной 60-секундной истории всех графиков. По нажатию одной кнопки или глобального хоткея (`Ctrl + Alt + Q`) утилита переключает профиль питания процессора на 99%, что аппаратно блокирует алгоритм Precision Boost / CPB на базовой частоте (~3.4 ГГц), сбрасывает напряжение на ядрах, снижает температуру на 15–25°C и делает компьютер абсолютно бесшумным. В версии 4.0 встроен модуль тюнинга мощности и акустики GPU (альтернатива MSI Afterburner), позволяющий программно ограничить лимит мощности и шум кулеров под нагрузкой.

---

## ✨ Ключевые возможности

### 1. 🔇 Переключение AMD Ryzen CPB & Precision Boost
* **Тихий режим (Quiet 99%):** Отключает Core Performance Boost (CPB), фиксируя тактовую частоту на базовом уровне (~3.4 ГГц), снижает нагрев и напряжение, мгновенно останавливая шум вентиляторов.
* **Режим Boost (100%):** Моментально возвращает полный многопоточный буст до 4.9+ ГГц для рендеринга, компиляции и игр.
* **Глобальный хоткей (`Ctrl + Alt + Q`):** Переключение режима из любого приложения или игры без сворачивания окон.
* **Авто-тишина при простое (Auto-Quiet):** Автоматический переход в тихий режим при отсутствии активности пользователя более 5 минут.

### 2. ⚡ Ограничение мощности и акустический тюнинг GPU (Аналог Afterburner)
* **Программный лимит мощности (Ватты):** Удобная настройка максимального энергопотребления видеокарты в тихом режиме для предотвращения раскрутки вентиляторов до максимальных оборотов.
* **Раздельное управление CPU и GPU:** Отдельные независимые кнопки переключения тихих и производительных режимов для процессора и видеокарты прямо в интерфейсе.
* **Аварийная защита от перегрева (Fail-Safe 83°C):** Автоматический сброс лимита при достижении критической температуры для гарантии безопасности оборудования.

### 3. 📊 Синхронизированные 60-секундные графики нагрузки
Все графики системы работают на единой 60-секундной временной шкале с векторными сглаженными кривыми и градиентной заливкой:
* 🟢 **Монитор CPU:** Модель процессора на первом месте, динамическая частота ядер и число потоков (например, `AMD Ryzen 7 6800H | 4.25 GHz | 16 потоков`), наглядная тепловая карта загрузки всех ядер (16/32 потока) и список **Top-5 процессов**.
* 🔵 **Монитор RAM:** Опрос типа и частоты памяти через Win32 SMBIOS Type 17 с отображением занятой и общей памяти (например, `DDR5/4800 | 18.5 / 64.0 GB`) с 0% нагрузки на CPU.
* 🟣 **Монитор GPU:** Нагрузка графического чипа в %, температура ядра (°C) с пунктирной линией, статус **Power Limit & Fan RPM** и **реальное энергопотребление в ваттах** (`⚡ 136W`) через официальный подписанный NVIDIA NVML (`nvmlDeviceGetPowerUsage`). Поддержка AMD Radeon (ADL) и Windows GPU Engine.
* 🌸 **Монитор VRAM:** Тип видеопамяти, процент нагрузки и точный объём занятой VRAM (например, `GDDR6 | 1.5 / 6.0 GB`).
* 🩵 **Монитор накопителей (DISK) с умным фокусом, расширенным режимом и раскрытием процессов (v4.03):** Общая дисковая активность и скорость чтения/записи в МБ/с (`R:12.4 W:45.0 MB/s`) с авто-фокусом на самом нагруженном диске. При включении **расширенного режима** в настройках график выводит отдельную цветную линию для каждого физического диска (NVMe SSD, SATA, HDD), маппит все логические разделы (`C:, D: [Samsung 980 PRO 1TB]`), предоставляет интерактивную легенду в основном окне с возможностью включения/отключения любого накопителя в один клик, а также кликом по диску разворачивает список **Топ активных процессов ввода/вывода (Disk I/O)** с иконками, скоростями чтения/записи и кнопкой быстрого перехода в Монитор ресурсов Windows.
* ❄️ **Монитор кулеров (Изолированное дополнение с 3 режимами и тестом кулеров):**
  * **3 переключаемых режима в настройках:**
    * **График (`📈`):** Синхронизированные кривые RPM в реальном времени.
    * **В 1 ряд (`🌀`):** Векторные карточки вентиляторов с динамическим числом лопастей, плавной анимацией вращения и горизонтальной прокруткой.
    * **Сетка (`▦`):** Компактная адаптивная сетка карточек, позволяющая видеть сразу все кулеры без прокрутки.
  * **Живые обороты в шапках процессора и видеокарты:**
    * **CPU:** Прямой вывод оборотов кулера процессора (например, `AMD Ryzen 9 5950X | 16C 32T | 🌀 1,010 RPM`).
    * **GPU:** Отображение реальных RPM или статуса тишины `💤 0 RPM (0dB)`, когда кулеры видеокарты находятся в полупассивном режиме.
  * **⚡ Тест раскрутки кулеров GPU (10с):** Кнопка 10-секундного теста в окне выбора кулеров для безопасной раскрутки вентиляторов видеокарты на 50% мощности через ШИМ.
  * **Окно выбора отображаемых кулеров (`⚙ Выбор`):** Индивидуальная настройка видимости каждого кулера в системе.
  * **Поддержка 3-кулерных видеокарт:** Автоматическое сопоставление 3 физических вертушек на платах с 2 аппаратными тахометрами (RTX 3090, 3080, 4090, 4080 и др.).
  * **Демо-режим:** Возможность включить визуализацию и оценить интерфейс даже на ноутбуках с заблокированным EC-контроллером.
  * **Изолированная архитектура:** Работает через локальный именованный канал (Named Pipe) с отдельным процессом `RyzenQuiet.FanService`.
  * **💡 Мониторинг кулеров процессора и платы в Windows 11 (Драйвер PawnIO):**
    В Windows 11 устаревшие драйверы ядра (например, WinRing0) блокируются политиками безопасности ядра (Core Isolation / Список уязвимых драйверов). LibreHardwareMonitor 0.9.6 использует современный, безопасный и подписанный драйвер **[PawnIO](https://pawnio.eu/)** для прямого доступа к контроллерам Super I/O материнских плат (Nuvoton, ITE, Fintek).
    * Для отображения кулера CPU, помпы СЖО и разъемов корпуса установите PawnIO с официального сайта: [**pawnio.eu**](https://pawnio.eu/) (прямой установщик: [**PawnIO_setup.exe**](https://github.com/namazso/PawnIO.Setup/releases/latest/download/PawnIO_setup.exe)).
    * Обороты кулеров видеокарты (NVIDIA NVAPI / AMD ADL) считываются сразу из коробки без установки драйверов ядра.

### 4. ⏱️ Мульти-секундомер, привязка к приложениям и независимый масштаб (v4.04)
* **Неограниченное количество независимых таймеров:** Создание любого числа параллельных секундомеров (кнопка `[+]` в шапке) с индивидуальными названиями, фирменными цветами и привязкой к конкретным программам.
* **Привязка к приложениям и умная агрегация процессов:** Возможность привязать секундомер к любому рабочему приложению (Adobe Photoshop, Illustrator, InDesign, Blender, Visual Studio, DaVinci Resolve и др.). Алгоритм интеллектуально находит и суммирует нагрузку CPU% и оперативную память RAM всех дочерних и служебных процессов выбранного пакета.
* **Таргетированный автостарт по нагрузке приложения (`⚡`):** Автоматический запуск отсчета чистого времени работы, когда привязанная программа активно выполняет вычисления, экспорт или рендеринг (CPU процесса ≥ 0.5% или превышен порог мощности), с автоматической паузой при простое.
* **Диалог выбора процессов и редактор профиля:** Удобный поиск запущенных процессов с группировкой по приложениям (`ProcessSelectDialog`), а также детальный редактор секундомера (`StopwatchEditDialog`) с выбором кастомного цвета из палитры, названия и привязанного `.exe`.
* **Индивидуальный масштаб графиков прямо в GUI (`[⊞ Auto]`, `[⊞ x2]` ... `[⊞ x16]`):** Персональные кнопки масштабирования прямо в строке каждого секундомера в интерфейсе. Позволяют наглядно увеличить кривую даже для легких фоновых процессов (например, нагрузка Illustrator в 3.5% масштабируется в 16 раз в отдельную четкую кривую) независимо от основного графика процессора.
* **Синхронное наложение кривых процессов с живыми бейджами:** Цветные кривые нагрузки отслеживаемых программ прорисовываются прямо поверх общего 60-секундного графика CPU с цветным маркером и живым процентом нагрузки (`● 46.0%`, `● 3.5%`) на правом конце кривой.
* **Высокопроизводительный потокобезопасный движок:** Защита от реентрабельности (`Interlocked.CompareExchange`), неблокирующий сбор метрик и потокобезопасные коллекции исключают любые зависания интерфейса и сбои мониторинга при активном переключении масштабов.
* **Гибкий выбор критерия нагрузки:** Переключатель источника мощности автостарта — `Target App`, `CPU`, `GPU`, `CPU + GPU` (суммарная мощность системы) или `Любой (Max)` (по первому превысившему порог компоненту).
* **Защита от ложных остановок (Гистерезис):** Настраиваемая задержка (1–10 секунд) предотвращает преждевременную остановку таймера при кратковременных просадках нагрузки (например, во время смены сцен в бенчмарках или экранов загрузки в играх).

### 5. 💽 Автоматическое расписание работы HDD без сна и защита от парковки (v4.05)
* **Работа по расписанию:** Настройка рабочих часов (по умолчанию с 07:00 до 17:00 с понедельника по пятницу), во время которых тайм-аут сна дисков в схеме электропитания Windows автоматически выставляется в `0` (никогда не усыплять). Шпиндели дисков остаются постоянно раскрученными, исключая любые задержки и микрофризы при закрытии программ (Photoshop, FastStone Capture, IDE и др.).
* **Акустическая тишина в нерабочее время:** Автоматический возврат к тайм-ауту энергосбережения (10, 15, 20, 30, 60 минут) по вечерам и в выходные дни для бесшумного сна вторичных накопителей.
* **Импульс бодрствования Keep-Alive (защита от APM):** Фоновый опрос корневых каталогов физических дисков каждые 90 секунд в рабочее время для предотвращения принудительной остановки шпинделей прошивками дисков (Western Digital, Toshiba и др.).
* **Мгновенная раскрутка всех HDD (`⚡ Раскрутить диски`):** Параллельная неблокирующая раскрутка всех подключенных жестких дисков в фоне по кнопке с цветовой индикацией статуса.
* **Индикация в HUD:** Иконка режима (`⚡` Бодрствование / `🌙` Разрешен сон) прямо в заголовке накопителей (DISK) основного окна с подробной подсказкой при наведении.

### 6. 📌 Плавающий виджет на рабочий стол / HUD
* **Режим трея (Docked):** Аккуратная всплывающая панель около системного трея, открывающаяся по клику на значок и скрывающаяся при клике в любое другое место.
* **Плавающий виджет (`⤢`):** Открепление в независимое окно с плавным перетаскиванием мышью, режимом **Поверх всех окон** (`📌`), ползунком прозрачности (от 40% до 100%) и сохранением координат и размеров на экране.

### 7. ⚙ Динамический бейдж в трее, масштабируемые настройки и управление службой
* **Живой значок в трее:** Отображение процента загрузки (CPU %, GPU % или RAM %) прямо на иконке в трее (32×32 px).
* **Информативная подсказка:** Многострочный тултип при наведении со всеми показателями системы.
* **Масштабируемое окно настроек:** Свободное изменение размеров окна мышью за края, углы или за маркер `◢` в правом нижнем углу, увеличенная ширина (500px) без горизонтальных полос прокрутки и сохранение выбранных размеров в `settings.json`.
* **Индикация и управление службой кулеров:** Понятный статус `• Active` с зеленой подсветкой и возможностью мягкой остановки при наведении, разделение реального мониторинга и симуляции/демо-режима.
* **Single Centered Vector Gear:** Clean 6-tooth vector settings cog centered right between CPU and GPU controls.
* **100% оффлайн и чистый код:** Никаких сторонних драйверов уровня ядра, никакой фоновой аналитики и телеметрии, настройки сохраняются локально в `%LOCALAPPDATA%\RyzenQuietPro\settings.json`.

### 8. 🌐 Полная мультиязычность и оптимизация под High-DPI экраны (v4.05)
* **8 встроенных языков:** Мгновенное переключение интерфейса без перезапуска между русским (`ru`), английским (`en`), немецким (`de`), испанским (`es`), французским (`fr`), японским (`ja`), португальским (`pt`) и китайским (`zh`) для всех окон, настроек и подсказок.
* **Адаптация под High-DPI экраны (PerMonitorV2):** Специализированная кастомная отрисовка элементов управления (OwnerDraw) и увеличенные границы кнопок гарантируют идеально четкое отображение шрифтов и цифр без срезания краев при любом масштабировании Windows (125%, 150%, 200%).
* **Активация уже запущенного экземпляра (IPC):** Защита от дубликатов процессов через системный мьютекс и межпроцессное оповещение `RyzenQuietPro_ShowDashboard`, которое автоматически разворачивает и выводит на передний план окно программы при повторном запуске ярлыка.
* **Защита от ухода за пределы экрана:** Автоматический контроль экранных координат возвращает оверлей в видимую область рабочего стола при отключении внешних мониторов или смене разрешения.

### 9. 🔍 Динамический масштаб интерфейса и адаптация под мониторы (v4.08)
* **Автоматически по монитору (Auto):** Вычисляет идеальный масштаб под разрешение целевого экрана (80% на FHD 1080p, 85% на FHD+, 90% на QHD, 100% на 2K, до 125% на 4K UHD), предотвращая чрезмерную громоздкость дашборда на небольших экранах.
* **Слайдер и быстрые пресеты:** Ручной выбор масштаба от 70% до 140% с шагом 5% и кнопками-пресетами (75%, 85%, 100%, 115%, 125%) в окне настроек.
* **Бесшовный переход между экранами:** При перетаскивании окна между мониторами масштаб и шрифты мгновенно пересчитываются на лету.

### 10. 📑 Сворачивание разделов в компактные полоски (v4.09)
<p align="center">
  <img src="images/RyzenQuietPro-v4_09.png" alt="RyzenQuiet PRO v4.09 Сворачивание разделов" width="370" />
</p>

* **Сворачивание блоков в один клик:** Клик по названию любого раздела (CPU, RAM, GPU, VRAM, DISK, FANS, Секундомер) или по его цветной разделительной полоске мгновенно сворачивает блок в ультракомпактную информационную полоску с сохранением заголовка, стрелочки-индикатора (`▸` / `▾`) и всей ключевой телеметрии в одну строку.
* **Автоматическая подгонка высоты HUD:** При сворачивании окно дашборда автоматически поджимается по высоте (минимальная базовая высота снижена со 350px до 160px), а при разворачивании плавно возвращает график и защищает окно от выхода за нижний край экрана.
* **Сохранение состояния:** Свернутость каждого раздела сохраняется в `settings.json` и восстанавливается при перезапуске программы.

### 11. 🚀 Интеграция с автозагрузкой Windows Task Manager и авто-восстановление (v4.10)
* **Автоматическое одобрение (`StartupApproved\Run`):** Программа нативно синхронизирует служебные бинарные ключи проводника Windows (`02 00 00 00...`), благодаря чему при включении автозапуска утилита сразу же получает статус **«Включено»** в Диспетчере задач Windows без необходимости ручных манипуляций.
* **Авто-восстановление и обновление пути (`SyncExecutablePathIfEnabled`):** При перемещении утилиты в другую папку или запуске свежего билда путь в реестре автозагрузки автоматически обновляется при первом старте.
* **Высокоточная диагностика статуса:** Галочка автозагрузки в настройках корректно валидирует как ветку `Run`, так и бинарные флаги одобрения Проводника.

### 12. 🗕 Автостарт в свернутом виде (v4.11)
* **Чекбокс в настройках и трее:** Добавлена новая опция «Автостарт в свернутом виде» в блоке настроек системы и в контекстном меню трея. Позволяет запускать программу при старте Windows полностью в свернутом виде в системный трей (даже если дашборд был откреплен в плавающий виджет на рабочем столе).
* **Поддержка аргументов командной строки (`--minimized`):** При включении опции в реестр автозапуска `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` автоматически прописывается аргумент `--minimized`, гарантирующий запуск утилиты в трей.
* **Мгновенное разворачивание:** Приложение продолжает работать в фоне, а дашборд мгновенно разворачивается по клику на иконку в трее или при повторном запуске ярлыка.

### 13. 🔄 Мониторинг синхронизации сервера обмена ServerSync (v4.14)
* **Что такое ServerSync:** Встроенный модуль мониторинга непрерывной двусторонней синхронизации рабочих файлов между серверами Дома и Работы под управлением демона **[ServerSync](https://github.com/SaidAuita/ServerSync)**.
* **Двойная шкала прогресса в HUD:**
  * *Текущий файл:* Пофайловая индикация передачи (имя файла с умным сокращением путей, переданный объем / общий размер в KB/MB/GB, процент, мгновенная скорость в МБ/с и направление: ⬆ Отправка или ⬇ Скачивание).
  * *Общая очередь:* Иконка 📦, количество оставшихся файлов, суммарный объем данных в очереди, общий процент выполнения и расчетный ETA.

<p align="center">
  <img src="images/RyzenQuietPro-v4_13.png" alt="Мониторинг прогресса синхронизации файлов ServerSync в RyzenQuiet PRO v4.14" width="370" />
</p>
* **Как подключиться и настроить:**
  * Откройте меню настроек (`⚙`) и перейдите к блоку **Сервер обмена**.
  * Укажите IP-адрес сервера ServerSync в вашей **текущей локальной сети**:
    * Находясь на работе: введите локальный IP рабочего сервера (например, `192.168.1.100`, порт `19888`).
    * Находясь дома: введите локальный IP домашнего сервера (например, `192.168.1.200`, порт `19888`).
  * Нажмите кнопку **[ Проверить ]** — утилита мгновенно опросит локальный эндпоинт телеметрии и покажет имя подключенного пира (`✓ work-server ↔ cladovka-server`).
* **Адаптивный опрос и нулевые накладные расходы:** При выключенном чекбоксе потребляет ровно 0 ресурсов (0 потоков, 0 таймеров, 0 запросов). В активном режиме динамически ускоряет опрос (до 550 мс) при передаче файлов и снижает частоту до 2.5 с в режиме синхронизации.

### 14. ⏱ Улучшенный менеджер таймеров и умный авто-док к трею (v4.15)
* **Отсутствие горизонтальной полосы прокрутки в настройках:** Динамический расчет ширины карточек в списке таймеров с точным учетом ширины вертикального скроллбара (`SystemInformation.VerticalScrollBarWidth`), элегантное сокращение длинных имен с троеточием (`AutoEllipsis`) и полный тултип с названием программы при наведении.
* **Надежное отображение модальных окон поверх интерфейса:** Исправлен Z-порядок и исключена блокировка окон `StopwatchEditDialog` и `ProcessSelectDialog` (`TopMost = true`, центрирование, удержание в рабочей области экрана и мгновенная передача фокуса) — окна редактирования таймеров гарантированно открываются на переднем плане и больше не теряются за дашбордом.
* **Постоянно видимый выбор приложения и кнопка «Обзор...»:** При создании новых таймеров опция выбора конкретного приложения теперь активна по умолчанию, а также добавлена кнопка **📁 Обзор...** для быстрого выбора любого исполняемого файла (`.exe`) с диска через системный диалог.
* **Лаконичное контекстное меню в трее:** Убран дублирующийся верхний пункт заголовка — оставлен один кликабельный жирный пункт для мгновенного разворачивания дашборда.
* **Умный авто-док к панели задач при сворачивании разделов:** В режиме Dock to Tray сворачивание любого блока (CPU, RAM, GPU, диски, кулеры, таймеры) автоматически сдвигает окно вниз и аккуратно стыкует его с границей панели задач (`workingArea.Bottom - 6`) без необходимости вручную выключать и снова включать прикрепление к трею.

<p align="center">
  <img src="images/RyzenQuietPro-v4_15-1.png" alt="RyzenQuiet PRO v4.15 Настройки таймеров без горизонтального скроллбара" width="370" />
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="images/RyzenQuietPro-v4_15-2.png" alt="RyzenQuiet PRO v4.15 Очищенное меню трея и авто-док" width="370" />
</p>

### 15. 🔤 Быстрая смена раскладки текста на лету (режим Punto Switcher, v4.16)
* **Низкоуровневый глобальный хук (`WH_KEYBOARD_LL`):** Перехват системных комбинаций <kbd>Pause</kbd> / <kbd>Break</kbd> (включая перевод Windows в `VK_CANCEL` при зажатом <kbd>Ctrl</kbd>), <kbd>Scroll Lock</kbd>, <kbd>Insert</kbd>, <kbd>~</kbd> и настраиваемых хоткеев без задержек и утечки служебных кодов.
* **Умная обработка невыделенного текста:** Если текст не был предварительно выделен, утилита автоматически выделяет весь текст в активном поле ввода (<kbd>Ctrl</kbd> + <kbd>A</kbd>), конвертирует раскладку и вставляет исправленный текст (<kbd>Ctrl</kbd> + <kbd>V</kbd>).
* **Двусторонняя конвертация RU ↔ EN:** Мгновенное исправление ошибочно набранного текста («ghbdtn» → «привет», «руддщ» → «hello») с сохранением регистра, спецсимволов и знаков препинания.
* **Удобный доступ в трее (2 прямых пункта):** Доступ без вложенных меню:
  * `🔤 Сменить раскладку текста` — моментальная смена раскладки в текущем активном окне.
  * `[✓] Смена раскладки (Ctrl+Pause)` — быстрое включение/отключение фонового хоткея в один клик.
* **Адаптивный интерфейс настроек:** Использование адаптивных `FlowLayoutPanel` для модификаторов и селектора клавиш — отсутствие наложений и обрезания кнопок на любых масштабах DPI.

### 16. 🖥️ Менеджер расположения иконок рабочего стола (v4.17)
<p align="center">
  <img src="images/RyzenQuietPro-v4_17.png" alt="RyzenQuiet PRO v4.17 Меню трея с иконками рабочего стола и датой сохранения" width="460" />
</p>

* **Полная поддержка мультимониторных конфигураций (2, 3 и более дисплеев):** Безупречное сохранение и восстановление координат значков на сложных рабочих столах, включая мониторы с отрицательными координатами слева от основного ($X < 0$: `-3840..0`).
* **Использование Win32 API `LVM_SETITEMPOSITION32` (`0x1031`):** Передача 32-битных знаковых координат `POINT` через изоляцию памяти процесса Explorer (`VirtualAllocEx` / `WriteProcessMemory`), что полностью исключает 16-битные искажения и сбивание позиций значков на боковых мониторах.
* **Динамическое отображение даты сохранения в трее:** В контекстном меню трея рядом с пунктом сохранения в скобках автоматически выводится дата последнего снимка: `💾 Сохранить расположение (2026-11-23)`.
* **Умная доступность пункта восстановления:** Пункт `↺ Восстановить расположение` активен только тогда, когда в системе есть сохранённый снимок.
* **Автовосстановление при смене разрешения:** Опция автоматического возвращения значков при системном событии `SystemEvents.DisplaySettingsChanged` с дебаунсом 1.5 секунды.
* **Карточка в окне настроек (`SettingsForm`):** Кнопки быстрого сохранения и восстановления, чекбокс автовосстановления и подробная строка статуса (количество значков, число мониторов, дата и точное время последнего сохранения).

### 17. 🌐 Быстрый перевод, интеграция с LLM и умная очистка VRAM (v4.18)
<p align="center">
  <img src="images/RyzenQuietPro-v4_18_1.png" alt="RyzenQuiet PRO v4.18 Модуль перевода и элементы управления VRAM" width="370" />
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="images/RyzenQuietPro-v4_18_2.png" alt="RyzenQuiet PRO v4.18 Окно быстрого перевода текстов" width="370" />
</p>

* **Интеграция с локальными LLM (Ollama / LM Studio):** Полная поддержка локальных систем генеративного ИИ (LM Studio на `:1234`, Ollama на `:11434` или собственных API) для мгновенного и конфиденциального перевода текстов без обращений к внешним облачным сервисам.
* **Умная очистка VRAM и защита от OOM (`⚡ VRAM`):** Кнопка ручной выгрузки моделей из видеопамяти (`/ VRAM`) в шапке дашборда и настраиваемый тайм-аут автоочистки VRAM (15с, 30с, 1м, 5м). Исключает нехватку памяти (CUDA Out-of-Memory), микрофризы и зависания при одновременной работе с тяжелыми нейросетями (ComfyUI, Stable Diffusion, Blender).
* **Плавающее окно быстрого перевода:** Единый экземпляр окна перевода со свободным редактированием текста (позиционирование курсора, свободный ввод, вставка, удаление), быстрыми кнопками переключения направлений (`[RU]`, `[EN]`) в заголовке и копированием в буфер без закрытия окна.
* **Распознавание текста с экрана (`📷 OCR`):** Моментальный захват выбранной области экрана, извлечение печатного текста и автоперевод в один клик.
* **Компактная компоновка окна настроек:** Разделение шкалы масштаба графиков CPU на две строки, полное устранение горизонтального скроллбара и компактные стрелки сворачивания всех карточек.

### 18. 🌐 Вкладка анализа сетевого трафика по процессам (v4.19)
<p align="center">
  <img src="images/RyzenQuietPro-v4_19.png" alt="RyzenQuiet PRO v4.19 Вкладка анализа сетевого трафика по процессам" width="420" />
</p>

* **Вкладка `🌐 Сеть` в шапке дашборда:** Переключатель `📊 Монитор` | `🌐 Сеть` с индикатором текущей скорости загрузки; полностью отключается в настройках, меню трея или через `ShowNetworkTab` в `settings.json` (при отключении сбор сетевой статистики и ETW полностью останавливаются).
* **Карточка «ИНТЕРНЕТ»:** Активный сетевой адаптер, IPv4, скорость линка, статус подключения, текущие скорости `↓`/`↑`, переключатель единиц `[МБ/с | Мбит/с]` и 3-минутный area-график с динамической шкалой.
* **Карточка «МОНИТОР ТРАФИКА»:** Кольцевая диаграмма (Donut Chart) распределения трафика по процессам (Топ-5 + «Другие процессы») с иконками приложений, живой скоростью `↓`/`↑`, объёмом за окно (`1 / 3 / 5 / 15 мин`), сортировкой по скорости или объёму и счётчиком активных TCP/UDP соединений `(N)`.
* **Нативный ETW-учёт и ретрансляция через FanService:** Использует встроенный перехват событий `Microsoft-Windows-Kernel-Network` (внутри процесса при правах администратора либо через уже запущенный `RyzenQuiet.FanService` по Named Pipe), не требует сторонних драйверов.

---

## ⌨️ Управление и горячие клавиши

| Сочетание / Кнопка | Действие |
|---|---|
| <kbd>Ctrl</kbd> + <kbd>Alt</kbd> + <kbd>Q</kbd> | Переключение между **Тихим режимом (99%)** и **Boost (100%)** |
| <kbd>Ctrl</kbd> + <kbd>Pause</kbd> *(настраиваемо)* | **Смена раскладки выделенного текста (RU ↔ EN)** в стиле Punto Switcher в любой программе |
| `Меню трея` → **Иконки рабочего стола** | **Сохранение и восстановление расположения иконок** при смене разрешений с датой снимка и автовосстановлением |
| `Клик по заголовку / полоске` | **Свернуть или развернуть раздел** (CPU, RAM, GPU, VRAM, DISK, FANS, Сервер обмена, Секундомер) в компактную информационную полоску |
| `⏱` **Секундомер** | Старт (`▶`), пауза (`⏸`), сброс (`↺`) или взвод автостарта (`⚡`) по мощности CPU/GPU или приложению |
| `[+]` **В шапке таймеров** | Добавить новый независимый секундомер с привязкой к программе и выбором цвета |
| `[⊞ Scale]` **Кнопка** | Циклическое переключение персонального масштаба кривой (`Auto`, `x2`, `x4`, `x8`, `x16`, `1x`, `Off`) |
| **Правый клик по таймеру** | Редактировать профиль секундомера (сменить приложение, имя, цвет) или удалить счетчик |
| `⤢` / `⤡` | Открепить в плавающий виджет на рабочий стол / Прикрепить к трею |
| `📌` | Закрепить оверлей поверх всех окон (Always-On-Top) |
| `⚙` | Меню видимости графиков, тюнинга GPU и списка процессов |
| `ℹ` | Диалоговое окно информации об оборудовании |
| **Ползунок прозрачности** | Регулировка прозрачности виджета от 40% до 100% |

---

## 📦 Варианты загрузки

| Редакция | Размер | Описание |
|---|---|---|
| **Standalone** *(Рекомендуется)* | ~73 МБ | Единый исполняемый файл со встроенной сжатой средой .NET 8. Работает из коробки на любой Windows 10/11 x64 без установки дополнительного ПО. |
| **Lite Edition** | ~1.8 МБ | Ультралегкий компактный файл. Требует установленного в системе Microsoft .NET 8 Desktop Runtime. |

> Скачать сборки можно на странице [**ph-cu-s.com/tools/ryzenquietpro**](https://ph-cu-s.com/tools/ryzenquietpro) или в разделе [**GitHub Releases**](https://github.com/SaidAuita/RyzenQuietPro/releases).

---

## 🛠️ Сборка из исходников

### Требования
* Windows 10 или 11 (64-bit)
* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Запуск сборки
Просто запустите скрипт `build.bat` в корне проекта:
```cmd
build.bat
```

Исполняемые файлы будут скомпилированы в каталог `build\`:
* `build\RyzenQuietPro-v4.16.exe` (Standalone)
* `build\RyzenQuietPro-v4.16-Lite.exe` (Lite)
* `build\plugins\FanService\RyzenQuiet.FanService.exe` (Fan Monitor Addon)

---

## 🛠️ Мои проекты

**[Каталог бесплатных утилит и инструментов (PH-CU-S Tools)](https://ph-cu-s.com/tools)**
* Сборник бесплатных скриптов, расширений и системных утилит для Adobe Illustrator, InDesign, Photoshop и оптимизации Windows.

**[ComfyUI Photoshop Plugin (PH-CU-S)](https://github.com/SaidAuita/ComfyUI_PH-CU-S)**
* Мощный плагин для Photoshop на базе ComfyUI, обеспечивающий прямую интеграцию с локальными генеративными моделями.

**[ServerSync](https://github.com/SaidAuita/ServerSync)**
* Легковесный высокоскоростной демон двусторонней синхронизации файлов между серверами по WebSockets с поддержкой inotify, SQLite-журнала, докачки чанками и встроенной телеметрии.

**[AI Dimension](https://github.com/SaidAuita/AI-Dimension)**
* Аналогичное расширение для автоматической расстановки размеров в Adobe Illustrator.

**[ID Dimension](https://github.com/SaidAuita/ID-Dimension)**
* Расширение и автономный скрипт для автоматической расстановки размеров в Adobe InDesign.

### 💎 QR код с логотипом произвольной формы

<table>
  <tr>
    <td align="center" width="50%">
      <a href="https://ph-cu-s.com/ru/ai-code-pro">
        <img src="images/ai_code_pro_ru.png" width="130" alt="AI Code PRO - QR код с логотипом произвольной формы" /><br/>
        <b>AI Code PRO</b>
      </a><br/>
      <sub>Генератор векторных штрихкодов (18 стандартов) и дизайнерских QR-кодов для <b>Adobe Illustrator</b></sub><br/><br/>
      <a href="https://ph-cu-s.com/ru/ai-code-pro"><img src="https://img.shields.io/badge/PRO-Расширение%20Illustrator-orange.svg" alt="AI Code PRO" /></a>
    </td>
    <td align="center" width="50%">
      <a href="https://ph-cu-s.com/ru/id-code-pro">
        <img src="images/id_code_pro_ru.png" width="130" alt="ID Code PRO - QR код с логотипом произвольной формы" /><br/>
        <b>ID Code PRO</b>
      </a><br/>
      <sub>Генератор векторных штрихкодов (18 стандартов) и дизайнерских QR-кодов для <b>Adobe InDesign</b></sub><br/><br/>
      <a href="https://ph-cu-s.com/ru/id-code-pro"><img src="https://img.shields.io/badge/PRO-Расширение%20InDesign-purple.svg" alt="ID Code PRO" /></a>
    </td>
  </tr>
</table>

---

## 📄 License
Распространяется под свободной лицензией **MIT**. Подробности в файле [LICENSE](LICENSE).
