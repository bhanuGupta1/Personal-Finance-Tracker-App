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

            // RegisterForm properties
            this.ClientSize = new Size(400, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(50, 50, 70);
            this.Load += new EventHandler(this.RegisterForm_Load);
            this.Name = "RegisterForm";
        }

        // Custom paint method for the main panel to add rounded corners and shadow effect
        private void PanelMain_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Rectangle panelRect = new Rectangle(0, 0, panelMain.Width, panelMain.Height);
            int radius = 20;

            using (GraphicsPath path = RoundedRect(panelRect, radius))
            using (SolidBrush brush = new SolidBrush(panelMain.BackColor))
            {
                graphics.FillPath(brush, path);
            }

            // Shadow effect
            graphics.DrawRectangle(new Pen(Color.FromArgb(60, 0, 0, 0), 5), new Rectangle(panelRect.X + 5, panelRect.Y + 5, panelRect.Width - 5, panelRect.Height - 5));
        }

        // Custom paint method for the Register button to add gradient background
        private void BtnRegister_Paint(object sender, PaintEventArgs e)
        {
            Button button = sender as Button;
            Rectangle rect = new Rectangle(0, 0, button.Width, button.Height);
            using (LinearGradientBrush brush = new LinearGradientBrush(rect, Color.FromArgb(90, 90, 180), Color.FromArgb(120, 120, 210), LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        // Utility method to create rounded rectangles
        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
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
