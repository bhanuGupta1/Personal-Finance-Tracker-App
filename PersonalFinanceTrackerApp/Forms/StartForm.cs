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
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }

        private void ToggleFullscreen()
        {
            if (isFullscreen)
            {
                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Normal;
                this.StartPosition = FormStartPosition.CenterScreen;
                this.ClientSize = new Size(800, 500);
            }
            else
            {
                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
            }
            isFullscreen = !isFullscreen;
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
