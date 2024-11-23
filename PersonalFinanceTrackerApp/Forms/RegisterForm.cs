using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PersonalFinanceTrackerApp.Data;
using PersonalFinanceTrackerApp.Models;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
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

            if (users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("A user with this email already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            var newUser = new User
            {
                Email = email,
                PasswordHash = User.HashPassword(password),
                Role = "User"
            };
            users.Add(newUser);
            DataHandler.SaveUsers(users);

            MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            var loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            txtEmail.Text = "Email";
            txtEmail.ForeColor = Color.Gray;

            txtPassword.Text = "Password";
            txtPassword.ForeColor = Color.Gray;
            txtPassword.PasswordChar = '\0';

            txtEmail.GotFocus += RemoveText;
            txtEmail.LostFocus += AddText;

            txtPassword.GotFocus += RemoveText;
            txtPassword.LostFocus += AddText;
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

        private void RemoveText(object sender, EventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox.Text == "Email" || textBox.Text == "Password")
            {
                textBox.Text = "";
                textBox.ForeColor = Color.White;
                if (textBox == txtPassword)
                {
                    txtPassword.PasswordChar = '•';
                }
            }
        }

        private void AddText(object sender, EventArgs e)
        {
            var textBox = sender as TextBox;
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                if (textBox == txtEmail)
                {
                    txtEmail.Text = "Email";
                }
                else if (textBox == txtPassword)
                {
                    txtPassword.Text = "Password";
                    txtPassword.PasswordChar = '\0';
                }
                textBox.ForeColor = Color.Gray;
            }
        }
    }
}