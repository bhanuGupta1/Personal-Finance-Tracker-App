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

            MessageBox.Show("Income added successfully.");
            this.Close();
        }
    }
}
