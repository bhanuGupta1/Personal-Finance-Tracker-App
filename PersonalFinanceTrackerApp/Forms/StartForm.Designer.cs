using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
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
        private PictureBox placeholderGIF; // Placeholder for the cool GIF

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
            this.components = new System.ComponentModel.Container();
            this.Text = "Personal Finance Tracker";
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(30, 30, 50);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(800, 500);

            // Gradient Panel
            this.gradientPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            this.gradientPanel.Paint += GradientPanel_Paint;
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

            // Placeholder GIF
            this.placeholderGIF = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(400, 200),
                Location = new Point((this.ClientSize.Width - 400) / 2, 120) // Center the GIF
            };
            this.gradientPanel.Controls.Add(this.placeholderGIF);

            // Load GIF from bin\Debug
            string gifPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "giphy.gif");
            if (File.Exists(gifPath))
            {
                this.placeholderGIF.Image = Image.FromFile(gifPath);
            }
            else
            {
                MessageBox.Show($"GIF not found at {gifPath}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Login Button
            this.btnLogin = new Button
            {
                Text = "Login",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(90, 90, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 50)
            };
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Click += BtnLogin_Click;
            this.gradientPanel.Controls.Add(this.btnLogin);

            // Register Button
            this.btnRegister = new Button
            {
                Text = "Register",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(60, 150, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 50)
            };
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.Click += BtnRegister_Click;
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
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Application.Exit();
            this.gradientPanel.Controls.Add(btnClose);

            // Fullscreen Button
            var btnFullscreen = new Button
            {
                Text = "🔳",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(50, 50, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(40, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnFullscreen.FlatAppearance.BorderSize = 0;
            btnFullscreen.Click += (s, e) => ToggleFullscreen();
            this.gradientPanel.Controls.Add(btnFullscreen);

            // Position Controls Dynamically on Form Load
            this.Load += StartForm_Load;
        }

        private void StartForm_Load(object sender, EventArgs e)
        {
            int centerX = this.ClientSize.Width / 2;

            // Set Login Button Position
            this.btnLogin.Location = new Point(centerX - (this.btnLogin.Width / 2), 350);

            // Set Register Button Position
            this.btnRegister.Location = new Point(centerX - (this.btnRegister.Width / 2), 420);

            // Set Close Button Position
            var btnClose = this.gradientPanel.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "X");
            if (btnClose != null)
            {
                btnClose.Location = new Point(this.ClientSize.Width - btnClose.Width - 10, 10);
            }

            // Set Fullscreen Button Position
            var btnFullscreen = this.gradientPanel.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "🔳");
            if (btnFullscreen != null)
            {
                btnFullscreen.Location = new Point(this.ClientSize.Width - btnFullscreen.Width - 60, 10);
            }

            // Re-center GIF
            this.placeholderGIF.Location = new Point((this.ClientSize.Width - this.placeholderGIF.Width) / 2, 120);
        }
    }
}
