using System;
using System.Windows.Forms;
using PersonalFinanceTrackerApp.Data;
using PersonalFinanceTrackerApp.Models;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class IncomeForm : Form
    {
        public IncomeForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var newIncome = new Income
            {
                Source = txtSource.Text,
                Amount = decimal.Parse(txtAmount.Text),
                Date = dtpDate.Value
            };

            var incomes = DataHandler.LoadData<Income>("incomes.json");
            incomes.Add(newIncome);
            DataHandler.SaveData(incomes, "incomes.json");

            MessageBox.Show("Income added successfully.");
            this.Close();
        }
    }
}
