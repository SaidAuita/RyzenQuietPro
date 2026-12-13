using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace RyzenQuietPro
{
    public enum NetworkTrackingMode
    {
        Disabled,
        InProcessEtw,
        FanServiceEtw,
        ConnectionsOnly
    }

    public class NetworkProcessItem
    {
        public string ExeName { get; set; } = "";
        public string FriendlyName { get; set; } = "";
        public string ExePath { get; set; } = "";
        public Image? Icon { get; set; }
        public double DownloadBytesPerSec { get; set; }
        public double UploadBytesPerSec { get; set; }
        public long WindowDownloadBytes { get; set; }
        public long WindowUploadBytes { get; set; }
        public long WindowTotalBytes => WindowDownloadBytes + WindowUploadBytes;
        public double SharePercent { get; set; }
        public int TcpConnections { get; set; }
        public int UdpEndpoints { get; set; }
        public int ConnectionCount => TcpConnections + UdpEndpoints;
        public List<int> Pids { get; set; } = new();
        public Color SliceColor { get; set; }
        public bool IsOtherBucket { get; set; }
    }

    public class NetworkMonitor : IDisposable
    {
        private const int HistoryLength = 180; // 3 minutes at 1s interval
        private const int MaxBucketSeconds = 900; // Up to 15 minutes

        public static readonly Color[] SlicePalette = new[]
        {
            Color.FromArgb(139, 92, 246),  // Soft Purple (matches router chart)
            Color.FromArgb(56, 189, 248),  // Sky Blue
            Color.FromArgb(239, 68, 68),   // Red
            Color.FromArgb(250, 204, 21),  // Amber/Yellow
            Color.FromArgb(161, 98, 7),    // Bronze/Brown
            Color.FromArgb(52, 211, 153),  // Emerald
            Color.FromArgb(236, 72, 153)   // Pink
        };
        public static readonly Color OtherSliceColor = Color.FromArgb(30, 41, 59);

        private readonly object _lock = new();
        private readonly List<float> _rxSpeedHistory = new(HistoryLength);
        private readonly List<float> _txSpeedHistory = new(HistoryLength);
        private readonly Queue<(DateTime Timestamp, Dictionary<string, (long Rx, long Tx)> Apps)> _windowBuckets = new();
        private readonly Dictionary<string, (long Rx, long Tx)> _externalAppDeltas = new(StringComparer.OrdinalIgnoreCase);

        private NetworkEtwCollector? _etwCollector;
        private bool _etwStartAttempted;
        private bool _isEnabled;
        private int _windowMinutes = 3;
        private int _sortMode = 0; // 0 = Live speed, 1 = Window total traffic

        private long _prevTotalBytesReceived = -1;
        private long _prevTotalBytesSent = -1;
        private DateTime _prevSampleTime = DateTime.MinValue;
        private DateTime _lastExternalDeltaTime = DateTime.MinValue;
        private DateTime _connectedSinceUtc = DateTime.MinValue;
        private bool _wasConnected;

        private List<NetworkProcessItem> _displayProcesses = new();
        private List<NetworkProcessItem> _donutSlices = new();

        public bool IsEnabled
        {
            get => _isEnabled;
            private set => _isEnabled = value;
        }

        public int WindowMinutes
        {
            get => _windowMinutes;
            set => _windowMinutes = Math.Clamp(value, 1, 15);
        }

        public int SortMode
        {
            get => _sortMode;
            set => _sortMode = value;
        }

        public NetworkTrackingMode TrackingMode { get; private set; } = NetworkTrackingMode.Disabled;
        public bool EtwAccessDenied { get; private set; }
        public string AdapterName { get; private set; } = "—";
        public string AdapterDescription { get; private set; } = "";
        public string AdapterIpAddress { get; private set; } = "";
        public long AdapterLinkSpeedBps { get; private set; }
        public bool IsConnected { get; private set; }
        public TimeSpan ConnectedDuration => (IsConnected && _connectedSinceUtc != DateTime.MinValue)
            ? (DateTime.UtcNow - _connectedSinceUtc)
            : TimeSpan.Zero;

        public double CurrentDownloadBytesPerSec { get; private set; }
        public double CurrentUploadBytesPerSec { get; private set; }
        public long TotalWindowDownloadBytes { get; private set; }
        public long TotalWindowUploadBytes { get; private set; }
        public long TotalWindowBytes => TotalWindowDownloadBytes + TotalWindowUploadBytes;
        public bool IsReceivingExternalDeltas => (DateTime.UtcNow - _lastExternalDeltaTime).TotalSeconds < 3.5;

        public IReadOnlyList<float> RxHistory
        {
            get { lock (_lock) return _rxSpeedHistory.ToArray(); }
        }

        public IReadOnlyList<float> TxHistory
        {
            get { lock (_lock) return _txSpeedHistory.ToArray(); }
        }

        public IReadOnlyList<NetworkProcessItem> DisplayProcesses
        {
            get { lock (_lock) return _displayProcesses.ToArray(); }
        }

        public IReadOnlyList<NetworkProcessItem> DonutSlices
        {
            get { lock (_lock) return _donutSlices.ToArray(); }
        }

        public NetworkMonitor()
        {
            lock (_lock)
            {
                for (int i = 0; i < HistoryLength; i++)
                {
                    _rxSpeedHistory.Add(0f);
                    _txSpeedHistory.Add(0f);
                }
            }
        }

        public void SetEnabled(bool enabled)
        {
            if (_isEnabled == enabled) return;
            _isEnabled = enabled;

            if (!enabled)
            {
                StopEtw();
                _etwStartAttempted = false;
                EtwAccessDenied = false;
                TrackingMode = NetworkTrackingMode.Disabled;
                ResetState();
            }
            else
            {
                TryStartEtw();
            }
        }

        public void TryStartEtw()
        {
            if (!_isEnabled) return;
            if (_etwCollector != null && _etwCollector.IsRunning)
            {
                TrackingMode = NetworkTrackingMode.InProcessEtw;
                return;
            }
            if (_etwStartAttempted && EtwAccessDenied) return;

            _etwStartAttempted = true;
            var collector = new NetworkEtwCollector("RyzenQuietPro_NetTrace");
            if (collector.Start())
            {
                _etwCollector = collector;
                EtwAccessDenied = false;
                TrackingMode = NetworkTrackingMode.InProcessEtw;
                Logger.Log("[NetworkMonitor] In-process ETW Kernel-Network started successfully.");
            }
            else
            {
                EtwAccessDenied = collector.IsAccessDenied;
                Logger.Log($"[NetworkMonitor] In-process ETW start failed (err={collector.LastError}). AccessDenied={EtwAccessDenied}");
                collector.Dispose();
                TrackingMode = NetworkTrackingMode.ConnectionsOnly;
            }
        }

        private void StopEtw()
        {
            try
            {
                _etwCollector?.Dispose();
            }
            catch { }
            _etwCollector = null;
        }

        /// <summary>
        /// Ingests per-PID byte deltas received from elevated FanService helper over Named Pipe.
        /// </summary>
        public void IngestExternalDeltas(IReadOnlyList<(int Pid, long Rx, long Tx)> deltas)
        {
            if (!_isEnabled || deltas == null || deltas.Count == 0) return;

            lock (_lock)
            {
                _lastExternalDeltaTime = DateTime.UtcNow;
                foreach (var d in deltas)
                {
                    if (d.Pid <= 0 || (d.Rx <= 0 && d.Tx <= 0)) continue;
                    var info = ProcessMonitor.ResolveProcessByPid(d.Pid);
                    string key = !string.IsNullOrEmpty(info.ExeName) ? info.ExeName : $"PID {d.Pid}";
                    _externalAppDeltas.TryGetValue(key, out var cur);
                    _externalAppDeltas[key] = (cur.Rx + d.Rx, cur.Tx + d.Tx);
                }
            }
        }

        public void ResetHistory()
        {
            lock (_lock)
            {
                _windowBuckets.Clear();
                _externalAppDeltas.Clear();
                _displayProcesses.Clear();
                _donutSlices.Clear();
                TotalWindowDownloadBytes = 0;
                TotalWindowUploadBytes = 0;
                _rxSpeedHistory.Clear();
                _txSpeedHistory.Clear();
                for (int i = 0; i < HistoryLength; i++)
                {
                    _rxSpeedHistory.Add(0f);
                    _txSpeedHistory.Add(0f);
                }
            }
        }

        private void ResetState()
        {
            _prevTotalBytesReceived = -1;
            _prevTotalBytesSent = -1;
            _prevSampleTime = DateTime.MinValue;
            CurrentDownloadBytesPerSec = 0;
            CurrentUploadBytesPerSec = 0;
            ResetHistory();
        }

        public void Sample()
        {
            if (!_isEnabled) return;

            var now = DateTime.UtcNow;
            double elapsedSec = _prevSampleTime != DateTime.MinValue ? (now - _prevSampleTime).TotalSeconds : 0;

            // 1. Sample Network Interface total throughput & metadata (always works without Admin)
            SampleInterfaces(now, elapsedSec);
            _prevSampleTime = now;

            // 2. Sample active TCP/UDP connections per ExeName (always works without Admin)
            var connCounts = QueryActiveConnectionsByApp();

            // 3. Collect per-app byte deltas from ETW (in-process or via FanService)
            Dictionary<string, (long Rx, long Tx)> currentSecApps;
            if (_etwCollector != null && _etwCollector.IsRunning)
            {
                TrackingMode = NetworkTrackingMode.InProcessEtw;
                var pidDeltas = _etwCollector.ConsumeDeltas();
                currentSecApps = new Dictionary<string, (long Rx, long Tx)>(StringComparer.OrdinalIgnoreCase);
                foreach (var kvp in pidDeltas)
                {
                    if (kvp.Value.Rx <= 0 && kvp.Value.Tx <= 0) continue;
                    var info = ProcessMonitor.ResolveProcessByPid(kvp.Key);
                    string key = !string.IsNullOrEmpty(info.ExeName) ? info.ExeName : $"PID {kvp.Key}";
                    currentSecApps.TryGetValue(key, out var cur);
                    currentSecApps[key] = (cur.Rx + kvp.Value.Rx, cur.Tx + kvp.Value.Tx);
                }
            }
            else if (IsReceivingExternalDeltas)
            {
                TrackingMode = NetworkTrackingMode.FanServiceEtw;
                lock (_lock)
                {
                    currentSecApps = new Dictionary<string, (long Rx, long Tx)>(_externalAppDeltas, StringComparer.OrdinalIgnoreCase);
                    _externalAppDeltas.Clear();
                }
            }
            else
            {
                TrackingMode = NetworkTrackingMode.ConnectionsOnly;
                currentSecApps = new Dictionary<string, (long Rx, long Tx)>(0, StringComparer.OrdinalIgnoreCase);
            }

            // 4. Push 1s bucket and compute rolling window totals + process list
            double rateDivisor = elapsedSec > 0.2 ? elapsedSec : 1.0;

            lock (_lock)
            {
                _windowBuckets.Enqueue((now, currentSecApps));
                DateTime maxCutoff = now.AddSeconds(-MaxBucketSeconds);
                while (_windowBuckets.Count > 0 && _windowBuckets.Peek().Timestamp < maxCutoff)
                {
                    _windowBuckets.Dequeue();
                }

                DateTime winCutoff = now.AddMinutes(-_windowMinutes);
                var windowTotals = new Dictionary<string, (long Rx, long Tx)>(StringComparer.OrdinalIgnoreCase);
                long totalWinRx = 0;
                long totalWinTx = 0;

                foreach (var bucket in _windowBuckets)
                {
                    if (bucket.Timestamp < winCutoff) continue;
                    foreach (var kvp in bucket.Apps)
                    {
                        windowTotals.TryGetValue(kvp.Key, out var cur);
                        windowTotals[kvp.Key] = (cur.Rx + kvp.Value.Rx, cur.Tx + kvp.Value.Tx);
                        totalWinRx += kvp.Value.Rx;
                        totalWinTx += kvp.Value.Tx;
                    }
                }

                TotalWindowDownloadBytes = totalWinRx;
                TotalWindowUploadBytes = totalWinTx;
                long totalWinAll = totalWinRx + totalWinTx;

                // Union of apps with window traffic + apps with current active connections
                var allKeys = new HashSet<string>(windowTotals.Keys, StringComparer.OrdinalIgnoreCase);
                foreach (var k in connCounts.Keys) allKeys.Add(k);

                var items = new List<NetworkProcessItem>(allKeys.Count);
                foreach (string exeKey in allKeys)
                {
                    windowTotals.TryGetValue(exeKey, out var winBytes);
                    currentSecApps.TryGetValue(exeKey, out var curBytes);
                    connCounts.TryGetValue(exeKey, out var cInfo);

                    if (winBytes.Rx == 0 && winBytes.Tx == 0 && cInfo.Tcp == 0 && cInfo.Udp == 0)
                        continue;

                    int samplePid = cInfo.Pids != null && cInfo.Pids.Count > 0 ? cInfo.Pids[0] : 0;
                    var details = samplePid > 0
                        ? ProcessMonitor.ResolveProcessDetails(samplePid, exeKey)
                        : ProcessMonitor.ResolveProcessDetails(0, exeKey);

                    double rxSpeed = curBytes.Rx / rateDivisor;
                    double txSpeed = curBytes.Tx / rateDivisor;
                    double share = totalWinAll > 0 ? ((winBytes.Rx + winBytes.Tx) * 100.0 / totalWinAll) : 0.0;

                    items.Add(new NetworkProcessItem
                    {
                        ExeName = exeKey,
                        FriendlyName = string.IsNullOrWhiteSpace(details.Name) ? exeKey : details.Name,
                        ExePath = details.Path,
                        Icon = details.Icon,
                        DownloadBytesPerSec = rxSpeed,
                        UploadBytesPerSec = txSpeed,
                        WindowDownloadBytes = winBytes.Rx,
                        WindowUploadBytes = winBytes.Tx,
                        SharePercent = share,
                        TcpConnections = cInfo.Tcp,
                        UdpEndpoints = cInfo.Udp,
                        Pids = cInfo.Pids ?? new List<int>()
                    });
                }

                // Sort items
                if (TrackingMode == NetworkTrackingMode.ConnectionsOnly)
                {
                    items.Sort((a, b) =>
                    {
                        int cmp = b.ConnectionCount.CompareTo(a.ConnectionCount);
                        return cmp != 0 ? cmp : string.Compare(a.FriendlyName, b.FriendlyName, StringComparison.OrdinalIgnoreCase);
                    });
                }
                else if (_sortMode == 0)
                {
                    // Live speed first (so active downloaders jump straight to the top), then window traffic
                    items.Sort((a, b) =>
                    {
                        double aLive = a.DownloadBytesPerSec + a.UploadBytesPerSec;
                        double bLive = b.DownloadBytesPerSec + b.UploadBytesPerSec;
                        bool aActive = aLive >= 512;
                        bool bActive = bLive >= 512;
                        if (aActive != bActive) return bActive.CompareTo(aActive);
                        if (aActive)
                        {
                            int sCmp = bLive.CompareTo(aLive);
                            if (sCmp != 0) return sCmp;
                        }
                        int wCmp = b.WindowTotalBytes.CompareTo(a.WindowTotalBytes);
                        if (wCmp != 0) return wCmp;
                        return b.ConnectionCount.CompareTo(a.ConnectionCount);
                    });
                }
                else
                {
                    // Total traffic in window first
                    items.Sort((a, b) =>
                    {
                        int wCmp = b.WindowTotalBytes.CompareTo(a.WindowTotalBytes);
                        if (wCmp != 0) return wCmp;
                        double aLive = a.DownloadBytesPerSec + a.UploadBytesPerSec;
                        double bLive = b.DownloadBytesPerSec + b.UploadBytesPerSec;
                        int sCmp = bLive.CompareTo(aLive);
                        return sCmp != 0 ? sCmp : b.ConnectionCount.CompareTo(a.ConnectionCount);
                    });
                }

                // Build Top-5 + "Other" display list and Donut slices
                const int maxVisible = 5;
                var display = new List<NetworkProcessItem>();
                var slices = new List<NetworkProcessItem>();

                if (TrackingMode == NetworkTrackingMode.ConnectionsOnly)
                {
                    for (int i = 0; i < Math.Min(6, items.Count); i++)
                    {
                        items[i].SliceColor = SlicePalette[i % SlicePalette.Length];
                        display.Add(items[i]);
                    }
                }
                else
                {
                    var trafficItems = items.Where(x => x.WindowTotalBytes > 0 || x.DownloadBytesPerSec > 0 || x.UploadBytesPerSec > 0).ToList();
                    if (trafficItems.Count == 0)
                    {
                        // Still show active connected processes if 0 bytes yet
                        for (int i = 0; i < Math.Min(6, items.Count); i++)
                        {
                            items[i].SliceColor = SlicePalette[i % SlicePalette.Length];
                            display.Add(items[i]);
                        }
                    }
                    else
                    {
                        int topCount = Math.Min(maxVisible, trafficItems.Count);
                        for (int i = 0; i < topCount; i++)
                        {
                            trafficItems[i].SliceColor = SlicePalette[i % SlicePalette.Length];
                            display.Add(trafficItems[i]);
                            if (trafficItems[i].WindowTotalBytes > 0)
                                slices.Add(trafficItems[i]);
                        }

                        if (trafficItems.Count > maxVisible)
                        {
                            long otherRx = 0, otherTx = 0;
                            double otherRxSpd = 0, otherTxSpd = 0;
                            int otherTcp = 0, otherUdp = 0;
                            for (int i = maxVisible; i < trafficItems.Count; i++)
                            {
                                otherRx += trafficItems[i].WindowDownloadBytes;
                                otherTx += trafficItems[i].WindowUploadBytes;
                                otherRxSpd += trafficItems[i].DownloadBytesPerSec;
                                otherTxSpd += trafficItems[i].UploadBytesPerSec;
                                otherTcp += trafficItems[i].TcpConnections;
                                otherUdp += trafficItems[i].UdpEndpoints;
                            }

                            var otherItem = new NetworkProcessItem
                            {
                                ExeName = "__other__",
                                FriendlyName = Loc.Get("NetOtherProcesses"),
                                DownloadBytesPerSec = otherRxSpd,
                                UploadBytesPerSec = otherTxSpd,
                                WindowDownloadBytes = otherRx,
                                WindowUploadBytes = otherTx,
                                SharePercent = totalWinAll > 0 ? ((otherRx + otherTx) * 100.0 / totalWinAll) : 0.0,
                                TcpConnections = otherTcp,
                                UdpEndpoints = otherUdp,
                                SliceColor = OtherSliceColor,
                                IsOtherBucket = true
                            };
                            display.Add(otherItem);
                            if (otherItem.WindowTotalBytes > 0)
                                slices.Add(otherItem);
                        }
                    }
                }

                _displayProcesses = display;
                _donutSlices = slices;
            }
        }

        private void SampleInterfaces(DateTime now, double elapsedSec)
        {
            try
            {
                var nics = NetworkInterface.GetAllNetworkInterfaces();
                NetworkInterface? primary = null;
                long totalRx = 0;
                long totalTx = 0;
                long bestScore = -1;

                foreach (var nic in nics)
                {
                    if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                        nic.NetworkInterfaceType == NetworkInterfaceType.Tunnel)
                    {
                        continue;
                    }

                    if (nic.OperationalStatus != OperationalStatus.Up)
                        continue;

                    // Skip virtual Hyper-V / WSL / VMware switches if a real physical adapter exists
                    bool isVirtual = nic.Description.Contains("Virtual", StringComparison.OrdinalIgnoreCase) ||
                                     nic.Description.Contains("Hyper-V", StringComparison.OrdinalIgnoreCase) ||
                                     nic.Description.Contains("Loopback", StringComparison.OrdinalIgnoreCase) ||
                                     nic.Name.Contains("vEthernet", StringComparison.OrdinalIgnoreCase);

                    IPv4InterfaceStatistics stats;
                    try { stats = nic.GetIPv4Statistics(); }
                    catch { continue; }

                    if (!isVirtual)
                    {
                        totalRx += stats.BytesReceived;
                        totalTx += stats.BytesSent;
                    }

                    long score = (isVirtual ? 0 : 1_000_000_000L) + Math.Max(0, nic.Speed / 1_000_000L);
                    var props = nic.GetIPProperties();
                    bool hasGateway = props.GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.ToString().Equals("0.0.0.0"));
                    if (hasGateway) score += 500_000_000L;

                    if (score > bestScore)
                    {
                        bestScore = score;
                        primary = nic;
                    }
                }

                if (primary != null)
                {
                    IsConnected = true;
                    if (!_wasConnected)
                    {
                        _connectedSinceUtc = now;
                        _wasConnected = true;
                    }

                    AdapterName = primary.Name;
                    AdapterDescription = primary.Description;
                    AdapterLinkSpeedBps = primary.Speed;

                    string ipv4 = "";
                    try
                    {
                        foreach (var ua in primary.GetIPProperties().UnicastAddresses)
                        {
                            if (ua.Address.AddressFamily == AddressFamily.InterNetwork)
                            {
                                ipv4 = ua.Address.ToString();
                                break;
                            }
                        }
                    }
                    catch { }
                    AdapterIpAddress = ipv4;

                    // Fallback if only virtual adapter existed
                    if (totalRx == 0 && totalTx == 0)
                    {
                        var st = primary.GetIPv4Statistics();
                        totalRx = st.BytesReceived;
                        totalTx = st.BytesSent;
                    }
                }
                else
                {
                    IsConnected = false;
                    _wasConnected = false;
                    _connectedSinceUtc = DateTime.MinValue;
                    AdapterName = Loc.Get("NetDisconnected");
                    AdapterDescription = "";
                    AdapterIpAddress = "";
                    AdapterLinkSpeedBps = 0;
                }

                double rxSpeed = 0;
                double txSpeed = 0;
                if (_prevTotalBytesReceived >= 0 && elapsedSec > 0.1)
                {
                    long dRx = totalRx - _prevTotalBytesReceived;
                    long dTx = totalTx - _prevTotalBytesSent;
                    if (dRx >= 0) rxSpeed = dRx / elapsedSec;
                    if (dTx >= 0) txSpeed = dTx / elapsedSec;
                }

                _prevTotalBytesReceived = totalRx;
                _prevTotalBytesSent = totalTx;

                CurrentDownloadBytesPerSec = rxSpeed;
                CurrentUploadBytesPerSec = txSpeed;

                lock (_lock)
                {
                    _rxSpeedHistory.Add((float)rxSpeed);
                    while (_rxSpeedHistory.Count > HistoryLength) _rxSpeedHistory.RemoveAt(0);

                    _txSpeedHistory.Add((float)txSpeed);
                    while (_txSpeedHistory.Count > HistoryLength) _txSpeedHistory.RemoveAt(0);
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"NetworkMonitor.SampleInterfaces error: {ex.Message}");
            }
        }

        private struct AppConnCount
        {
            public int Tcp;
            public int Udp;
            public List<int> Pids;
        }

        private static Dictionary<string, AppConnCount> QueryActiveConnectionsByApp()
        {
            var result = new Dictionary<string, AppConnCount>(StringComparer.OrdinalIgnoreCase);

            void AddConn(int pid, bool isTcp)
            {
                if (pid <= 0) return;
                var info = ProcessMonitor.ResolveProcessByPid(pid);
                string key = !string.IsNullOrEmpty(info.ExeName) ? info.ExeName : $"PID {pid}";
                if (!result.TryGetValue(key, out var entry))
                {
                    entry = new AppConnCount { Pids = new List<int>(2) };
                }
                if (isTcp) entry.Tcp++;
                else entry.Udp++;
                if (!entry.Pids.Contains(pid)) entry.Pids.Add(pid);
                result[key] = entry;
            }

            // TCP IPv4 & IPv6 (exclude LISTEN state = 2)
            QueryTcpTable(AF_INET, pid => AddConn(pid, true));
            QueryTcpTable(AF_INET6, pid => AddConn(pid, true));

            // UDP IPv4 & IPv6
            QueryUdpTable(AF_INET, pid => AddConn(pid, false));
            QueryUdpTable(AF_INET6, pid => AddConn(pid, false));

            return result;
        }

        private static void QueryTcpTable(int af, Action<int> onActivePid)
        {
            int size = 0;
            GetExtendedTcpTable(IntPtr.Zero, ref size, false, af, TCP_TABLE_OWNER_PID_ALL, 0);
            if (size <= 0) return;

            IntPtr buf = Marshal.AllocHGlobal(size);
            try
            {
                if (GetExtendedTcpTable(buf, ref size, false, af, TCP_TABLE_OWNER_PID_ALL, 0) != 0)
                    return;

                int count = Marshal.ReadInt32(buf);
                IntPtr rowPtr = IntPtr.Add(buf, 4);

                if (af == AF_INET)
                {
                    int rowSize = Marshal.SizeOf<MIB_TCPROW_OWNER_PID>();
                    for (int i = 0; i < count; i++)
                    {
                        var row = Marshal.PtrToStructure<MIB_TCPROW_OWNER_PID>(IntPtr.Add(rowPtr, i * rowSize));
                        if (row.dwState != MIB_TCP_STATE_LISTEN)
                            onActivePid((int)row.dwOwningPid);
                    }
                }
                else
                {
                    int rowSize = Marshal.SizeOf<MIB_TCP6ROW_OWNER_PID>();
                    for (int i = 0; i < count; i++)
                    {
                        var row = Marshal.PtrToStructure<MIB_TCP6ROW_OWNER_PID>(IntPtr.Add(rowPtr, i * rowSize));
                        if (row.dwState != MIB_TCP_STATE_LISTEN)
                            onActivePid((int)row.dwOwningPid);
                    }
                }
            }
            catch { }
            finally
            {
                Marshal.FreeHGlobal(buf);
            }
        }

        private static void QueryUdpTable(int af, Action<int> onPid)
        {
            int size = 0;
            GetExtendedUdpTable(IntPtr.Zero, ref size, false, af, UDP_TABLE_OWNER_PID, 0);
            if (size <= 0) return;

            IntPtr buf = Marshal.AllocHGlobal(size);
            try
            {
                if (GetExtendedUdpTable(buf, ref size, false, af, UDP_TABLE_OWNER_PID, 0) != 0)
                    return;

                int count = Marshal.ReadInt32(buf);
                IntPtr rowPtr = IntPtr.Add(buf, 4);

                if (af == AF_INET)
                {
                    int rowSize = Marshal.SizeOf<MIB_UDPROW_OWNER_PID>();
                    for (int i = 0; i < count; i++)
                    {
                        var row = Marshal.PtrToStructure<MIB_UDPROW_OWNER_PID>(IntPtr.Add(rowPtr, i * rowSize));
                        onPid((int)row.dwOwningPid);
                    }
                }
                else
                {
                    int rowSize = Marshal.SizeOf<MIB_UDP6ROW_OWNER_PID>();
                    for (int i = 0; i < count; i++)
                    {
                        var row = Marshal.PtrToStructure<MIB_UDP6ROW_OWNER_PID>(IntPtr.Add(rowPtr, i * rowSize));
                        onPid((int)row.dwOwningPid);
                    }
                }
            }
            catch { }
            finally
            {
                Marshal.FreeHGlobal(buf);
            }
        }

        public static string FormatBytesShort(long bytes)
        {
            if (bytes <= 0) return "0 " + Loc.Get("NetUnit_B");
            double val = bytes;
            string[] units = {
                Loc.Get("NetUnit_B"),
                Loc.Get("NetUnit_KB"),
                Loc.Get("NetUnit_MB"),
                Loc.Get("NetUnit_GB"),
                Loc.Get("NetUnit_TB")
            };
            int idx = 0;
            while (val >= 1024.0 && idx < units.Length - 1)
            {
                val /= 1024.0;
                idx++;
            }
            return idx == 0 ? $"{val:F0} {units[idx]}" : (val >= 100 ? $"{val:F0} {units[idx]}" : (val >= 10 ? $"{val:F1} {units[idx]}" : $"{val:F2} {units[idx]}"));
        }

        public static string FormatSpeed(double bytesPerSec, bool showMbps)
        {
            if (bytesPerSec < 1)
            {
                return showMbps ? $"0 {Loc.Get("NetUnit_Kbps")}" : $"0 {Loc.Get("NetUnit_KBs")}";
            }

            if (showMbps)
            {
                double bits = bytesPerSec * 8.0;
                if (bits >= 1_000_000_000.0)
                    return $"{bits / 1_000_000_000.0:F2} {Loc.Get("NetUnit_Gbps")}";
                if (bits >= 1_000_000.0)
                {
                    double mbps = bits / 1_000_000.0;
                    return mbps >= 100 ? $"{mbps:F0} {Loc.Get("NetUnit_Mbps")}" : $"{mbps:F1} {Loc.Get("NetUnit_Mbps")}";
                }
                return $"{bits / 1_000.0:F0} {Loc.Get("NetUnit_Kbps")}";
            }
            else
            {
                if (bytesPerSec >= 1024.0 * 1024.0 * 1024.0)
                    return $"{bytesPerSec / (1024.0 * 1024.0 * 1024.0):F2} {Loc.Get("NetUnit_GBs")}";
                if (bytesPerSec >= 1024.0 * 1024.0)
                {
                    double mbs = bytesPerSec / (1024.0 * 1024.0);
                    return mbs >= 100 ? $"{mbs:F0} {Loc.Get("NetUnit_MBs")}" : $"{mbs:F1} {Loc.Get("NetUnit_MBs")}";
                }
                return $"{bytesPerSec / 1024.0:F0} {Loc.Get("NetUnit_KBs")}";
            }
        }

        public static string FormatLinkSpeed(long bps)
        {
            if (bps <= 0) return "";
            if (bps >= 1_000_000_000L)
            {
                double gbps = bps / 1_000_000_000.0;
                return (Math.Abs(gbps - Math.Round(gbps)) < 0.05)
                    ? $"{gbps:F0} {Loc.Get("NetUnit_Gbps")}"
                    : $"{gbps:F1} {Loc.Get("NetUnit_Gbps")}";
            }
            return $"{bps / 1_000_000.0:F0} {Loc.Get("NetUnit_Mbps")}";
        }

        public void Dispose()
        {
            StopEtw();
        }

        #region Win32 IP Helper Interop

        private const int AF_INET = 2;
        private const int AF_INET6 = 23;
        private const int TCP_TABLE_OWNER_PID_ALL = 5;
        private const int UDP_TABLE_OWNER_PID = 1;
        private const uint MIB_TCP_STATE_LISTEN = 2;

        [DllImport("iphlpapi.dll", SetLastError = true)]
        private static extern uint GetExtendedTcpTable(IntPtr pTcpTable, ref int pdwSize, bool bOrder, int ulAf, int TableClass, uint Reserved);

        [DllImport("iphlpapi.dll", SetLastError = true)]
        private static extern uint GetExtendedUdpTable(IntPtr pUdpTable, ref int pdwSize, bool bOrder, int ulAf, int TableClass, uint Reserved);

        [StructLayout(LayoutKind.Sequential)]
        private struct MIB_TCPROW_OWNER_PID
        {
            public uint dwState;
            public uint dwLocalAddr;
            public uint dwLocalPort;
            public uint dwRemoteAddr;
            public uint dwRemotePort;
            public uint dwOwningPid;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MIB_TCP6ROW_OWNER_PID
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public byte[] ucLocalAddr;
            public uint dwLocalScopeId;
            public uint dwLocalPort;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public byte[] ucRemoteAddr;
            public uint dwRemoteScopeId;
            public uint dwRemotePort;
            public uint dwState;
            public uint dwOwningPid;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MIB_UDPROW_OWNER_PID
        {
            public uint dwLocalAddr;
            public uint dwLocalPort;
            public uint dwOwningPid;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MIB_UDP6ROW_OWNER_PID
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public byte[] ucLocalAddr;
            public uint dwLocalScopeId;
            public uint dwLocalPort;
            public uint dwOwningPid;
        }

        #endregion
    }
}
