using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using MySql.Data.MySqlClient;

namespace oop
{
    public partial class Form2 : Form
    {
        // ─── Panels ───────────────────────────────────────────────────────────
        private Panel sidePanel, mainPanel;
        private Panel predView, portView, chartView;

        // ─── Side controls ────────────────────────────────────────────────────
        private ComboBox companyDropdown;
        private Button btnPred, btnPort, btnChart, btnRun;

        // ─── NEW nav buttons ──────────────────────────────────────────────────
        private Button btnBuy, btnProfile;

        // ─── Header ───────────────────────────────────────────────────────────
        private Label mainTitle, statusBadge;

        // ─── Prediction view ──────────────────────────────────────────────────
        private DataGridView predGrid;
        private Label predStatus;
        private Panel loadingOverlay;
        private Label loadingLabel;
        private System.Windows.Forms.Timer dotTimer;
        private int dotCount = 0;

        // ─── Chart ────────────────────────────────────────────────────────────
        private Panel chartCanvas;
        private Label chartMsg;
        private double[] lastPrices = new double[0];
        private bool lastBullish = true;
        private string lastTicker = "";

        // ─── Ticker tape ──────────────────────────────────────────────────────
        private Panel tickerPanel;
        private Label tickerLabel;
        private System.Windows.Forms.Timer tickerTimer;
        private int tickerX = 0;
        private string tickerText = "  AAPL  $269.82  ▲+1.2%        GOOGL  $142.10  ▼-0.8%        TSLA  $251.10  ▲+3.5%        MSFT  $380.20  ▲+0.9%        AMZN  $187.40  ▼-1.1%        NVDA  $878.50  ▲+5.2%        ";

        // ─── HTTP ─────────────────────────────────────────────────────────────
        private static readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };

        // ─── Data ─────────────────────────────────────────────────────────────
        private string[] companies = {
            "Apple Inc.  —  AAPL",
            "Google LLC  —  GOOGL",
            "Tesla Inc.  —  TSLA",
            "Microsoft  —  MSFT",
            "Amazon  —  AMZN",
            "NVIDIA  —  NVDA"
        };
        private string[] tickers = { "AAPL", "GOOGL", "TSLA", "MSFT", "AMZN", "NVDA" };
        private string[] modelAcc = { "94.2%", "91.8%", "88.5%", "95.1%", "90.3%", "96.7%" };
        private string[] modelConf = { "High", "Medium", "High", "Very High", "Medium", "Very High" };

        // ─── Buy Stock view ───────────────────────────────────────────────────
        private Panel buyView;
        private TextBox txtUsername, txtQuantity;
        private ComboBox buyCompanyDropdown;
        private Label buyStatus;

        // ─── Profile view ─────────────────────────────────────────────────────
        private Panel profileView;
        private DataGridView profileGrid;
        private Label profileStatus;

        // ─── MySQL connection string ───────────────────────────────────────────
        private const string ConnStr = "Server=localhost;Database=oop;Uid=root;Pwd=naveed123;";

        // ─────────────────────────────────────────────────────────────────────
        public Form2()
        {
            this.Text = "TradeVision  —  AI Stock Intelligence Terminal";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(7, 9, 18);
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };

            BuildTickerTape();
            BuildSidePanel();
            BuildMainPanel();
            BuildPredView();
            BuildPortView();
            BuildChartView();
            BuildBuyView();
            BuildProfileView();
            BuildLoadingOverlay();
            StartTicker();

            ShowView("pred");
        }

        // ═══════════════════════════════════════════════════════════════════
        //  TICKER TAPE
        // ═══════════════════════════════════════════════════════════════════
        private void BuildTickerTape()
        {
            tickerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 28,
                BackColor = Color.FromArgb(4, 6, 14)
            };
            this.Controls.Add(tickerPanel);

            tickerLabel = new Label
            {
                Text = tickerText + tickerText,
                Font = new Font("Consolas", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 220, 110),
                AutoSize = true,
                Location = new Point(0, 6),
                BackColor = Color.Transparent
            };
            tickerPanel.Controls.Add(tickerLabel);
        }

        private void StartTicker()
        {
            tickerTimer = new System.Windows.Forms.Timer { Interval = 20 };
            tickerTimer.Tick += (s, e) => {
                tickerX -= 1;
                if (Math.Abs(tickerX) >= tickerLabel.Width / 2) tickerX = 0;
                tickerLabel.Location = new Point(tickerX, 6);
            };
            tickerTimer.Start();
        }

        // ═══════════════════════════════════════════════════════════════════
        //  SIDE PANEL
        // ═══════════════════════════════════════════════════════════════════
        private void BuildSidePanel()
        {
            sidePanel = new Panel
            {
                Width = 260,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(10, 13, 26)
            };
            sidePanel.Paint += (s, e) => {
                var g = e.Graphics;
                using (var pen = new Pen(Color.FromArgb(0, 255, 136, 40), 1))
                    g.DrawLine(pen, 259, 0, 259, sidePanel.Height);
            };
            this.Controls.Add(sidePanel);

            // ── Logo ──
            Panel logoPanel = new Panel
            {
                Size = new Size(260, 70),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(6, 9, 20)
            };
            logoPanel.Paint += (s, e) => {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var b = new LinearGradientBrush(new Point(18, 16), new Point(50, 48),
                    Color.FromArgb(0, 180, 70), Color.FromArgb(0, 255, 136)))
                using (var path = MakeRoundRect(new Rectangle(18, 16, 36, 36), 8))
                    g.FillPath(b, path);
                g.DrawString("📈", new Font("Segoe UI Emoji", 13f), Brushes.White, 22, 18);
                using (var bw = new SolidBrush(Color.White))
                    g.DrawString("Trade", new Font("Segoe UI", 14f, FontStyle.Bold), bw, 62, 20);
                using (var bg = new SolidBrush(Color.FromArgb(0, 255, 136)))
                    g.DrawString("Vision", new Font("Segoe UI", 14f, FontStyle.Bold), bg, 120, 20);
                g.DrawString("AI Terminal", new Font("Segoe UI", 7.5f), new SolidBrush(Color.FromArgb(60, 180, 100)), 64, 40);
            };
            sidePanel.Controls.Add(logoPanel);

            // Bottom border of logo
            sidePanel.Controls.Add(new Panel { Size = new Size(260, 1), Location = new Point(0, 70), BackColor = Color.FromArgb(0, 255, 136, 20) });

            // ── Nav ──
            sidePanel.Controls.Add(SideLabel("NAVIGATION", 86));
            btnPred = NavBtn("📊   Prediction", 106, () => ShowView("pred"));
            btnPort = NavBtn("💼   Portfolio", 150, () => ShowView("port"));
            btnChart = NavBtn("📈   Charts", 194, () => ShowView("chart"));
            btnBuy = NavBtn("🛒   Buy Stock", 238, () => ShowView("buy"));
            btnProfile = NavBtn("👤   Profile", 282, () => ShowView("profile"));

            sidePanel.Controls.Add(btnPred);
            sidePanel.Controls.Add(btnPort);
            sidePanel.Controls.Add(btnChart);
            sidePanel.Controls.Add(btnBuy);
            sidePanel.Controls.Add(btnProfile);

            sidePanel.Controls.Add(new Panel { Size = new Size(224, 1), Location = new Point(18, 332), BackColor = Color.FromArgb(0, 255, 136, 20) });

            // ── Company select ──
            sidePanel.Controls.Add(SideLabel("SELECT COMPANY", 344));

            companyDropdown = new ComboBox
            {
                Location = new Point(18, 364),
                Width = 224,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(12, 16, 32),
                ForeColor = Color.FromArgb(180, 200, 220),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f)
            };
            companyDropdown.Items.AddRange(companies);
            companyDropdown.SelectedIndex = 0;
            sidePanel.Controls.Add(companyDropdown);

            sidePanel.Controls.Add(new Panel { Size = new Size(224, 1), Location = new Point(18, 400), BackColor = Color.FromArgb(0, 255, 136, 20) });
            sidePanel.Controls.Add(SideLabel("AI PREDICTION ENGINE", 410));

            // ── Run button ──
            btnRun = new Button
            {
                Location = new Point(18, 430),
                Size = new Size(224, 48),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(4, 12, 8),
                BackColor = Color.FromArgb(0, 210, 100),
                Text = "⚡   RUN AI MODEL",
                Cursor = Cursors.Hand
            };
            btnRun.FlatAppearance.BorderSize = 0;
            btnRun.Paint += (s, e) => {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var b = new LinearGradientBrush(new Point(0, 0), new Point(224, 0),
                    Color.FromArgb(0, 160, 70), Color.FromArgb(0, 240, 120)))
                using (var path = MakeRoundRect(new Rectangle(0, 0, btnRun.Width - 1, btnRun.Height - 1), 8))
                    g.FillPath(b, path);
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString(btnRun.Text, btnRun.Font, new SolidBrush(Color.FromArgb(4, 12, 8)), new RectangleF(0, 0, btnRun.Width, btnRun.Height), sf);
            };
            btnRun.Click += async (s, e) => await RunPrediction();
            sidePanel.Controls.Add(btnRun);

            // ── Exit ──
            Button exit = new Button
            {
                Location = new Point(18, 500),
                Size = new Size(224, 36),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(100, 120, 140),
                BackColor = Color.Transparent,
                Text = "✖   Exit Dashboard",
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            exit.FlatAppearance.BorderSize = 0;
            exit.Click += (s, e) => Application.Exit();
            sidePanel.Controls.Add(exit);
        }

        private Label SideLabel(string text, int y) => new Label
        {
            Text = text,
            ForeColor = Color.FromArgb(50, 70, 90),
            Font = new Font("Segoe UI", 7f, FontStyle.Bold),
            Location = new Point(20, y),
            AutoSize = true,
            BackColor = Color.Transparent
        };

        private Button NavBtn(string text, int y, Action onClick)
        {
            var b = new Button
            {
                Text = text,
                Location = new Point(0, y),
                Size = new Size(260, 38),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(100, 130, 160),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(22, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(15, 22, 44);
            b.Click += (s, e) => onClick();
            return b;
        }

        private void SetNavActive(Button active)
        {
            foreach (var b in new[] { btnPred, btnPort, btnChart, btnBuy, btnProfile })
            {
                b.ForeColor = Color.FromArgb(100, 130, 160);
                b.BackColor = Color.Transparent;
            }
            active.ForeColor = Color.FromArgb(0, 255, 136);
            active.BackColor = Color.FromArgb(0, 255, 136, 12);
        }

        // ═══════════════════════════════════════════════════════════════════
        //  MAIN PANEL
        // ═══════════════════════════════════════════════════════════════════
        private void BuildMainPanel()
        {
            mainPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(7, 9, 18) };
            this.Controls.Add(mainPanel);
            mainPanel.BringToFront();

            // Header
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.FromArgb(9, 12, 24)
            };
            header.Paint += (s, e) => {
                e.Graphics.DrawLine(new Pen(Color.FromArgb(0, 255, 136, 30), 1), 0, 57, header.Width, 57);
            };
            mainPanel.Controls.Add(header);

            mainTitle = new Label
            {
                Text = "AI Prediction Engine",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                Location = new Point(24, 13),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            header.Controls.Add(mainTitle);

            statusBadge = new Label
            {
                Text = "● READY",
                ForeColor = Color.FromArgb(0, 200, 100),
                BackColor = Color.FromArgb(0, 40, 20),
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                Location = new Point(270, 19),
                AutoSize = true,
                Padding = new Padding(8, 4, 8, 4)
            };
            header.Controls.Add(statusBadge);
        }

        // ═══════════════════════════════════════════════════════════════════
        //  PREDICTION VIEW
        // ═══════════════════════════════════════════════════════════════════
        private void BuildPredView()
        {
            predView = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(7, 9, 18), Visible = false };
            mainPanel.Controls.Add(predView);

            predStatus = new Label
            {
                Text = "  Select a company and click  ⚡ RUN AI MODEL  to fetch live predictions from FastAPI",
                ForeColor = Color.FromArgb(60, 90, 110),
                Font = new Font("Segoe UI", 9f),
                Dock = DockStyle.Top,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(5, 8, 16)
            };
            predView.Controls.Add(predStatus);

            predGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(7, 9, 18),
                ForeColor = Color.FromArgb(160, 180, 190),
                GridColor = Color.FromArgb(12, 18, 30),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ScrollBars = ScrollBars.Vertical,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                EnableHeadersVisualStyles = false
            };

            predGrid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(8, 12, 26),
                ForeColor = Color.FromArgb(0, 200, 100),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                SelectionBackColor = Color.FromArgb(8, 12, 26),
                SelectionForeColor = Color.FromArgb(0, 200, 100),
                Padding = new Padding(0, 4, 0, 4)
            };
            predGrid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(7, 9, 18),
                ForeColor = Color.FromArgb(160, 185, 195),
                SelectionBackColor = Color.FromArgb(12, 22, 42),
                SelectionForeColor = Color.White,
                Font = new Font("Segoe UI", 9f),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(0, 4, 0, 4)
            };
            predGrid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(9, 12, 22),
                ForeColor = Color.FromArgb(160, 185, 195),
                SelectionBackColor = Color.FromArgb(12, 22, 42),
                SelectionForeColor = Color.White,
                Font = new Font("Segoe UI", 9f),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };

            predGrid.ColumnHeadersHeight = 36;
            predGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            predGrid.RowTemplate.Height = 30;

            predGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "num", HeaderText = "#", MinimumWidth = 44 });
            predGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "date", HeaderText = "DATE", MinimumWidth = 160 });
            predGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "price", HeaderText = "PREDICTED PRICE", MinimumWidth = 150 });
            predGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "chg", HeaderText = "DAILY CHANGE", MinimumWidth = 180 });
            predGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "sig", HeaderText = "SIGNAL", MinimumWidth = 120 });
            predGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "sent", HeaderText = "SENTIMENT", MinimumWidth = 120 });
            predGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "vol", HeaderText = "EST. VOLUME", MinimumWidth = 130 });

            predGrid.CellPainting += PredGrid_CellPainting;

            predView.Controls.Add(predGrid);
            predGrid.BringToFront();
        }

        private void PredGrid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            bool isUp = (predGrid.Rows[e.RowIndex].Tag as string) == "up";
            int chgCol = predGrid.Columns["chg"].Index;
            int sigCol = predGrid.Columns["sig"].Index;
            int numCol = predGrid.Columns["num"].Index;

            if (e.ColumnIndex == numCol)
            {
                e.PaintBackground(e.CellBounds, true);
                using (var br = new SolidBrush(Color.FromArgb(45, 65, 80)))
                {
                    var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    e.Graphics.DrawString(e.Value?.ToString() ?? "", e.CellStyle.Font, br, e.CellBounds, fmt);
                }
                e.Handled = true;
                return;
            }

            if (e.ColumnIndex == chgCol || e.ColumnIndex == sigCol)
            {
                e.PaintBackground(e.CellBounds, true);
                Color fg = isUp ? Color.FromArgb(0, 210, 100) : Color.FromArgb(255, 70, 80);
                using (var br = new SolidBrush(fg))
                {
                    var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    e.Graphics.DrawString(e.Value?.ToString() ?? "", new Font("Segoe UI", 9f, FontStyle.Bold), br, e.CellBounds, fmt);
                }
                e.Handled = true;
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        //  PORTFOLIO VIEW
        // ═══════════════════════════════════════════════════════════════════
        private void BuildPortView()
        {
            portView = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(7, 9, 18), Visible = false };
            mainPanel.Controls.Add(portView);

            portView.Controls.Add(new Label
            {
                Text = "  PORTFOLIO  —  LIVE HOLDINGS",
                ForeColor = Color.FromArgb(50, 75, 95),
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(5, 8, 16)
            });

            var items = new[] {
                new{ name="Apple Inc.",  tick="AAPL",  price="$269.82", chg="▲ +2.34%", up=true,  shares="12", val="$3,237.84" },
                new{ name="Google LLC",  tick="GOOGL", price="$142.10", chg="▼ -0.80%", up=false, shares="8",  val="$1,136.80" },
                new{ name="NVIDIA",      tick="NVDA",  price="$878.50", chg="▲ +5.20%", up=true,  shares="5",  val="$4,392.50" },
                new{ name="Microsoft",   tick="MSFT",  price="$380.20", chg="▲ +0.90%", up=true,  shares="10", val="$3,802.00" },
                new{ name="Tesla Inc.",  tick="TSLA",  price="$251.10", chg="▲ +3.50%", up=true,  shares="15", val="$3,766.50" },
                new{ name="Amazon",      tick="AMZN",  price="$187.40", chg="▼ -1.10%", up=false, shares="20", val="$3,748.00" },
            };

            Panel scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.Transparent };
            portView.Controls.Add(scroll);

            int y = 14;
            foreach (var it in items)
            {
                Panel card = new Panel
                {
                    Location = new Point(20, y),
                    Size = new Size(800, 64),
                    BackColor = Color.FromArgb(10, 14, 28)
                };
                card.Paint += (s, e) => {
                    var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var pen = new Pen(Color.FromArgb(0, 255, 136, 18), 1))
                    using (var path = MakeRoundRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 6))
                        g.DrawPath(pen, path);
                    Color accent = it.up ? Color.FromArgb(0, 200, 100) : Color.FromArgb(220, 60, 70);
                    using (var ab = new SolidBrush(accent))
                        g.FillRectangle(ab, 0, 12, 3, 40);
                };

                card.Controls.Add(new Label { Text = it.name, ForeColor = Color.FromArgb(210, 225, 235), Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), Location = new Point(16, 10), AutoSize = true, BackColor = Color.Transparent });
                card.Controls.Add(new Label { Text = it.tick, ForeColor = Color.FromArgb(60, 90, 110), Font = new Font("Segoe UI", 8.5f), Location = new Point(16, 32), AutoSize = true, BackColor = Color.Transparent });
                card.Controls.Add(new Label { Text = it.shares + " shares", ForeColor = Color.FromArgb(80, 110, 130), Font = new Font("Segoe UI", 8.5f), Location = new Point(280, 22), AutoSize = true, BackColor = Color.Transparent });
                card.Controls.Add(new Label { Text = it.price, ForeColor = Color.White, Font = new Font("Segoe UI", 11f, FontStyle.Bold), Location = new Point(510, 10), AutoSize = true, BackColor = Color.Transparent });
                card.Controls.Add(new Label
                {
                    Text = it.chg,
                    ForeColor = it.up ? Color.FromArgb(0, 210, 100) : Color.FromArgb(255, 70, 80),
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Location = new Point(510, 34),
                    AutoSize = true,
                    BackColor = Color.Transparent
                });
                card.Controls.Add(new Label { Text = it.val, ForeColor = Color.FromArgb(140, 170, 180), Font = new Font("Segoe UI", 9f), Location = new Point(660, 22), AutoSize = true, BackColor = Color.Transparent });

                scroll.Controls.Add(card);
                y += 76;
            }

            Panel sumBar = new Panel { Dock = DockStyle.Bottom, Height = 46, BackColor = Color.FromArgb(6, 9, 20) };
            sumBar.Paint += (s, e) => {
                e.Graphics.DrawLine(new Pen(Color.FromArgb(0, 255, 136, 25), 1), 0, 0, sumBar.Width, 0);
            };
            sumBar.Controls.Add(new Label { Text = "Total Portfolio Value:", ForeColor = Color.FromArgb(80, 110, 130), Font = new Font("Segoe UI", 9f), Location = new Point(22, 13), AutoSize = true });
            sumBar.Controls.Add(new Label { Text = "$20,083.64", ForeColor = Color.FromArgb(0, 220, 110), Font = new Font("Segoe UI", 13f, FontStyle.Bold), Location = new Point(190, 9), AutoSize = true });
            sumBar.Controls.Add(new Label { Text = "▲ +2.14% today", ForeColor = Color.FromArgb(0, 180, 90), Font = new Font("Segoe UI", 9f, FontStyle.Bold), Location = new Point(310, 15), AutoSize = true });
            portView.Controls.Add(sumBar);
        }

        // ═══════════════════════════════════════════════════════════════════
        //  CHART VIEW
        // ═══════════════════════════════════════════════════════════════════
        private void BuildChartView()
        {
            chartView = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(7, 9, 18), Visible = false };
            mainPanel.Controls.Add(chartView);

            chartCanvas = new Panel
            {
                Location = new Point(20, 18),
                Size = new Size(940, 400),
                BackColor = Color.FromArgb(9, 12, 24)
            };
            chartCanvas.Paint += DrawChart;
            chartView.Controls.Add(chartCanvas);

            chartMsg = new Label
            {
                Text = "No data — run a prediction first",
                ForeColor = Color.FromArgb(45, 65, 80),
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(20, 428),
                AutoSize = true
            };
            chartView.Controls.Add(chartMsg);
        }

        private void DrawChart(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int W = chartCanvas.Width, H = chartCanvas.Height;
            int pL = 68, pR = 20, pT = 24, pB = 40;
            int cw = W - pL - pR, ch = H - pT - pB;

            using (var bg = new LinearGradientBrush(new Point(0, 0), new Point(0, H), Color.FromArgb(9, 12, 24), Color.FromArgb(6, 8, 18)))
                g.FillRectangle(bg, 0, 0, W, H);

            if (lastPrices == null || lastPrices.Length < 2)
            {
                using (var b = new SolidBrush(Color.FromArgb(35, 55, 70)))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString("Run a prediction to see the chart", new Font("Segoe UI", 11f), b, new RectangleF(0, 0, W, H), sf);
                return;
            }

            double mn = lastPrices.Min(), mx = lastPrices.Max();
            double pad = (mx - mn) * 0.12;
            double lo = mn - pad, hi = mx + pad, rng = hi - lo;
            Color lc = lastBullish ? Color.FromArgb(0, 210, 100) : Color.FromArgb(240, 60, 70);

            using (var gPen = new Pen(Color.FromArgb(14, 22, 36), 1))
            using (var fnt = new Font("Consolas", 7.5f))
            using (var lb = new SolidBrush(Color.FromArgb(55, 80, 100)))
            {
                for (int i = 0; i <= 6; i++)
                {
                    float y = pT + i * (float)ch / 6;
                    double val = hi - i * (hi - lo) / 6;
                    g.DrawLine(gPen, pL, y, W - pR, y);
                    g.DrawString("$" + val.ToString("0.00"), fnt, lb, 2, y - 7);
                }
            }

            PointF[] pts = new PointF[lastPrices.Length];
            for (int i = 0; i < lastPrices.Length; i++)
            {
                float x = pL + (float)i / (lastPrices.Length - 1) * cw;
                float y = pT + (float)((1 - (lastPrices[i] - lo) / rng) * ch);
                pts[i] = new PointF(x, y);
            }

            PointF[] fill = new PointF[pts.Length + 2];
            fill[0] = new PointF(pts[0].X, H - pB);
            Array.Copy(pts, 0, fill, 1, pts.Length);
            fill[fill.Length - 1] = new PointF(pts[pts.Length - 1].X, H - pB);
            using (var br = new LinearGradientBrush(new Point(0, pT), new Point(0, H - pB),
                Color.FromArgb(55, lc), Color.FromArgb(4, lc)))
                g.FillPolygon(br, fill);

            using (var lpen = new Pen(lc, 2.5f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLines(lpen, pts);

            foreach (var (p, i) in pts.Select((p, i) => (p, i)).Where(x => x.i % 5 == 0 || x.i == pts.Length - 1))
            {
                g.FillEllipse(new SolidBrush(Color.FromArgb(7, 9, 18)), p.X - 4, p.Y - 4, 8, 8);
                g.FillEllipse(new SolidBrush(lc), p.X - 2.5f, p.Y - 2.5f, 5, 5);
            }

            DateTime today = DateTime.Today;
            using (var fnt = new Font("Segoe UI", 7.5f))
            using (var lb = new SolidBrush(Color.FromArgb(55, 80, 100)))
            {
                for (int i = 0; i < lastPrices.Length; i += 5)
                    g.DrawString(today.AddDays(i + 1).ToString("dd MMM"), fnt, lb, pts[i].X - 16, H - pB + 6);
            }

            string trend = lastBullish ? "↑ Bullish Trend" : "↓ Bearish Trend";
            using (var fnt = new Font("Segoe UI", 9f, FontStyle.Bold))
            using (var lb = new SolidBrush(lc))
                g.DrawString(trend, fnt, lb, W - 110, pT + 4);
        }

        // ═══════════════════════════════════════════════════════════════════
        //  BUY STOCK VIEW
        // ═══════════════════════════════════════════════════════════════════
        private void BuildBuyView()
        {
            buyView = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(7, 9, 18), Visible = false };
            mainPanel.Controls.Add(buyView);

            buyView.Controls.Add(new Label
            {
                Text = "  BUY STOCK  —  ENTER ORDER DETAILS",
                ForeColor = Color.FromArgb(50, 75, 95),
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(5, 8, 16)
            });

            Panel card = new Panel
            {
                Location = new Point(40, 55),
                Size = new Size(480, 340),
                BackColor = Color.FromArgb(10, 14, 28)
            };
            card.Paint += (s, e) => {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(0, 255, 136, 30), 1))
                using (var path = MakeRoundRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 10))
                    g.DrawPath(pen, path);
            };
            buyView.Controls.Add(card);

            // Username
            card.Controls.Add(new Label
            {
                Text = "USERNAME",
                ForeColor = Color.FromArgb(50, 80, 100),
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                Location = new Point(30, 30),
                AutoSize = true,
                BackColor = Color.Transparent
            });
            txtUsername = new TextBox
            {
                Location = new Point(30, 50),
                Size = new Size(420, 30),
                BackColor = Color.FromArgb(6, 9, 20),
                ForeColor = Color.FromArgb(180, 210, 225),
                Font = new Font("Segoe UI", 10.5f),
                BorderStyle = BorderStyle.FixedSingle
            };
            card.Controls.Add(txtUsername);

            // Company
            card.Controls.Add(new Label
            {
                Text = "SELECT COMPANY",
                ForeColor = Color.FromArgb(50, 80, 100),
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                Location = new Point(30, 96),
                AutoSize = true,
                BackColor = Color.Transparent
            });
            buyCompanyDropdown = new ComboBox
            {
                Location = new Point(30, 116),
                Width = 420,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(6, 9, 20),
                ForeColor = Color.FromArgb(180, 200, 220),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f)
            };
            buyCompanyDropdown.Items.AddRange(companies);
            buyCompanyDropdown.SelectedIndex = 0;
            card.Controls.Add(buyCompanyDropdown);

            // Quantity
            card.Controls.Add(new Label
            {
                Text = "STOCK QUANTITY",
                ForeColor = Color.FromArgb(50, 80, 100),
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                Location = new Point(30, 162),
                AutoSize = true,
                BackColor = Color.Transparent
            });
            txtQuantity = new TextBox
            {
                Location = new Point(30, 182),
                Size = new Size(420, 30),
                BackColor = Color.FromArgb(6, 9, 20),
                ForeColor = Color.FromArgb(180, 210, 225),
                Font = new Font("Segoe UI", 10.5f),
                BorderStyle = BorderStyle.FixedSingle
            };
            card.Controls.Add(txtQuantity);

            // Submit button
            Button btnSubmit = new Button
            {
                Location = new Point(30, 232),
                Size = new Size(420, 46),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(4, 12, 8),
                BackColor = Color.FromArgb(0, 210, 100),
                Text = "💰   CONFIRM PURCHASE",
                Cursor = Cursors.Hand
            };
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Paint += (s, e) => {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var b = new LinearGradientBrush(new Point(0, 0), new Point(btnSubmit.Width, 0),
                    Color.FromArgb(0, 160, 70), Color.FromArgb(0, 240, 120)))
                using (var path = MakeRoundRect(new Rectangle(0, 0, btnSubmit.Width - 1, btnSubmit.Height - 1), 8))
                    g.FillPath(b, path);
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString(btnSubmit.Text, btnSubmit.Font, new SolidBrush(Color.FromArgb(4, 12, 8)),
                        new RectangleF(0, 0, btnSubmit.Width, btnSubmit.Height), sf);
            };
            btnSubmit.Click += BuyStock_Click;
            card.Controls.Add(btnSubmit);

            // Status
            buyStatus = new Label
            {
                Location = new Point(30, 290),
                Size = new Size(420, 30),
                ForeColor = Color.FromArgb(60, 100, 80),
                Font = new Font("Segoe UI", 9f),
                BackColor = Color.Transparent,
                Text = ""
            };
            card.Controls.Add(buyStatus);
        }

        private void BuyStock_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string companyName = tickers[buyCompanyDropdown.SelectedIndex];

            if (string.IsNullOrWhiteSpace(username))
            {
                buyStatus.ForeColor = Color.FromArgb(220, 80, 80);
                buyStatus.Text = "⚠  Please enter a username.";
                return;
            }
            if (!int.TryParse(txtQuantity.Text.Trim(), out int qty) || qty <= 0)
            {
                buyStatus.ForeColor = Color.FromArgb(220, 80, 80);
                buyStatus.Text = "⚠  Please enter a valid positive quantity.";
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();
                    string sql = "INSERT INTO info (username, company_name, stock_quantity) VALUES (@u, @c, @q)";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@c", companyName);
                        cmd.Parameters.AddWithValue("@q", qty);
                        cmd.ExecuteNonQuery();
                    }
                }
                buyStatus.ForeColor = Color.FromArgb(0, 200, 100);
                buyStatus.Text = $"✅  Purchased {qty} shares of {companyName} for '{username}'";
                txtUsername.Clear();
                txtQuantity.Clear();
                buyCompanyDropdown.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                buyStatus.ForeColor = Color.FromArgb(220, 80, 80);
                buyStatus.Text = "❌  DB Error: " + ex.Message;
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        //  PROFILE VIEW  —  ALL STOCK HOLDERS
        // ═══════════════════════════════════════════════════════════════════
        private void BuildProfileView()
        {
            profileView = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(7, 9, 18), Visible = false };
            mainPanel.Controls.Add(profileView);

            profileStatus = new Label
            {
                Text = "  All registered stock purchases",
                ForeColor = Color.FromArgb(50, 75, 95),
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(5, 8, 16)
            };
            profileView.Controls.Add(profileStatus);

            Button btnRefresh = new Button
            {
                Location = new Point(20, 44),
                Size = new Size(130, 32),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 200, 100),
                BackColor = Color.FromArgb(0, 30, 15),
                Text = "🔄  Refresh",
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 136, 40);
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.Click += (s, e) => LoadProfileData();
            profileView.Controls.Add(btnRefresh);

            profileGrid = new DataGridView
            {
                Location = new Point(20, 86),
                BackgroundColor = Color.FromArgb(7, 9, 18),
                ForeColor = Color.FromArgb(160, 180, 190),
                GridColor = Color.FromArgb(12, 18, 30),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ScrollBars = ScrollBars.Vertical,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                EnableHeadersVisualStyles = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            profileGrid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(8, 12, 26),
                ForeColor = Color.FromArgb(0, 200, 100),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                SelectionBackColor = Color.FromArgb(8, 12, 26),
                SelectionForeColor = Color.FromArgb(0, 200, 100),
                Padding = new Padding(0, 4, 0, 4)
            };
            profileGrid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(7, 9, 18),
                ForeColor = Color.FromArgb(160, 185, 195),
                SelectionBackColor = Color.FromArgb(12, 22, 42),
                SelectionForeColor = Color.White,
                Font = new Font("Segoe UI", 9f),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(0, 4, 0, 4)
            };
            profileGrid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(9, 12, 22),
                ForeColor = Color.FromArgb(160, 185, 195),
                SelectionBackColor = Color.FromArgb(12, 22, 42),
                SelectionForeColor = Color.White,
                Font = new Font("Segoe UI", 9f),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };
            profileGrid.ColumnHeadersHeight = 36;
            profileGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            profileGrid.RowTemplate.Height = 30;

            profileGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "pid", HeaderText = "ID" });
            profileGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "pusr", HeaderText = "USERNAME" });
            profileGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "pcomp", HeaderText = "COMPANY (TICKER)" });
            profileGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "pqty", HeaderText = "QUANTITY" });

            profileView.Controls.Add(profileGrid);

            profileView.Resize += (s, e) => {
                profileGrid.Size = new Size(profileView.Width - 40, profileView.Height - 96);
            };
        }

        private void LoadProfileData()
        {
            profileGrid.Rows.Clear();
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();
                    string sql = "SELECT id, username, company_name, stock_quantity FROM info ORDER BY id DESC";
                    using (var cmd = new MySqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int r = profileGrid.Rows.Add(
                                reader["id"].ToString(),
                                reader["username"].ToString(),
                                reader["company_name"].ToString(),
                                reader["stock_quantity"].ToString()
                            );
                            profileGrid.Rows[r].Cells["pqty"].Style.ForeColor = Color.FromArgb(0, 200, 100);
                            profileGrid.Rows[r].Cells["pqty"].Style.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                        }
                    }
                }
                profileStatus.Text = $"  ✅  {profileGrid.Rows.Count} records loaded from oop.info";
                profileStatus.ForeColor = Color.FromArgb(0, 160, 90);
            }
            catch (Exception ex)
            {
                profileStatus.Text = "  ❌  DB Error: " + ex.Message;
                profileStatus.ForeColor = Color.FromArgb(220, 80, 80);
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        //  LOADING OVERLAY
        // ═══════════════════════════════════════════════════════════════════
        private void BuildLoadingOverlay()
        {
            loadingOverlay = new Panel
            {
                Size = new Size(380, 160),
                BackColor = Color.FromArgb(12, 16, 32),
                Visible = false
            };
            loadingOverlay.Paint += (s, e) => {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(0, 255, 136, 60), 1.5f))
                using (var path = MakeRoundRect(new Rectangle(0, 0, loadingOverlay.Width - 1, loadingOverlay.Height - 1), 10))
                    g.DrawPath(pen, path);
            };

            loadingLabel = new Label
            {
                Text = "⏳  Connecting to FastAPI",
                ForeColor = Color.FromArgb(0, 210, 110),
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Location = new Point(30, 40),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            loadingOverlay.Controls.Add(loadingLabel);

            Label sub = new Label
            {
                Text = "Please wait — fetching live predictions…",
                ForeColor = Color.FromArgb(70, 100, 120),
                Font = new Font("Segoe UI", 9f),
                Location = new Point(30, 72),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            loadingOverlay.Controls.Add(sub);

            Label hint = new Label
            {
                Text = "FastAPI  ›  http://127.0.0.1:8000",
                ForeColor = Color.FromArgb(40, 65, 80),
                Font = new Font("Consolas", 8f),
                Location = new Point(30, 100),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            loadingOverlay.Controls.Add(hint);

            mainPanel.Controls.Add(loadingOverlay);
            loadingOverlay.BringToFront();

            dotTimer = new System.Windows.Forms.Timer { Interval = 500 };
            dotTimer.Tick += (s, e) => {
                dotCount = (dotCount + 1) % 4;
                string dots = new string('.', dotCount);
                loadingLabel.Text = "⏳  Connecting to FastAPI" + dots;
            };
        }

        private void ShowLoading(bool show, string ticker = "")
        {
            if (show)
            {
                loadingOverlay.Location = new Point(
                    (mainPanel.Width - loadingOverlay.Width) / 2,
                    (mainPanel.Height - loadingOverlay.Height) / 2
                );
                loadingOverlay.Visible = true;
                loadingOverlay.BringToFront();
                dotTimer.Start();
            }
            else
            {
                dotTimer.Stop();
                loadingOverlay.Visible = false;
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        //  VIEW SWITCHER
        // ═══════════════════════════════════════════════════════════════════
        private void ShowView(string v)
        {
            predView.Visible = false;
            portView.Visible = false;
            chartView.Visible = false;
            buyView.Visible = false;
            profileView.Visible = false;

            switch (v)
            {
                case "pred":
                    predView.Visible = true;
                    mainTitle.Text = "AI Prediction Engine";
                    SetNavActive(btnPred);
                    break;
                case "port":
                    portView.Visible = true;
                    mainTitle.Text = "Portfolio Dashboard";
                    SetNavActive(btnPort);
                    break;
                case "chart":
                    chartView.Visible = true;
                    mainTitle.Text = "Live Chart View";
                    SetNavActive(btnChart);
                    chartCanvas.Invalidate();
                    break;
                case "buy":
                    buyView.Visible = true;
                    mainTitle.Text = "Buy Stock";
                    SetNavActive(btnBuy);
                    break;
                case "profile":
                    profileView.Visible = true;
                    mainTitle.Text = "All Stock Holders";
                    SetNavActive(btnProfile);
                    LoadProfileData();
                    break;
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        //  FETCH FROM FASTAPI
        // ═══════════════════════════════════════════════════════════════════
        private async Task RunPrediction()
        {
            int idx = companyDropdown.SelectedIndex;
            string ticker = tickers[idx];
            string name = companies[idx];
            string url = $"http://127.0.0.1:8000/predict/{ticker}";

            btnRun.Enabled = false;
            ShowView("pred");
            ShowLoading(true, ticker);

            predGrid.Rows.Clear();
            statusBadge.Text = "⏳ LOADING";
            statusBadge.ForeColor = Color.FromArgb(220, 170, 0);
            statusBadge.BackColor = Color.FromArgb(28, 22, 0);

            predStatus.Text = $"  ⏳  Fetching 30-day predictions for {name} from FastAPI…";
            predStatus.ForeColor = Color.FromArgb(180, 150, 0);

            double[] prices = null;
            int attempt = 0;

            while (prices == null)
            {
                attempt++;
                try
                {
                    string json = await http.GetStringAsync(url);
                    json = json.Trim();
                    JArray arr;

                    if (json.StartsWith("["))
                    {
                        arr = JArray.Parse(json);
                    }
                    else
                    {
                        var obj = JObject.Parse(json);
                        arr = (JArray)(obj["next_30_days_predictions"] ?? obj["predictions"] ?? obj["data"]);
                    }

                    if (arr == null || arr.Count == 0)
                        throw new Exception("Empty data from API");

                    prices = new double[arr.Count];
                    for (int i = 0; i < arr.Count; i++)
                        prices[i] = Convert.ToDouble(arr[i]);
                }
                catch (Exception ex)
                {
                    string reason = ex.Message.Contains("Connection refused") || ex.Message.Contains("actively refused")
                        ? "Server not started"
                        : ex.Message.Contains("timed out") ? "Timed out" : "Internal server error";

                    if (loadingOverlay.IsHandleCreated)
                        loadingOverlay.Invoke((Action)(() => {
                            loadingLabel.Text = $"⏳  Attempt {attempt}  ({reason})";
                        }));

                    predStatus.Text = $"  ⚠  Attempt {attempt} — {reason} — retrying in 2s…";
                    predStatus.ForeColor = Color.FromArgb(200, 130, 0);
                    Application.DoEvents();

                    await Task.Delay(2000);
                }
            }

            ShowLoading(false);
            btnRun.Enabled = true;
            FillGrid(idx, ticker, name, prices);
        }

        // ═══════════════════════════════════════════════════════════════════
        //  FILL GRID WITH REAL DATA
        // ═══════════════════════════════════════════════════════════════════
        private void FillGrid(int idx, string ticker, string name, double[] prices)
        {
            predGrid.Rows.Clear();

            DateTime today = DateTime.Today;
            bool bullish = prices[prices.Length - 1] > prices[0];
            lastPrices = prices;
            lastBullish = bullish;
            lastTicker = ticker;

            string[] sentBull = { "Bullish 🟢", "Bullish 🟢", "Strong Buy 💹", "Neutral ⬜", "Cautious 🟡" };
            string[] sentBear = { "Bearish 🔴", "Bearish 🔴", "Sell 📉", "Neutral ⬜", "Cautious 🟡" };
            string[] sents = bullish ? sentBull : sentBear;

            int[] volBase = { 12, 9, 15, 11, 8, 14, 10, 13, 7, 16, 11, 9, 12, 8, 14, 10, 13, 7, 15, 11 };
            Random rng = new Random(idx * 13 + 7);

            for (int i = 0; i < prices.Length; i++)
            {
                double p = prices[i];
                double prev = i == 0 ? prices[0] - (prices[1] - prices[0]) : prices[i - 1];
                double delta = p - prev;
                bool isUp = delta >= 0;

                string chgTxt = (isUp ? "▲ +" : "▼ ")
                    + Math.Abs(delta).ToString("F2")
                    + "  ("
                    + (Math.Abs(delta / prev) * 100).ToString("F2") + "%)";

                string signal = delta > 3 ? "Strong Buy" : delta > 0 ? "Buy" : delta < -3 ? "Strong Sell" : "Sell";
                string sent = sents[i % sents.Length];
                long vol = (long)(volBase[i % volBase.Length] * 1_000_000L + rng.Next(100_000, 900_000));

                int r = predGrid.Rows.Add(
                    i + 1,
                    today.AddDays(i + 1).ToString("ddd, dd MMM yyyy"),
                    "  $" + p.ToString("F2"),
                    chgTxt,
                    signal,
                    sent,
                    vol.ToString("N0")
                );

                predGrid.Rows[r].Tag = isUp ? "up" : "down";

                predGrid.Rows[r].Cells["price"].Style.ForeColor = Color.FromArgb(230, 240, 245);
                predGrid.Rows[r].Cells["price"].Style.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

                predGrid.Rows[r].Cells["sent"].Style.ForeColor =
                    sent.Contains("Bull") || sent.Contains("Buy") ? Color.FromArgb(0, 185, 90) :
                    sent.Contains("Bear") || sent.Contains("Sell") ? Color.FromArgb(220, 60, 70) :
                                                                     Color.FromArgb(120, 140, 160);

                predGrid.Rows[r].Cells["date"].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            statusBadge.Text = "● LIVE";
            statusBadge.ForeColor = Color.FromArgb(0, 210, 100);
            statusBadge.BackColor = Color.FromArgb(0, 40, 20);

            string trendWord = bullish ? "↑ Bullish" : "↓ Bearish";
            predStatus.Text = $"  ✅  {prices.Length} predictions loaded  |  {ticker}  |  {trendWord}  |  Accuracy: {modelAcc[idx]}  |  Confidence: {modelConf[idx]}";
            predStatus.ForeColor = Color.FromArgb(0, 170, 90);

            chartMsg.Text = $"{ticker} — 30-day AI forecast  |  {trendWord}  |  Range: ${prices.Min():F2} – ${prices.Max():F2}";
            chartCanvas.Invalidate();
        }

        // ═══════════════════════════════════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════════════════════════════════
        private GraphicsPath MakeRoundRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(r.Right - radius * 2, r.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(r.Right - radius * 2, r.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(r.X, r.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
