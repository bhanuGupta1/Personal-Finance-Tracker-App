using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class LoginForm : Form
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnLogin;
        private LinkLabel linkRegister;
        private LinkLabel linkForgotPassword;
        private Label lblTitle;
        private CheckBox chkRememberMe;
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
            // Load background image
            string imagePath = System.IO.Path.Combine(Application.StartupPath, "login_background.jpg");
            this.backgroundPictureBox = new PictureBox
            {
                Image = Image.FromFile(imagePath),
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            this.Controls.Add(this.backgroundPictureBox);

            // Main panel with semi-transparent background and shadow effect
            this.panelMain = new Panel
            {
                BackColor = Color.FromArgb(200, 255, 255, 255),  // Semi-transparent white
                Size = new Size(340, 420),
                Location = new Point(30, 50)
            };
            this.panelMain.Paint += new PaintEventHandler(DrawPanelShadow);

            // Title label
            this.lblTitle = new Label
            {
                Text = "Welcome Back!",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 70),
                AutoSize = true,
                Location = new Point(85, 20)
            };

            // Adding panelMain and its controls to backgroundPictureBox
            this.backgroundPictureBox.Controls.Add(this.panelMain);
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.txtEmail);
            this.panelMain.Controls.Add(this.txtPassword);
            this.panelMain.Controls.Add(this.btnLogin);
            this.panelMain.Controls.Add(this.linkRegister);

            // lblTitle
            this.lblTitle.Text = "Welcome Back!";
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(70, 20);

            // txtEmail
            this.txtEmail.Font = new Font("Segoe UI", 10F);
            this.txtEmail.ForeColor = Color.Gray;
            this.txtEmail.Text = "Email";
            this.txtEmail.GotFocus += new EventHandler(this.RemoveText);
            this.txtEmail.LostFocus += new EventHandler(this.AddText);
            this.txtEmail.BackColor = Color.FromArgb(60, 60, 80);
            this.txtEmail.BorderStyle = BorderStyle.FixedSingle;
            this.txtEmail.Size = new Size(260, 25);
            this.txtEmail.Location = new Point(40, 80);

            // txtPassword
            this.txtPassword.Font = new Font("Segoe UI", 10F);
            this.txtPassword.ForeColor = Color.Gray;
            this.txtPassword.Text = "Password";
            this.txtPassword.GotFocus += new EventHandler(this.RemoveText);
            this.txtPassword.LostFocus += new EventHandler(this.AddText);
            this.txtPassword.BackColor = Color.FromArgb(60, 60, 80);
            this.txtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txtPassword.Size = new Size(260, 25);
            this.txtPassword.Location = new Point(40, 120);

            // btnLogin
            this.btnLogin.Text = "Sign In";
            this.btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.BackColor = Color.FromArgb(100, 100, 180);
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Size = new Size(260, 35);
            this.btnLogin.Location = new Point(40, 160);
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);

            // linkRegister
            this.linkRegister.Text = "New user? Register here";
            this.linkRegister.AutoSize = true;
            this.linkRegister.LinkColor = Color.LightBlue;
            this.linkRegister.Font = new Font("Segoe UI", 9F);
            this.linkRegister.Location = new Point(110, 210);
            this.linkRegister.LinkClicked += new LinkLabelLinkClickedEventHandler(this.linkRegister_LinkClicked);

            // Form styling
            this.ClientSize = new Size(400, 500);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Controls.Add(this.backgroundPictureBox);

            this.ResumeLayout(false);
        }

        private void RemoveText(object sender, EventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox.Text == "Email" || textBox.Text == "Password")
            {
                textBox.Text = "";
                textBox.ForeColor = Color.White;
                if (textBox == txtPassword) textBox.PasswordChar = '•';
            }
        }

        private void AddText(object sender, EventArgs e)
        {
            var textBox = sender as TextBox;
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                if (textBox == txtEmail)
                {
                    textBox.Text = "Email";
                }
                else if (textBox == txtPassword)
                {
                    textBox.Text = "Password";
                    textBox.PasswordChar = '\0';
                }
                textBox.ForeColor = Color.Gray;
            }
        }
    }
}
