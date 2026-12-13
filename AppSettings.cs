using System;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace RyzenQuietPro
{
    public class AppSettings
    {
        public bool LiveTrayIcon { get; set; } = true;
        public int TrayMetric { get; set; } = 0; // 0 = CPU, 1 = GPU, 2 = RAM
        public bool AutoQuietOnIdle { get; set; } = false;
        public int IdleMinutes { get; set; } = 5;
        public bool ShowTopProcesses { get; set; } = false;
        public bool ShowTopVramProcesses { get; set; } = false;
        public bool ShowAllGpus { get; set; } = false;

        // GPU Acoustic & Power Tuning
        public bool GpuTuningEnabled { get; set; } = true;
        public bool SeparateCpuGpuControl { get; set; } = false;
        public bool GpuIsQuietMode { get; set; } = true;
        public int GpuSilentPowerWatts { get; set; } = 240;
        public int GpuStockPowerWatts { get; set; } = 336;
        public bool GpuFanCapEnabled { get; set; } = false;
        public int GpuFanMaxPercent { get; set; } = 45; // 30% to 100%
        public int GpuTargetTempC { get; set; } = 75;
        public int GpuFailSafeTempC { get; set; } = 83;

        // Stopwatch Module Settings
        public bool ShowStopwatch { get; set; } = true;
        public bool StopwatchAutoStartEnabled { get; set; } = false;
        public int StopwatchTriggerSource { get; set; } = 0; // 0 = Max(CPU, GPU), 1 = CPU, 2 = GPU, 3 = Total (CPU + GPU)
        public int StopwatchAutoStartWatts { get; set; } = 50;
        public int StopwatchAutoStopWatts { get; set; } = 30;
        public int StopwatchHysteresisSeconds { get; set; } = 3;
        public System.Collections.Generic.List<StopwatchProfile> Stopwatches { get; set; } = new();


        // Visible Modules & Graphs
        public bool ShowCpuGraph { get; set; } = true;
        public int CpuGraphScale { get; set; } = 1; // 1 = 1x (100%), 2 = 2x (50%), 4 = 4x (25%), 6 = 6x (16.7%), 8 = 8x (12.5%), 0 = Auto
        public bool ShowCpuCores { get; set; } = true;
        public bool ShowRamGraph { get; set; } = true;

        // Collapsible Dashboard Sections (interactive compact strip mode)
        public bool SectionStopwatchCollapsed { get; set; } = false;
        public bool SectionCpuCollapsed { get; set; } = false;
        public bool SectionRamCollapsed { get; set; } = false;
        public bool SectionGpuCollapsed { get; set; } = false;
        public bool SectionVramCollapsed { get; set; } = false;
        public bool SectionDiskCollapsed { get; set; } = false;
        public bool SectionFansCollapsed { get; set; } = false;
        public bool SectionServerSyncCollapsed { get; set; } = false;
        public bool SectionTranslateCollapsed { get; set; } = false;

        // Collapsible Settings Cards (remembers collapsed/expanded state)
        public System.Collections.Generic.Dictionary<string, bool> SettingsCardsCollapsed { get; set; } = new();

        // Translation & LLM Integration Module
        public bool ShowTranslateModule { get; set; } = true;
        public string TranslateApiUrl { get; set; } = "http://127.0.0.1:1234/v1";
        public string TranslateModel { get; set; } = "";
        public string TranslateTargetLang { get; set; } = "ru";
        public int TranslateVramTimeoutMinutes { get; set; } = 5; // 0 = disabled, 1, 2, 5, 10, 15, 30 min
        public bool TranslateAutoCopy { get; set; } = false;
        public int TranslatePopupWidth { get; set; } = 580;
        public int TranslatePopupHeight { get; set; } = 340;
        public string TranslateRecentLang1 { get; set; } = "en";
        public string TranslateRecentLang2 { get; set; } = "ru";

        // Hotkey 1: Translate Selected Text (default: Ctrl + Alt + T)
        public bool HotkeyTranslateEnabled { get; set; } = true;
        public bool HotkeyTranslateCtrl { get; set; } = true;
        public bool HotkeyTranslateAlt { get; set; } = true;
        public bool HotkeyTranslateShift { get; set; } = false;
        public bool HotkeyTranslateWin { get; set; } = false;
        public int HotkeyTranslateKey { get; set; } = (int)Keys.T;

        // Hotkey 2: Screen Selection OCR (default: Ctrl + Alt + O)
        public bool HotkeyOcrEnabled { get; set; } = true;
        public bool HotkeyOcrCtrl { get; set; } = true;
        public bool HotkeyOcrAlt { get; set; } = true;
        public bool HotkeyOcrShift { get; set; } = false;
        public bool HotkeyOcrWin { get; set; } = false;
        public int HotkeyOcrKey { get; set; } = (int)Keys.O;

        // Hotkey 3: Screen Selection OCR + Translate (default: Ctrl + Alt + P)
        public bool HotkeyOcrTranslateEnabled { get; set; } = true;
        public bool HotkeyOcrTranslateCtrl { get; set; } = true;
        public bool HotkeyOcrTranslateAlt { get; set; } = true;
        public bool HotkeyOcrTranslateShift { get; set; } = false;
        public bool HotkeyOcrTranslateWin { get; set; } = false;
        public int HotkeyOcrTranslateKey { get; set; } = (int)Keys.P;

        // ServerSync Integration Module (Exchange server sync telemetry)
        public bool ServerSyncEnabled { get; set; } = false;
        public string ServerSyncHost { get; set; } = "127.0.0.1";
        public int ServerSyncPort { get; set; } = 19888;
        public string ServerSyncLastFile { get; set; } = "";
        public string ServerSyncLastRelPath { get; set; } = "";
        public string ServerSyncLastDirection { get; set; } = "";
        public long ServerSyncLastTimestamp { get; set; } = 0;

        // Keyboard Layout Switcher (Punto Switcher mode)
        public bool LayoutSwitchEnabled { get; set; } = true;
        public bool LayoutSwitchModifiersCtrl { get; set; } = true;
        public bool LayoutSwitchModifiersAlt { get; set; } = false;
        public bool LayoutSwitchModifiersShift { get; set; } = false;
        public bool LayoutSwitchModifiersWin { get; set; } = false;
        public int LayoutSwitchVirtualKey { get; set; } = (int)Keys.Pause; // Default: Ctrl + Pause

        // Desktop Icon Layout Manager (Multi-Monitor)
        public bool AutoRestoreDesktopIcons { get; set; } = false;

        // Network Traffic Monitor Tab
        public bool ShowNetworkTab { get; set; } = true;
        public int ActiveDashboardTab { get; set; } = 0; // 0 = Monitor, 1 = Network
        public int NetworkWindowMinutes { get; set; } = 3; // 1, 3, 5, 15
        public bool NetworkShowMbps { get; set; } = false; // false = MB/s, true = Mbps
        public int NetworkSortMode { get; set; } = 0; // 0 = Speed, 1 = Total traffic
        public bool NetworkUseFanService { get; set; } = false; // Allow elevated FanService ETW relay

        public bool ShowGpuGraph { get; set; } = true;
        public bool ShowGpuTempLine { get; set; } = true;
        public bool ShowGpuFanSpeed { get; set; } = true;
        public bool ShowVramGraph { get; set; } = true;
        public bool ShowDiskGraph { get; set; } = true;
        public bool EnhancedDiskMode { get; set; } = false;
        public bool DiskLegendExpanded { get; set; } = false;
        public System.Collections.Generic.List<string> HiddenDiskIds { get; set; } = new();

        // HDD Awake & Sleep Schedule
        public bool HddScheduleEnabled { get; set; } = true;
        public int HddWorkStartHour { get; set; } = 7;
        public int HddWorkStartMinute { get; set; } = 0;
        public int HddWorkEndHour { get; set; } = 17;
        public int HddWorkEndMinute { get; set; } = 0;
        public bool HddWorkDaysOnly { get; set; } = true; // Monday to Friday
        public int HddOffHoursTimeoutMinutes { get; set; } = 20; // Default off-hours timeout
        public bool HddKeepAlivePulse { get; set; } = true; // Prevent internal APM firmware spin-down

        public bool IsDiskVisible(string diskId, string instanceName)
        {
            if (HiddenDiskIds == null || HiddenDiskIds.Count == 0) return true;
            return !HiddenDiskIds.Contains(diskId) && !HiddenDiskIds.Contains(instanceName);
        }

        public void SetDiskVisibility(string diskId, bool visible)
        {
            HiddenDiskIds ??= new();
            if (visible)
            {
                HiddenDiskIds.Remove(diskId);
            }
            else
            {
                if (!HiddenDiskIds.Contains(diskId))
                    HiddenDiskIds.Add(diskId);
            }
        }
        public bool ShowFanGraph { get; set; } = false;
        public bool EnableFanAddon { get; set; } = false;
        public int FanVisualMode { get; set; } = 0; // 0 = Graph (default), 1 = 1 Row (Icons), 2 = Grid (Multi-row)
        public int FanScalePercent { get; set; } = 100; // 100% to 200%
        public bool FanLargeIcons
        {
            get => FanScalePercent >= 150;
            set
            {
                if (value && FanScalePercent < 150) FanScalePercent = 200;
                else if (!value && FanScalePercent >= 150) FanScalePercent = 100;
            }
        }
        [System.Text.Json.Serialization.JsonIgnore]
        public float FanScale => Math.Clamp(FanScalePercent, 80, 250) / 100f;
        public int LastKnownFanCount { get; set; } = 0;
        public bool EnableFanDemo { get; set; } = false;
        public System.Collections.Generic.List<string> HiddenFanIds { get; set; } = new();

        public bool IsFanVisible(string fanId, string fanName)
        {
            if (HiddenFanIds == null || HiddenFanIds.Count == 0) return true;
            return !HiddenFanIds.Contains(fanId) && !HiddenFanIds.Contains(fanName);
        }

        public void SetFanVisibility(string fanId, bool visible)
        {
            HiddenFanIds ??= new();
            if (visible)
            {
                HiddenFanIds.Remove(fanId);
            }
            else
            {
                if (!HiddenFanIds.Contains(fanId))
                    HiddenFanIds.Add(fanId);
            }
        }

        public string Language { get; set; } = "auto";

        // Detached Floating HUD settings
        public bool IsDetached { get; set; } = false;
        public int WindowX { get; set; } = -1;
        public int WindowY { get; set; } = -1;
        public int WindowWidth { get; set; } = 420;
        public int WindowHeight { get; set; } = 530;
        public bool AlwaysOnTop { get; set; } = true;
        public double WidgetOpacity { get; set; } = 0.96;
        public int SettingsWidth { get; set; } = 500;
        public int SettingsHeight { get; set; } = 0;
        public int UiScalePercent { get; set; } = 100;
        public bool AutoUiScale { get; set; } = false;
        public bool StartMinimized { get; set; } = false;

        public int GetEffectiveUiScalePercent(Screen? screen = null)
        {
            if (!AutoUiScale)
            {
                return Math.Clamp(UiScalePercent, 60, 150);
            }

            int h = screen?.WorkingArea.Height ?? Screen.PrimaryScreen?.WorkingArea.Height ?? 1080;

            if (h <= 1050) return 80;
            if (h <= 1150) return 85;
            if (h <= 1300) return 90;
            if (h <= 1500) return 100;
            if (h <= 1800) return 115;
            return 125;
        }

        public float GetEffectiveUiScale(Screen? screen = null)
        {
            return GetEffectiveUiScalePercent(screen) / 100f;
        }

        [System.Text.Json.Serialization.JsonIgnore]
        public float UiScale => GetEffectiveUiScale();

        private static readonly string SettingsFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RyzenQuietPro"
        );
        private static readonly string SettingsFile = Path.Combine(SettingsFolder, "settings.json");

        public static AppSettings Load()
        {
            AppSettings settings;
            try
            {
                if (File.Exists(SettingsFile))
                {
                    string json = File.ReadAllText(SettingsFile);
                    settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
                else
                {
                    settings = new AppSettings();
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Failed to load settings: {ex.Message}");
                settings = new AppSettings();
            }

            settings.EnsureDefaultStopwatch();
            return settings;
        }

        public void EnsureDefaultStopwatch()
        {
            Stopwatches ??= new();
            if (Stopwatches.Count == 0)
            {
                Stopwatches.Add(new StopwatchProfile
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Name = "",
                    TargetExe = "",
                    TargetFriendlyName = "",
                    ColorHex = "#34D399", // Emerald
                    IsAutoArmed = StopwatchAutoStartEnabled,
                    ShowOnCpuGraph = true,
                    GraphScale = 0
                });
            }
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(SettingsFolder);
                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsFile, json);
            }
            catch (Exception ex)
            {
                Logger.Log($"Failed to save settings: {ex.Message}");
            }
        }
    }

    public class StopwatchProfile
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Name { get; set; } = "";
        public string TargetExe { get; set; } = ""; // Empty string = Any program / Global power
        public string TargetFriendlyName { get; set; } = "";
        public string ColorHex { get; set; } = "#34D399";
        public bool IsAutoArmed { get; set; } = false;
        public bool ShowOnCpuGraph { get; set; } = true;
        public int GraphScale { get; set; } = 0; // 0 = Auto, 1 = 1x, 2 = 2x, 4 = 4x, 8 = 8x, 16 = 16x, -1 = Off
        public bool IsVisible { get; set; } = true;
    }
}
