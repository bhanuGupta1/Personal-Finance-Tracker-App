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
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            var users = DataHandler.LoadUsers();

            if (users.Any(u => u.Email == email))
            {
                MessageBox.Show("User already exists.");
                return;
            }

            users.Add(new User { Email = email, PasswordHash = User.HashPassword(password), Role = "User" });
            DataHandler.SaveUsers(users);

            MessageBox.Show("Registration successful!");
            new LoginForm().Show();
            this.Hide();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            // Additional initialization if needed
        }

        private void RemoveText(object sender, EventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox.Text == "Email" || textBox.Text == "Password")
            {
                textBox.Text = "";
                textBox.ForeColor = Color.White;
                if (textBox == txtPassword) textBox.PasswordChar = '•'; // Mask password input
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
                    textBox.PasswordChar = '\0'; // Remove password mask
                }
                textBox.ForeColor = Color.Gray;
            }
        }
    }
}
