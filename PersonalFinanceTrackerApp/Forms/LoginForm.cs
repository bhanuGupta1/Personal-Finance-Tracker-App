using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PersonalFinanceTrackerApp.Data;
using PersonalFinanceTrackerApp.Models;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class LoginForm : Form
    {

        public LoginForm()
        {
            InitializeComponent();
            InitializeForgotPasswordLink();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || email == "Email")
            {
                MessageBox.Show("Please enter a valid email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password) || password == "Password")
            {
                MessageBox.Show("Please enter a password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Focus();
                return;
            }

            var users = DataHandler.LoadUsers();

            var user = users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
                                                 && u.PasswordHash == User.HashPassword(password));
            if (user != null)
            {
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                new DashboardForm().Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid email or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            var startForm = new StartForm();
            startForm.Show();
            this.Hide();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtEmail.Text = "Email";
            txtEmail.ForeColor = Color.Gray;

            txtPassword.Text = "Password";
            txtPassword.ForeColor = Color.Gray;
            txtPassword.PasswordChar = '\0'; // Unmasked for placeholder

            // Attach focus events for placeholders
            txtEmail.GotFocus += RemovePlaceholderText;
            txtEmail.LostFocus += AddPlaceholderText;

            txtPassword.GotFocus += RemovePlaceholderText;
            txtPassword.LostFocus += AddPlaceholderText;
        }

        private void RemovePlaceholderText(object sender, EventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox.Text == "Email" || textBox.Text == "Password")
            {
                textBox.Text = "";
                textBox.ForeColor = Color.White;

                if (textBox == txtPassword)
                {
                    txtPassword.PasswordChar = '•'; // Mask password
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
                else if (textBox == txtPassword)
                {
                    textBox.Text = "Password";
                    txtPassword.PasswordChar = '\0'; // Unmask for placeholder
                }
                textBox.ForeColor = Color.Gray;
            }
        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }

        private void InitializeForgotPasswordLink()
        {
            // Initialize the LinkLabel
            linkForgotPassword = new LinkLabel
            {
                Text = "Forgot Password?",
                AutoSize = true,
                Location = new Point(200, 230), // Adjust based on your layout
                LinkColor = Color.LightBlue,
                ActiveLinkColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Cursor = Cursors.Hand
            };

            linkForgotPassword.Click += LinkForgotPassword_Click;

            // Add to the form
            this.Controls.Add(linkForgotPassword);
        }

        private void LinkForgotPassword_Click(object sender, EventArgs e)
        {
            var forgotPasswordForm = new ForgotPasswordForm();
            forgotPasswordForm.Show();
            this.Hide();
        }
    }
}
