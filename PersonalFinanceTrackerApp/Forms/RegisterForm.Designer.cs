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
                Image = Image.FromFile(System.IO.Path.Combine(Application.StartupPath, "Login_background.jpg"))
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
                Text = "Create Account",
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
                UseSystemPasswordChar = false
            };
            this.panelMain.Controls.Add(this.txtPassword);

            // Register button
            this.btnRegister = new Button
            {
                Text = "Register",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(90, 90, 180),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(300, 40),
                Location = new Point((this.panelMain.Width - 300) / 2, 220)
            };
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.Click += btnRegister_Click;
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

        // Custom paint method for the Register button to add gradient background and ensure text visibility
        private void BtnRegister_Paint(object sender, PaintEventArgs e)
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

        // Utility method to create rounded rectangles
        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}
