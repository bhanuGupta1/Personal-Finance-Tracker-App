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
        private decimal monthlyBudget = 1000m;
        private bool isDarkMode = true; // Default theme

        public DashboardForm()
        {
            InitializeComponent();
            Load += DashboardForm_Load;
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
            UpdateChart();
            ApplyTheme(); // Apply initial theme on load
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
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.ShowDialog();
        }

        private void BtnToggleTheme_Click(object sender, EventArgs e)
        {
            isDarkMode = !isDarkMode;
            ApplyTheme();

            // Ensure background GIF is always at the back after theme toggling
            backgroundGif.SendToBack();
        }

        private void ApplyTheme()
        {
            Color backgroundColor = isDarkMode ? Color.FromArgb(70, 70, 85) : Color.FromArgb(245, 245, 245);
            Color panelColor = isDarkMode ? Color.FromArgb(85, 85, 95) : Color.FromArgb(230, 230, 230);
            Color textColor = isDarkMode ? Color.LightGray : Color.DarkSlateGray;

            mainPanel.BackColor = backgroundColor;
            panelHeader.BackColor = panelColor;
            panelSummary.BackColor = panelColor;
            panelFooter.BackColor = panelColor;

            lblTotalIncome.ForeColor = textColor;
            lblTotalExpenses.ForeColor = textColor;
            lblBudgetRemaining.ForeColor = textColor;
        

            dgvExpenses.BackgroundColor = panelColor;
            dgvIncome.BackgroundColor = panelColor;
            chartOverview.BackColor = panelColor;
            pieChart.BackColor = panelColor;
        }
    }
}
