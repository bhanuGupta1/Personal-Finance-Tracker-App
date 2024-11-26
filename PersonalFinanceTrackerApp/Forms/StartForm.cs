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

        private void CenterGif()
        {
            if (placeholderGIF?.Image != null)
            {
                placeholderGIF.Location = new Point(
                    (this.ClientSize.Width - placeholderGIF.Width) / 2,
                    100
                );
            }
        }

        private void StartForm_SizeChanged(object sender, EventArgs e)
        {
            this.SuspendLayout();
            AdjustButtonPositions();
            CenterGif();
            this.ResumeLayout(false);
        }

        private void AdjustButtonPositions()
        {
            if (!this.IsHandleCreated || this.IsDisposed) return;

            int centerX = this.ClientSize.Width / 2;
            int buttonSpacing = 20;
            int baseY = this.ClientSize.Height - 300;

            targetLoginX = centerX - btnLogin.Width - buttonSpacing;
            targetRegisterX = centerX + buttonSpacing;

            if (loginButtonProgress >= 1.0f)
                btnLogin.Left = targetLoginX;
            if (registerButtonProgress >= 1.0f)
                btnRegister.Left = targetRegisterX;

            btnLogin.Top = baseY;
            btnRegister.Top = baseY;
            btnAboutUs.Top = baseY + 80;
            btnNeedHelp.Top = baseY + 80;
            btnSubscriptionDetails.Top = baseY + 160;
            btnExtraFeature.Top = baseY + 160;
            btnClose.Top = baseY + 220;

            btnAboutUs.Left = centerX - btnAboutUs.Width - buttonSpacing;
            btnNeedHelp.Left = centerX + buttonSpacing;
            btnSubscriptionDetails.Left = centerX - btnSubscriptionDetails.Width - buttonSpacing;
            btnExtraFeature.Left = centerX + buttonSpacing;
            btnClose.Left = centerX - btnClose.Width / 2;

            // Adjust fullscreen button relative to close button
            if (btnFullscreen != null)
            {
                btnFullscreen.Top = btnClose.Top;
                btnFullscreen.Left = btnClose.Left - btnFullscreen.Width - 10;
            }
        }

        private void ButtonAnimationTimer_Tick(object sender, EventArgs e)
        {
            bool needsInvalidate = false;

            if (loginButtonProgress < 1.0f)
            {
                loginButtonProgress = Math.Min(loginButtonProgress + AnimationSpeed, 1.0f);
                btnLogin.Left = (int)(loginStartX + (targetLoginX - loginStartX) * EaseOutCubic(loginButtonProgress));
                needsInvalidate = true;
            }

            if (registerButtonProgress < 1.0f)
            {
                registerButtonProgress = Math.Min(registerButtonProgress + AnimationSpeed, 1.0f);
                btnRegister.Left = (int)(registerStartX + (targetRegisterX - registerStartX) * EaseOutCubic(registerButtonProgress));
                needsInvalidate = true;
            }

            if (loginButtonProgress >= 1.0f && registerButtonProgress >= 1.0f)
            {
                buttonAnimationTimer.Stop();
            }

            if (needsInvalidate)
            {
                btnLogin.Invalidate();
                btnRegister.Invalidate();
            }
        }

        private float EaseOutCubic(float t)
        {
            return 1 - (float)Math.Pow(1 - t, 3);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            buttonAnimationTimer?.Dispose();
            backgroundImage?.Dispose();
            gifImage?.Dispose();
            base.OnFormClosing(e);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnFullscreen_Click(object sender, EventArgs e)
        {
            this.WindowState = this.WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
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