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
        private const int AnimationSpeed = 10;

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
        }

        private void StartForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Load assets and initialize UI
                LoadAssets();

                // Start button animation
                buttonAnimationTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during form initialization: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading assets: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonAnimationTimer_Tick(object sender, EventArgs e)
        {
            // Slide buttons in from the bottom
            if (btnLogin.Top > 400)
            {
                btnLogin.Top -= AnimationSpeed;
                btnRegister.Top -= AnimationSpeed;
            }
            else
            {
                buttonAnimationTimer.Stop();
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

                // Show Dashboard instead of returning to StartForm
                if (loginForm.DialogResult == DialogResult.OK)
                {
                    using (var dashboardForm = new DashboardForm())
                    {
                        dashboardForm.ShowDialog();
                    }
                }
                Application.Exit(); // Close the application after Login
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            using (var registerForm = new RegisterForm())
            {
                this.Hide();
                registerForm.ShowDialog();

                // Show Dashboard instead of returning to StartForm
                if (registerForm.DialogResult == DialogResult.OK)
                {
                    using (var dashboardForm = new DashboardForm())
                    {
                        dashboardForm.ShowDialog();
                    }
                }
                Application.Exit(); // Close the application after Register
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
