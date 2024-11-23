using System;
using System.Linq;
using System.Windows.Forms;
using PersonalFinanceTrackerApp.Models;
using PersonalFinanceTrackerApp.Data;
using System.Collections.Generic;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class ExpenseForm : Form
    {
        private Expense _expenseToEdit;
        private List<Expense> _expenses;

        public ExpenseForm(Expense expense = null)
        {
            InitializeComponent();
            _expenses = DataHandler.LoadData<Expense>("expenses.json");

            // Populate ComboBox with existing expenses
            PopulateExpenseSelector();

            if (expense != null)
            {
                _expenseToEdit = expense;
                txtCategory.Text = expense.Category;
                txtAmount.Text = expense.Amount.ToString("F2");
                dtpDate.Value = expense.Date;
                btnDelete.Visible = true; // Show Delete button when editing
            }
            else
            {
                btnDelete.Visible = false; // Hide Delete button when adding a new expense
            }
        }

        private void PopulateExpenseSelector()
        {
            cmbExpenseSelector.Items.Clear();
            foreach (var expense in _expenses)
            {
                cmbExpenseSelector.Items.Add($"{expense.Category} - {expense.Amount:C} - {expense.Date.ToShortDateString()}");
            }

            if (cmbExpenseSelector.Items.Count > 0)
                cmbExpenseSelector.SelectedIndex = 0; // Select the first item by default
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategory.Text) ||
                string.IsNullOrWhiteSpace(txtAmount.Text) ||
                !decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Please enter valid data.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_expenseToEdit != null)
            {
                // Edit the existing expense
                var expense = _expenses.FirstOrDefault(exp => exp.Id == _expenseToEdit.Id);
                if (expense != null)
                {
                    expense.Category = txtCategory.Text;
                    expense.Amount = amount;
                    expense.Date = dtpDate.Value;
                }
            }
            else
            {
                // Add a new expense
                var newExpense = new Expense
                {
                    Id = Guid.NewGuid(),
                    Category = txtCategory.Text,
                    Amount = amount,
                    Date = dtpDate.Value
                };
                _expenses.Add(newExpense);
            }

            DataHandler.SaveData(_expenses, "expenses.json");
            MessageBox.Show("Expense saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            PopulateExpenseSelector(); // Refresh the selector after save
            ClearForm();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (cmbExpenseSelector.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an expense to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var selectedExpense = _expenses[cmbExpenseSelector.SelectedIndex];
            var confirm = MessageBox.Show($"Are you sure you want to delete the expense: {selectedExpense.Category} - {selectedExpense.Amount:C}?",
                                          "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                _expenses.Remove(selectedExpense);
                DataHandler.SaveData(_expenses, "expenses.json");
                MessageBox.Show("Expense deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PopulateExpenseSelector(); // Refresh the selector after deletion
            }
        }

        private void ClearForm()
        {
            txtCategory.Clear();
            txtAmount.Clear();
            dtpDate.Value = DateTime.Now;
            _expenseToEdit = null;
            btnDelete.Visible = false;
        }

        private void CmbExpenseSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Populate fields when an expense is selected
            if (cmbExpenseSelector.SelectedIndex != -1)
            {
                var selectedExpense = _expenses[cmbExpenseSelector.SelectedIndex];
                txtCategory.Text = selectedExpense.Category;
                txtAmount.Text = selectedExpense.Amount.ToString("F2");
                dtpDate.Value = selectedExpense.Date;
                _expenseToEdit = selectedExpense;
                btnDelete.Visible = true; // Show Delete button when an expense is selected
            }
        }

        private void ExpenseForm_Load(object sender, EventArgs e)
        {

        }
    }
}
