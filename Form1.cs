using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MySql.Data.MySqlClient;   // Install: NuGet > MySql.Data

namespace oop
{
    public partial class Form1 : Form
    {
        // ──────────────────────────────────────────────────
        //  DATABASE SETTINGS  ← change these three values
        // ──────────────────────────────────────────────────
        private const string DB_HOST = "localhost";
        private const string DB_NAME = "projectoop";   // ← your DB
        private const string DB_USER = "root";
        private const string DB_PASSWORD = "wc2028aus@naveed";     // ← your password
        private const string DB_TABLE = "users";      // ← your table
        //   Expected table columns: email VARCHAR, password VARCHAR
        //   CREATE TABLE users (
        //       id       INT AUTO_INCREMENT PRIMARY KEY,
        //       email    VARCHAR(255) NOT NULL UNIQUE,
        //       password VARCHAR(255) NOT NULL
        //   );
        // ──────────────────────────────────────────────────

        private string ConnectionString =>
            $"Server={DB_HOST};Database={DB_NAME};Uid={DB_USER};Pwd={DB_PASSWORD};";

        Panel leftPanel, rightPanel;
        TextBox txtEmail, txtPassword;

        // Mode toggle
        bool isSignUp = false;
        Label lblToggleMode;
        Panel btnAction;
        Label lblActionBtn;
        Label lblTitle;
        Label lblSubtitle;
        Label lblSecure;

        public Form1()
        {
            this.Text = "TradeVision  —  Stock Intelligence Platform";
            this.Size = new Size(900, 570);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(10, 15, 30);

            BuildLeftPanel();
            BuildRightPanel();
        }

        // ─────────────────────── HELPERS ───────────────────────
        Label CreateLabel(string text, int x, int y, int size, Color color, bool bold = false)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = color,
                AutoSize = true
            };
        }

        Panel CreateInput(int x, int y, string placeholder, string icon, bool isPassword, out TextBox txt)
        {
            Panel panel = new Panel
            {
                Size = new Size(400, 42),
                Location = new Point(x, y),
                BackColor = Color.FromArgb(12, 22, 40)
            };
            panel.Paint += InputPanel_Paint;

            Label ic = new Label
            {
                Text = icon,
                Location = new Point(12, 10),
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(0, 180, 80),
                AutoSize = true
            };

            txt = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Location = new Point(44, 10),
                Size = new Size(330, 28),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.White,
                BackColor = panel.BackColor,
                PlaceholderText = placeholder
            };

            if (isPassword) txt.PasswordChar = '●';

            panel.Controls.Add(ic);
            panel.Controls.Add(txt);
            return panel;
        }

        Panel CreateButton(string text, int x, int y)
        {
            Panel btn = new Panel
            {
                Size = new Size(400, 44),
                Location = new Point(x, y),
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(0, 200, 85)
            };
            btn.Paint += LoginButton_Paint;
            btn.Click += LoginButton_Click;

            Label lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(5, 14, 26),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            lbl.Click += LoginButton_Click;

            btn.Controls.Add(lbl);
            lblActionBtn = lbl;
            return btn;
        }

        // ─────────────────────── LEFT PANEL (UNCHANGED) ───────────────────────
        void BuildLeftPanel()
        {
            leftPanel = new Panel
            {
                Size = new Size(370, 540),
                BackColor = Color.FromArgb(6, 16, 32)
            };
            leftPanel.Paint += LeftPanel_Paint;
            Controls.Add(leftPanel);

            Panel logoBox = new Panel { Size = new Size(42, 42), Location = new Point(36, 36) };
            logoBox.Paint += LogoBox_Paint;
            leftPanel.Controls.Add(logoBox);

            leftPanel.Controls.Add(CreateLabel("TRADE VISION", 90, 40, 13, Color.White, true));
            leftPanel.Controls.Add(CreateLabel("STOCK INTELLIGENCE PLATFORM", 90, 62, 7, Color.FromArgb(0, 180, 80)));

            Panel chart = new Panel { Size = new Size(300, 160), Location = new Point(36, 120) };
            chart.Paint += ChartPanel_Paint;
            leftPanel.Controls.Add(chart);

            leftPanel.Controls.Add(CreateLabel("——  AI-POWERED", 36, 310, 8, Color.FromArgb(0, 255, 136), true));
            leftPanel.Controls.Add(CreateLabel("Trade Smarter.", 36, 332, 20, Color.White, true));
            leftPanel.Controls.Add(CreateLabel("Not Harder.", 36, 362, 20, Color.FromArgb(0, 255, 136), true));
            leftPanel.Controls.Add(CreateLabel("Real-time insights & advanced analytics.", 36, 400, 9, Color.FromArgb(100, 180, 130)));
        }

        // ─────────────────────── RIGHT PANEL ───────────────────────
        void BuildRightPanel()
        {
            rightPanel = new Panel
            {
                Size = new Size(528, 540),
                Location = new Point(370, 0),
                BackColor = Color.FromArgb(7, 13, 26)
            };
            rightPanel.Paint += RightPanel_Paint;
            Controls.Add(rightPanel);

            // Dynamic labels (updated when toggling Login ↔ Sign Up)
            lblSecure = CreateLabel("SECURE ACCESS", 60, 48, 8, Color.FromArgb(0, 255, 136), true);
            rightPanel.Controls.Add(lblSecure);

            lblTitle = CreateLabel("Welcome Back", 57, 68, 26, Color.White, true);
            rightPanel.Controls.Add(lblTitle);

            lblSubtitle = CreateLabel("Sign in to your TradeVision dashboard", 60, 108, 9, Color.FromArgb(100, 150, 120));
            rightPanel.Controls.Add(lblSubtitle);

            rightPanel.Controls.Add(CreateLabel("EMAIL ADDRESS", 60, 152, 8, Color.FromArgb(0, 255, 136), true));
            rightPanel.Controls.Add(CreateInput(60, 172, "trader@example.com", "✉", false, out txtEmail));

            rightPanel.Controls.Add(CreateLabel("PASSWORD", 60, 232, 8, Color.FromArgb(0, 255, 136), true));
            rightPanel.Controls.Add(CreateInput(60, 252, "Enter your password", "🔒", true, out txtPassword));

            btnAction = CreateButton("▶   ACCESS DASHBOARD", 60, 350);
            rightPanel.Controls.Add(btnAction);

            // Toggle link: "Don't have an account? Sign Up"
            lblToggleMode = new Label
            {
                Location = new Point(60, 410),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(0, 200, 100),
                Cursor = Cursors.Hand,
                Text = "Don't have an account?  Sign Up"
            };
            lblToggleMode.Click += ToggleMode_Click;
            rightPanel.Controls.Add(lblToggleMode);
        }

        // ─────────────────────── TOGGLE LOGIN / SIGN UP ───────────────────────
        void ToggleMode_Click(object s, EventArgs e)
        {
            // When called programmatically after signup, don't flip the flag again
            if (s != null) isSignUp = !isSignUp;

            if (isSignUp)
            {
                lblSecure.Text = "CREATE ACCOUNT";
                lblTitle.Text = "Join TradeVision";
                lblSubtitle.Text = "Create your TradeVision account";
                if (lblActionBtn != null) lblActionBtn.Text = "▶   CREATE ACCOUNT";
                lblToggleMode.Text = "Already have an account?  Log In";
            }
            else
            {
                lblSecure.Text = "SECURE ACCESS";
                lblTitle.Text = "Welcome Back";
                lblSubtitle.Text = "Sign in to your TradeVision dashboard";
                if (lblActionBtn != null) lblActionBtn.Text = "▶   ACCESS DASHBOARD";
                lblToggleMode.Text = "Don't have an account?  Sign Up";
            }

            txtEmail.Clear();
            txtPassword.Clear();
        }

        // ─────────────────────── BUTTON CLICK ───────────────────────
        void LoginButton_Click(object s, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your email and password.",
                    "TradeVision", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isSignUp)
                HandleSignUp(email, password);
            else
                HandleLogin(email, password);
        }

        // ─────────────────────── LOGIN (reads from DB) ───────────────────────
        void HandleLogin(string email, string password)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    string query = $"SELECT COUNT(*) FROM `{DB_TABLE}` " +
                                   "WHERE email = @email AND password = @password";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@password", password);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            // ✅ Credentials matched — open dashboard
                            Form2 dashboard = new Form2();
                            dashboard.FormClosed += (sender, args) => Application.Exit();
                            dashboard.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid email or password. Please try again.",
                                "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtPassword.Clear();
                            txtPassword.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error:\n{ex.Message}",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────── SIGN UP (inserts into DB) ───────────────────────
        void HandleSignUp(string email, string password)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();

                    // Check if email already exists
                    string checkQuery = $"SELECT COUNT(*) FROM `{DB_TABLE}` WHERE email = @email";
                    using (var checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@email", email);
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (exists > 0)
                        {
                            MessageBox.Show("An account with this email already exists.\nPlease log in instead.",
                                "Email Taken", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Insert new user
                    string insertQuery = $"INSERT INTO `{DB_TABLE}` (email, password) " +
                                         "VALUES (@email, @password)";

                    using (var insertCmd = new MySqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@email", email);
                        insertCmd.Parameters.AddWithValue("@password", password);
                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Account created successfully! You can now log in.",
                        "Welcome to TradeVision", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // ✅ Auto-switch back to login after successful signup
                    isSignUp = true;           // ToggleMode will flip it to false
                    ToggleMode_Click(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error:\n{ex.Message}",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────── PAINT (ALL UNCHANGED) ───────────────────────
        void LeftPanel_Paint(object s, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen p = new Pen(Color.FromArgb(15, 0, 255, 136)))
            {
                g.DrawEllipse(p, 180, -80, 280, 280);
                g.DrawEllipse(p, -60, 340, 180, 180);
            }

            using (Pen p = new Pen(Color.FromArgb(13, 32, 64)))
                g.DrawLine(p, 369, 0, 369, 540);
        }

        void LogoBox_Paint(object s, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var b = new LinearGradientBrush(new Point(0, 0), new Point(42, 42),
                Color.FromArgb(0, 180, 70), Color.FromArgb(0, 255, 136)))
            {
                var path = RoundedRect(new Rectangle(0, 0, 42, 42), 10);
                g.FillPath(b, path);
            }

            g.DrawString("📈", new Font("Segoe UI", 14), Brushes.White, 8, 8);
        }

        void ChartPanel_Paint(object s, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Point[] pts = {
                new Point(0,120), new Point(40,100), new Point(70,115),
                new Point(100,80), new Point(130,55), new Point(160,65),
                new Point(190,35), new Point(220,45), new Point(255,20),
                new Point(300,10)
            };

            using (Pen p = new Pen(Color.FromArgb(0, 255, 136), 2))
                g.DrawLines(p, pts);
        }

        void InputPanel_Paint(object s, PaintEventArgs e)
        {
            var g = e.Graphics;
            var p = (Panel)s;
            var rect = new Rectangle(0, 0, p.Width - 1, p.Height - 1);

            using (var path = RoundedRect(rect, 8))
            using (var pen = new Pen(Color.FromArgb(0, 255, 136, 30)))
                g.DrawPath(pen, path);
        }

        void LoginButton_Paint(object s, PaintEventArgs e)
        {
            var g = e.Graphics;
            var p = (Panel)s;

            using (var b = new LinearGradientBrush(new Point(0, 0), new Point(p.Width, 0),
                Color.FromArgb(0, 170, 70), Color.FromArgb(0, 255, 136)))
            using (var path = RoundedRect(new Rectangle(0, 0, p.Width, p.Height), 8))
                g.FillPath(b, path);
        }

        void RightPanel_Paint(object s, PaintEventArgs e)
        {
            var g = e.Graphics;
            using (Pen p = new Pen(Color.FromArgb(0, 255, 136, 40)))
                g.DrawLine(p, 0, 538, 528, 538);
        }

        GraphicsPath RoundedRect(Rectangle r, int rad)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, rad * 2, rad * 2, 180, 90);
            path.AddArc(r.Right - rad * 2, r.Y, rad * 2, rad * 2, 270, 90);
            path.AddArc(r.Right - rad * 2, r.Bottom - rad * 2, rad * 2, rad * 2, 0, 90);
            path.AddArc(r.X, r.Bottom - rad * 2, rad * 2, rad * 2, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}