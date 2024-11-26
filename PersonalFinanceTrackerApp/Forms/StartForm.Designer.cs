using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class StartForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel gradientPanel;
        private Label lblWelcome;
        private PictureBox placeholderGIF;
        private Button btnLogin;
        private Button btnRegister;
        private Controls.CustomRoundButton btnClose;
        private Controls.CustomRoundButton btnFullscreen;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Form settings
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1200, 800);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Gradient panel
            this.gradientPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(20, 20, 40)
            };

            // Welcome label
            this.lblWelcome = new Label
            {
                Text = "Welcome to Personal Finance Tracker",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 80
            };

            // Placeholder GIF
            this.placeholderGIF = new PictureBox
            {
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(600, 300),
                Location = new Point((1200 - 600) / 2, 100) // Centered horizontally
            };

            // Login button
            this.btnLogin = new Button
            {
                Text = "Login",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                BackColor = Color.FromArgb(90, 90, 240),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 60),
                Location = new Point(500, 800) // Initial off-screen position
            };
            this.btnLogin.Click += BtnLogin_Click;

            // Register button
            this.btnRegister = new Button
            {
                Text = "Register",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                BackColor = Color.FromArgb(60, 180, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 60),
                Location = new Point(750, 800) // Initial off-screen position
            };
            this.btnRegister.Click += BtnRegister_Click;

            // Close button
            this.btnClose = new Controls.CustomRoundButton
            {
                Text = "X",
                BackColor = Color.FromArgb(180, 50, 50),
                Location = new Point(1160, 20)
            };
            this.btnClose.Click += BtnClose_Click;

            // Fullscreen button
            this.btnFullscreen = new Controls.CustomRoundButton
            {
                Text = "□",
                BackColor = Color.FromArgb(60, 60, 60),
                Location = new Point(1120, 20)
            };
            this.btnFullscreen.Click += BtnFullscreen_Click;

            // Add controls to gradient panel in correct order
            this.gradientPanel.Controls.Add(this.lblWelcome);
            this.gradientPanel.Controls.Add(this.placeholderGIF); // Add GIF first
            this.gradientPanel.Controls.Add(this.btnLogin);      // Add buttons after
            this.gradientPanel.Controls.Add(this.btnRegister);
            this.gradientPanel.Controls.Add(this.btnClose);
            this.gradientPanel.Controls.Add(this.btnFullscreen);

            // Add gradient panel to the form
            this.Controls.Add(this.gradientPanel);
        }
    }
}
