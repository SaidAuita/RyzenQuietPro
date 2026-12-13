using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace RyzenQuietPro
{
    /// <summary>
    /// Router-style Network Traffic Analyzer panel showing live interface throughput,
    /// area speed chart, rolling-window donut distribution, and per-process download/upload speeds.
    /// </summary>
    public sealed class NetworkTrafficPanel : Panel
    {
        private readonly HardwareMonitor _hardware;
        private readonly AppSettings _settings;
        private readonly ToolTip _toolTip;
        private readonly Action _onEnableEtwRequested;

        private float _uiScale = 1.0f;
        private int _hoveredRowIndex = -1;
        private int _lastTooltipRowIndex = -2;

        // Interactive hit rectangles (computed during Paint)
        private Rectangle _rectUnitToggle;
        private Rectangle _rectSortToggle;
        private Rectangle _rectWindowToggle;
        private Rectangle _rectResetBtn;
        private Rectangle _rectEnableEtwBtn;
        private readonly List<(Rectangle Rect, int ProcessIndex)> _rowHitRects = new();
        private readonly List<(float StartAngle, float SweepAngle, int ProcessIndex, RectangleF DonutRect)> _sliceHits = new();

        public float UiScale
        {
            get => _uiScale;
            set => _uiScale = Math.Max(0.6f, value);
        }

        public NetworkTrafficPanel(
            HardwareMonitor hardware,
            AppSettings settings,
            ToolTip toolTip,
            Action onEnableEtwRequested)
        {
            _hardware = hardware;
            _settings = settings;
            _toolTip = toolTip;
            _onEnableEtwRequested = onEnableEtwRequested;

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            this.BackColor = Color.FromArgb(22, 22, 26);

            this.MouseMove += OnPanelMouseMove;
            this.MouseLeave += (s, e) =>
            {
                if (_hoveredRowIndex != -1)
                {
                    _hoveredRowIndex = -1;
                    _lastTooltipRowIndex = -2;
                    _toolTip.SetToolTip(this, null);
                    this.Invalidate();
                }
                this.Cursor = Cursors.Default;
            };
            this.MouseClick += OnPanelMouseClick;
        }

        private void OnPanelMouseMove(object? sender, MouseEventArgs e)
        {
            bool onControl = _rectUnitToggle.Contains(e.Location) ||
                             _rectSortToggle.Contains(e.Location) ||
                             _rectWindowToggle.Contains(e.Location) ||
                             _rectResetBtn.Contains(e.Location) ||
                             (!_rectEnableEtwBtn.IsEmpty && _rectEnableEtwBtn.Contains(e.Location));

            int newHover = -1;
            foreach (var r in _rowHitRects)
            {
                if (r.Rect.Contains(e.Location))
                {
                    newHover = r.ProcessIndex;
                    break;
                }
            }

            if (newHover == -1 && _sliceHits.Count > 0)
            {
                var first = _sliceHits[0];
                var rc = first.DonutRect;
                float cx = rc.X + rc.Width / 2f;
                float cy = rc.Y + rc.Height / 2f;
                float dx = e.X - cx;
                float dy = e.Y - cy;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                float outerR = rc.Width / 2f;
                float innerR = outerR * 0.48f;
                if (dist >= innerR && dist <= outerR)
                {
                    float angle = (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI);
                    if (angle < 0) angle += 360f;
                    // Our pie starts at -90 deg (top)
                    float relAngle = (angle + 90f) % 360f;
                    foreach (var s in _sliceHits)
                    {
                        float start = (s.StartAngle + 90f) % 360f;
                        if (start < 0) start += 360f;
                        if (relAngle >= start && relAngle <= start + s.SweepAngle)
                        {
                            newHover = s.ProcessIndex;
                            break;
                        }
                    }
                }
            }

            this.Cursor = onControl ? Cursors.Hand : Cursors.Default;

            if (newHover != _hoveredRowIndex)
            {
                _hoveredRowIndex = newHover;
                this.Invalidate();
            }

            if (_hoveredRowIndex != _lastTooltipRowIndex)
            {
                _lastTooltipRowIndex = _hoveredRowIndex;
                UpdateProcessTooltip(_hoveredRowIndex);
            }
        }

        private void UpdateProcessTooltip(int idx)
        {
            var procs = _hardware.Network.DisplayProcesses;
            if (idx < 0 || idx >= procs.Count)
            {
                _toolTip.SetToolTip(this, null);
                return;
            }

            var p = procs[idx];
            string dlSpeed = $"{NetworkMonitor.FormatSpeed(p.DownloadBytesPerSec, false)} ({NetworkMonitor.FormatSpeed(p.DownloadBytesPerSec, true)})";
            string ulSpeed = $"{NetworkMonitor.FormatSpeed(p.UploadBytesPerSec, false)} ({NetworkMonitor.FormatSpeed(p.UploadBytesPerSec, true)})";
            string winDl = NetworkMonitor.FormatBytesShort(p.WindowDownloadBytes);
            string winUl = NetworkMonitor.FormatBytesShort(p.WindowUploadBytes);
            string conns = string.Format(Loc.Get("NetConnectionsCount"), p.ConnectionCount, p.TcpConnections, p.UdpEndpoints);

            string title = p.IsOtherBucket
                ? p.FriendlyName
                : (string.IsNullOrEmpty(p.ExeName) || p.FriendlyName.Equals(p.ExeName, StringComparison.OrdinalIgnoreCase)
                    ? p.FriendlyName
                    : $"{p.FriendlyName} ({p.ExeName})");

            string tip = $"{title}\n↓ {dlSpeed} · {winDl}\n↑ {ulSpeed} · {winUl}\n{conns}";
            if (!p.IsOtherBucket && !string.IsNullOrEmpty(p.ExePath))
            {
                tip += $"\n{p.ExePath}";
            }
            _toolTip.SetToolTip(this, tip);
        }

        private void OnPanelMouseClick(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            if (_rectUnitToggle.Contains(e.Location))
            {
                _settings.NetworkShowMbps = !_settings.NetworkShowMbps;
                _settings.Save();
                this.Invalidate();
            }
            else if (_rectSortToggle.Contains(e.Location))
            {
                _settings.NetworkSortMode = _settings.NetworkSortMode == 0 ? 1 : 0;
                _hardware.Network.SortMode = _settings.NetworkSortMode;
                _settings.Save();
                _hardware.Network.Sample();
                this.Invalidate();
            }
            else if (_rectWindowToggle.Contains(e.Location))
            {
                int[] windows = { 1, 3, 5, 15 };
                int curIdx = Array.IndexOf(windows, _settings.NetworkWindowMinutes);
                int nextWin = windows[(curIdx + 1) % windows.Length];
                _settings.NetworkWindowMinutes = nextWin;
                _hardware.Network.WindowMinutes = nextWin;
                _settings.Save();
                _hardware.Network.Sample();
                this.Invalidate();
            }
            else if (_rectResetBtn.Contains(e.Location))
            {
                _hardware.Network.ResetHistory();
                this.Invalidate();
            }
            else if (!_rectEnableEtwBtn.IsEmpty && _rectEnableEtwBtn.Contains(e.Location))
            {
                _onEnableEtwRequested?.Invoke();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            _rowHitRects.Clear();
            _sliceHits.Clear();
            _rectEnableEtwBtn = Rectangle.Empty;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;
            if (w < 60 || h < 60) return;

            float s = _uiScale;
            int gap = (int)Math.Round(8 * s);
            bool sideBySide = w >= (int)Math.Round(610 * s);

            Rectangle rectInternet;
            Rectangle rectTraffic;

            if (sideBySide)
            {
                int leftW = (int)Math.Round((w - gap) * 0.44);
                int rightW = w - gap - leftW;
                rectInternet = new Rectangle(0, 0, leftW, h);
                rectTraffic = new Rectangle(leftW + gap, 0, rightW, h);
            }
            else
            {
                int minTopH = (int)Math.Round(148 * s);
                int maxTopH = (int)Math.Round(186 * s);
                int topH = Math.Clamp((int)Math.Round(h * 0.37), minTopH, Math.Max(minTopH, Math.Min(maxTopH, h - (int)Math.Round(160 * s))));
                rectInternet = new Rectangle(0, 0, w, topH);
                rectTraffic = new Rectangle(0, topH + gap, w, Math.Max(80, h - topH - gap));
            }

            DrawInternetCard(g, rectInternet, s);
            DrawTrafficMonitorCard(g, rectTraffic, s);
        }

        private void DrawCardFrame(Graphics g, Rectangle rect)
        {
            using var bgBrush = new SolidBrush(Color.FromArgb(18, 20, 26));
            using var borderPen = new Pen(Color.FromArgb(38, 42, 54), 1f);
            using var path = CreateRoundedRect(rect.X, rect.Y, rect.Width - 1, rect.Height - 1, 6);
            g.FillPath(bgBrush, path);
            g.DrawPath(borderPen, path);
        }

        private void DrawInternetCard(Graphics g, Rectangle rect, float s)
        {
            DrawCardFrame(g, rect);
            var net = _hardware.Network;
            int pad = (int)Math.Round(10 * s);
            int innerW = rect.Width - pad * 2;
            int curY = rect.Y + (int)Math.Round(8 * s);

            using var fontTitle = new Font("Segoe UI", (float)Math.Max(6.0, Math.Round(8.5f * s, 1)), FontStyle.Bold);
            using var fontAdapter = new Font("Segoe UI", (float)Math.Max(6.0, Math.Round(9.0f * s, 1)), FontStyle.Bold);
            using var fontSub = new Font("Segoe UI", (float)Math.Max(5.2, Math.Round(7.4f * s, 1)));
            using var fontPill = new Font("Segoe UI", (float)Math.Max(5.0, Math.Round(7.2f * s, 1)), FontStyle.Bold);
            using var fontSpeed = new Font("Segoe UI", (float)Math.Max(5.8, Math.Round(8.5f * s, 1)), FontStyle.Bold);

            // Row 1: Title "ИНТЕРНЕТ" + Unit Toggle Pill [МБ/с | Мбит/с]
            int titleRowH = Math.Max((int)Math.Round(20 * s), (int)Math.Ceiling(fontTitle.GetHeight(g)) + 2);
            using (var titleBrush = new SolidBrush(Color.FromArgb(200, 210, 225)))
            using (var sfTitle = new StringFormat { LineAlignment = StringAlignment.Center })
            {
                g.DrawString(Loc.Get("NetCardInternet"), fontTitle, titleBrush, new RectangleF(rect.X + pad, curY, innerW - 60 * s, titleRowH), sfTitle);
            }

            string unitText = _settings.NetworkShowMbps ? Loc.Get("NetUnit_Mbps") : Loc.Get("NetUnit_MBs");
            int pillW = (int)Math.Round(54 * s);
            int pillH = (int)Math.Round(18 * s);
            _rectUnitToggle = new Rectangle(rect.Right - pad - pillW, curY + (titleRowH - pillH) / 2, pillW, pillH);
            DrawInteractivePill(g, _rectUnitToggle, unitText, fontPill, Color.FromArgb(56, 189, 248), Color.FromArgb(26, 36, 52));
            curY += titleRowH + (int)Math.Round(2 * s);

            // Row 2: Adapter Name + Live Download/Upload Speeds
            string adapterText = net.AdapterName;
            string speedDl = $"↓ {NetworkMonitor.FormatSpeed(net.CurrentDownloadBytesPerSec, _settings.NetworkShowMbps)}";
            string speedUl = $"↑ {NetworkMonitor.FormatSpeed(net.CurrentUploadBytesPerSec, _settings.NetworkShowMbps)}";

            SizeF ulSize = g.MeasureString(speedUl, fontSpeed);
            SizeF dlSize = g.MeasureString(speedDl, fontSpeed);
            int speedsTotalW = (int)Math.Ceiling(dlSize.Width + ulSize.Width + 10 * s);
            int adapterRowH = Math.Max((int)Math.Round(20 * s), (int)Math.Ceiling(Math.Max(fontAdapter.GetHeight(g), fontSpeed.GetHeight(g))) + 2);

            var nameRect = new RectangleF(rect.X + pad, curY, Math.Max(60, innerW - speedsTotalW - 6), adapterRowH);
            using (var adapterBrush = new SolidBrush(Color.FromArgb(238, 242, 248)))
            using (var sf = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            {
                g.DrawString(adapterText, fontAdapter, adapterBrush, nameRect, sf);
            }

            float ulX = rect.Right - pad - ulSize.Width;
            float dlX = ulX - dlSize.Width - (int)Math.Round(8 * s);
            float spdY = curY + (adapterRowH - ulSize.Height) / 2f;
            using (var dlBrush = new SolidBrush(Color.FromArgb(56, 189, 248)))
            using (var ulBrush = new SolidBrush(Color.FromArgb(52, 211, 153)))
            {
                g.DrawString(speedDl, fontSpeed, dlBrush, dlX, spdY);
                g.DrawString(speedUl, fontSpeed, ulBrush, ulX, spdY);
            }
            curY += adapterRowH + (int)Math.Round(3 * s);

            // Row 3: Status Badge (green pill like router) + Adapter Description / IP
            string linkStr = NetworkMonitor.FormatLinkSpeed(net.AdapterLinkSpeedBps);
            string durStr = FormatDuration(net.ConnectedDuration);
            string statusLabel = net.IsConnected
                ? $"● {Loc.Get("NetConnected")}" + (!string.IsNullOrEmpty(durStr) ? $"  {durStr}" : "")
                : $"● {Loc.Get("NetDisconnected")}";

            SizeF stSize = g.MeasureString(statusLabel, fontPill);
            int stW = Math.Min(innerW, (int)Math.Ceiling(stSize.Width + 12 * s));
            int stH = (int)Math.Round(17 * s);
            var stRect = new Rectangle(rect.X + pad, curY, stW, stH);
            Color stTextCol = net.IsConnected ? Color.FromArgb(52, 211, 153) : Color.FromArgb(248, 113, 113);
            Color stBgCol = net.IsConnected ? Color.FromArgb(18, 48, 38) : Color.FromArgb(48, 22, 26);
            using (var stBg = new SolidBrush(stBgCol))
            using (var stPath = CreateRoundedRect(stRect.X, stRect.Y, stRect.Width, stRect.Height, 4))
            using (var stBrush = new SolidBrush(stTextCol))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(stBg, stPath);
                g.DrawString(statusLabel, fontPill, stBrush, stRect, sf);
            }

            // Right of status pill: IP / Link speed
            string meta = string.Join(" · ", new[] { net.AdapterIpAddress, linkStr }.Where(x => !string.IsNullOrEmpty(x)));
            if (!string.IsNullOrEmpty(meta) && stW + 8 < innerW)
            {
                var metaRect = new RectangleF(stRect.Right + 8 * s, curY, Math.Max(10, rect.Right - pad - (stRect.Right + 8 * s)), stH);
                using var metaBrush = new SolidBrush(Color.FromArgb(135, 145, 165));
                using var sf = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
                g.DrawString(meta, fontSub, metaBrush, metaRect, sf);
            }

            curY += stH + (int)Math.Round(8 * s);

            // Row 4: Area Speed Graph (Download blue area + Upload emerald line)
            int chartH = Math.Max(32, rect.Bottom - pad - curY);
            var chartRect = new Rectangle(rect.X + pad, curY, innerW, chartH);
            DrawInternetAreaChart(g, chartRect, s);
        }

        private void DrawInternetAreaChart(Graphics g, Rectangle chartRect, float s)
        {
            var rxHist = _hardware.Network.RxHistory;
            var txHist = _hardware.Network.TxHistory;
            if (rxHist.Count < 2) return;

            float peakBps = 0f;
            for (int i = 0; i < rxHist.Count; i++)
            {
                if (rxHist[i] > peakBps) peakBps = rxHist[i];
                if (i < txHist.Count && txHist[i] > peakBps) peakBps = txHist[i];
            }

            double ceilingBps = ComputeNiceCeilingBps(peakBps, _settings.NetworkShowMbps);
            string ceilingLabel = NetworkMonitor.FormatSpeed(ceilingBps, _settings.NetworkShowMbps);

            using var fontScale = new Font("Segoe UI", (float)Math.Max(5.0, Math.Round(7.0f * s, 1)));
            SizeF lblSize = g.MeasureString(ceilingLabel, fontScale);

            int topLineY = chartRect.Y + (int)Math.Round(lblSize.Height / 2f) + 2;
            int bottomY = chartRect.Bottom - 1;
            int plotH = Math.Max(12, bottomY - topLineY);

            // Dotted ceiling line + label on right (just like router screenshot: "200 Мбит/с")
            int labelPad = (int)Math.Round(4 * s);
            int lineRight = (int)(chartRect.Right - lblSize.Width - labelPad);
            if (lineRight > chartRect.X + 20)
            {
                using var dashPen = new Pen(Color.FromArgb(75, 110, 130, 155), 1f) { DashStyle = DashStyle.Dot };
                g.DrawLine(dashPen, chartRect.X, topLineY, lineRight, topLineY);
            }
            using (var scaleBrush = new SolidBrush(Color.FromArgb(148, 163, 184)))
            {
                g.DrawString(ceilingLabel, fontScale, scaleBrush, chartRect.Right - lblSize.Width, chartRect.Y);
            }

            // Mid dotted line (50%)
            int midY = topLineY + plotH / 2;
            using (var midPen = new Pen(Color.FromArgb(35, 100, 116, 139), 1f) { DashStyle = DashStyle.Dot })
            {
                g.DrawLine(midPen, chartRect.X, midY, chartRect.Right, midY);
            }

            // Bottom baseline
            using (var basePen = new Pen(Color.FromArgb(45, 55, 72), 1f))
            {
                g.DrawLine(basePen, chartRect.X, bottomY, chartRect.Right, bottomY);
            }

            // Plot Download Area + Line
            PlotAreaSeries(g, chartRect, topLineY, bottomY, plotH, rxHist, ceilingBps,
                Color.FromArgb(56, 189, 248), Color.FromArgb(88, 56, 189, 248), Color.FromArgb(12, 56, 189, 248));

            // Plot Upload Line (subtle emerald)
            PlotAreaSeries(g, chartRect, topLineY, bottomY, plotH, txHist, ceilingBps,
                Color.FromArgb(52, 211, 153), Color.FromArgb(35, 52, 211, 153), Color.FromArgb(4, 52, 211, 153));
        }

        private static void PlotAreaSeries(
            Graphics g,
            Rectangle chartRect,
            int topY,
            int bottomY,
            int plotH,
            IReadOnlyList<float> data,
            double ceilingBps,
            Color lineColor,
            Color fillTop,
            Color fillBottom)
        {
            if (data.Count < 2 || ceilingBps <= 0) return;

            var pts = new PointF[data.Count];
            for (int i = 0; i < data.Count; i++)
            {
                float x = chartRect.X + (float)i / (data.Count - 1) * chartRect.Width;
                float norm = (float)Math.Clamp(data[i] / ceilingBps, 0.0, 1.0);
                float y = bottomY - norm * plotH;
                pts[i] = new PointF(x, y);
            }

            using var areaPath = new GraphicsPath();
            areaPath.AddLine(chartRect.X, bottomY, pts[0].X, pts[0].Y);
            areaPath.AddLines(pts);
            areaPath.AddLine(pts[^1].X, pts[^1].Y, chartRect.Right, bottomY);
            areaPath.CloseFigure();

            using (var gradBrush = new LinearGradientBrush(
                new Rectangle(chartRect.X, topY, Math.Max(1, chartRect.Width), Math.Max(1, plotH + 2)),
                fillTop, fillBottom, LinearGradientMode.Vertical))
            {
                g.FillPath(gradBrush, areaPath);
            }

            using var linePen = new Pen(lineColor, 1.6f);
            g.DrawLines(linePen, pts);
        }

        private static double ComputeNiceCeilingBps(double peakBps, bool showMbps)
        {
            if (showMbps)
            {
                double peakMbps = peakBps * 8.0 / 1_000_000.0;
                double[] stepsMbps = { 1, 2, 5, 10, 20, 50, 100, 200, 300, 500, 1000, 2500, 5000, 10000 };
                foreach (double st in stepsMbps)
                {
                    if (peakMbps <= st * 0.85) return st * 1_000_000.0 / 8.0;
                }
                return Math.Max(peakBps * 1.2, 1000.0 * 1_000_000.0 / 8.0);
            }
            else
            {
                double peakMbs = peakBps / (1024.0 * 1024.0);
                double[] stepsMbs = { 0.25, 0.5, 1, 2, 5, 10, 25, 50, 100, 150, 300, 500, 1000 };
                foreach (double st in stepsMbs)
                {
                    if (peakMbs <= st * 0.85) return st * 1024.0 * 1024.0;
                }
                return Math.Max(peakBps * 1.2, 100.0 * 1024.0 * 1024.0);
            }
        }

        private void DrawTrafficMonitorCard(Graphics g, Rectangle rect, float s)
        {
            DrawCardFrame(g, rect);
            var net = _hardware.Network;
            int pad = (int)Math.Round(10 * s);
            int innerW = rect.Width - pad * 2;
            int curY = rect.Y + (int)Math.Round(8 * s);

            using var fontTitle = new Font("Segoe UI", (float)Math.Max(6.0, Math.Round(8.5f * s, 1)), FontStyle.Bold);
            using var fontPill = new Font("Segoe UI", (float)Math.Max(5.0, Math.Round(7.1f * s, 1)), FontStyle.Bold);
            using var fontSummaryLbl = new Font("Segoe UI", (float)Math.Max(5.2, Math.Round(7.5f * s, 1)));
            using var fontSummaryVal = new Font("Segoe UI", (float)Math.Max(5.8, Math.Round(8.5f * s, 1)), FontStyle.Bold);

            // Header row: "МОНИТОР ТРАФИКА" + [⚡ Скорость] [3 мин ▾] [↺]
            using (var titleBrush = new SolidBrush(Color.FromArgb(200, 210, 225)))
            {
                g.DrawString(Loc.Get("NetCardTraffic"), fontTitle, titleBrush, rect.X + pad, curY);
            }

            int pillH = (int)Math.Round(18 * s);
            int resetW = (int)Math.Round(22 * s);
            _rectResetBtn = new Rectangle(rect.Right - pad - resetW, curY - 1, resetW, pillH);
            DrawInteractivePill(g, _rectResetBtn, "↺", fontPill, Color.FromArgb(148, 163, 184), Color.FromArgb(26, 30, 42));

            int winW = (int)Math.Round(52 * s);
            _rectWindowToggle = new Rectangle(_rectResetBtn.Left - (int)Math.Round(4 * s) - winW, curY - 1, winW, pillH);
            string winText = string.Format(Loc.Get("NetWindowMin"), _settings.NetworkWindowMinutes);
            DrawInteractivePill(g, _rectWindowToggle, winText, fontPill, Color.FromArgb(56, 189, 248), Color.FromArgb(26, 36, 52));

            int sortW = (int)Math.Round(66 * s);
            _rectSortToggle = new Rectangle(_rectWindowToggle.Left - (int)Math.Round(4 * s) - sortW, curY - 1, sortW, pillH);
            string sortText = _settings.NetworkSortMode == 0 ? ("⚡ " + Loc.Get("NetSortSpeed")) : ("📊 " + Loc.Get("NetSortTotal"));
            DrawInteractivePill(g, _rectSortToggle, sortText, fontPill, Color.FromArgb(168, 85, 247), Color.FromArgb(34, 26, 48));

            curY += (int)Math.Round(23 * s);

            // If ETW is not active (non-admin & no FanService), show compact 1-click activation bar
            if (net.TrackingMode == NetworkTrackingMode.ConnectionsOnly)
            {
                int bannerH = (int)Math.Round(24 * s);
                var bannerRect = new Rectangle(rect.X + pad, curY, innerW, bannerH);
                using (var bBrush = new SolidBrush(Color.FromArgb(36, 30, 22)))
                using (var bPen = new Pen(Color.FromArgb(120, 82, 32), 1f))
                using (var bPath = CreateRoundedRect(bannerRect.X, bannerRect.Y, bannerRect.Width, bannerRect.Height, 4))
                {
                    g.FillPath(bBrush, bPath);
                    g.DrawPath(bPen, bPath);
                }

                int btnW = Math.Min((int)Math.Round(185 * s), innerW - (int)Math.Round(8 * s));
                _rectEnableEtwBtn = new Rectangle(bannerRect.Right - btnW - (int)Math.Round(4 * s), curY + (int)Math.Round(3 * s), btnW, bannerH - (int)Math.Round(6 * s));
                DrawInteractivePill(g, _rectEnableEtwBtn, "🔓 " + Loc.Get("NetEnableEtwBtn"), fontPill, Color.FromArgb(250, 204, 21), Color.FromArgb(52, 40, 20));

                int hintW = _rectEnableEtwBtn.Left - bannerRect.X - (int)Math.Round(8 * s);
                if (hintW > 45)
                {
                    using var hBrush = new SolidBrush(Color.FromArgb(215, 185, 120));
                    using var sf = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
                    g.DrawString(Loc.Get("NetEnableEtwHint"), fontSummaryLbl, hBrush, new RectangleF(bannerRect.X + 6 * s, curY, hintW, bannerH), sf);
                }

                curY += bannerH + (int)Math.Round(6 * s);
            }

            int remainH = rect.Bottom - pad - curY;
            if (remainH < 40) return;

            bool wideCard = rect.Width >= (int)Math.Round(450 * s);
            if (wideCard)
            {
                // Side-by-side inside Traffic card (Donut + Summary on left, Process List on right — matching router layout!)
                int leftColW = (int)Math.Round(Math.Clamp(rect.Width * 0.36, 120 * s, 175 * s));
                int donutSize = (int)Math.Round(Math.Min(leftColW - 14 * s, Math.Max(64 * s, remainH - 46 * s)));
                var donutRect = new RectangleF(rect.X + pad + (leftColW - donutSize) / 2f, curY + (int)Math.Round(2 * s), donutSize, donutSize);

                DrawDonutChart(g, donutRect);

                // Total traffic summary centered below donut
                int sumY = (int)Math.Round(donutRect.Bottom + 8 * s);
                DrawWindowSummary(g, new Rectangle(rect.X + pad, sumY, leftColW, Math.Max(28, rect.Bottom - pad - sumY)), s, centered: true, fontSummaryLbl, fontSummaryVal);

                int listX = rect.X + pad + leftColW + (int)Math.Round(10 * s);
                int listW = rect.Right - pad - listX;
                DrawProcessList(g, new Rectangle(listX, curY, listW, remainH), s);
            }
            else
            {
                // Compact stacked layout for 420px HUD:
                // Top row: Donut (left) + Window total summary (right)
                int topSummaryH = (int)Math.Round(Math.Clamp(remainH * 0.36, 72 * s, 96 * s));
                int donutSize = Math.Max(48, topSummaryH - (int)Math.Round(4 * s));
                var donutRect = new RectangleF(rect.X + pad + (int)Math.Round(4 * s), curY + (topSummaryH - donutSize) / 2f, donutSize, donutSize);

                DrawDonutChart(g, donutRect);

                int sumX = (int)Math.Round(donutRect.Right + 14 * s);
                int sumW = Math.Max(60, rect.Right - pad - sumX);
                DrawWindowSummary(g, new Rectangle(sumX, curY + (int)Math.Round(6 * s), sumW, topSummaryH - (int)Math.Round(6 * s)), s, centered: false, fontSummaryLbl, fontSummaryVal);

                curY += topSummaryH + (int)Math.Round(6 * s);

                // Divider line
                using (var divPen = new Pen(Color.FromArgb(32, 36, 48), 1f))
                {
                    g.DrawLine(divPen, rect.X + pad, curY - 3, rect.Right - pad, curY - 3);
                }

                // Full-width Process List below
                int listH = Math.Max(30, rect.Bottom - pad - curY);
                DrawProcessList(g, new Rectangle(rect.X + pad, curY, innerW, listH), s);
            }
        }

        private void DrawWindowSummary(Graphics g, Rectangle area, float s, bool centered, Font fontLbl, Font fontVal)
        {
            var net = _hardware.Network;
            string winTitle = string.Format(Loc.Get("NetTotalTrafficWindow"), _settings.NetworkWindowMinutes);
            string dlTot = $"↓ {NetworkMonitor.FormatBytesShort(net.TotalWindowDownloadBytes)}";
            string ulTot = $"↑ {NetworkMonitor.FormatBytesShort(net.TotalWindowUploadBytes)}";

            var sf = new StringFormat
            {
                Alignment = centered ? StringAlignment.Center : StringAlignment.Near,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };

            using var lblBrush = new SolidBrush(Color.FromArgb(148, 163, 184));
            g.DrawString(winTitle, fontLbl, lblBrush, new RectangleF(area.X, area.Y, area.Width, 18 * s), sf);

            int valY = area.Y + (int)Math.Round(18 * s);
            using var dlBrush = new SolidBrush(Color.FromArgb(226, 232, 240));
            using var ulBrush = new SolidBrush(Color.FromArgb(148, 163, 184));

            if (centered)
            {
                g.DrawString($"{dlTot}   {ulTot}", fontVal, dlBrush, new RectangleF(area.X, valY, area.Width, 20 * s), sf);
            }
            else
            {
                g.DrawString(dlTot, fontVal, dlBrush, area.X, valY);
                SizeF dlW = g.MeasureString(dlTot, fontVal);
                g.DrawString(ulTot, fontVal, ulBrush, area.X + dlW.Width + 10 * s, valY);

                // Also show live interface / active downloaders count on 3rd line in stacked mode
                string liveLine = $"⚡ ↓ {NetworkMonitor.FormatSpeed(net.CurrentDownloadBytesPerSec, _settings.NetworkShowMbps)}   ↑ {NetworkMonitor.FormatSpeed(net.CurrentUploadBytesPerSec, _settings.NetworkShowMbps)}";
                using var liveBrush = new SolidBrush(Color.FromArgb(56, 189, 248));
                g.DrawString(liveLine, fontLbl, liveBrush, new RectangleF(area.X, valY + 20 * s, area.Width, 18 * s), sf);
            }
        }

        private void DrawDonutChart(Graphics g, RectangleF donutRect)
        {
            var slices = _hardware.Network.DonutSlices;
            long total = 0;
            foreach (var sl in slices) total += sl.WindowTotalBytes;

            if (slices.Count == 0 || total <= 0)
            {
                // Empty placeholder ring
                using var emptyPen = new Pen(Color.FromArgb(42, 48, 64), donutRect.Width * 0.24f);
                float inset = donutRect.Width * 0.14f;
                g.DrawEllipse(emptyPen, donutRect.X + inset, donutRect.Y + inset, donutRect.Width - inset * 2, donutRect.Height - inset * 2);
                return;
            }

            float startAngle = -90f;
            var displayProcs = _hardware.Network.DisplayProcesses;

            for (int i = 0; i < slices.Count; i++)
            {
                var sl = slices[i];
                float sweep = (float)(sl.WindowTotalBytes * 360.0 / total);
                if (sweep < 1.2f && slices.Count > 1) sweep = 1.2f;

                int procIdx = -1;
                for (int j = 0; j < displayProcs.Count; j++)
                {
                    if (displayProcs[j].ExeName.Equals(sl.ExeName, StringComparison.OrdinalIgnoreCase))
                    {
                        procIdx = j;
                        break;
                    }
                }

                bool isHovered = procIdx >= 0 && procIdx == _hoveredRowIndex;
                RectangleF drawRect = donutRect;
                if (isHovered)
                {
                    drawRect.Inflate(2.5f, 2.5f);
                }

                Color c = isHovered ? ControlPaint.Light(sl.SliceColor, 0.2f) : sl.SliceColor;
                using (var brush = new SolidBrush(c))
                {
                    g.FillPie(brush, drawRect.X, drawRect.Y, drawRect.Width, drawRect.Height, startAngle, sweep);
                }

                _sliceHits.Add((startAngle, sweep, procIdx, donutRect));
                startAngle += sweep;
            }

            // Inner hole cutout
            float holeScale = 0.48f;
            float holeW = donutRect.Width * holeScale;
            float holeH = donutRect.Height * holeScale;
            float holeX = donutRect.X + (donutRect.Width - holeW) / 2f;
            float holeY = donutRect.Y + (donutRect.Height - holeH) / 2f;
            using var holeBrush = new SolidBrush(Color.FromArgb(18, 20, 26));
            g.FillEllipse(holeBrush, holeX, holeY, holeW, holeH);
        }

        private void DrawProcessList(Graphics g, Rectangle area, float s)
        {
            var procs = _hardware.Network.DisplayProcesses;
            if (procs.Count == 0)
            {
                using var emptyFont = new Font("Segoe UI", (float)Math.Max(5.2, Math.Round(8.0f * s, 1)), FontStyle.Italic);
                using var emptyBrush = new SolidBrush(Color.FromArgb(130, 140, 160));
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(Loc.Get("NetNoActivity"), emptyFont, emptyBrush, area, sf);
                return;
            }

            int maxRows = Math.Min(6, procs.Count);
            int rowH = Math.Clamp(area.Height / Math.Max(maxRows, 1), (int)Math.Round(20 * s), (int)Math.Round(28 * s));
            int visibleRows = Math.Min(procs.Count, Math.Max(1, area.Height / rowH));

            float fontSz = (float)Math.Max(5.2, Math.Round(7.8f * s, 1));
            using var fontName = new Font("Segoe UI", fontSz);
            using var fontSpeed = new Font("Segoe UI", fontSz, FontStyle.Bold);
            using var fontVol = new Font("Segoe UI", (float)Math.Max(4.8, Math.Round(7.2f * s, 1)));
            using var fontBadge = new Font("Segoe UI", (float)Math.Max(4.6, Math.Round(6.8f * s, 1)), FontStyle.Bold);

            using var brushName = new SolidBrush(Color.FromArgb(226, 232, 240));
            using var brushActiveDl = new SolidBrush(Color.FromArgb(56, 189, 248));
            using var brushActiveUl = new SolidBrush(Color.FromArgb(52, 211, 153));
            using var brushMuted = new SolidBrush(Color.FromArgb(148, 163, 184));
            using var dividerPen = new Pen(Color.FromArgb(28, 32, 44), 1f);

            int sqSize = Math.Max(6, (int)Math.Round(8 * s));
            int iconSize = Math.Max(10, (int)Math.Round(15 * s));
            int badgeD = Math.Max(14, (int)Math.Round(17 * s));
            bool showSpeeds = _hardware.Network.TrackingMode != NetworkTrackingMode.ConnectionsOnly;

            // Pre-measure widest speed & volume labels so numbers never truncate prematurely
            int measuredVolW = (int)Math.Round(96 * s);
            int measuredSpdW = (int)Math.Round(60 * s);
            if (showSpeeds)
            {
                for (int i = 0; i < visibleRows; i++)
                {
                    var pr = procs[i];
                    string vStr = $"↓{NetworkMonitor.FormatBytesShort(pr.WindowDownloadBytes)} ↑{NetworkMonitor.FormatBytesShort(pr.WindowUploadBytes)}";
                    int vw = (int)Math.Ceiling(g.MeasureString(vStr, fontVol).Width) + 2;
                    if (vw > measuredVolW) measuredVolW = vw;

                    string sStr = pr.DownloadBytesPerSec >= 1024
                        ? $"↓ {NetworkMonitor.FormatSpeed(pr.DownloadBytesPerSec, _settings.NetworkShowMbps)}"
                        : (pr.UploadBytesPerSec >= 1024
                            ? $"↑ {NetworkMonitor.FormatSpeed(pr.UploadBytesPerSec, _settings.NetworkShowMbps)}"
                            : "0 " + (_settings.NetworkShowMbps ? Loc.Get("NetUnit_Kbps") : Loc.Get("NetUnit_KBs")));
                    int sw = (int)Math.Ceiling(g.MeasureString(sStr, fontSpeed).Width) + 2;
                    if (sw > measuredSpdW) measuredSpdW = sw;
                }
                int maxStatsBudget = Math.Max(120, area.Width - badgeD - iconSize - sqSize - (int)Math.Round(95 * s));
                if (measuredVolW + measuredSpdW > maxStatsBudget)
                {
                    measuredVolW = Math.Max((int)Math.Round(84 * s), (int)(maxStatsBudget * 0.62));
                    measuredSpdW = Math.Max((int)Math.Round(52 * s), maxStatsBudget - measuredVolW);
                }
            }

            for (int i = 0; i < visibleRows; i++)
            {
                var proc = procs[i];
                int y = area.Y + i * rowH;
                var rowRect = new Rectangle(area.X, y, area.Width, rowH);
                _rowHitRects.Add((rowRect, i));

                if (i == _hoveredRowIndex)
                {
                    using var hoverBrush = new SolidBrush(Color.FromArgb(30, 36, 52));
                    g.FillRectangle(hoverBrush, rowRect);
                }

                // 1. Colored slice square
                using (var sqBrush = new SolidBrush(proc.SliceColor))
                using (var sqPath = CreateRoundedRect(area.X + 2, y + (rowH - sqSize) / 2f, sqSize, sqSize, 2))
                {
                    g.FillPath(sqBrush, sqPath);
                }

                int curX = area.X + sqSize + (int)Math.Round(7 * s);

                // 2. App icon
                if (proc.Icon != null)
                {
                    g.DrawImage(proc.Icon, curX, y + (rowH - iconSize) / 2, iconSize, iconSize);
                    curX += iconSize + (int)Math.Round(5 * s);
                }
                else if (proc.IsOtherBucket)
                {
                    curX += (int)Math.Round(2 * s);
                }

                // 3. Connection count badge on far right: "(6)" in blue circle like router screenshot
                int rightX = area.Right - badgeD - 2;
                var badgeRect = new Rectangle(rightX, y + (rowH - badgeD) / 2, badgeD, badgeD);
                if (proc.ConnectionCount > 0)
                {
                    using var badgePen = new Pen(Color.FromArgb(56, 189, 248), 1.1f);
                    using var badgeBrush = new SolidBrush(Color.FromArgb(56, 189, 248));
                    using var bsf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawEllipse(badgePen, badgeRect);
                    g.DrawString(proc.ConnectionCount > 99 ? "99+" : proc.ConnectionCount.ToString(), fontBadge, badgeBrush, badgeRect, bsf);
                }
                else
                {
                    using var dashBrush = new SolidBrush(Color.FromArgb(100, 110, 130));
                    using var bsf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("—", fontBadge, dashBrush, badgeRect, bsf);
                }

                int statsRight = rightX - (int)Math.Round(6 * s);

                if (showSpeeds)
                {
                    // Right columns: [↓ speed] [↓ vol ↑ vol]
                    int volW = measuredVolW;
                    int spdW = measuredSpdW;

                    int volX = statsRight - volW;
                    int spdX = volX - spdW - (int)Math.Round(4 * s);

                    string volStr = $"↓{NetworkMonitor.FormatBytesShort(proc.WindowDownloadBytes)} ↑{NetworkMonitor.FormatBytesShort(proc.WindowUploadBytes)}";
                    var volRect = new RectangleF(volX, y, volW, rowH);
                    using (var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                    {
                        g.DrawString(volStr, fontVol, brushMuted, volRect, sfRight);
                    }

                    bool isDlActive = proc.DownloadBytesPerSec >= 1024;
                    bool isUlActive = proc.UploadBytesPerSec >= 1024;
                    string spdStr;
                    Brush spdBrush;
                    if (isDlActive)
                    {
                        spdStr = $"↓ {NetworkMonitor.FormatSpeed(proc.DownloadBytesPerSec, _settings.NetworkShowMbps)}";
                        spdBrush = brushActiveDl;
                    }
                    else if (isUlActive)
                    {
                        spdStr = $"↑ {NetworkMonitor.FormatSpeed(proc.UploadBytesPerSec, _settings.NetworkShowMbps)}";
                        spdBrush = brushActiveUl;
                    }
                    else
                    {
                        spdStr = "0 " + (_settings.NetworkShowMbps ? Loc.Get("NetUnit_Kbps") : Loc.Get("NetUnit_KBs"));
                        spdBrush = brushMuted;
                    }

                    var spdRect = new RectangleF(spdX, y, spdW, rowH);
                    using (var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                    {
                        g.DrawString(spdStr, isDlActive || isUlActive ? fontSpeed : fontVol, spdBrush, spdRect, sfRight);
                    }

                    int nameW = Math.Max(30, spdX - curX - (int)Math.Round(4 * s));
                    var nameRect = new RectangleF(curX, y, nameW, rowH);
                    using var sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
                    g.DrawString(proc.FriendlyName, fontName, brushName, nameRect, sfLeft);
                }
                else
                {
                    int nameW = Math.Max(30, statsRight - curX - (int)Math.Round(4 * s));
                    var nameRect = new RectangleF(curX, y, nameW, rowH);
                    using var sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
                    g.DrawString(proc.FriendlyName, fontName, brushName, nameRect, sfLeft);
                }

                if (i < visibleRows - 1)
                {
                    g.DrawLine(dividerPen, area.X + 2, y + rowH - 1, area.Right - 2, y + rowH - 1);
                }
            }
        }

        private static void DrawInteractivePill(Graphics g, Rectangle rect, string text, Font font, Color fg, Color bg)
        {
            using var bgBrush = new SolidBrush(bg);
            using var borderPen = new Pen(Color.FromArgb(65, fg.R, fg.G, fg.B), 1f);
            using var path = CreateRoundedRect(rect.X, rect.Y, rect.Width, rect.Height, 4);
            using var fgBrush = new SolidBrush(fg);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.FillPath(bgBrush, path);
            g.DrawPath(borderPen, path);
            g.DrawString(text, font, fgBrush, rect, sf);
        }

        private static GraphicsPath CreateRoundedRect(float x, float y, float w, float h, float r)
        {
            var path = new GraphicsPath();
            float d = Math.Min(r * 2f, Math.Min(w, h));
            if (d <= 0.5f)
            {
                path.AddRectangle(new RectangleF(x, y, w, h));
                return path;
            }
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static string FormatDuration(TimeSpan ts)
        {
            if (ts <= TimeSpan.Zero) return "";
            if (ts.TotalDays >= 1) return $"{(int)ts.TotalDays}d {ts.Hours:D2}:{ts.Minutes:D2}";
            return $"{ts.Hours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
        }
    }
}
