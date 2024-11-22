// DashboardForm.cs
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using PersonalFinanceTrackerApp.Data;
using PersonalFinanceTrackerApp.Models;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            LoadData();
            this.BackColor = Color.FromArgb(45, 45, 65);  // Dark theme background
        }

        private void LoadData()
        {
            try
            {
                var expenses = DataHandler.LoadData<Expense>("expenses.json");
                var incomes = DataHandler.LoadData<Income>("incomes.json");

                decimal totalIncome = 0;
                decimal totalExpenses = 0;

                foreach (var income in incomes)
                {
                    totalIncome += income.Amount;
                }

                foreach (var expense in expenses)
                {
                    totalExpenses += expense.Amount;
                }

                // Update labels
                lblTotalIncome.Text = $"Total Income: ${totalIncome:N2}";
                lblTotalExpenses.Text = $"Total Expenses: ${totalExpenses:N2}";
                lblBudgetRemaining.Text = $"Budget Remaining: ${(totalIncome - totalExpenses):N2}";

                // Update charts
                UpdateCharts(expenses, incomes);

                // Update DataGridViews
                dgvExpenses.DataSource = expenses;
                dgvIncome.DataSource = incomes;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCharts(System.Collections.Generic.List<Expense> expenses, System.Collections.Generic.List<Income> incomes)
        {
            // Clear existing series
            chartOverview.Series.Clear();
            pieChart.Series.Clear();

            // Overview Chart (Line chart for trend)
            var incomeSeries = new Series("Income")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.LimeGreen
            };

            var expenseSeries = new Series("Expenses")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.Crimson
            };

            foreach (var income in incomes)
            {
                incomeSeries.Points.AddXY(income.Date, income.Amount);
            }

            foreach (var expense in expenses)
            {
                expenseSeries.Points.AddXY(expense.Date, expense.Amount);
            }

            chartOverview.Series.Add(incomeSeries);
            chartOverview.Series.Add(expenseSeries);

            // Pie Chart
            var pieSeries = new Series("Income vs Expenses")
            {
                ChartType = SeriesChartType.Pie
            };

            decimal totalIncome = incomes.Sum(i => i.Amount);
            decimal totalExpenses = expenses.Sum(e => e.Amount);

            pieSeries.Points.AddXY("Income", totalIncome);
            pieSeries.Points.AddXY("Expenses", totalExpenses);
            pieSeries.Points[0].Color = Color.LimeGreen;
            pieSeries.Points[1].Color = Color.Crimson;

            pieChart.Series.Add(pieSeries);
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            var expenseForm = new ExpenseForm();
            expenseForm.ShowDialog();
            LoadData(); // Refresh data after adding expense
        }

        private void btnAddIncome_Click(object sender, EventArgs e)
        {
            var incomeForm = new IncomeForm();
            incomeForm.ShowDialog();
            LoadData(); // Refresh data after adding income
        }

        private void btnViewReports_Click(object sender, EventArgs e)
        {
            var reportsForm = new ReportsForm();
            reportsForm.ShowDialog();
        }

        private void BtnToggleTheme_Click(object sender, EventArgs e)
        {
            // Implement theme toggle logic here if needed
            if (this.BackColor == Color.FromArgb(45, 45, 65))
            {
                this.BackColor = Color.FromArgb(240, 240, 240);
                // Update other controls' colors for light theme
            }
            else
            {
                this.BackColor = Color.FromArgb(45, 45, 65);
                // Update other controls' colors for dark theme
            }
        }
    }
}