using System;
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
        private LinkLabel linkRegister;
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
            // Load background image from the Debug folder
            string imagePath = System.IO.Path.Combine(Application.StartupPath, "login_background.jpg");
            this.backgroundPictureBox = new PictureBox();

            // Background PictureBox settings
            this.backgroundPictureBox.Image = Image.FromFile(imagePath);
            this.backgroundPictureBox.Dock = DockStyle.Fill;
            this.backgroundPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Controls.Add(this.backgroundPictureBox);

            // Main panel with rounded corners and shadow effect
            this.panelMain = new Panel
            {
                BackColor = Color.FromArgb(200, 255, 255, 255),
                Size = new Size(350, 400),
                Location = new Point(25, 50),
                BorderStyle = BorderStyle.None
            };

            // Title label
            this.lblTitle = new Label
            {
                Text = "Sign In",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 70),
                AutoSize = true,
                Location = new Point(125, 20)
            };

            // Email TextBox
            this.txtEmail = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray,
                Text = "Email",
                Size = new Size(260, 30),
                Location = new Point(45, 80),
                BackColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.txtEmail.GotFocus += RemoveText;
            this.txtEmail.LostFocus += AddText;

            // Password TextBox
            this.txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray,
                Text = "Password",
                Size = new Size(260, 30),
                Location = new Point(45, 130),
                BackColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.txtPassword.GotFocus += RemoveText;
            this.txtPassword.LostFocus += AddText;

            // Login Button
            this.btnLogin = new Button
            {
                Text = "Login",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(75, 110, 175),
                Size = new Size(260, 35),
                Location = new Point(45, 190),
                FlatStyle = FlatStyle.Flat
            };
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Click += btnLogin_Click;

            // Register LinkLabel
            this.linkRegister = new LinkLabel
            {
                Text = "New user? Register here",
                AutoSize = true,
                LinkColor = Color.FromArgb(75, 110, 175),
                Font = new Font("Segoe UI", 9F),
                Location = new Point(110, 250)
            };
            this.linkRegister.LinkClicked += linkRegister_LinkClicked;

            // Adding controls to the panel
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
