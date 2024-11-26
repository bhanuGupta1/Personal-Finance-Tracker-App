using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class StartForm : Form
    {
        private Timer buttonAnimationTimer;
        private Random random;
        private const int AnimationSpeed = 20; // Increased speed for faster animation

        private int loginButtonStartX; // Starting X position for Login button
        private int registerButtonStartX; // Starting X position for Register button

        public StartForm()
        {
            InitializeComponent();

            // Enable double buffering for smoother rendering
            DoubleBuffered = true;

            // Initialize random generator
            random = new Random();

            // Initialize animation timer
            buttonAnimationTimer = new Timer { Interval = 16 };
            buttonAnimationTimer.Tick += ButtonAnimationTimer_Tick;

            // Form events
            this.Load += StartForm_Load;
            this.SizeChanged += StartForm_SizeChanged; // Adjust layout on resize
        }

        private void StartForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Make the form full screen
                this.WindowState = FormWindowState.Maximized;
                this.FormBorderStyle = FormBorderStyle.None;

                // Load assets and initialize UI
                LoadAssets();

                // Initialize button positions for animation
                loginButtonStartX = -btnLogin.Width; // Start off-screen to the left
                registerButtonStartX = this.ClientSize.Width + btnRegister.Width; // Start off-screen to the right

                btnLogin.Left = loginButtonStartX;
                btnRegister.Left = registerButtonStartX;

                // Start button animation
                buttonAnimationTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during form initialization: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartForm_SizeChanged(object sender, EventArgs e)
        {
            // Adjust positions dynamically on resize
            AdjustButtonPositions();
        }

        private void LoadAssets()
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
                        gradientPanel.BackgroundImage = Image.FromStream(stream);
                        gradientPanel.BackgroundImageLayout = ImageLayout.Stretch;
                    }
                }

                // Load GIF
                string gifPath = Path.Combine(assetsPath, "giphy.gif");
                if (File.Exists(gifPath))
                {
                    placeholderGIF.Image = Image.FromFile(gifPath);
                    placeholderGIF.SizeMode = PictureBoxSizeMode.Zoom;

                    // Center the GIF dynamically
                    placeholderGIF.Size = new Size(600, 400);
                    placeholderGIF.Location = new Point(
                        (this.ClientSize.Width - placeholderGIF.Width) / 2,
                        100
                    );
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
            if (btnLogin != null)
            {
                btnLogin.Top = this.ClientSize.Height - 300; // Final Y position for Login
                btnLogin.Left = centerX - btnLogin.Width - buttonSpacing; // Centered to the left
            }

            if (btnRegister != null)
            {
                btnRegister.Top = this.ClientSize.Height - 300; // Final Y position for Register
                btnRegister.Left = centerX + buttonSpacing; // Centered to the right
            }

            // Adjust About Us and Need Help buttons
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

            // Adjust Subscription Details and Extra Feature buttons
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
        }

        private void ButtonAnimationTimer_Tick(object sender, EventArgs e)
        {
            // Slide Login button in from the left
            if (btnLogin.Left < (this.ClientSize.Width / 2 - btnLogin.Width - 20))
            {
                btnLogin.Left += AnimationSpeed;
            }

            // Slide Register button in from the right
            if (btnRegister.Left > (this.ClientSize.Width / 2 + 20))
            {
                btnRegister.Left -= AnimationSpeed;
            }

            // Stop animation once both buttons are in position
            if (btnLogin.Left >= (this.ClientSize.Width / 2 - btnLogin.Width - 20) &&
                btnRegister.Left <= (this.ClientSize.Width / 2 + 20))
            {
                buttonAnimationTimer.Stop();
                AdjustButtonPositions(); // Final adjustment to ensure alignment
            }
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
