using System;
using System.Linq;
using System.Windows.Forms;
using PersonalFinanceTrackerApp.Data;
using PersonalFinanceTrackerApp.Models;
using System.Collections.Generic;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class IncomeForm : Form
    {
        private Income _incomeToEdit;
        private List<Income> _incomes;

        public IncomeForm(Income income = null)
        {
            InitializeComponent();
            _incomes = DataHandler.LoadData<Income>("incomes.json");

            // Populate ComboBox with existing incomes
            PopulateIncomeSelector();

            if (income != null)
            {
                _incomeToEdit = income;
                txtSource.Text = income.Source;
                txtAmount.Text = income.Amount.ToString("F2");
                dtpDate.Value = income.Date;
                btnDelete.Visible = true; // Show Delete button when editing
            }
            else
            {
                btnDelete.Visible = false; // Hide Delete button when adding a new income
            }
        }

        private void PopulateIncomeSelector()
        {
            cmbIncomeSelector.Items.Clear();
            foreach (var income in _incomes)
            {
                cmbIncomeSelector.Items.Add($"{income.Source} - {income.Amount:C} - {income.Date.ToShortDateString()}");
            }

            if (cmbIncomeSelector.Items.Count > 0)
                cmbIncomeSelector.SelectedIndex = 0; // Select the first item by default
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSource.Text) ||
                string.IsNullOrWhiteSpace(txtAmount.Text) ||
                !decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Please enter valid data.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_incomeToEdit != null)
            {
                // Edit the existing income
                var income = _incomes.FirstOrDefault(inc => inc.Id == _incomeToEdit.Id);
                if (income != null)
                {
                    income.Source = txtSource.Text;
                    income.Amount = amount;
                    income.Date = dtpDate.Value;
                }
            }
            else
            {
                // Add a new income
                var newIncome = new Income
                {
                    Id = Guid.NewGuid(),
                    Source = txtSource.Text,
                    Amount = amount,
                    Date = dtpDate.Value
                };
                _incomes.Add(newIncome);
            }

            DataHandler.SaveData(_incomes, "incomes.json");
            MessageBox.Show("Income saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            PopulateIncomeSelector(); // Refresh the selector after save
            ClearForm();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (cmbIncomeSelector.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an income to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var selectedIncome = _incomes[cmbIncomeSelector.SelectedIndex];
            var confirm = MessageBox.Show($"Are you sure you want to delete the income: {selectedIncome.Source} - {selectedIncome.Amount:C}?",
                                          "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                _incomes.Remove(selectedIncome);
                DataHandler.SaveData(_incomes, "incomes.json");
                MessageBox.Show("Income deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PopulateIncomeSelector(); // Refresh the selector after deletion
            }
        }

        private void ClearForm()
        {
            txtSource.Clear();
            txtAmount.Clear();
            dtpDate.Value = DateTime.Now;
            _incomeToEdit = null;
            btnDelete.Visible = false;
        }

        private void CmbIncomeSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Populate fields when an income is selected
            if (cmbIncomeSelector.SelectedIndex != -1)
            {
                var selectedIncome = _incomes[cmbIncomeSelector.SelectedIndex];
                txtSource.Text = selectedIncome.Source;
                txtAmount.Text = selectedIncome.Amount.ToString("F2");
                dtpDate.Value = selectedIncome.Date;
                _incomeToEdit = selectedIncome;
                btnDelete.Visible = true; // Show Delete button when an income is selected
            }
        }
    }
}
