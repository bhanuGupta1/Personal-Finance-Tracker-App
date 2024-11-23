using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using PersonalFinanceTrackerApp.Data;
using PersonalFinanceTrackerApp.Models;
using System.IO;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            Load += ReportsForm_Load;
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            UpdateCharts();
        }

        private void LoadReportData()
        {
            // Load income and expense data from files
            var expenses = DataHandler.LoadData<Expense>("expenses.json");
            var incomes = DataHandler.LoadData<Income>("incomes.json");

            // Calculate totals
            decimal totalIncome = incomes.Sum(i => i.Amount);
            decimal totalExpenses = expenses.Sum(e => e.Amount);
            decimal netBalance = totalIncome - totalExpenses;

            // Update labels with summary values
            lblTotalIncome.Text = $"Total Income: {totalIncome:C}";
            lblTotalExpenses.Text = $"Total Expenses: {totalExpenses:C}";
            lblNetBalance.Text = $"Net Balance: {netBalance:C}";

            // Bind data to data grids
            dgvExpenses.DataSource = expenses;
            dgvIncome.DataSource = incomes;
        }

        private void UpdateCharts()
        {
            // Load income and expense data from files
            var expenses = DataHandler.LoadData<Expense>("expenses.json");
            var incomes = DataHandler.LoadData<Income>("incomes.json");

            // Clear previous series
            pieChart.Series.Clear();
            lineChart.Series.Clear();

            // Pie Chart for Income vs Expenses
            Series pieSeries = new Series("IncomeExpenseRatio")
            {
                ChartType = SeriesChartType.Pie
            };
            pieSeries.Points.AddXY("Income", incomes.Sum(i => i.Amount));
            pieSeries.Points.AddXY("Expenses", expenses.Sum(e => e.Amount));
            pieChart.Series.Add(pieSeries);

            // Line Chart for trend over time
            Series incomeSeries = new Series("Income")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.Date
            };
            Series expenseSeries = new Series("Expenses")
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
            lineChart.Series.Add(incomeSeries);
            lineChart.Series.Add(expenseSeries);
        }

        private void btnExportToCSV_Click(object sender, EventArgs e)
        {
            var expenses = DataHandler.LoadData<Expense>("expenses.json");
            var incomes = DataHandler.LoadData<Income>("incomes.json");

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV file|*.csv", FileName = "FinanceReport.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("Income Report");
                        sw.WriteLine("Date,Amount,Source");
                        foreach (var income in incomes)
                        {
                            sw.WriteLine($"{income.Date},{income.Amount},{income.Source}");
                        }

                        sw.WriteLine("\nExpense Report");
                        sw.WriteLine("Date,Amount,Category");
                        foreach (var expense in expenses)
                        {
                            sw.WriteLine($"{expense.Date},{expense.Amount},{expense.Category}");
                        }
                    }
                    MessageBox.Show("Report exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
