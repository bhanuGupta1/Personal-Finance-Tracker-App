using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox emailTextBox;
        private TextBox passwordTextBox;
        private Button registerButton;
        private Label titleLabel;
        private Panel mainPanel;
        private PictureBox backgroundPictureBox;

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
            // Initialize components container
            this.components = new System.ComponentModel.Container();

            // Configure form for full-screen mode
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(Screen.PrimaryScreen.WorkingArea.Width, Screen.PrimaryScreen.WorkingArea.Height);
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.Black;

            // Add a background image to the form
            this.backgroundPictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = Image.FromFile(System.IO.Path.Combine(Application.StartupPath, "register_background.jpg"))
            };
            this.Controls.Add(this.backgroundPictureBox);

            // Main panel with updated background transparency and alignment
            this.mainPanel = new Panel
            {
                BackColor = Color.FromArgb(220, 35, 35, 50),
                Size = new Size(430, 430),
                Location = new Point(
                    (this.ClientSize.Width - 430) / 2,
                    (this.ClientSize.Height - 430) / 2
                )
            };
            this.backgroundPictureBox.Controls.Add(this.mainPanel);

            // Title label with updated text alignment
            this.titleLabel = new Label
            {
                Text = "Register Account",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.WhiteSmoke,
                Size = new Size(320, 50),
                Location = new Point((this.mainPanel.Width - 320) / 2, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.mainPanel.Controls.Add(this.titleLabel);

            // Email input field with refined placeholder text
            this.emailTextBox = new TextBox
            {
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.LightGray,
                Text = "Enter email address",
                BackColor = Color.FromArgb(65, 65, 90),
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(310, 30),
                Location = new Point((this.mainPanel.Width - 310) / 2, 110)
            };
            this.mainPanel.Controls.Add(this.emailTextBox);

            // Password input field with enhanced background
            this.passwordTextBox = new TextBox
            {
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.LightGray,
                Text = "Enter your password",
                BackColor = Color.FromArgb(65, 65, 90),
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(310, 30),
                Location = new Point((this.mainPanel.Width - 310) / 2, 170),
                UseSystemPasswordChar = false
            };
            this.mainPanel.Controls.Add(this.passwordTextBox);

            // Register button with additional hover effects
            this.registerButton = new Button
            {
                Text = "Sign Up",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(100, 100, 220),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(310, 45),
                Location = new Point((this.mainPanel.Width - 310) / 2, 240)
            };
            this.registerButton.FlatAppearance.BorderSize = 0;
            this.registerButton.Click += registerButton_Click;
            this.mainPanel.Controls.Add(this.registerButton);
        }
    }
}
