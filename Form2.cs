using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace oop
{
    public partial class Form2 : Form
    {
        // Ticker
        private Panel tickerPanel;
        private Label tickerLabel;
        private System.Windows.Forms.Timer tickerTimer;
        private int tickerOffset = 0;
        private string tickerText = "  AAPL  $182.45  ▲+1.2%        GOOGL  $141.20  ▼-0.8%        TSLA  $248.90  ▲+3.5%        MSFT  $378.60  ▲+0.9%        AMZN  $185.30  ▼-1.1%        NVDA  $875.40  ▲+5.2%        META  $505.10  ▲+2.1%        NFLX  $628.70  ▼-0.5%        ";

        // Blink timer for live dot
        private System.Windows.Forms.Timer blinkTimer;
        private bool blinkState = true;
        private Label liveDotLabel;

        // Layout panels
        private Panel sidePanel;
        private Panel mainPanel;

        // Dynamic controls
        private ComboBox companyDropdown;
        private Label priceLabel;
        private Label priceChangeLabel;
        private Label companyNameLabel;
        private Panel chartPanel;
        private Label[] statValues = new Label[4];

        // Per-company data
        private string[] companies = {
            "Apple Inc.  —  AAPL", "Google LLC  —  GOOGL", "Tesla Inc.  —  TSLA",
            "Microsoft  —  MSFT",  "Amazon  —  AMZN",      "NVIDIA  —  NVDA",
            "Meta  —  META",       "Netflix  —  NFLX"
        };
        private string[] prices = { "$189.40", "$141.20", "$248.90", "$378.60", "$185.30", "$875.40", "$505.10", "$628.70" };
        private string[] changes = { "▲ +2.34% today", "▼ -0.8% today", "▲ +3.5% today", "▲ +0.9% today", "▼ -1.1% today", "▲ +5.2% today", "▲ +2.1% today", "▼ -0.5% today" };
        private string[] trends = { "↑ Bullish", "↓ Bearish", "↑ Bullish", "↑ Bullish", "↓ Bearish", "↑ Strong Buy", "↑ Bullish", "↓ Bearish" };
        private string[] accuracy = { "94.2%", "91.8%", "88.5%", "95.1%", "90.3%", "96.7%", "93.4%", "89.2%" };
        private string[] conf = { "High", "Medium", "High", "Very High", "Medium", "Very High", "High", "Medium" };
        private string[] risk = { "Medium", "High", "High", "Low", "Medium", "Medium", "Low", "High" };

        private int[][] chartData = {
            new int[]{ 120,100,115,80,55,65,35,45,20,10 },
            new int[]{ 60,80,70,90,85,100,95,110,105,120 },
            new int[]{ 100,90,110,70,50,60,30,40,15,5 },
            new int[]{ 130,110,120,90,70,75,50,55,30,15 },
            new int[]{ 80,95,85,100,110,105,120,115,125,130 },
            new int[]{ 140,120,130,100,75,80,50,55,25,10 },
            new int[]{ 110,95,105,80,60,70,40,48,22,8 },
            new int[]{ 70,85,75,95,100,110,105,115,120,130 }
        };

        public Form2()
        {
            this.Text = "TradeVision  —  AI Stock Intelligence Dashboard";
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(5, 10, 20);
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };

            BuildTicker();
            BuildSidePanel();
            BuildMainPanel();
            StartTimers();
        }

        // ══════════════════════════════════════════════════════════
        //  TICKER
        // ══════════════════════════════════════════════════════════
        private void BuildTicker()
        {
            tickerPanel = new Panel();
            tickerPanel.Dock = DockStyle.Top;
            tickerPanel.Height = 32;
            tickerPanel.BackColor = Color.FromArgb(4, 8, 18);
            tickerPanel.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(0, 255, 136, 40), 1))
                    e.Graphics.DrawLine(p, 0, 31, tickerPanel.Width, 31);
            };
            this.Controls.Add(tickerPanel);

            tickerLabel = new Label();
            tickerLabel.Text = tickerText + tickerText + tickerText;
            tickerLabel.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            tickerLabel.ForeColor = Color.FromArgb(0, 220, 110);
            tickerLabel.AutoSize = true;
            tickerLabel.Location = new Point(0, 8);
            tickerPanel.Controls.Add(tickerLabel);
        }

        // ══════════════════════════════════════════════════════════
        //  SIDE PANEL
        // ══════════════════════════════════════════════════════════
        private void BuildSidePanel()
        {
            sidePanel = new Panel();
            sidePanel.Width = 300;
            sidePanel.Dock = DockStyle.Left;
            sidePanel.BackColor = Color.FromArgb(4, 10, 22);
            sidePanel.Paint += SidePanel_Paint;
            this.Controls.Add(sidePanel);

            // ── Logo ──
            Panel logoArea = new Panel();
            logoArea.Size = new Size(300, 80);
            logoArea.Location = new Point(0, 32);
            logoArea.BackColor = Color.Transparent;
            logoArea.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var b = new LinearGradientBrush(new Point(24, 20), new Point(64, 60),
                    Color.FromArgb(0, 180, 70), Color.FromArgb(0, 255, 136)))
                using (var path = RoundedRect(new Rectangle(24, 20, 42, 42), 10))
                    g.FillPath(b, path);
                g.DrawString("📈", new Font("Segoe UI", 16), Brushes.White, 30, 25);
                using (var bw = new SolidBrush(Color.White))
                    g.DrawString("Trade", new Font("Segoe UI", 18, FontStyle.Bold), bw, 76, 22);
                using (var bg = new SolidBrush(Color.FromArgb(0, 255, 136)))
                    g.DrawString("Vision", new Font("Segoe UI", 18, FontStyle.Bold), bg, 149, 22);
                using (var bs = new SolidBrush(Color.FromArgb(60, 130, 90)))
                    g.DrawString("STOCK INTELLIGENCE AI", new Font("Segoe UI", 7, FontStyle.Bold), bs, 78, 52);
            };
            sidePanel.Controls.Add(logoArea);

            // Divider
            AddDivider(sidePanel, 20, 112, 260);

            // ── Company selection ──
            sidePanel.Controls.Add(MakeLabel("STEP 01  —  SELECT COMPANY", 24, 124, 7.5f, Color.FromArgb(0, 180, 90), true));
            sidePanel.Controls.Add(MakeLabel("Choose a stock to analyze", 24, 143, 10f, Color.White, true));

            companyDropdown = new ComboBox();
            companyDropdown.Size = new Size(252, 38);
            companyDropdown.Location = new Point(24, 172);
            companyDropdown.Font = new Font("Segoe UI", 10.5f);
            companyDropdown.FlatStyle = FlatStyle.Flat;
            companyDropdown.BackColor = Color.FromArgb(10, 22, 42);
            companyDropdown.ForeColor = Color.White;
            companyDropdown.DropDownStyle = ComboBoxStyle.DropDownList;
            companyDropdown.Items.AddRange(companies);
            companyDropdown.SelectedIndex = 0;
            companyDropdown.SelectedIndexChanged += OnCompanyChanged;
            sidePanel.Controls.Add(companyDropdown);

            // Run button
            Panel runBtn = new Panel();
            runBtn.Size = new Size(252, 46);
            runBtn.Location = new Point(24, 220);
            runBtn.Cursor = Cursors.Hand;
            runBtn.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var p = (Panel)s;
                using (var b = new LinearGradientBrush(new Point(0, 0), new Point(p.Width, 0),
                    Color.FromArgb(0, 155, 60), Color.FromArgb(0, 255, 136)))
                using (var path = RoundedRect(new Rectangle(0, 0, p.Width, p.Height), 10))
                    g.FillPath(b, path);
            };
            runBtn.Click += RunAnalysis;
            sidePanel.Controls.Add(runBtn);

            Label runLbl = new Label();
            runLbl.Text = "⚡  RUN PREDICTION ANALYSIS";
            runLbl.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            runLbl.ForeColor = Color.FromArgb(3, 10, 20);
            runLbl.Dock = DockStyle.Fill;
            runLbl.TextAlign = ContentAlignment.MiddleCenter;
            runLbl.Cursor = Cursors.Hand;
            runLbl.Click += RunAnalysis;
            runBtn.Controls.Add(runLbl);

            // Divider
            AddDivider(sidePanel, 20, 284, 260);

            // ── Nav items ──
            string[] navIcons = { "▣", "◈", "◉", "◎" };
            string[] navLabels = { "Dashboard", "Live Charts", "Alerts", "Settings" };
            for (int i = 0; i < navLabels.Length; i++)
            {
                bool isActive = (i == 0);
                Panel navRow = new Panel();
                navRow.Size = new Size(260, 42);
                navRow.Location = new Point(20, 294 + i * 50);
                navRow.BackColor = isActive ? Color.FromArgb(0, 255, 136, 16) : Color.Transparent;
                navRow.Cursor = Cursors.Hand;
                if (isActive)
                    navRow.Paint += (s, e) =>
                    {
                        using (Pen p = new Pen(Color.FromArgb(0, 255, 136, 55), 1))
                        using (var path = RoundedRect(new Rectangle(0, 0, navRow.Width - 1, navRow.Height - 1), 8))
                            e.Graphics.DrawPath(p, path);
                    };
                sidePanel.Controls.Add(navRow);

                Label iconLbl = MakeLabel(navIcons[i], 14, 12, 11f,
                    isActive ? Color.FromArgb(0, 255, 136) : Color.FromArgb(70, 110, 90), true);
                Label textLbl = MakeLabel(navLabels[i], 36, 12, 10f,
                    isActive ? Color.FromArgb(0, 255, 136) : Color.FromArgb(100, 150, 120), isActive);
                navRow.Controls.Add(iconLbl);
                navRow.Controls.Add(textLbl);

                if (isActive)
                {
                    Panel activeLine = new Panel();
                    activeLine.Size = new Size(3, 24);
                    activeLine.Location = new Point(257, 9);
                    activeLine.BackColor = Color.FromArgb(0, 255, 136);
                    navRow.Controls.Add(activeLine);
                }
            }

            // ── Exit button ──
            Panel exitBtn = new Panel();
            exitBtn.Size = new Size(252, 40);
            exitBtn.Location = new Point(24, 560);
            exitBtn.BackColor = Color.FromArgb(255, 50, 70, 14);
            exitBtn.Cursor = Cursors.Hand;
            exitBtn.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(255, 70, 90, 40), 1))
                using (var path = RoundedRect(new Rectangle(0, 0, exitBtn.Width - 1, exitBtn.Height - 1), 8))
                    e.Graphics.DrawPath(p, path);
            };
            exitBtn.Click += (s, e) => this.Close();
            sidePanel.Controls.Add(exitBtn);

            Label exitLbl = MakeLabel("✕   Exit Dashboard", 0, 0, 9.5f, Color.FromArgb(255, 90, 110), true);
            exitLbl.Dock = DockStyle.Fill;
            exitLbl.TextAlign = ContentAlignment.MiddleCenter;
            exitLbl.Cursor = Cursors.Hand;
            exitLbl.Click += (s, e) => this.Close();
            exitBtn.Controls.Add(exitLbl);
        }

        private void SidePanel_Paint(object s, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen p = new Pen(Color.FromArgb(0, 255, 136, 35), 1))
                g.DrawLine(p, 299, 0, 299, sidePanel.Height);
            using (Pen p2 = new Pen(Color.FromArgb(0, 255, 136, 7), 1))
            {
                g.DrawEllipse(p2, -80, 400, 280, 280);
                g.DrawEllipse(p2, 100, -70, 220, 220);
            }
        }

        // ══════════════════════════════════════════════════════════
        //  MAIN PANEL
        // ══════════════════════════════════════════════════════════
        private void BuildMainPanel()
        {
            mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Color.FromArgb(5, 10, 20);
            mainPanel.Padding = new Padding(28, 0, 28, 20);
            this.Controls.Add(mainPanel);
            mainPanel.BringToFront();

            // ── Header ──
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 72;
            header.BackColor = Color.FromArgb(6, 13, 26);
            header.Padding = new Padding(0);
            header.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen p = new Pen(Color.FromArgb(0, 255, 136, 28), 1))
                    g.DrawLine(p, 0, 71, header.Width, 71);
                using (var bw = new SolidBrush(Color.White))
                    g.DrawString("AI Stock", new Font("Segoe UI", 22, FontStyle.Bold), bw, 28, 18);
                using (var bg = new SolidBrush(Color.FromArgb(0, 255, 136)))
                    g.DrawString("Dashboard", new Font("Segoe UI", 22, FontStyle.Bold), bg, 155, 18);
                using (var bs = new SolidBrush(Color.FromArgb(55, 110, 80)))
                    g.DrawString("TRADEVISION  ·  REAL-TIME PREDICTION ENGINE  ·  ML POWERED", new Font("Segoe UI", 7f, FontStyle.Bold), bs, 28, 52);
            };
            mainPanel.Controls.Add(header);

            liveDotLabel = new Label();
            liveDotLabel.Text = "●  LIVE";
            liveDotLabel.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            liveDotLabel.ForeColor = Color.FromArgb(0, 255, 136);
            liveDotLabel.AutoSize = true;
            liveDotLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            liveDotLabel.Location = new Point(600, 28);
            header.Controls.Add(liveDotLabel);
            header.Resize += (s, e) => liveDotLabel.Location = new Point(header.Width - 80, 28);

            // ── Content ──
            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.BackColor = Color.Transparent;
            mainPanel.Controls.Add(content);

            // ROW 1 — Price card + Chart card (top half)
            Panel row1 = new Panel();
            row1.Dock = DockStyle.Top;
            row1.Height = 170;
            row1.BackColor = Color.Transparent;
            row1.Padding = new Padding(0, 14, 0, 0);
            content.Controls.Add(row1);

            // Price card (fixed left)
            Panel priceCard = MakeCard(0, 14, 330, 146);
            priceCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            row1.Controls.Add(priceCard);

            priceCard.Controls.Add(MakeLabel("SELECTED STOCK", 18, 14, 7.5f, Color.FromArgb(0, 175, 85), true));
            companyNameLabel = MakeLabel("Apple Inc.  —  AAPL", 18, 33, 12f, Color.White, true);
            priceCard.Controls.Add(companyNameLabel);
            priceCard.Controls.Add(MakeLabel("60-Day Price Summary", 18, 60, 8.5f, Color.FromArgb(70, 115, 95), false));
            priceLabel = MakeLabel("$189.40", 18, 78, 28f, Color.White, true);
            priceCard.Controls.Add(priceLabel);
            priceChangeLabel = MakeLabel("▲ +2.34% today", 22, 125, 9.5f, Color.FromArgb(0, 255, 136), true);
            priceCard.Controls.Add(priceChangeLabel);

            // Chart card (fills remaining)
            Panel chartCard = MakeCard(344, 14, 100, 146);
            chartCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            row1.Controls.Add(chartCard);
            row1.Resize += (s, e) => chartCard.Width = row1.Width - 344;

            chartCard.Controls.Add(MakeLabel("PRICE TREND  —  60 DAYS", 18, 14, 7.5f, Color.FromArgb(0, 175, 85), true));

            chartPanel = new Panel();
            chartPanel.Location = new Point(14, 36);
            chartPanel.Height = 96;
            chartPanel.BackColor = Color.Transparent;
            chartPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            chartPanel.Paint += ChartPanel_Paint;
            chartCard.Controls.Add(chartPanel);
            chartCard.Resize += (s, e) => chartPanel.Width = chartCard.Width - 28;
            chartPanel.Width = 400;

            // ROW 2 — 4 stat cards
            Panel row2 = new Panel();
            row2.Dock = DockStyle.Top;
            row2.Height = 116;
            row2.BackColor = Color.Transparent;
            row2.Padding = new Padding(0, 12, 0, 0);
            content.Controls.Add(row2);

            string[] statTitles = { "ACCURACY", "7-DAY TREND", "CONFIDENCE", "RISK LEVEL" };
            string[] statVals = { "94.2%", "↑ Bullish", "High", "Medium" };
            Color[] statColors = {
                Color.White,
                Color.FromArgb(0, 255, 136),
                Color.FromArgb(0, 200, 255),
                Color.FromArgb(255, 180, 0)
            };
            string[] statSubs = { "ML Model Score", "Market Sentiment", "Signal Strength", "Volatility Index" };

            for (int i = 0; i < 4; i++)
            {
                int ci = i;
                Panel wrap = new Panel();
                wrap.BackColor = Color.Transparent;
                wrap.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
                wrap.Height = 96;
                row2.Controls.Add(wrap);
                row2.Resize += (s, e) =>
                {
                    int w = row2.Width / 4;
                    wrap.Location = new Point(ci * w, 12);
                    wrap.Width = w - 10;
                };

                Panel inner = MakeCard(0, 0, 0, 0);
                inner.Dock = DockStyle.Fill;
                wrap.Controls.Add(inner);

                int ci2 = ci;
                inner.Paint += (s, e) =>
                {
                    using (var b = new LinearGradientBrush(new Point(0, 0), new Point(50, 0),
                        statColors[ci2], Color.Transparent))
                        e.Graphics.FillRectangle(b, 0, 0, 50, 3);
                };

                inner.Controls.Add(MakeLabel(statTitles[i], 16, 16, 7.5f, Color.FromArgb(80, 120, 100), true));
                Label sv = MakeLabel(statVals[i], 16, 35, 18f, statColors[i], true);
                inner.Controls.Add(sv);
                statValues[i] = sv;
                inner.Controls.Add(MakeLabel(statSubs[i], 16, 68, 7.5f, Color.FromArgb(55, 95, 75), false));
            }

            // ROW 3 — Signals + Market Overview (fills rest)
            Panel row3 = new Panel();
            row3.Dock = DockStyle.Fill;
            row3.BackColor = Color.Transparent;
            row3.Padding = new Padding(0, 12, 0, 0);
            content.Controls.Add(row3);

            // Signals card
            Panel sigCard = MakeCard(0, 12, 330, 0);
            sigCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            sigCard.Dock = DockStyle.Left;
            sigCard.Width = 330;
            row3.Controls.Add(sigCard);

            sigCard.Controls.Add(MakeLabel("PREDICTION SIGNALS", 18, 16, 7.5f, Color.FromArgb(0, 175, 85), true));
            sigCard.Controls.Add(MakeLabel("AI Analysis Breakdown", 18, 35, 12f, Color.White, true));

            string[] signals = { "Moving Average Cross", "RSI Indicator", "MACD Signal", "Volume Analysis", "Bollinger Bands" };
            string[] sigBadge = { "BULLISH", "NEUTRAL", "BUY", "HIGH", "SQUEEZE" };
            Color[] sigCol = {
                Color.FromArgb(0, 255, 136), Color.FromArgb(255, 180, 0),
                Color.FromArgb(0, 255, 136), Color.FromArgb(0, 200, 255),
                Color.FromArgb(255, 180, 0)
            };

            for (int i = 0; i < signals.Length; i++)
            {
                Panel sr = new Panel();
                sr.Size = new Size(294, 30);
                sr.Location = new Point(16, 66 + i * 36);
                sr.BackColor = Color.Transparent;
                sr.Paint += (s, e) =>
                {
                    using (Pen p = new Pen(Color.FromArgb(0, 255, 136, 12), 1))
                        e.Graphics.DrawLine(p, 0, 29, ((Panel)s).Width, 29);
                };
                sigCard.Controls.Add(sr);

                sr.Controls.Add(MakeLabel(signals[i], 0, 7, 9f, Color.FromArgb(150, 195, 170), false));

                Label badge = new Label();
                badge.Text = sigBadge[i];
                badge.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
                badge.ForeColor = sigCol[i];
                badge.Size = new Size(70, 16);
                badge.TextAlign = ContentAlignment.MiddleCenter;
                badge.Location = new Point(218, 7);
                sr.Controls.Add(badge);
            }

            // Market Overview card
            Panel mktCard = MakeCard(344, 12, 0, 0);
            mktCard.Dock = DockStyle.Fill;
            row3.Controls.Add(mktCard);
            mktCard.BringToFront();

            mktCard.Controls.Add(MakeLabel("MARKET OVERVIEW", 18, 16, 7.5f, Color.FromArgb(0, 175, 85), true));
            mktCard.Controls.Add(MakeLabel("Real-Time Market Stats", 18, 35, 12f, Color.White, true));

            string[] mktLbls = { "Market Cap", "P/E Ratio", "52W High", "52W Low", "Avg Volume", "Beta" };
            string[] mktVals = { "$2.94T", "28.4x", "$198.23", "$142.88", "58.2M", "1.24" };

            for (int i = 0; i < mktLbls.Length; i++)
            {
                int row = i / 2, col = i % 2;
                Panel mBox = new Panel();
                mBox.Size = new Size(164, 52);
                mBox.Location = new Point(16 + col * 176, 68 + row * 60);
                mBox.BackColor = Color.FromArgb(8, 20, 40);
                mBox.Paint += (s, e) =>
                {
                    var g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var path = RoundedRect(new Rectangle(0, 0, ((Panel)s).Width - 1, ((Panel)s).Height - 1), 6))
                    using (Pen p = new Pen(Color.FromArgb(0, 255, 136, 20), 1))
                        g.DrawPath(p, path);
                };
                mktCard.Controls.Add(mBox);
                mBox.Controls.Add(MakeLabel(mktLbls[i], 10, 8, 7.5f, Color.FromArgb(75, 120, 95), false));
                mBox.Controls.Add(MakeLabel(mktVals[i], 10, 26, 12.5f, Color.White, true));
            }

            // Trigger resize
            row2.Width = row2.Width;
        }

        // ══════════════════════════════════════════════════════════
        //  CHART PAINT
        // ══════════════════════════════════════════════════════════
        private void ChartPanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var panel = (Panel)sender;
            int w = panel.Width, h = panel.Height;
            if (w < 10 || h < 10) return;

            int idx = companyDropdown?.SelectedIndex ?? 0;
            int[] data = chartData[idx];
            int pts = data.Length;

            // Grid
            using (Pen gp = new Pen(Color.FromArgb(0, 255, 136, 10), 1))
                for (int i = 1; i < 4; i++)
                    g.DrawLine(gp, 0, h * i / 4, w, h * i / 4);

            // Points
            PointF[] points = new PointF[pts];
            for (int i = 0; i < pts; i++)
                points[i] = new PointF(i * (w - 1f) / (pts - 1), h - 4 - data[i] * (h - 10f) / 140f);

            // Fill
            PointF[] fill = new PointF[pts + 2];
            fill[0] = new PointF(0, h);
            for (int i = 0; i < pts; i++) fill[i + 1] = points[i];
            fill[pts + 1] = new PointF(w - 1, h);

            using (var fb = new LinearGradientBrush(new Point(0, 0), new Point(0, h),
                Color.FromArgb(40, 0, 255, 136), Color.Transparent))
                g.FillPolygon(fb, fill);

            bool goingDown = data[0] > data[pts - 1];
            Color lineColor = goingDown ? Color.FromArgb(255, 68, 102) : Color.FromArgb(0, 255, 136);

            using (Pen lp = new Pen(lineColor, 2.2f))
                g.DrawLines(lp, points);

            float ex = points[pts - 1].X, ey = points[pts - 1].Y;
            g.FillEllipse(new SolidBrush(lineColor), ex - 4, ey - 4, 8, 8);
            g.FillEllipse(new SolidBrush(Color.FromArgb(80, lineColor.R, lineColor.G, lineColor.B)), ex - 7, ey - 7, 14, 14);
        }

        // ══════════════════════════════════════════════════════════
        //  EVENTS
        // ══════════════════════════════════════════════════════════
        private void OnCompanyChanged(object sender, EventArgs e)
        {
            int i = companyDropdown.SelectedIndex;
            priceLabel.Text = prices[i];
            priceChangeLabel.Text = changes[i];
            priceChangeLabel.ForeColor = changes[i].Contains("▲") ? Color.FromArgb(0, 255, 136) : Color.FromArgb(255, 68, 102);
            companyNameLabel.Text = companies[i];

            if (statValues[0] != null)
            {
                statValues[0].Text = accuracy[i];
                statValues[1].Text = trends[i];
                statValues[1].ForeColor = trends[i].Contains("↑") ? Color.FromArgb(0, 255, 136) : Color.FromArgb(255, 68, 102);
                statValues[2].Text = conf[i];
                statValues[3].Text = risk[i];
                statValues[3].ForeColor = risk[i] == "Low" ? Color.FromArgb(0, 255, 136)
                    : risk[i] == "High" ? Color.FromArgb(255, 68, 102)
                    : Color.FromArgb(255, 180, 0);
            }
            chartPanel?.Invalidate();
        }

        private void RunAnalysis(object sender, EventArgs e)
        {
            int i = companyDropdown.SelectedIndex;
            MessageBox.Show(
                "Company:    " + companies[i] + "\n" +
                "Price:          " + prices[i] + "   (" + changes[i] + ")\n\n" +
                "Prediction:  " + trends[i] + "\n" +
                "Confidence: " + conf[i] + "\n" +
                "Accuracy:   " + accuracy[i] + "\n" +
                "Risk Level:  " + risk[i],
                "TradeVision  —  Prediction Result",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ══════════════════════════════════════════════════════════
        //  TIMERS
        // ══════════════════════════════════════════════════════════
        private void StartTimers()
        {
            tickerTimer = new System.Windows.Forms.Timer();
            tickerTimer.Interval = 25;
            tickerTimer.Tick += (s, e) =>
            {
                tickerOffset -= 1;
                if (Math.Abs(tickerOffset) >= tickerLabel.Width / 3)
                    tickerOffset = 0;
                tickerLabel.Location = new Point(tickerOffset, 8);
            };
            tickerTimer.Start();

            blinkTimer = new System.Windows.Forms.Timer();
            blinkTimer.Interval = 800;
            blinkTimer.Tick += (s, e) =>
            {
                blinkState = !blinkState;
                if (liveDotLabel != null)
                    liveDotLabel.ForeColor = blinkState
                        ? Color.FromArgb(0, 255, 136)
                        : Color.FromArgb(0, 90, 55);
            };
            blinkTimer.Start();
        }

        // ══════════════════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════════════════
        private Panel MakeCard(int x, int y, int w, int h)
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            if (w > 0) card.Width = w;
            if (h > 0) card.Height = h;
            card.BackColor = Color.FromArgb(7, 16, 32);
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var p = (Panel)s;
                using (var path = RoundedRect(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 10))
                using (var bg = new SolidBrush(Color.FromArgb(7, 16, 32)))
                using (var pen = new Pen(Color.FromArgb(0, 255, 136, 28), 1))
                {
                    g.FillPath(bg, path);
                    g.DrawPath(pen, path);
                }
            };
            return card;
        }

        private Label MakeLabel(string text, int x, int y, float size, Color color, bool bold)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = color,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        private void AddDivider(Panel parent, int x, int y, int width)
        {
            Panel div = new Panel();
            div.Size = new Size(width, 1);
            div.Location = new Point(x, y);
            div.BackColor = Color.FromArgb(0, 255, 136, 25);
            parent.Controls.Add(div);
        }

        private GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}