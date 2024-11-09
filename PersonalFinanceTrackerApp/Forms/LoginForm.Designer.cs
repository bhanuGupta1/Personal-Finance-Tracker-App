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
            // Load the background image from Debug folder
            string imagePath = System.IO.Path.Combine(Application.StartupPath, "login_background.jpg");
            this.backgroundPictureBox = new PictureBox();

            // Background PictureBox
            this.backgroundPictureBox.Image = Image.FromFile(imagePath);
            this.backgroundPictureBox.Dock = DockStyle.Fill;
            this.backgroundPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Controls.Add(this.backgroundPictureBox);

            this.panelMain = new Panel();
            this.lblTitle = new Label();
            this.txtEmail = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.linkRegister = new LinkLabel();

            // Panel for the main content with a semi-transparent color
            this.panelMain.BackColor = Color.FromArgb(150, 0, 0, 0); // Semi-transparent black overlay
            this.panelMain.Size = new Size(340, 350);
            this.panelMain.Location = new Point(30, 75);
            this.panelMain.BorderStyle = BorderStyle.FixedSingle;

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
            this.txtPassword.GotFocus += new System.EventHandler(this.RemoveText);
            this.txtPassword.LostFocus += new System.EventHandler(this.AddText);
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Size = new System.Drawing.Size(260, 25);
            this.txtPassword.Location = new System.Drawing.Point(40, 120);
            this.txtPassword.Padding = new System.Windows.Forms.Padding(8);

            // btnLogin
            this.btnLogin.Text = "Login";
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(100, 100, 180);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Size = new System.Drawing.Size(260, 35);
            this.btnLogin.Location = new System.Drawing.Point(40, 160);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // linkRegister
            this.linkRegister.Text = "New user? Register here";
            this.linkRegister.AutoSize = true;
            this.linkRegister.LinkColor = System.Drawing.Color.LightBlue;
            this.linkRegister.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.linkRegister.Location = new System.Drawing.Point(110, 210);
            this.linkRegister.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkRegister_LinkClicked);

            this.ResumeLayout(false);
        }

        // Placeholder text methods
        private void RemoveText(object sender, EventArgs e)
        {
            var textBox = sender as System.Windows.Forms.TextBox;
            if (textBox.Text == "Email" || textBox.Text == "Password")
            {
                textBox.Text = "";
                textBox.ForeColor = System.Drawing.Color.White;
                if (textBox == txtPassword) textBox.PasswordChar = '•'; // Only set PasswordChar for txtPassword
            }
        }

        private void AddText(object sender, EventArgs e)
        {
            var textBox = sender as System.Windows.Forms.TextBox;
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                if (textBox == txtEmail)
                {
                    textBox.Text = "Email";
                }
                else if (textBox == txtPassword)
                {
                    textBox.Text = "Password";
                    textBox.PasswordChar = '\0'; // Clear PasswordChar when showing placeholder
                }
                textBox.ForeColor = System.Drawing.Color.Gray;
            }
        }
    }
}
