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

            // Email TextBox
            this.txtEmail = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray,
                Text = "Email",
                Size = new Size(260, 30),
                Location = new Point(40, 80),
                BackColor = Color.FromArgb(240, 240, 240),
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
                Location = new Point(40, 130),
                BackColor = Color.FromArgb(240, 240, 240),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.txtPassword.GotFocus += RemoveText;
            this.txtPassword.LostFocus += AddText;

            // "Remember Me" CheckBox
            this.chkRememberMe = new CheckBox
            {
                Text = "Remember Me",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(80, 80, 100),
                Location = new Point(40, 180),
                AutoSize = true
            };

            // Login Button
            this.btnLogin = new Button
            {
                Text = "Login",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(260, 35),
                Location = new Point(40, 220),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(58, 123, 213)
            };
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Click += btnLogin_Click;

            // "Forgot Password" LinkLabel
            this.linkForgotPassword = new LinkLabel
            {
                Text = "Forgot Password?",
                AutoSize = true,
                LinkColor = Color.FromArgb(58, 123, 213),
                Font = new Font("Segoe UI", 9F),
                Location = new Point(200, 180)
            };

            // Register LinkLabel
            this.linkRegister = new LinkLabel
            {
                Text = "New user? Register here",
                AutoSize = true,
                LinkColor = Color.FromArgb(58, 123, 213),
                Font = new Font("Segoe UI", 9F),
                Location = new Point(110, 270)
            };

            // Adding controls to the panel
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.txtEmail);
            this.panelMain.Controls.Add(this.txtPassword);
            this.panelMain.Controls.Add(this.chkRememberMe);
            this.panelMain.Controls.Add(this.btnLogin);
            this.panelMain.Controls.Add(this.linkForgotPassword);
            this.panelMain.Controls.Add(this.linkRegister);

            // Adding main panel to backgroundPictureBox
            this.backgroundPictureBox.Controls.Add(this.panelMain);

            // Form styling
            this.ClientSize = new Size(400, 500);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.ResumeLayout(false);
        }

        // Draw shadow for panel
        private void DrawPanelShadow(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddRectangle(new Rectangle(panel.Location.X - 5, panel.Location.Y - 5, panel.Width + 10, panel.Height + 10));
                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = Color.Gray;
                    brush.SurroundColors = new Color[] { Color.Transparent };
                    e.Graphics.FillPath(brush, path);
                }
            }
        }

        // Placeholder handling for TextBoxes
        private void RemoveText(object sender, EventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox.Text == "Email" || textBox.Text == "Password")
            {
                textBox.Text = "";
                textBox.ForeColor = Color.Black;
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
