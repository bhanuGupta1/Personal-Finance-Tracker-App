using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblTitle;
        private Panel panelMain;
        private PictureBox backgroundPictureBox;
        private LinkLabel linkRegister;
        private LinkLabel linkForgotPassword; // Forgot Password LinkLabel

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
            this.components = new System.ComponentModel.Container();

            // Set form properties
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(Screen.PrimaryScreen.WorkingArea.Width, Screen.PrimaryScreen.WorkingArea.Height);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.Black;

            // Background image
            this.backgroundPictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = Image.FromFile(System.IO.Path.Combine(Application.StartupPath, "Background.gif"))
            };
            this.Controls.Add(this.backgroundPictureBox);

            // Main panel
            this.panelMain = new Panel
            {
                BackColor = Color.FromArgb(200, 30, 30, 45),
                Size = new Size(400, 450),
                Location = new Point(
                    (this.ClientSize.Width - 400) / 2,
                    (this.ClientSize.Height - 450) / 2
                )
            };
            this.backgroundPictureBox.Controls.Add(this.panelMain); // Ensure it is added to the Controls collection

            // Title label
            this.lblTitle = new Label
            {
                Text = "Login",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(300, 50),
                Location = new Point((this.panelMain.Width - 300) / 2, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.panelMain.Controls.Add(this.lblTitle);

            // Email textbox
            this.txtEmail = new TextBox
            {
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.Gray,
                Text = "Email",
                BackColor = Color.FromArgb(60, 60, 80),
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(300, 30),
                Location = new Point((this.panelMain.Width - 300) / 2, 100)
            };
            this.panelMain.Controls.Add(this.txtEmail);

            // Password textbox
            this.txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.Gray,
                Text = "Password",
                BackColor = Color.FromArgb(60, 60, 80),
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(300, 30),
                Location = new Point((this.panelMain.Width - 300) / 2, 160),
                UseSystemPasswordChar = false // Placeholder visible initially
            };
            this.panelMain.Controls.Add(this.txtPassword);

            // Login button
            this.btnLogin = new Button
            {
                Text = "Login",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(90, 90, 180),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(300, 40),
                Location = new Point((this.panelMain.Width - 300) / 2, 220)
            };
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Click += btnLogin_Click;
            this.panelMain.Controls.Add(this.btnLogin);

            // Forgot Password link
            this.linkForgotPassword = new LinkLabel
            {
                Text = "Forgot Password?",
                Font = new Font("Segoe UI", 9F),
                LinkColor = Color.LightBlue,
                AutoSize = true,
                Location = new Point((this.panelMain.Width - 300) / 2 + 90, 270)
            };
            this.linkForgotPassword.LinkClicked += LinkForgotPassword_LinkClicked; // Event handler
            this.panelMain.Controls.Add(this.linkForgotPassword);

            // Register link
            this.linkRegister = new LinkLabel
            {
                Text = "Don't have an account? Register here",
                Font = new Font("Segoe UI", 9F),
                LinkColor = Color.LightBlue,
                AutoSize = true,
                Location = new Point((this.panelMain.Width - 300) / 2 + 50, 300)
            };
            this.linkRegister.LinkClicked += linkRegister_LinkClicked;
            this.panelMain.Controls.Add(this.linkRegister);

            // Back button
            var btnBack = new Button
            {
                Text = "Back",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(90, 90, 180),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(120, 40),
                Location = new Point((this.panelMain.Width - 260) / 2, 340)
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += btnBack_Click;
            this.panelMain.Controls.Add(btnBack);

            // Close button
            var btnClose = new Button
            {
                Text = "Close",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(180, 50, 50),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(120, 40),
                Location = new Point((this.panelMain.Width - 260) / 2 + 140, 340)
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += btnClose_Click;
            this.panelMain.Controls.Add(btnClose);

            // Assign the correct Load event
            this.Load += LoginForm_Load;
        }


        // Event handler for Forgot Password link
        private void LinkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var forgotPasswordForm = new ForgotPasswordForm();
            forgotPasswordForm.Show();
            this.Hide();
        }
    }
}
