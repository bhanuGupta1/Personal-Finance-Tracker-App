using System;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.LinkLabel linkRegister;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelMain;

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
            this.panelMain = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.linkRegister = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();

            // Form styling
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.BackColor = System.Drawing.Color.FromArgb(50, 50, 70);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // panelMain
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(30, 30, 45);
            this.panelMain.Size = new System.Drawing.Size(340, 240);
            this.panelMain.Location = new System.Drawing.Point(30, 30);
            this.panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.txtEmail);
            this.panelMain.Controls.Add(this.txtPassword);
            this.panelMain.Controls.Add(this.btnLogin);
            this.panelMain.Controls.Add(this.linkRegister);
            this.Controls.Add(this.panelMain);

            // lblTitle
            this.lblTitle.Text = "Welcome Back!";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Size = new System.Drawing.Size(200, 40);
            this.lblTitle.Location = new System.Drawing.Point(70, 20);

            // txtEmail (with placeholder workaround)
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.ForeColor = System.Drawing.Color.Gray;
            this.txtEmail.Text = "Email";
            this.txtEmail.GotFocus += new System.EventHandler(this.RemoveText);
            this.txtEmail.LostFocus += new System.EventHandler(this.AddText);
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Size = new System.Drawing.Size(260, 25);
            this.txtEmail.Location = new System.Drawing.Point(40, 80);
            this.txtEmail.Padding = new System.Windows.Forms.Padding(8);

            // txtPassword (with placeholder workaround)
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.ForeColor = System.Drawing.Color.Gray;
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
