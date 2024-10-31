using System;
using System.Windows.Forms;
using PersonalFinanceTrackerApp.Models;
using PersonalFinanceTrackerApp.Data;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class ExpenseForm : Form
    {
        private Expense _expenseToEdit;

        public ExpenseForm(Expense expense = null)
        {
            InitializeComponent();
            if (expense != null)
            {
                _expenseToEdit = expense;
                txtCategory.Text = expense.Category;
                txtAmount.Text = expense.Amount.ToString();
                dtpDate.Value = expense.Date;
            }
        }

        private void ExpenseForm_Load(object sender, EventArgs e)
        {
            // Perform any initialization or loading logic here if needed.
        }

        private void btnSave_Click(object sender, EventArgs eventArgs)
        {
            if (string.IsNullOrWhiteSpace(txtCategory.Text) ||
                string.IsNullOrWhiteSpace(txtAmount.Text) ||
                !decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Please enter valid data.");
                return;
            }

            var expenses = DataHandler.LoadData<Expense>("expenses.json");

            if (_expenseToEdit != null)
            {
                var existingExpense = expenses.Find(e => e.Id == _expenseToEdit.Id);
                existingExpense.Category = txtCategory.Text;
                existingExpense.Amount = amount;
                existingExpense.Date = dtpDate.Value;
            }
            else
            {
                var newExpense = new Expense
                {
                    Id = Guid.NewGuid(),
                    Category = txtCategory.Text,
                    Amount = amount,
                    Date = dtpDate.Value
                };
                expenses.Add(newExpense);
            }

            DataHandler.SaveData(expenses, "expenses.json");
            MessageBox.Show("Expense saved successfully.");
            this.Close();
        }
    }
}
