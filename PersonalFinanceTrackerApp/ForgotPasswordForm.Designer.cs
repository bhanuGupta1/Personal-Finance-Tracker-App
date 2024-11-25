using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class ForgotPasswordForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtEmail;
        private TextBox txtNewPassword;
        private Button btnResetPassword;
        private Label lblTitle;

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

            // Form properties
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new Size(400, 300);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Forgot Password";

            // Title Label
            lblTitle = new Label
            {
                Text = "Reset Password",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(120, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);

            // Email TextBox
            txtEmail = new TextBox
            {
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.Gray,
                Text = "Email",
                BackColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(250, 30),
                Location = new Point(75, 80)
            };
            this.Controls.Add(txtEmail);

            // New Password TextBox
            txtNewPassword = new TextBox
            {
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.Gray,
                Text = "New Password",
                BackColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(250, 30),
                Location = new Point(75, 130),
                UseSystemPasswordChar = false
            };
            this.Controls.Add(txtNewPassword);

            // Reset Password Button
            btnResetPassword = new Button
            {
                Text = "Reset Password",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(90, 90, 180),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(250, 40),
                Location = new Point(75, 190)
            };
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.Click += btnResetPassword_Click;
            this.Controls.Add(btnResetPassword);

            this.Load += ForgotPasswordForm_Load;
        }
    }
}
