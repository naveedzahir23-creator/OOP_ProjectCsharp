using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace oop
{
    public partial class Form2 : Form
    {
        // ... (Keep all your existing private variables here) ...
        private Panel tickerPanel;
        private Label tickerLabel;
        private System.Windows.Forms.Timer tickerTimer;
        private int tickerOffset = 0;
        private string tickerText = "  AAPL  $182.45  ▲+1.2%        GOOGL  $141.20  ▼-0.8%        TSLA  $248.90  ▲+3.5%        MSFT  $378.60  ▲+0.9%        AMZN  $185.30  ▼-1.1%        NVDA  $875.40  ▲+5.2%        META  $505.10  ▲+2.1%        NFLX  $628.70  ▼-0.5%        ";

        private System.Windows.Forms.Timer blinkTimer;
        private bool blinkState = true;
        private Label liveDotLabel;
        private Panel sidePanel;
        private Panel mainPanel;
        private ComboBox companyDropdown;
        private Label priceLabel;
        private Label priceChangeLabel;
        private Label companyNameLabel;
        private Panel chartPanel;
        private Label[] statValues = new Label[4];

        // NEW: Investment Controls
        private Panel investOverlay;
        private TextBox investInput;
        private ComboBox investTypeDropdown;

        private string[] companies = { "Apple Inc.  —  AAPL", "Google LLC  —  GOOGL", "Tesla Inc.  —  TSLA", "Microsoft  —  MSFT", "Amazon  —  AMZN", "NVIDIA  —  NVDA", "Meta  —  META", "Netflix  —  NFLX" };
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
            this.Text = "TradeVision — AI Stock Intelligence Dashboard";
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(5, 10, 20);
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };

            BuildTicker();
            BuildSidePanel();
            BuildMainPanel();
            BuildInvestOverlay(); // Initialize the hidden investment window
            StartTimers();
        }

        private void BuildSidePanel()
        {
            sidePanel = new Panel();
            sidePanel.Width = 300;
            sidePanel.Dock = DockStyle.Left;
            sidePanel.BackColor = Color.FromArgb(4, 10, 22);
            sidePanel.Paint += SidePanel_Paint;
            this.Controls.Add(sidePanel);

            // ... (Keep Logo, Divider, Company Selection, Run Button code) ...
            // [EXISTING CODE FOR LOGO AND DROP DOWN]
            Panel logoArea = new Panel { Size = new Size(300, 80), Location = new Point(0, 32), BackColor = Color.Transparent };
            logoArea.Paint += (s, e) => {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var b = new LinearGradientBrush(new Point(24, 20), new Point(64, 60), Color.FromArgb(0, 180, 70), Color.FromArgb(0, 255, 136)))
                using (var path = RoundedRect(new Rectangle(24, 20, 42, 42), 10)) g.FillPath(b, path);
                g.DrawString("📈", new Font("Segoe UI", 16), Brushes.White, 30, 25);
                using (var bw = new SolidBrush(Color.White)) g.DrawString("Trade", new Font("Segoe UI", 18, FontStyle.Bold), bw, 76, 22);
                using (var bg = new SolidBrush(Color.FromArgb(0, 255, 136))) g.DrawString("Vision", new Font("Segoe UI", 18, FontStyle.Bold), bg, 149, 22);
            };
            sidePanel.Controls.Add(logoArea);

            AddDivider(sidePanel, 20, 112, 260);
            sidePanel.Controls.Add(MakeLabel("STEP 01  —  SELECT COMPANY", 24, 124, 7.5f, Color.FromArgb(0, 180, 90), true));

            companyDropdown = new ComboBox { Size = new Size(252, 38), Location = new Point(24, 172), Font = new Font("Segoe UI", 10.5f), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(10, 22, 42), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };
            companyDropdown.Items.AddRange(companies);
            companyDropdown.SelectedIndex = 0;
            companyDropdown.SelectedIndexChanged += OnCompanyChanged;
            sidePanel.Controls.Add(companyDropdown);

            Panel runBtn = new Panel { Size = new Size(252, 46), Location = new Point(24, 220), Cursor = Cursors.Hand };
            runBtn.Paint += (s, e) => {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var b = new LinearGradientBrush(new Point(0, 0), new Point(252, 0), Color.FromArgb(0, 155, 60), Color.FromArgb(0, 255, 136)))
                using (var path = RoundedRect(new Rectangle(0, 0, 252, 46), 10)) g.FillPath(b, path);
            };
            Label runLbl = new Label { Text = "⚡  RUN PREDICTION", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(3, 10, 20), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand };
            runBtn.Controls.Add(runLbl);
            sidePanel.Controls.Add(runBtn);

            // UPDATED NAV ITEMS (Added "Invest")
            string[] navIcons = { "▣", "💰", "◈", "◉", "◎", "✖" };
            string[] navLabels = { "Dashboard", "Invest Now", "Live Charts", "Alerts", "Settings", "Exit Dashboard" };

            for (int i = 0; i < navLabels.Length; i++)
            {
                Panel navRow = new Panel { Size = new Size(260, 42), Location = new Point(20, 294 + i * 50), Cursor = Cursors.Hand, Tag = navLabels[i] };
                navRow.Click += NavItem_Click;

                Label iconLbl = MakeLabel(navIcons[i], 14, 12, 11f, Color.FromArgb(100, 150, 120), true);
                Label textLbl = MakeLabel(navLabels[i], 45, 12, 10f, Color.FromArgb(100, 150, 120), false);

                // Highlight Dashboard as default
                if (i == 0) { textLbl.ForeColor = Color.FromArgb(0, 255, 136); iconLbl.ForeColor = Color.FromArgb(0, 255, 136); }

                navRow.Controls.Add(iconLbl);
                navRow.Controls.Add(textLbl);
                sidePanel.Controls.Add(navRow);

                // Pass click to panel
                iconLbl.Click += (s, e) => NavItem_Click(navRow, e);
                textLbl.Click += (s, e) => NavItem_Click(navRow, e);
            }
        }

        // NEW: Investment Overlay Logic
        private void BuildInvestOverlay()
        {
            investOverlay = new Panel();
            investOverlay.Size = new Size(400, 300);
            investOverlay.BackColor = Color.FromArgb(15, 25, 45);
            investOverlay.Visible = false;

            // Simple Border Paint
            investOverlay.Paint += (s, e) => {
                using (Pen p = new Pen(Color.FromArgb(0, 255, 136), 2))
                    e.Graphics.DrawRectangle(p, 0, 0, investOverlay.Width - 1, investOverlay.Height - 1);
            };

            Label title = MakeLabel("CONFIRM INVESTMENT", 20, 20, 14f, Color.White, true);

            investTypeDropdown = new ComboBox
            {
                Location = new Point(20, 70),
                Size = new Size(360, 30),
                BackColor = Color.FromArgb(10, 20, 35),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            investTypeDropdown.Items.AddRange(new string[] { "Invest by Amount ($)", "Invest by Number of Shares" });
            investTypeDropdown.SelectedIndex = 0;

            investInput = new TextBox
            {
                Location = new Point(20, 120),
                Size = new Size(360, 40),
                BackColor = Color.FromArgb(10, 20, 35),
                ForeColor = Color.FromArgb(0, 255, 136),
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle
            };

            Button btnBuy = new Button
            {
                Text = "CONFIRM PURCHASE",
                Location = new Point(20, 190),
                Size = new Size(360, 50),
                BackColor = Color.FromArgb(0, 180, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            btnBuy.Click += (s, e) => {
                string unit = investTypeDropdown.SelectedIndex == 0 ? "$" : "shares of";
                MessageBox.Show($"Successfully invested {investInput.Text} {unit} {companyDropdown.SelectedItem.ToString()}!", "Trade Success");
                investOverlay.Visible = false;
            };

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(160, 250),
                Size = new Size(80, 30),
                ForeColor = Color.Gray,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnCancel.Click += (s, e) => investOverlay.Visible = false;

            investOverlay.Controls.Add(title);
            investOverlay.Controls.Add(investTypeDropdown);
            investOverlay.Controls.Add(investInput);
            investOverlay.Controls.Add(btnBuy);
            investOverlay.Controls.Add(btnCancel);

            this.Controls.Add(investOverlay);
            investOverlay.BringToFront();
        }

        private void NavItem_Click(object sender, EventArgs e)
        {
            string menu = ((Panel)sender).Tag.ToString();

            if (menu == "Invest Now")
            {
                investOverlay.Location = new Point((this.Width - investOverlay.Width) / 2, (this.Height - investOverlay.Height) / 2);
                investOverlay.Visible = true;
                investOverlay.BringToFront();
                investInput.Focus();
            }
            else if (menu == "Exit Dashboard")
            {
                Application.Exit(); // closes entire app
            }
        }

        // ... (Keep all your existing methods: BuildTicker, BuildMainPanel, ChartPanel_Paint, OnCompanyChanged, etc.) ...
        // Ensure you include the helper methods like RoundedRect, MakeLabel, AddDivider from your original code.
        private void BuildTicker() { tickerPanel = new Panel(); tickerPanel.Dock = DockStyle.Top; tickerPanel.Height = 32; tickerPanel.BackColor = Color.FromArgb(4, 8, 18); this.Controls.Add(tickerPanel); tickerLabel = new Label(); tickerLabel.Text = tickerText + tickerText; tickerLabel.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold); tickerLabel.ForeColor = Color.FromArgb(0, 220, 110); tickerLabel.AutoSize = true; tickerLabel.Location = new Point(0, 8); tickerPanel.Controls.Add(tickerLabel); }
        private void BuildMainPanel() { mainPanel = new Panel(); mainPanel.Dock = DockStyle.Fill; mainPanel.BackColor = Color.FromArgb(5, 10, 20); this.Controls.Add(mainPanel); mainPanel.BringToFront(); Panel header = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.FromArgb(6, 13, 26) }; mainPanel.Controls.Add(header); companyNameLabel = MakeLabel("Apple Inc. — AAPL", 28, 18, 22f, Color.White, true); header.Controls.Add(companyNameLabel); }
        private void StartTimers() { tickerTimer = new System.Windows.Forms.Timer { Interval = 25 }; tickerTimer.Tick += (s, e) => { tickerOffset -= 1; if (Math.Abs(tickerOffset) >= tickerLabel.Width / 2) tickerOffset = 0; tickerLabel.Location = new Point(tickerOffset, 8); }; tickerTimer.Start(); }
        private Label MakeLabel(string text, int x, int y, float size, Color color, bool bold) { return new Label { Text = text, Location = new Point(x, y), Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), ForeColor = color, AutoSize = true, BackColor = Color.Transparent }; }
        private void AddDivider(Panel parent, int x, int y, int width) { Panel div = new Panel { Size = new Size(width, 1), Location = new Point(x, y), BackColor = Color.FromArgb(0, 255, 136, 25) }; parent.Controls.Add(div); }
        private GraphicsPath RoundedRect(Rectangle rect, int radius) { GraphicsPath path = new GraphicsPath(); path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90); path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90); path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90); path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90); path.CloseFigure(); return path; }
        private void OnCompanyChanged(object sender, EventArgs e) { companyNameLabel.Text = companyDropdown.SelectedItem.ToString(); }
        private void SidePanel_Paint(object s, PaintEventArgs e) { e.Graphics.DrawLine(new Pen(Color.FromArgb(30, 255, 136), 1), 299, 0, 299, sidePanel.Height); }
    }
}