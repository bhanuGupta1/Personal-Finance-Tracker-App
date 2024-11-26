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
        private Button btnAboutUs;
        private Button btnNeedHelp;
        private Button btnSubscriptionDetails;
        private Button btnExtraFeature;
        private Controls.CustomRoundButton btnClose;
        private Controls.CustomRoundButton btnFullscreen;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                buttonAnimationTimer?.Dispose();
                backgroundImage?.Dispose();
                gifImage?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Form settings
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1920, 1080);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Enable double buffering for gradient panel
            this.gradientPanel = new Panel();
            this.gradientPanel.Dock = DockStyle.Fill;
            this.gradientPanel.BackColor = Color.FromArgb(20, 20, 40);
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, gradientPanel, new object[] { true });

            // Welcome label with optimized text rendering
            this.lblWelcome = new Label
            {
                Text = "Welcome to Personal Finance Tracker",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 80,
                UseCompatibleTextRendering = true
            };

            // Optimized PictureBox for GIF
            this.placeholderGIF = new PictureBox
            {
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(600, 300),
                Location = new Point((1200 - 600) / 2, 100)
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
                UseVisualStyleBackColor = true
            };

            // Register button
            this.btnRegister = new Button
            {
                Text = "Register",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                BackColor = Color.FromArgb(60, 180, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 60),
                UseVisualStyleBackColor = true
            };

            // About Us button
            this.btnAboutUs = new Button
            {
                Text = "About Us",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(50, 50, 120),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 50),
                UseVisualStyleBackColor = true
            };

            // Need Help button
            this.btnNeedHelp = new Button
            {
                Text = "Need Help?",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(50, 100, 150),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 50),
                UseVisualStyleBackColor = true
            };

            // Subscription Details button
            this.btnSubscriptionDetails = new Button
            {
                Text = "Subscription Details",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(100, 150, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(250, 50),
                UseVisualStyleBackColor = true
            };

            // Extra Feature button
            this.btnExtraFeature = new Button
            {
                Text = "Extra Feature",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.FromArgb(150, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 50),
                UseVisualStyleBackColor = true
            };

            // Close button
            this.btnClose = new Controls.CustomRoundButton
            {
                Text = "X",
                BackColor = Color.FromArgb(180, 50, 50),
                Size = new Size(40, 40)
            };

            // Fullscreen button
            this.btnFullscreen = new Controls.CustomRoundButton
            {
                Text = "□",
                BackColor = Color.FromArgb(60, 60, 60),
                Size = new Size(40, 40)
            };

            // Add click handlers
            this.btnLogin.Click += BtnLogin_Click;
            this.btnRegister.Click += BtnRegister_Click;
            this.btnAboutUs.Click += BtnAboutUs_Click;
            this.btnNeedHelp.Click += BtnNeedHelp_Click;
            this.btnSubscriptionDetails.Click += BtnSubscriptionDetails_Click;
            this.btnExtraFeature.Click += BtnExtraFeature_Click;
            this.btnClose.Click += BtnClose_Click;
            this.btnFullscreen.Click += BtnFullscreen_Click;

            // Configure hover states for buttons
            foreach (Button btn in new[] { btnLogin, btnRegister, btnAboutUs, btnNeedHelp, btnSubscriptionDetails, btnExtraFeature })
            {
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 60);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
            }

            // Add controls to gradient panel in proper order
            this.gradientPanel.Controls.Add(this.btnClose);
            this.gradientPanel.Controls.Add(this.btnFullscreen);
            this.gradientPanel.Controls.Add(this.lblWelcome);
            this.gradientPanel.Controls.Add(this.placeholderGIF);
            this.gradientPanel.Controls.Add(this.btnLogin);
            this.gradientPanel.Controls.Add(this.btnRegister);
            this.gradientPanel.Controls.Add(this.btnAboutUs);
            this.gradientPanel.Controls.Add(this.btnNeedHelp);
            this.gradientPanel.Controls.Add(this.btnSubscriptionDetails);
            this.gradientPanel.Controls.Add(this.btnExtraFeature);

            // Add gradient panel to form
            this.Controls.Add(this.gradientPanel);

            // Set tab order
            this.btnLogin.TabIndex = 0;
            this.btnRegister.TabIndex = 1;
            this.btnAboutUs.TabIndex = 2;
            this.btnNeedHelp.TabIndex = 3;
            this.btnSubscriptionDetails.TabIndex = 4;
            this.btnExtraFeature.TabIndex = 5;
            this.btnClose.TabIndex = 6;
            this.btnFullscreen.TabIndex = 7;
        }
    }
}