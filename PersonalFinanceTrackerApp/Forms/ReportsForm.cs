using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using PersonalFinanceTrackerApp.Data;
using PersonalFinanceTrackerApp.Models;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void LoadReports()
        {
            try
            {
                // Load data
                var expenses = DataHandler.LoadData<Expense>("expenses.json");
                var incomes = DataHandler.LoadData<Income>("incomes.json");

                // Populate DataGridViews
                dgvExpenses.DataSource = expenses;
                dgvIncomes.DataSource = incomes;

                // Populate Summary Labels
                lblTotalIncome.Text = $"Total Income: {incomes.Sum(i => i.Amount):C}";
                lblTotalExpenses.Text = $"Total Expenses: {expenses.Sum(e => e.Amount):C}";
                lblNetSavings.Text = $"Net Savings: {incomes.Sum(i => i.Amount) - expenses.Sum(e => e.Amount):C}";

                // Populate Charts
                PopulateCharts(incomes, expenses);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading reports: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateCharts(List<Income> incomes, List<Expense> expenses)
        {
            chartIncomeExpense.Series.Clear();

            // Line Chart: Income and Expense Trends
            var incomeSeries = new Series("Income")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.Date
            };
            var expenseSeries = new Series("Expenses")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.Date
            };

            foreach (var income in incomes)
            {
                incomeSeries.Points.AddXY(income.Date, income.Amount);
            }

            foreach (var expense in expenses)
            {
                expenseSeries.Points.AddXY(expense.Date, expense.Amount);
            }

            chartIncomeExpense.Series.Add(incomeSeries);
            chartIncomeExpense.Series.Add(expenseSeries);

            // Pie Chart: Income vs Expense Distribution
            chartDistribution.Series.Clear();
            var pieSeries = new Series
            {
                ChartType = SeriesChartType.Pie,
                Name = "Distribution"
            };
            pieSeries.Points.AddXY("Income", incomes.Sum(i => i.Amount));
            pieSeries.Points.AddXY("Expenses", expenses.Sum(e => e.Amount));
            chartDistribution.Series.Add(pieSeries);
        }
    }
}
