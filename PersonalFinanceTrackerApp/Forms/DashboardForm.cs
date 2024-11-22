using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using PersonalFinanceTrackerApp.Data;
using PersonalFinanceTrackerApp.Models;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class DashboardForm : Form
    {
        // UI Components - Keep these in the main file
        private Panel pnlTop;
        private Panel pnlChart;
        private Panel pnlTransactions;
        private Panel pnlCalendar;
        private Panel pnlSummary;
        private Label lblGreeting;
        private Label lblWelcomeBack;
        private Chart incomeExpenseChart;
        private Chart doughnutChart;
        private FlowLayoutPanel transactionsList;
        private TableLayoutPanel mainContainer;
        private Label lblBalance;
        private Label lblGrowthRate;

        public DashboardForm()
        {
            InitializeComponent();
            InitializeModernUI();
            LoadDashboardData();
        }

        private void InitializeModernUI()
        {
            // Form settings
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.ForeColor = Color.White;

            try
            {
                string backgroundPath = Path.Combine(Application.StartupPath, "Resources", "dashboard_background.jpg");
                if (File.Exists(backgroundPath))
                {
                    this.BackgroundImage = Image.FromFile(backgroundPath);
                    this.BackgroundImageLayout = ImageLayout.Stretch;
                }
                else
                {
                    // Try resources folder
                    backgroundPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\Resources\dashboard_background.jpg"));
                    if (File.Exists(backgroundPath))
                    {
                        this.BackgroundImage = Image.FromFile(backgroundPath);
                        this.BackgroundImageLayout = ImageLayout.Stretch;
                    }
                }
            }
            catch (Exception ex)
            {
                this.BackColor = Color.FromArgb(18, 18, 18);
                Debug.WriteLine($"Background image loading failed: {ex.Message}");
            }


            InitializeTopPanel();
            InitializeMainLayout();
            InitializeChartPanel();
            InitializeTransactionsPanel();
            InitializeCalendarPanel();
            InitializeSummaryPanel();
        }

        private void InitializeTopPanel()
        {
            pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.FromArgb(40, 40, 40)
            };

            lblGreeting = new Label
            {
                Text = $"Good {GetTimeOfDay()}, Bhanu!",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            lblWelcomeBack = new Label
            {
                Text = "Welcome Back",
                Font = new Font("Segoe UI", 14, FontStyle.Regular),
                ForeColor = Color.FromArgb(200, 200, 200),
                AutoSize = true,
                Location = new Point(20, 60)
            };

            pnlTop.Controls.Add(lblGreeting);
            pnlTop.Controls.Add(lblWelcomeBack);
            this.Controls.Add(pnlTop);
        }

        private void InitializeMainLayout()
        {
            mainContainer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.Transparent
            };

            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            this.Controls.Add(mainContainer);
            mainContainer.BringToFront();
        }

        private void InitializeChartPanel()
        {
            pnlChart = CreateRoundedPanel();
            incomeExpenseChart = CreateLineChart();
            pnlChart.Controls.Add(incomeExpenseChart);
            mainContainer.Controls.Add(pnlChart, 0, 0);
        }

        private void InitializeTransactionsPanel()
        {
            pnlTransactions = CreateRoundedPanel();

            Label lblTransactions = new Label
            {
                Text = "Transactions",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 15)
            };

            transactionsList = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15, 50, 15, 15),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            pnlTransactions.Controls.Add(lblTransactions);
            pnlTransactions.Controls.Add(transactionsList);
            mainContainer.Controls.Add(pnlTransactions, 0, 1);
        }

        private void InitializeCalendarPanel()
        {
            pnlCalendar = CreateRoundedPanel();
            // Calendar implementation to be added later
            mainContainer.Controls.Add(pnlCalendar, 1, 0);
        }

        private void InitializeSummaryPanel()
        {
            pnlSummary = CreateRoundedPanel();
            doughnutChart = CreatePieChart();
            pnlSummary.Controls.Add(doughnutChart);
            mainContainer.Controls.Add(pnlSummary, 1, 1);
        }

        private Panel CreateRoundedPanel()
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                BackColor = Color.FromArgb(80, 28, 28, 28),
                Padding = new Padding(15)
            };
        }

        private Chart CreateLineChart()
        {
            var chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            var chartArea = new ChartArea
            {
                BackColor = Color.Transparent,
                BorderColor = Color.Transparent,
                AxisX = { LineColor = Color.FromArgb(100, 100, 100) },
                AxisY = { LineColor = Color.FromArgb(100, 100, 100) }
            };

            chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(40, 40, 40);
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(40, 40, 40);
            chartArea.AxisX.LabelStyle.ForeColor = Color.Gray;
            chartArea.AxisY.LabelStyle.ForeColor = Color.Gray;

            chart.ChartAreas.Add(chartArea);
            return chart;
        }

        private Chart CreatePieChart()
        {
            var chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            var chartArea = new ChartArea
            {
                BackColor = Color.Transparent
            };

            chart.ChartAreas.Add(chartArea);
            return chart;
        }

        private void LoadDashboardData()
        {
            try
            {
                var expenses = DataHandler.LoadData<Expense>("expenses.json");
                var incomes = DataHandler.LoadData<Income>("incomes.json");

                UpdateChartsData(expenses, incomes);
                UpdateTransactionsListData(expenses, incomes);

                // Update balance and growth rate
                decimal totalIncome = incomes.Sum(i => i.Amount);
                decimal totalExpenses = expenses.Sum(e => e.Amount);
                decimal balance = totalIncome - totalExpenses;

                if (lblBalance != null)
                {
                    lblBalance.Text = $"${balance:N2}";
                    decimal growthRate = totalIncome > 0 ? (balance / totalIncome) * 100 : 0;
                    lblGrowthRate.Text = $"{growthRate:N1}%";
                    lblGrowthRate.ForeColor = growthRate >= 0 ? Color.FromArgb(76, 217, 100) : Color.FromArgb(255, 59, 48);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateChartsData(List<Expense> expenses, List<Income> incomes)
        {
            if (incomeExpenseChart == null || doughnutChart == null) return;

            // Clear existing series
            incomeExpenseChart.Series.Clear();
            doughnutChart.Series.Clear();

            // Line chart for Income vs Expenses
            var incomeSeries = new Series("Income")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.FromArgb(76, 217, 100),
                BorderWidth = 3
            };

            var expenseSeries = new Series("Expenses")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.FromArgb(255, 59, 48),
                BorderWidth = 3
            };

            // Group data by month
            var incomeByMonth = incomes
                .GroupBy(i => i.Date.ToString("MMM"))
                .OrderBy(g => g.First().Date)
                .ToDictionary(g => g.Key, g => g.Sum(i => i.Amount));

            var expensesByMonth = expenses
                .GroupBy(e => e.Date.ToString("MMM"))
                .OrderBy(g => g.First().Date)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

            foreach (var month in incomeByMonth.Keys)
            {
                incomeSeries.Points.AddXY(month, incomeByMonth[month]);
                expenseSeries.Points.AddXY(month, expensesByMonth.ContainsKey(month) ? expensesByMonth[month] : 0);
            }

            incomeExpenseChart.Series.Add(incomeSeries);
            incomeExpenseChart.Series.Add(expenseSeries);

            // Doughnut chart
            var summaryPieSeries = new Series("Summary")
            {
                ChartType = SeriesChartType.Doughnut
            };

            decimal totalIncome = incomes.Sum(i => i.Amount);
            decimal totalExpenses = expenses.Sum(e => e.Amount);

            summaryPieSeries.Points.AddXY("Income", totalIncome);
            summaryPieSeries.Points.AddXY("Expenses", totalExpenses);

            summaryPieSeries.Points[0].Color = Color.FromArgb(76, 217, 100);
            summaryPieSeries.Points[1].Color = Color.FromArgb(255, 59, 48);

            doughnutChart.Series.Add(summaryPieSeries);
        }

        private void UpdateTransactionsListData(List<Expense> expenses, List<Income> incomes)
        {
            if (transactionsList == null) return;

            transactionsList.Controls.Clear();

            // Combine and sort transactions by date
            var allTransactions = new List<Control>();

            foreach (var expense in expenses.OrderByDescending(e => e.Date).Take(5))
            {
                var panel = CreateTransactionItem(
                    expense.Category,
                    expense.Date,
                    expense.Amount,
                    false
                );
                allTransactions.Add(panel);
            }

            foreach (var income in incomes.OrderByDescending(i => i.Date).Take(5))
            {
                var panel = CreateTransactionItem(
                    income.Source,
                    income.Date,
                    income.Amount,
                    true
                );
                allTransactions.Add(panel);
            }

            foreach (var transaction in allTransactions.OrderByDescending(t =>
                (t.Tag as DateTime?).GetValueOrDefault(DateTime.MinValue)))
            {
                transactionsList.Controls.Add(transaction);
            }
        }

        private Panel CreateTransactionItem(string title, DateTime date, decimal amount, bool isIncome)
        {
            var panel = new Panel
            {
                Width = transactionsList.Width - 40,
                Height = 60,
                BackColor = Color.FromArgb(40, 40, 40),
                Margin = new Padding(0, 0, 0, 10),
                Tag = date
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 12),
                ForeColor = Color.White,
                Location = new Point(15, 10),
                AutoSize = true
            };

            var lblDate = new Label
            {
                Text = date.ToString("MMM dd, yyyy"),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(15, 35),
                AutoSize = true
            };

            var lblAmount = new Label
            {
                Text = $"{(isIncome ? "+" : "-")}${Math.Abs(amount):N2}",
                Font = new Font("Segoe UI Semibold", 12),
                ForeColor = isIncome ? Color.FromArgb(76, 217, 100) : Color.FromArgb(255, 59, 48),
                Location = new Point(panel.Width - 120, 20),
                AutoSize = true
            };

            panel.Controls.AddRange(new Control[] { lblTitle, lblDate, lblAmount });
            return panel;
        }

        private string GetTimeOfDay()
        {
            var hour = DateTime.Now.Hour;
            if (hour < 12) return "Morning";
            if (hour < 17) return "Afternoon";
            return "Evening";
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            var expenseForm = new ExpenseForm();
            expenseForm.ShowDialog();
            LoadDashboardData();
        }

        private void btnAddIncome_Click(object sender, EventArgs e)
        {
            var incomeForm = new IncomeForm();
            incomeForm.ShowDialog();
            LoadDashboardData();
        }

        private void btnViewReports_Click(object sender, EventArgs e)
        {
            var reportsForm = new ReportsForm();
            reportsForm.ShowDialog();
        }

        private void BtnToggleTheme_Click(object sender, EventArgs e)
        {
            if (this.BackColor == Color.FromArgb(18, 18, 18))
            {
                this.BackColor = Color.FromArgb(240, 240, 240);
            }
            else
            {
                this.BackColor = Color.FromArgb(18, 18, 18);
            }
        }
    }
}