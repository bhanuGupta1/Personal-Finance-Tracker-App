using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class StartForm : Form
    {
        private Timer buttonAnimationTimer;
        private int animationStep;
        private const int AnimationSpeed = 10;

        public StartForm()
        {
            InitializeComponent();

            // Enable double buffering for smoother rendering
            DoubleBuffered = true;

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
                animationStep = 0;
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
                // Set the fullscreen background
                string bgPath = Path.Combine(Application.StartupPath, "Assets", "background.jpg");
                if (File.Exists(bgPath))
                {
                    using (var stream = new FileStream(bgPath, FileMode.Open, FileAccess.Read))
                    {
                        gradientPanel.BackgroundImage = Image.FromStream(stream);
                        gradientPanel.BackgroundImageLayout = ImageLayout.Stretch;
                    }
                }

                // Set the centered and scaled GIF
                string gifPath = Path.Combine(Application.StartupPath, "Assets", "giphy.gif");
                if (File.Exists(gifPath))
                {
                    placeholderGIF.Image = Image.FromFile(gifPath);
                    placeholderGIF.SizeMode = PictureBoxSizeMode.Zoom;
                    placeholderGIF.Size = new Size(600, 300); // Fixed size
                    placeholderGIF.Location = new Point(
                        (gradientPanel.Width - placeholderGIF.Width) / 2,
                        100 // Adjust vertical position
                    );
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
            // Navigate to LoginForm
            using (var loginForm = new LoginForm())
            {
                this.Hide(); // Hide the StartForm
                loginForm.ShowDialog(); // Show the LoginForm as a dialog
                this.Show(); // Show the StartForm again if needed
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            // Navigate to RegisterForm
            using (var registerForm = new RegisterForm())
            {
                this.Hide(); // Hide the StartForm
                registerForm.ShowDialog(); // Show the RegisterForm as a dialog
                this.Show(); // Show the StartForm again if needed
            }
        }
    }
}
