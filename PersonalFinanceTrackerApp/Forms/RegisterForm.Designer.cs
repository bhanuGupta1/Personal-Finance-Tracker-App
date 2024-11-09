using System;
using System.Drawing;
using System.Drawing.Drawing2D;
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
            // Load the background image from the application's folder
            string imagePath = System.IO.Path.Combine(Application.StartupPath, "login_background.jpg");
            this.backgroundPictureBox = new PictureBox
            {
                Image = Image.FromFile(imagePath),
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            this.Controls.Add(this.backgroundPictureBox);

            // Main Panel with semi-transparent background, rounded corners, and shadow
            this.panelMain = new Panel
            {
                BackColor = Color.FromArgb(200, 30, 30, 45), // Semi-transparent dark overlay
                Size = new Size(340, 280),
                Location = new Point(30, 30),
            };
            this.panelMain.Paint += new PaintEventHandler(this.PanelMain_Paint);
            this.backgroundPictureBox.Controls.Add(this.panelMain);

            // Title Label
            this.lblTitle = new Label
            {
                Text = "Create Account",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(60, 20),
                Size = new Size(220, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Email TextBox with placeholder
            this.txtEmail = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray,
                Text = "Email",
                BackColor = Color.FromArgb(60, 60, 80),
                BorderStyle = BorderStyle.None,
                Location = new Point(40, 80),
                Size = new Size(260, 23)
            };
            this.txtEmail.GotFocus += new EventHandler(this.RemoveText);
            this.txtEmail.LostFocus += new EventHandler(this.AddText);

            // Password TextBox with placeholder and password masking
            this.txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray,
                Text = "Password",
                BackColor = Color.FromArgb(60, 60, 80),
                BorderStyle = BorderStyle.None,
                Location = new Point(40, 120),
                Size = new Size(260, 23)
            };
            this.txtPassword.GotFocus += new EventHandler(this.RemoveText);
            this.txtPassword.LostFocus += new EventHandler(this.AddText);

            // Register Button with gradient background and hover effect
            this.btnRegister = new Button
            {
                Text = "Register",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(100, 100, 180),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(260, 35),
                Location = new Point(40, 160)
            };
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.Click += new EventHandler(this.btnRegister_Click);
            this.btnRegister.Paint += new PaintEventHandler(this.BtnRegister_Paint);
            this.btnRegister.MouseEnter += (s, e) => this.btnRegister.BackColor = ControlPaint.Light(Color.FromArgb(100, 100, 180));
            this.btnRegister.MouseLeave += (s, e) => this.btnRegister.BackColor = Color.FromArgb(100, 100, 180);

            // Add controls to panel
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.txtEmail);
            this.panelMain.Controls.Add(this.txtPassword);
            this.panelMain.Controls.Add(this.btnRegister);

            // lblTitle
            this.lblTitle.Text = "Create Account";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Size = new System.Drawing.Size(220, 40);
            this.lblTitle.Location = new System.Drawing.Point(60, 20);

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

            // btnRegister
            this.btnRegister.Text = "Register";
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(100, 100, 180);
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.Size = new System.Drawing.Size(260, 35);
            this.btnRegister.Location = new System.Drawing.Point(40, 160);
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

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
