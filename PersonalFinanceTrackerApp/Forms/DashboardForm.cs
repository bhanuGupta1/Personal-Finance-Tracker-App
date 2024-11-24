using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using PersonalFinanceTrackerApp.Data;
using PersonalFinanceTrackerApp.Models;
using System.Linq;
using System.Collections.Generic;
using PersonalFinanceTrackerApp.Controls;
using System.Diagnostics;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class DashboardForm : Form
    {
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
        private Button btnAddIncome;
        private Button btnAddExpense;
        private Button btnViewReports;

        // Commenting unused fields
        // private Label lblBalance;
        // private Label lblGrowthRate;
        private CustomCalendar calendar;

        private readonly Color accentGreen = Color.FromArgb(76, 217, 100);
        private readonly Color accentRed = Color.FromArgb(255, 59, 48);
        private readonly Color darkBackground = Color.FromArgb(28, 28, 28);
        private readonly Color darkPanel = Color.FromArgb(38, 38, 38);

        public DashboardForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.DoubleBuffer, true);
            this.DoubleBuffered = true;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;  // Turn on WS_EX_COMPOSITED
                return cp;
            }
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }
        private void InitializeModernUI()
        {
            // Set form properties
            this.WindowState = FormWindowState.Maximized; // Fullscreen mode
            this.FormBorderStyle = FormBorderStyle.None; // Borderless design
            this.BackColor = darkBackground; // Dark theme background
            this.ForeColor = Color.White;

            try
            {
                // Load and apply the background image
                string backgroundPath = Path.Combine(Application.StartupPath, "Resources", "dashboard_background.jpg");
                if (File.Exists(backgroundPath))
                {
                    using (var img = Image.FromFile(backgroundPath))
                    {
                        this.BackgroundImage = new Bitmap(img);
                    }
                    this.BackgroundImageLayout = ImageLayout.Stretch;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Background image loading failed: {ex.Message}");
            }

            // Create the main container
            var mainContainer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent,
                Padding = new Padding(20),
                Margin = new Padding(0)
            };

            // Define row styles for layout
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 100)); // Top panel
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Content area

            // Initialize the top panel
            InitializeTopPanel();
            InitializeActionButtons(); // Add action buttons to the top panel

            // Add the top panel to the main container
            mainContainer.Controls.Add(pnlTop, 0, 0);

            // Create and configure the content panel for the main layout
            var contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(20)
            };
            mainContainer.Controls.Add(contentPanel, 0, 1);

            // Add the main container to the form
            this.Controls.Add(mainContainer);
            mainContainer.BringToFront();

            // Initialize remaining panels and components
            InitializeMainLayout();
            InitializeChartPanel();
            InitializeTransactionsPanel();
            InitializeCalendarPanel();
            InitializeSummaryPanel();

            // Load dashboard data
            LoadDashboardData();

            // Add fade-in animations for panels
            AnimatePanels();

            // Force UI to refresh and redraw
            this.Refresh();

            Debug.WriteLine("UI Initialization completed");
        }

        private void InitializeTopPanel()
        {
            pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.FromArgb(0, 0, 0, 0)  // Transparent background
            };

            var welcomePanel = new Panel
            {
                Width = 400,
                Height = 80,
                BackColor = Color.FromArgb(180, 28, 28, 28)
            };
            welcomePanel.Location = new Point((pnlTop.Width - welcomePanel.Width) / 2, 10);

            lblGreeting = new Label
            {
                Text = $"Good {GetTimeOfDay()}, Bhanu!",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };
            lblGreeting.Location = new Point((welcomePanel.Width - lblGreeting.Width) / 2, 10);

            lblWelcomeBack = new Label
            {
                Text = "Welcome Back",
                Font = new Font("Segoe UI", 14),
                ForeColor = Color.FromArgb(200, 200, 200),
                AutoSize = true
            };
            lblWelcomeBack.Location = new Point((welcomePanel.Width - lblWelcomeBack.Width) / 2, 45);

            welcomePanel.Controls.AddRange(new Control[] { lblGreeting, lblWelcomeBack });
            pnlTop.Controls.Add(welcomePanel);
        }

        private void AddActionButtons()
        {
            // Removed existing button panel
            var existingPanel = pnlTop.Controls.OfType<Panel>()
                .FirstOrDefault(p => p.Tag?.ToString() == "ActionButtons");
            if (existingPanel != null)
            {
                pnlTop.Controls.Remove(existingPanel);
            }

            // Container for buttons
            var buttonPanel = new Panel
            {
                Height = 40,
                Dock = DockStyle.Right,
                BackColor = Color.Transparent,
                Tag = "ActionButtons" // Mark this panel for identification
            };

            var buttons = new[]
            {
        CreateActionButton("Add Income", Color.FromArgb(76, 217, 100), () => new IncomeForm().ShowDialog()),
        CreateActionButton("Add Expense", Color.FromArgb(255, 59, 48), () => new ExpenseForm().ShowDialog()),
        CreateActionButton("View Reports", Color.FromArgb(90, 90, 180), () => new ReportsForm().ShowDialog())
    };

            int spacing = 10;
            int totalWidth = buttons.Sum(b => b.Width + spacing);
            buttonPanel.Width = totalWidth;

            int currentX = 0;
            foreach (var btn in buttons)
            {
                btn.Location = new Point(currentX, 0);
                buttonPanel.Controls.Add(btn);
                currentX += btn.Width + spacing;
            }

            pnlTop.Controls.Add(buttonPanel);
            buttonPanel.Location = new Point(pnlTop.Width - buttonPanel.Width - 20, 30);
        }

        private Button CreateActionButton(string text, Color color, Action onClick)
        {
            var btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => onClick();

            // Hover effects
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(color);
            btn.MouseLeave += (s, e) => btn.BackColor = color;

            return btn;
        }

        private void InitializeMainLayout()
        {
            mainContainer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.FromArgb(28, 28, 28),
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
            };

            mainContainer.ColumnStyles.Clear();
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

            mainContainer.RowStyles.Clear();
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            // Set cell spacing
            mainContainer.Margin = new Padding(0);
            mainContainer.Padding = new Padding(10);
            mainContainer.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;

            this.Controls.Add(mainContainer);
            mainContainer.BringToFront();
        }

        private void InitializeActionButtons()
        {
            // Container panel for buttons
            var buttonPanel = new Panel
            {
                Height = 40,
                Width = 400,
                BackColor = Color.Transparent,
                Location = new Point(pnlTop.Width - 420, 30)
            };

            // Add Income Button
            btnAddIncome = new Button
            {
                Text = "Add Income",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(76, 217, 100),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(0, 0),
                Cursor = Cursors.Hand
            };
            btnAddIncome.FlatAppearance.BorderSize = 0;
            btnAddIncome.Click += (s, e) =>
            {
                var incomeForm = new IncomeForm();
                incomeForm.FormClosed += (s2, e2) => LoadDashboardData();
                incomeForm.ShowDialog();
            };

            // Add Expense Button
            btnAddExpense = new Button
            {
                Text = "Add Expense",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 59, 48),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(130, 0),
                Cursor = Cursors.Hand
            };
            btnAddExpense.FlatAppearance.BorderSize = 0;
            btnAddExpense.Click += (s, e) =>
            {
                var expenseForm = new ExpenseForm();
                expenseForm.FormClosed += (s2, e2) => LoadDashboardData();
                expenseForm.ShowDialog();
            };

            // View Reports Button
            btnViewReports = new Button
            {
                Text = "View Reports",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(90, 90, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(260, 0),
                Cursor = Cursors.Hand
            };
            btnViewReports.FlatAppearance.BorderSize = 0;
            btnViewReports.Click += (s, e) =>
            {
                var reportsForm = new ReportsForm();
                reportsForm.ShowDialog();
            };

            // Add hover effects
            foreach (Button btn in new[] { btnAddIncome, btnAddExpense, btnViewReports })
            {
                btn.MouseEnter += (s, e) =>
                {
                    Button button = (Button)s;
                    button.BackColor = ControlPaint.Light(button.BackColor);
                };
                btn.MouseLeave += (s, e) =>
                {
                    if (s == btnAddIncome)
                        btnAddIncome.BackColor = Color.FromArgb(76, 217, 100);
                    else if (s == btnAddExpense)
                        btnAddExpense.BackColor = Color.FromArgb(255, 59, 48);
                    else if (s == btnViewReports)
                        btnViewReports.BackColor = Color.FromArgb(90, 90, 180);
                };
            }

            // Add buttons to panel
            buttonPanel.Controls.AddRange(new Control[] { btnAddIncome, btnAddExpense, btnViewReports });
            pnlTop.Controls.Add(buttonPanel);
        }
        private Panel CreateRoundedPanel()
        {
            var panel = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                BackColor = Color.FromArgb(28, 28, 28),
                Padding = new Padding(15),
                Radius = 15
            };

            // Add shadow effect
            panel.Paint += (s, e) =>
            {
                using (var path = new GraphicsPath())
                {
                    path.AddRectangle(panel.ClientRectangle);
                    using (var brush = new PathGradientBrush(path))
                    {
                        brush.CenterColor = Color.FromArgb(40, 0, 0, 0); // Shadow color
                        brush.SurroundColors = new[] { Color.Transparent }; // Fade to transparent
                        e.Graphics.FillPath(brush, path);
                    }
                }
            };

            return panel;
        }
        private void AnimatePanels()
        {
            var panels = new[] { pnlChart, pnlTransactions, pnlCalendar, pnlSummary };
            int delay = 0;

            foreach (var panel in panels)
            {
                panel.Visible = false; // Initially hide the panel
                Timer timer = new Timer { Interval = 100 + delay };
                timer.Tick += (s, e) =>
                {
                    panel.Visible = true; // Show the panel with a delay
                    StartColorTransition(panel, Color.Transparent, panel.BackColor); // Smooth transition
                    timer.Stop();
                };
                timer.Start();
                delay += 100; // Increment delay for staggered animation
            }
        }

        private void InitializeChartPanel()
        {
            pnlChart = CreateRoundedPanel();

            Label lblChartTitle = new Label
            {
                Text = "Income vs Expenses",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 15)
            };

            incomeExpenseChart = CreateEnhancedLineChart();
            incomeExpenseChart.Location = new Point(15, 50);
            incomeExpenseChart.Size = new Size(pnlChart.Width - 30, pnlChart.Height - 70);
            incomeExpenseChart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            pnlChart.Controls.Add(lblChartTitle);
            pnlChart.Controls.Add(incomeExpenseChart);
            mainContainer.Controls.Add(pnlChart, 0, 0);

            AddPanelHoverEffect(pnlChart);
        }
        private Chart CreateEnhancedLineChart()
        {
            var chart = new Chart
            {
                BackColor = Color.FromArgb(28, 28, 28),
                AntiAliasing = AntiAliasingStyles.All,
                TextAntiAliasingQuality = TextAntiAliasingQuality.High,
                Dock = DockStyle.Fill
            };

            var chartArea = new ChartArea
            {
                BackColor = Color.FromArgb(28, 28, 28),
                BorderColor = Color.Transparent,
                BorderWidth = 0,
                AxisX = {
            LineColor = Color.FromArgb(50, 50, 50),
            MajorGrid = { LineColor = Color.FromArgb(35, 35, 35) },
            LabelStyle = {
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(150, 150, 150),
                Format = "MMM"
            },
            Interval = 1,
            IntervalType = DateTimeIntervalType.Months,
            IntervalOffset = 0
        },
                AxisY = {
            LineColor = Color.FromArgb(50, 50, 50),
            MajorGrid = { LineColor = Color.FromArgb(35, 35, 35) },
            LabelStyle = {
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(150, 150, 150),
                Format = "${0:#,0}K"
            }
        }
            };

            chart.ChartAreas.Add(chartArea);

            var legend = new Legend
            {
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Docking = Docking.Top,
                Alignment = StringAlignment.Near
            };
            chart.Legends.Add(legend);

            return chart;
        }


        private void UpdateLineChartData(List<Expense> expenses, List<Income> incomes)
        {
            if (incomeExpenseChart == null) return;

            incomeExpenseChart.Series.Clear();
            var chartArea = incomeExpenseChart.ChartAreas[0];

            // Better styling
            chartArea.BackColor = Color.FromArgb(28, 28, 28);
            chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(45, 45, 45);
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(45, 45, 45);

            // Format Y-axis to use K/M suffixes for better readability
            chartArea.AxisY.LabelStyle = new LabelStyle
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(150, 150, 150)
            };

            // Custom number formatting for large numbers
            chartArea.AxisY.LabelStyle.Format = "${0:#,##0}";

            // Set custom interval to avoid too many labels
            double maxValue = Math.Max(
                incomes.Sum(i => (double)i.Amount),
                expenses.Sum(e => (double)e.Amount)
            );

            chartArea.AxisY.Interval = GetNiceInterval(maxValue);

            var incomeSeries = new Series("Income")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.FromArgb(76, 217, 100),
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                XValueType = ChartValueType.DateTime
            };

            var expenseSeries = new Series("Expenses")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.FromArgb(255, 59, 48),
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                XValueType = ChartValueType.DateTime
            };

            // Group by month and calculate totals
            var startDate = new DateTime(2024, 10, 1); // Start from October 2024
            var endDate = new DateTime(2024, 12, 31);  // End at December 2024

            for (var date = startDate; date <= endDate; date = date.AddMonths(1))
            {
                var monthIncome = incomes
                    .Where(i => i.Date.Year == date.Year && i.Date.Month == date.Month)
                    .Sum(i => i.Amount);

                var monthExpenses = expenses
                    .Where(e => e.Date.Year == date.Year && e.Date.Month == date.Month)
                    .Sum(e => e.Amount);

                incomeSeries.Points.AddXY(date, (double)monthIncome);
                expenseSeries.Points.AddXY(date, (double)monthExpenses);
            }

            incomeExpenseChart.Series.Add(incomeSeries);
            incomeExpenseChart.Series.Add(expenseSeries);

            // Format X-axis
            chartArea.AxisX.LabelStyle = new LabelStyle
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(150, 150, 150),
                Format = "MMM yyyy"
            };
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.IntervalType = DateTimeIntervalType.Months;
            chartArea.AxisX.MajorGrid.Interval = 1;
            chartArea.AxisX.MajorGrid.IntervalType = DateTimeIntervalType.Months;
        }

        private double GetNiceInterval(double maxValue)
        {
            // Find the magnitude (10^n) close to the maxValue
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(maxValue)));
            double niceInterval = magnitude;

            if (maxValue / (magnitude / 2) < 10)
                niceInterval = magnitude / 2;
            else if (maxValue / magnitude > 5)
                niceInterval = magnitude * 2;

            return niceInterval;
        }

        private void InitializeTransactionsPanel()
        {
            pnlTransactions = CreateRoundedPanel();
            pnlTransactions.Padding = new Padding(20);
            pnlTransactions.BackColor = Color.FromArgb(28, 28, 28);

            // Header panel
            var headerPanel = new Panel
            {
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.Transparent
            };

            var titleLabel = new Label
            {
                Text = "Transactions",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            var viewAllBtn = new Button
            {
                Text = "View All",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(76, 217, 100),
                Size = new Size(80, 30),
                Location = new Point(headerPanel.Width - 100, 0),
                Cursor = Cursors.Hand
            };
            viewAllBtn.FlatAppearance.BorderSize = 0;
            viewAllBtn.Click += (s, e) => ShowAllTransactions();

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(viewAllBtn);

            // Create scrollable transaction list
            transactionsList = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 0)
            };

            pnlTransactions.Controls.Add(headerPanel);
            pnlTransactions.Controls.Add(transactionsList);
            mainContainer.Controls.Add(pnlTransactions, 0, 1);
        }

        private void UpdateTransactionsListData(List<Expense> expenses, List<Income> incomes)
        {
            Debug.WriteLine("Updating transactions list");
            if (transactionsList == null) return;

            transactionsList.SuspendLayout();
            transactionsList.Controls.Clear();

            // Add total balance header
            var balancePanel = new RoundedPanel
            {
                Width = transactionsList.Width - 25,
                Height = 80,
                BackColor = Color.FromArgb(38, 38, 38),
                Margin = new Padding(0, 0, 0, 20),
                Radius = 10
            };

            decimal totalIncome = incomes.Sum(i => i.Amount);
            decimal totalExpense = expenses.Sum(e => e.Amount);
            decimal balance = totalIncome - totalExpense;
            decimal growthRate = totalIncome > 0 ? ((totalIncome - totalExpense) / totalIncome) * 100 : 0;

            var lblBalance = new Label
            {
                Text = "Total Balance",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 12),
                Location = new Point(15, 15),
                AutoSize = true
            };

            var lblAmount = new Label
            {
                Text = $"${balance:N2}",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = balance >= 0 ? Color.FromArgb(76, 217, 100) : Color.FromArgb(255, 59, 48),
                Location = new Point(15, 35),
                AutoSize = true
            };

            var lblGrowth = new Label
            {
                Text = $"{(growthRate >= 0 ? "+" : "-")}{Math.Abs(growthRate):N2}%",
                Font = new Font("Segoe UI", 12),
                ForeColor = growthRate >= 0 ? Color.FromArgb(76, 217, 100) : Color.FromArgb(255, 59, 48),
                Location = new Point(balancePanel.Width - 80, 30),
                AutoSize = true
            };

            balancePanel.Controls.AddRange(new Control[] { lblBalance, lblAmount, lblGrowth });
            transactionsList.Controls.Add(balancePanel);

            // Get all transactions and sort by date
            var allTransactions = expenses.Select(e => new
            {
                Title = e.Category,
                Date = e.Date,
                Amount = -e.Amount, // Negative for expenses
                IsIncome = false
            })
            .Concat(incomes.Select(i => new
            {
                Title = i.Source,
                Date = i.Date,
                Amount = i.Amount,
                IsIncome = true
            }))
            .OrderByDescending(t => t.Date)
            .Take(5);

            // Add transaction items
            foreach (var transaction in allTransactions)
            {
                var itemPanel = new RoundedPanel
                {
                    Width = transactionsList.Width - 25,
                    Height = 65,
                    BackColor = Color.FromArgb(38, 38, 38),
                    Margin = new Padding(0, 0, 0, 10),
                    Radius = 10
                };

                // Add hover effect
                itemPanel.MouseEnter += (s, e) => {
                    itemPanel.BackColor = Color.FromArgb(45, 45, 45);
                    itemPanel.Cursor = Cursors.Hand;
                };
                itemPanel.MouseLeave += (s, e) => {
                    itemPanel.BackColor = Color.FromArgb(38, 38, 38);
                };

                // Date label in gray
                var lblDate = new Label
                {
                    Text = transaction.Date.ToString("MMM dd, yyyy"),
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 9),
                    Location = new Point(15, 12),
                    AutoSize = true
                };

                // Title label
                var lblTitle = new Label
                {
                    Text = transaction.Title,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI Semibold", 12),
                    Location = new Point(15, 32),
                    AutoSize = true
                };

                // Amount label (right-aligned)
                var transactionAmount = new Label  // Changed variable name from lblAmount to transactionAmount
                {
                    Text = $"{(transaction.IsIncome ? "+" : "")}{transaction.Amount:C2}",
                    Font = new Font("Segoe UI Semibold", 12),
                    ForeColor = transaction.IsIncome ? Color.FromArgb(76, 217, 100) : Color.FromArgb(255, 59, 48),
                    TextAlign = ContentAlignment.MiddleRight,
                    AutoSize = true
                };
                transactionAmount.Location = new Point(itemPanel.Width - transactionAmount.Width - 15, 22);  // Updated reference

                // Add click handler for transaction details
                itemPanel.Click += (s, e) => ShowTransactionDetails(
                    transaction.Title,
                    transaction.Date,
                    transaction.Amount,
                    transaction.IsIncome
                );

                itemPanel.Controls.AddRange(new Control[] { lblDate, lblTitle, lblAmount });
                transactionsList.Controls.Add(itemPanel);

                Debug.WriteLine($"Added transaction: {transaction.Title} - {transaction.Amount}");
            }

            transactionsList.ResumeLayout();
            Debug.WriteLine($"Total transactions added: {transactionsList.Controls.Count}");
        }

        private Panel CreateTransactionItem(string title, DateTime date, decimal amount, bool isIncome)
        {
            var panel = new RoundedPanel
            {
                Width = transactionsList.Width - 40,
                Height = 65,
                BackColor = Color.FromArgb(38, 38, 38),
                Margin = new Padding(0, 0, 0, 10)
            };

            // Title
            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 12),
                ForeColor = Color.White,
                Location = new Point(20, 12),
                AutoSize = true
            };

            // Date
            var lblDate = new Label
            {
                Text = GetFormattedDate(date),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(20, 35),
                AutoSize = true
            };

            // Amount
            var lblAmount = new Label
            {
                Text = $"{(isIncome ? "+" : "-")}${Math.Abs(amount):N2}",
                Font = new Font("Segoe UI Semibold", 12),
                ForeColor = isIncome ? Color.FromArgb(76, 217, 100) : Color.FromArgb(255, 59, 48),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight
            };

            // Position amount on the right
            lblAmount.Location = new Point(panel.Width - lblAmount.Width - 20, 22);

            // Add controls
            panel.Controls.AddRange(new Control[] { lblTitle, lblDate, lblAmount });

            return panel;
        }

        private void ShowTransactionDetails(string title, DateTime date, decimal amount, bool isIncome)
        {
            MessageBox.Show(
                $"Transaction Details:\n\n{title}\n{date:g}\n{(isIncome ? "Income" : "Expense")}: ${Math.Abs(amount):N2}",
                "Transaction Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void ShowAllTransactions()
        {
            var reportsForm = new ReportsForm();
            reportsForm.ShowDialog();
        }
        private void InitializeCalendarPanel()
        {
            pnlCalendar = CreateRoundedPanel();

            Label lblCalendar = new Label
            {
                Text = "Calendar",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 15)
            };

            calendar = new CustomCalendar
            {
                Location = new Point(15, 50),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 40, 0, 0)
            };

            pnlCalendar.Controls.Add(lblCalendar);
            pnlCalendar.Controls.Add(calendar);
            mainContainer.Controls.Add(pnlCalendar, 1, 0);

            AddPanelHoverEffect(pnlCalendar);
        }
        private void InitializeSummaryPanel()
        {
            pnlSummary = CreateRoundedPanel();

            Label lblSummary = new Label
            {
                Text = "Summary",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 15)
            };

            doughnutChart = CreateEnhancedDoughnutChart();
            doughnutChart.Location = new Point(15, 50);
            doughnutChart.Size = new Size(pnlSummary.Width - 30, pnlSummary.Height - 70);
            doughnutChart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            pnlSummary.Controls.Add(lblSummary);
            pnlSummary.Controls.Add(doughnutChart);
            mainContainer.Controls.Add(pnlSummary, 1, 1);

            AddPanelHoverEffect(pnlSummary);
        }
        private Chart CreateEnhancedDoughnutChart()
        {
            var chart = new Chart
            {
                BackColor = Color.Transparent,
                AntiAliasing = AntiAliasingStyles.All,
                TextAntiAliasingQuality = TextAntiAliasingQuality.High
            };

            var chartArea = new ChartArea
            {
                BackColor = Color.Transparent,
                Area3DStyle =
                {
                    Enable3D = true,
                    Inclination = 0,
                    IsClustered = true
                }
            };
            chart.ChartAreas.Add(chartArea);

            var legend = new Legend
            {
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center
            };
            chart.Legends.Add(legend);

            return chart;
        }
        private void UpdateDoughnutChartData(List<Expense> expenses, List<Income> incomes)
        {
            if (doughnutChart == null) return;

            doughnutChart.Series.Clear();
            doughnutChart.BackColor = Color.FromArgb(28, 28, 28);

            var series = new Series("Summary")
            {
                ChartType = SeriesChartType.Doughnut,
                CustomProperties = "DoughnutRadius=80,PieStartAngle=270"
            };

            decimal totalIncome = incomes.Sum(i => i.Amount);
            decimal totalExpenses = expenses.Sum(e => e.Amount);

            // Add data points
            series.Points.AddXY("Income", (double)totalIncome);
            series.Points.AddXY("Expenses", (double)totalExpenses);

            // Style the points
            series.Points[0].Color = Color.FromArgb(76, 217, 100);
            series.Points[1].Color = Color.FromArgb(255, 59, 48);

            // Format labels
            series.Points[0].Label = $"${totalIncome:N0}";
            series.Points[1].Label = $"${totalExpenses:N0}";

            // Add center annotation
            decimal balance = totalIncome - totalExpenses;
            var annotation = new TextAnnotation
            {
                Text = $"${balance:N0}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = balance >= 0 ? Color.FromArgb(76, 217, 100) : Color.FromArgb(255, 59, 48),
                AnchorX = 50,
                AnchorY = 50,
                Alignment = ContentAlignment.MiddleCenter
            };

            doughnutChart.Annotations.Clear();
            doughnutChart.Annotations.Add(annotation);
            doughnutChart.Series.Add(series);
        }
        private void UpdateCalendarHighlights(List<Expense> expenses, List<Income> incomes)
        {
            if (calendar == null) return;

            var allDates = new HashSet<DateTime>();

            // Add expense dates
            foreach (var expense in expenses)
            {
                allDates.Add(expense.Date.Date);
            }

            // Add income dates
            foreach (var income in incomes)
            {
                allDates.Add(income.Date.Date);
            }

            calendar.HighlightDates(allDates);
        }

        private void LoadDashboardData()
        {
            try
            {
                Debug.WriteLine("Starting to load dashboard data");

                string currentDirectory = Application.StartupPath;
                Debug.WriteLine($"Current Directory: {currentDirectory}");

                // Use absolute paths
                string expensesPath = Path.Combine(currentDirectory, "expenses.json");
                string incomesPath = Path.Combine(currentDirectory, "incomes.json");

                Debug.WriteLine($"Expenses Path: {expensesPath}");
                Debug.WriteLine($"Incomes Path: {incomesPath}");

                // Ensure directories exist
                Directory.CreateDirectory(Path.GetDirectoryName(expensesPath));
                Directory.CreateDirectory(Path.GetDirectoryName(incomesPath));

                // Create files if they don't exist
                if (!File.Exists(expensesPath))
                {
                    File.WriteAllText(expensesPath, "[]");
                    Debug.WriteLine("Created expenses.json");
                }

                if (!File.Exists(incomesPath))
                {
                    File.WriteAllText(incomesPath, "[]");
                    Debug.WriteLine("Created incomes.json");
                }

                // Load data with explicit paths
                var expenses = DataHandler.LoadData<Expense>(expensesPath) ?? new List<Expense>();
                var incomes = DataHandler.LoadData<Income>(incomesPath) ?? new List<Income>();

                Debug.WriteLine($"Loaded Expenses Count: {expenses.Count}");
                Debug.WriteLine($"Loaded Incomes Count: {incomes.Count}");

                // Update UI components with data
                Debug.WriteLine("Updating line chart data");
                UpdateLineChartData(expenses, incomes);

                Debug.WriteLine("Updating doughnut chart data");
                UpdateDoughnutChartData(expenses, incomes);

                Debug.WriteLine("Updating transactions list");
                UpdateTransactionsListData(expenses, incomes);

                Debug.WriteLine("Updating calendar highlights");
                UpdateCalendarHighlights(expenses, incomes);

                Debug.WriteLine("Dashboard data loaded successfully");

                // Refresh the dashboard
                this.Invoke((MethodInvoker)delegate {
                    this.Refresh();
                    Debug.WriteLine("Dashboard refreshed");
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading dashboard data: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // Helper method to show an empty state when there is no data
        private void ShowEmptyState()
        {
            // Clear existing UI elements
            if (incomeExpenseChart != null)
                incomeExpenseChart.Series.Clear();
            if (doughnutChart != null)
                doughnutChart.Series.Clear();
            if (transactionsList != null)
                transactionsList.Controls.Clear();

            // Add a message prompting the user to add transactions
            Label lblEmpty = new Label
            {
                Text = "No transactions yet.\nClick 'Add Income' or 'Add Expense' to get started!",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(transactionsList.Width - 30, 60),
                Location = new Point(15, 50)
            };
            transactionsList.Controls.Add(lblEmpty);
        }

        private void AddPanelHoverEffect(Panel panel)
        {
            Color originalColor = panel.BackColor;
            panel.MouseEnter += (s, e) => StartColorTransition(panel, originalColor, ControlPaint.Light(originalColor, 0.1f));
            panel.MouseLeave += (s, e) => StartColorTransition(panel, panel.BackColor, originalColor);
        }

        private void StartColorTransition(Control control, Color startColor, Color endColor)
        {
            const int steps = 10;
            Timer timer = new Timer { Interval = 20 };
            int currentStep = 0;

            timer.Tick += (s, e) =>
            {
                currentStep++;
                if (currentStep >= steps)
                {
                    control.BackColor = endColor;
                    timer.Stop();
                    return;
                }

                float progress = (float)currentStep / steps;
                control.BackColor = Color.FromArgb(
                    (int)(startColor.R + (endColor.R - startColor.R) * progress),
                    (int)(startColor.G + (endColor.G - startColor.G) * progress),
                    (int)(startColor.B + (endColor.B - startColor.B) * progress)
                );
            };

            timer.Start();
        }
        private string GetFormattedDate(DateTime date)
        {
            if (date.Date == DateTime.Today)
                return "Today";
            if (date.Date == DateTime.Today.AddDays(-1))
                return "Yesterday";
            if (date.Year == DateTime.Today.Year)
                return date.ToString("MMM dd");
            return date.ToString("MMM dd, yyyy");

        }
        private Image GetCategoryIcon(string category)
        {
            // Replace with your logic for loading icons based on categories
            string iconPath = category.ToLower() switch
            {
                "food" => "Resources/Icons/food.png",
                "transport" => "Resources/Icons/transport.png",
                "shopping" => "Resources/Icons/shopping.png",
                "income" => "Resources/Icons/income.png",
                _ => "Resources/Icons/default.png"
            };

            if (System.IO.File.Exists(iconPath))
            {
                return Image.FromFile(iconPath);
            }

            return null; // Fallback to no icon if file doesn't exist
        }

        private string GetTimeOfDay()
        {
            var hour = DateTime.Now.Hour;
            if (hour < 12) return "Morning";
            if (hour < 17) return "Afternoon";
            return "Evening";
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitializeModernUI();
            Debug.WriteLine("Form Load completed");
        }

        private void AnimateFormLoad()
        {
            this.Opacity = 0;
            Timer fadeTimer = new Timer { Interval = 10 };
            fadeTimer.Tick += (s, e) =>
            {
                if (this.Opacity < 1)
                    this.Opacity += 0.05;
                else
                    fadeTimer.Stop();
            };
            fadeTimer.Start();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(30, Color.Black),
                Color.FromArgb(60, Color.Black),
                90F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
    }
}
