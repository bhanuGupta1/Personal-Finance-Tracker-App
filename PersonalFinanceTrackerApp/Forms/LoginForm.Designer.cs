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
                Image = Image.FromFile(System.IO.Path.Combine(Application.StartupPath, "login_background.jpg"))
            };
            this.Controls.Add(this.backgroundPictureBox);

            // Main panel
            this.panelMain = new Panel
            {
                BackColor = Color.FromArgb(200, 30, 30, 45),
                Size = new Size(400, 400),
                Location = new Point(
                    (this.ClientSize.Width - 400) / 2,
                    (this.ClientSize.Height - 400) / 2
                )
            };
            this.backgroundPictureBox.Controls.Add(this.panelMain);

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
                BackColor = Color.FromArgb(100, 100, 180),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(260, 35),
                Location = new Point(40, 180)
            };
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
            this.btnLogin.Paint += new PaintEventHandler(this.BtnLogin_Paint);
            this.btnLogin.MouseEnter += (s, e) => this.btnLogin.BackColor = ControlPaint.Light(Color.FromArgb(100, 100, 180));
            this.btnLogin.MouseLeave += (s, e) => this.btnLogin.BackColor = Color.FromArgb(100, 100, 180);

            // Forgot Password LinkLabel
            this.linkForgotPassword = new LinkLabel
            {
                Text = "Forgot Password?",
                AutoSize = true,
                LinkColor = Color.LightBlue,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(200, 150)
            };

            // Register LinkLabel
            this.linkRegister = new LinkLabel
            {
                Text = "New user? Register here",
                AutoSize = true,
                LinkColor = Color.LightBlue,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(100, 225)
            };
            this.linkRegister.LinkClicked += new LinkLabelLinkClickedEventHandler(this.linkRegister_LinkClicked);

            // Add controls to panel
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.txtEmail);
            this.panelMain.Controls.Add(this.txtPassword);
            this.panelMain.Controls.Add(this.chkRememberMe);
            this.panelMain.Controls.Add(this.btnLogin);
            this.panelMain.Controls.Add(this.linkForgotPassword);
            this.panelMain.Controls.Add(this.linkRegister);

            // LoginForm properties
            this.ClientSize = new Size(400, 400);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "LoginForm";
        }

        // Draw shadow for the main panel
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

        // Custom paint method for the Login button to add gradient background
        private void BtnLogin_Paint(object sender, PaintEventArgs e)
        {
            Button button = sender as Button;
            Rectangle rect = new Rectangle(0, 0, button.Width, button.Height);

            // Draw the gradient background
            using (LinearGradientBrush brush = new LinearGradientBrush(rect, Color.FromArgb(90, 90, 180), Color.FromArgb(120, 120, 210), LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, rect);
            }

            // Draw the text on top of the gradient
            TextRenderer.DrawText(e.Graphics, button.Text, button.Font, rect, button.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // Placeholder management for Email and Password text fields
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
