using System;
using System.Drawing;
using System.Windows.Forms;
using PersonalFinanceTrackerApp.Models;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class OnboardingForm : Form
    {
        private TextBox txtName;
        private ComboBox cmbGoal;
        private Button btnNext;

        private OnboardingData onboardingData = new OnboardingData();

        public OnboardingForm()
        {
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Form Properties
            this.Text = "Onboarding - Personal Finance Tracker";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Welcome Label
            Label lblWelcome = new Label
            {
                Text = "Welcome! Let’s get started with your journey to better finances.",
                AutoSize = true,
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(20, 20),
                MaximumSize = new Size(360, 0),
                ForeColor = Color.Black
            };
            this.Controls.Add(lblWelcome);

            // Name Label
            Label lblName = new Label
            {
                Text = "What should we call you?",
                AutoSize = true,
                Location = new Point(20, 70),
                Font = new Font("Arial", 10),
                ForeColor = Color.Black
            };
            this.Controls.Add(lblName);

            // Name TextBox
            txtName = new TextBox
            {
                Location = new Point(20, 95),
                Width = 200
            };
            this.Controls.Add(txtName);

            // Financial Goal Label
            Label lblGoal = new Label
            {
                Text = "What is your main financial goal?",
                AutoSize = true,
                Location = new Point(20, 140),
                Font = new Font("Arial", 10),
                ForeColor = Color.Black
            };
            this.Controls.Add(lblGoal);

            // Financial Goal ComboBox
            cmbGoal = new ComboBox
            {
                Location = new Point(20, 165),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbGoal.Items.AddRange(new string[]
            {
                "Save for a home",
                "Pay off debt",
                "Build wealth"
            });
            cmbGoal.SelectedIndex = 0;
            this.Controls.Add(cmbGoal);

            // Next Button
            btnNext = new Button
            {
                Text = "Next",
                Location = new Point(20, 210),
                Width = 100,
                Height = 30,
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat
            };
            btnNext.Click += BtnNext_Click; // Attach event handler
            this.Controls.Add(btnNext);
        }

        // Event Handler for Next Button
        private void BtnNext_Click(object sender, EventArgs e)
        {
            // Collect data from fields
            onboardingData.Name = txtName.Text;
            onboardingData.FinancialGoal = cmbGoal.SelectedItem?.ToString();

            // Validate input
            if (string.IsNullOrEmpty(onboardingData.Name) || string.IsNullOrEmpty(onboardingData.FinancialGoal))
            {
                MessageBox.Show("Please fill in all fields to proceed.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Save data to JSON
            onboardingData.SaveData();

            // Show confirmation and close the form
            MessageBox.Show($"Thank you, {onboardingData.Name}! Your goal to {onboardingData.FinancialGoal} has been recorded.");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
