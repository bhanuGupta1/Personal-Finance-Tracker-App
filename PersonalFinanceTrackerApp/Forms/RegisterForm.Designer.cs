using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnRegister;
        private Label lblTitle;
        private Panel panelMain;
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

            // Configure form properties for a seamless full-screen experience
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(Screen.PrimaryScreen.WorkingArea.Width, Screen.PrimaryScreen.WorkingArea.Height);
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.Black;

            // Set up background image for enhanced UI
            this.backgroundPictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = Image.FromFile(System.IO.Path.Combine(Application.StartupPath, "login_background.jpg"))
            };
            this.Controls.Add(this.backgroundPictureBox);

            // Create main container panel with semi-transparent background
            this.panelMain = new Panel
            {
                BackColor = Color.FromArgb(200, 30, 30, 50),
                Size = new Size(420, 420),
                Location = new Point(
                    (this.ClientSize.Width - 420) / 2,
                    (this.ClientSize.Height - 420) / 2
                )
            };
            this.backgroundPictureBox.Controls.Add(this.panelMain);

            // Add title label with improved styling
            this.lblTitle = new Label
            {
                Text = "Sign Up Now",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(320, 50),
                Location = new Point((this.panelMain.Width - 320) / 2, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.panelMain.Controls.Add(this.lblTitle);

            // Add email input field with placeholder text
            this.txtEmail = new TextBox
            {
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.LightGray,
                Text = "Enter your email",
                BackColor = Color.FromArgb(60, 60, 85),
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(300, 30),
                Location = new Point((this.panelMain.Width - 300) / 2, 100)
            };
            this.panelMain.Controls.Add(this.txtEmail);

            // Add password input field with visibility toggle option
            this.txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.LightGray,
                Text = "Enter your password",
                BackColor = Color.FromArgb(60, 60, 85),
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(300, 30),
                Location = new Point((this.panelMain.Width - 300) / 2, 160),
                UseSystemPasswordChar = false
            };
            this.panelMain.Controls.Add(this.txtPassword);

            // Add a stylized Register button
            this.btnRegister = new Button
            {
                Text = "Register Now",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(100, 100, 200),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(300, 40),
                Location = new Point((this.panelMain.Width - 300) / 2, 220)
            };
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.Click += btnRegister_Click;
            this.panelMain.Controls.Add(this.btnRegister);
        }
    }
}
