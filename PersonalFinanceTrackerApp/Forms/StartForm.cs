using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class StartForm : Form
    {
        private Timer buttonAnimationTimer;
        private const float AnimationSpeed = 0.015f;
        private float loginButtonProgress = 0;
        private float registerButtonProgress = 0;
        private int targetLoginX;
        private int targetRegisterX;
        private int loginStartX;
        private int registerStartX;
        private Image backgroundImage;
        private Image gifImage;

        public StartForm()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.DoubleBuffer |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            InitializeComponent();

            buttonAnimationTimer = new Timer { Interval = 20 };
            buttonAnimationTimer.Tick += ButtonAnimationTimer_Tick;

            this.Load += StartForm_Load;
            this.SizeChanged += StartForm_SizeChanged;
            this.Shown += StartForm_Shown;

            ConfigureButtons();
        }

        private void ConfigureButtons()
        {
            foreach (Control control in gradientPanel.Controls)
            {
                if (control is Button btn && !(control is Controls.CustomRoundButton))
                {
                    btn.UseVisualStyleBackColor = true;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 60);
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 40);
                }
            }
        }

        private void StartForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.WindowState = FormWindowState.Maximized;
                this.FormBorderStyle = FormBorderStyle.None;

                LoadAssetsAsync();

                loginStartX = -btnLogin.Width;
                registerStartX = this.ClientSize.Width + btnRegister.Width;
                targetLoginX = (this.ClientSize.Width / 2) - btnLogin.Width - 20;
                targetRegisterX = (this.ClientSize.Width / 2) + 20;

                btnLogin.Left = loginStartX;
                btnRegister.Left = registerStartX;

                AdjustButtonPositions();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during form initialization: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartForm_Shown(object sender, EventArgs e)
        {
            buttonAnimationTimer.Start();
        }

        private async void LoadAssetsAsync()
        {
            try
            {
                string assetsPath = Path.Combine(Application.StartupPath, "Assets");

                // Load background
                string bgPath = Path.Combine(assetsPath, "background.jpg");
                if (File.Exists(bgPath))
                {
                    using (var stream = new FileStream(bgPath, FileMode.Open, FileAccess.Read))
                    {
                        backgroundImage?.Dispose();
                        backgroundImage = Image.FromStream(stream);
                        gradientPanel.BackgroundImage = backgroundImage;
                        gradientPanel.BackgroundImageLayout = ImageLayout.Stretch;
                    }
                }

                // Load GIF
                string gifPath = Path.Combine(assetsPath, "giphy.gif");
                if (File.Exists(gifPath))
                {
                    gifImage?.Dispose();
                    gifImage = Image.FromFile(gifPath);
                    placeholderGIF.Image = gifImage;
                    placeholderGIF.SizeMode = PictureBoxSizeMode.Zoom;
                    placeholderGIF.Size = new Size(600, 400);
                    CenterGif();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading assets: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AdjustButtonPositions()
        {
            int centerX = this.ClientSize.Width / 2;
            int buttonSpacing = 20;

            // Set target positions for buttons after animation
            targetLoginX = centerX - btnLogin.Width - buttonSpacing;
            targetRegisterX = centerX + buttonSpacing;

            if (btnLogin != null)
            {
                btnLogin.Top = this.ClientSize.Height - 300; // Final Y position for Login
            }

            if (btnRegister != null)
            {
                btnRegister.Top = this.ClientSize.Height - 300; // Final Y position for Register
            }

            // Adjust other buttons
            if (btnAboutUs != null)
            {
                btnAboutUs.Top = this.ClientSize.Height - 220;
                btnAboutUs.Left = centerX - btnAboutUs.Width - buttonSpacing;
            }

            if (btnNeedHelp != null)
            {
                btnNeedHelp.Top = this.ClientSize.Height - 220;
                btnNeedHelp.Left = centerX + buttonSpacing;
            }

            if (btnSubscriptionDetails != null)
            {
                btnSubscriptionDetails.Top = this.ClientSize.Height - 140;
                btnSubscriptionDetails.Left = centerX - btnSubscriptionDetails.Width - buttonSpacing;
            }

            if (btnExtraFeature != null)
            {
                btnExtraFeature.Top = this.ClientSize.Height - 140;
                btnExtraFeature.Left = centerX + buttonSpacing;
            }

            // Close Button
            if (btnClose != null)
            {
                btnClose.Top = this.ClientSize.Height - 80;
                btnClose.Left = centerX - btnClose.Width / 2;
            }
        }

        private void ButtonAnimationTimer_Tick(object sender, EventArgs e)
        {
            // Easing for smoother animation
            loginButtonProgress = Math.Min(loginButtonProgress + AnimationSpeed, 1.0f);
            registerButtonProgress = Math.Min(registerButtonProgress + AnimationSpeed, 1.0f);

            // Calculate eased positions
            btnLogin.Left = (int)(loginStartX + (targetLoginX - loginStartX) * EaseOutQuad(loginButtonProgress));
            btnRegister.Left = (int)(registerStartX + (targetRegisterX - registerStartX) * EaseOutQuad(registerButtonProgress));

            // Stop animation once both buttons reach their target positions
            if (loginButtonProgress >= 1.0f && registerButtonProgress >= 1.0f)
            {
                buttonAnimationTimer.Stop();
            }
        }

        private float EaseOutQuad(float t)
        {
            return t * (2 - t); // Smooth easing function
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnFullscreen_Click(object sender, EventArgs e)
        {
            this.WindowState = this.WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            using (var loginForm = new LoginForm())
            {
                this.Hide();
                loginForm.ShowDialog();

               
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            using (var registerForm = new RegisterForm())
            {
                this.Hide();
                registerForm.ShowDialog();

               
            }
        }

        private void BtnAboutUs_Click(object sender, EventArgs e)
        {
            using (var aboutUsForm = new AboutUsForm())
            {
                aboutUsForm.ShowDialog();
            }
        }

        private void BtnNeedHelp_Click(object sender, EventArgs e)
        {
            using (var needHelpForm = new NeedHelpForm())
            {
                needHelpForm.ShowDialog();
            }
        }

        private void BtnSubscriptionDetails_Click(object sender, EventArgs e)
        {
            using (var subscriptionDetailsForm = new SubscriptionDetailsForm())
            {
                subscriptionDetailsForm.ShowDialog();
            }
        }

        private void BtnExtraFeature_Click(object sender, EventArgs e)
        {
            using (var extraFeatureForm = new ExtraFeatureForm())
            {
                extraFeatureForm.ShowDialog();
            }
        }
    }
}
