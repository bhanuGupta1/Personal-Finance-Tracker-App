using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class StartForm
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblWelcome;
        private Panel gradientPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // Initialize the form
            this.components = new System.ComponentModel.Container();
            this.Text = "Personal Finance Tracker";
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 50);

            // Gradient Panel
            this.gradientPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            this.gradientPanel.Paint += new PaintEventHandler(this.GradientPanel_Paint);
            this.Controls.Add(this.gradientPanel);

            // Welcome Label
            this.lblWelcome = new Label
            {
                Text = "Welcome to Personal Finance Tracker",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 100
            };
            this.gradientPanel.Controls.Add(this.lblWelcome);

            // Login Button
            this.btnLogin = new Button
            {
                Text = "Login",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(90, 90, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 50),
                Location = new Point((this.ClientSize.Width - 200) / 2, 200)
            };
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Click += new EventHandler(this.BtnLogin_Click);
            this.gradientPanel.Controls.Add(this.btnLogin);

            // Register Button
            this.btnRegister = new Button
            {
                Text = "Register",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(60, 150, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 50),
                Location = new Point((this.ClientSize.Width - 200) / 2, 280)
            };
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.Click += new EventHandler(this.BtnRegister_Click);
            this.gradientPanel.Controls.Add(this.btnRegister);

            // Close Button
            var btnClose = new Button
            {
                Text = "X",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(180, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(40, 40),
                Location = new Point(this.ClientSize.Width - 50, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Application.Exit();
            this.gradientPanel.Controls.Add(btnClose);
        }

        private void GradientPanel_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.gradientPanel.ClientRectangle,
                Color.FromArgb(30, 30, 50),
                Color.FromArgb(60, 60, 90),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.gradientPanel.ClientRectangle);
            }
        }
    }
}
