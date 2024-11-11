using System;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using PersonalFinanceTrackerApp.Data;
using PersonalFinanceTrackerApp.Models;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class DashboardForm : Form
    {
        private decimal monthlyBudget = 1000m;

        public DashboardForm()
        {
            InitializeComponent();
            Load += DashboardForm_Load; // Only one Load event handler assignment
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
            UpdateChart();
        }

        private void LoadDashboardData()
        {
            var expenses = DataHandler.LoadData<Expense>("expenses.json");
            var incomes = DataHandler.LoadData<Income>("incomes.json");

            decimal totalIncome = incomes.Sum(i => i.Amount);
            decimal totalExpenses = expenses.Sum(e => e.Amount);
            decimal budgetRemaining = monthlyBudget - totalExpenses;

            lblTotalIncome.Text = $"Total Income: {totalIncome:C}";
            lblTotalExpenses.Text = $"Total Expenses: {totalExpenses:C}";
            lblBudgetRemaining.Text = budgetRemaining >= 0
                ? $"Budget Remaining: {budgetRemaining:C}"
                : "Budget Exceeded!";

            dgvExpenses.DataSource = expenses;
            dgvIncome.DataSource = incomes;
        }

        private void UpdateChart()
        {
            chartOverview.Series.Clear();

            var incomeSeries = new Series("Income")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.Date
            };
            var expensesSeries = new Series("Expenses")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.Date
            };

            chartOverview.Series.Add(incomeSeries);
            chartOverview.Series.Add(expensesSeries);

            var expenses = DataHandler.LoadData<Expense>("expenses.json");
            var incomes = DataHandler.LoadData<Income>("incomes.json");

            foreach (var income in incomes)
            {
                incomeSeries.Points.AddXY(income.Date, income.Amount);
            }

            foreach (var expense in expenses)
            {
                expensesSeries.Points.AddXY(expense.Date, expense.Amount);
            }
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            new ExpenseForm().ShowDialog();
            LoadDashboardData();
            UpdateChart();
        }

        private void btnAddIncome_Click(object sender, EventArgs e)
        {
            new IncomeForm().ShowDialog();
            LoadDashboardData();
            UpdateChart();
        }

        private void btnViewReports_Click(object sender, EventArgs e)
        {
            // Open the report viewing form (if available)
            // new ReportForm().ShowDialog(); // Uncomment if you have a ReportForm

            // Optionally, refresh dashboard data after viewing reports
            LoadDashboardData();
            UpdateChart();
        }
    }
}
