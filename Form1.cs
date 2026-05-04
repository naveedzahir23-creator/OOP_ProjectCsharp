using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace oop
{
    public partial class Form1 : Form
    {
        Panel leftPanel, rightPanel;
        TextBox txtEmail, txtPassword;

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

        // ---------- HELPERS ----------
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
            return btn;
        }

        // ---------- LEFT PANEL ----------
        void BuildLeftPanel()
        {
            leftPanel = new Panel
            {
                Size = new Size(370, 540),
                BackColor = Color.FromArgb(6, 16, 32)
            };
            leftPanel.Paint += LeftPanel_Paint;
            Controls.Add(leftPanel);

            Panel logoBox = new Panel
            {
                Size = new Size(42, 42),
                Location = new Point(36, 36)
            };
            logoBox.Paint += LogoBox_Paint;
            leftPanel.Controls.Add(logoBox);

            leftPanel.Controls.Add(CreateLabel("TRADE VISION", 90, 40, 13, Color.White, true));
            leftPanel.Controls.Add(CreateLabel("STOCK INTELLIGENCE PLATFORM", 90, 62, 7, Color.FromArgb(0, 180, 80)));

            Panel chart = new Panel
            {
                Size = new Size(300, 160),
                Location = new Point(36, 120)
            };
            chart.Paint += ChartPanel_Paint;
            leftPanel.Controls.Add(chart);

            leftPanel.Controls.Add(CreateLabel("——  AI-POWERED", 36, 310, 8, Color.FromArgb(0, 255, 136), true));
            leftPanel.Controls.Add(CreateLabel("Trade Smarter.", 36, 332, 20, Color.White, true));
            leftPanel.Controls.Add(CreateLabel("Not Harder.", 36, 362, 20, Color.FromArgb(0, 255, 136), true));
            leftPanel.Controls.Add(CreateLabel("Real-time insights & advanced analytics.", 36, 400, 9, Color.FromArgb(100, 180, 130)));
        }

        // ---------- RIGHT PANEL ----------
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

            rightPanel.Controls.Add(CreateLabel("SECURE ACCESS", 60, 48, 8, Color.FromArgb(0, 255, 136), true));
            rightPanel.Controls.Add(CreateLabel("Welcome Back", 57, 68, 26, Color.White, true));
            rightPanel.Controls.Add(CreateLabel("Sign in to your TradeVision dashboard", 60, 108, 9, Color.FromArgb(100, 150, 120)));

            rightPanel.Controls.Add(CreateLabel("EMAIL ADDRESS", 60, 152, 8, Color.FromArgb(0, 255, 136), true));
            rightPanel.Controls.Add(CreateInput(60, 172, "trader@example.com", "✉", false, out txtEmail));

            rightPanel.Controls.Add(CreateLabel("PASSWORD", 60, 232, 8, Color.FromArgb(0, 255, 136), true));
            rightPanel.Controls.Add(CreateInput(60, 252, "Enter your password", "🔒", true, out txtPassword));

            rightPanel.Controls.Add(CreateButton("▶   ACCESS DASHBOARD", 60, 350));
        }

        // ---------- LOGIN — FIXED NAVIGATION ----------
        void LoginButton_Click(object s, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Empty field check
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your email and password.",
                    "TradeVision", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Credentials check
            if (email == "admin" && password == "1234")
            {
                Form2 dashboard = new Form2();

                // Jab dashboard band ho to poora app band ho
                dashboard.FormClosed += (sender, args) => Application.Exit();

                dashboard.Show();
                this.Hide(); // Login form hide karo
            }
            else
            {
                MessageBox.Show("Invalid email or password. Please try again.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        // ---------- PAINT ----------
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