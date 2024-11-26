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
