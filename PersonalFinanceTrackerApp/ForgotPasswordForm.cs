using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PersonalFinanceTrackerApp.Data;
using PersonalFinanceTrackerApp.Models;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class ForgotPasswordForm : Form
    {
        public ForgotPasswordForm()
        {
            InitializeComponent();
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || email == "Email")
            {
                MessageBox.Show("Please enter a valid email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
            {
                MessageBox.Show("Please enter a valid password (minimum 6 characters).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNewPassword.Focus();
                return;
            }

            var users = DataHandler.LoadUsers();

            var user = users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            if (user != null)
            {
                user.PasswordHash = User.HashPassword(newPassword);
                DataHandler.SaveUsers(users);

                MessageBox.Show("Password reset successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                new LoginForm().Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Email not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
            }
        }

        private void ForgotPasswordForm_Load(object sender, EventArgs e)
        {
            txtEmail.Text = "Email";
            txtEmail.ForeColor = Color.Gray;

            txtNewPassword.Text = "New Password";
            txtNewPassword.ForeColor = Color.Gray;
            txtNewPassword.PasswordChar = '\0';

            txtEmail.GotFocus += RemovePlaceholderText;
            txtEmail.LostFocus += AddPlaceholderText;

            txtNewPassword.GotFocus += RemovePlaceholderText;
            txtNewPassword.LostFocus += AddPlaceholderText;
        }

        private void RemovePlaceholderText(object sender, EventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox.Text == "Email" || textBox.Text == "New Password")
            {
                textBox.Text = "";
                textBox.ForeColor = Color.White;

                if (textBox == txtNewPassword)
                {
                    txtNewPassword.PasswordChar = '•';
                }
            }
        }

        private void AddPlaceholderText(object sender, EventArgs e)
        {
            var textBox = sender as TextBox;
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                if (textBox == txtEmail)
                {
                    textBox.Text = "Email";
                }
                else if (textBox == txtNewPassword)
                {
                    textBox.Text = "New Password";
                    txtNewPassword.PasswordChar = '\0';
                }
                textBox.ForeColor = Color.Gray;
            }
        }
    }
}
