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
            this.DoubleBuffered = true;
            InitializeModernUI();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }
        private void InitializeModernUI()
        {
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBackground;
            this.ForeColor = Color.White;

            try
            {
                string backgroundPath = System.IO.Path.Combine(Application.StartupPath, "Resources", "dashboard_background.jpg");
                if (System.IO.File.Exists(backgroundPath))
                {
                    this.BackgroundImage = Image.FromFile(backgroundPath);
                    this.BackgroundImageLayout = ImageLayout.Stretch;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Background image loading failed: {ex.Message}");
            }

            InitializeTopPanel();
            AddActionButtons();
            InitializeMainLayout();
            InitializeChartPanel();
            InitializeTransactionsPanel();
            InitializeCalendarPanel();
            InitializeSummaryPanel();
            AnimatePanels();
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

            // Add the action buttons to the top panel
            AddActionButtons();

            this.Controls.Add(pnlTop);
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
            // Initialize the main container for dashboard panels
            mainContainer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, // Fill the form
                Padding = new Padding(15), // Add spacing around the container
                ColumnCount = 2, // Two columns
                RowCount = 2, // Two rows
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single, // Add cell borders for better visibility
                BackColor = Color.FromArgb(28, 28, 28) // Dark background for contrast
            };

            // Adjust column widths (65% left, 35% right)
            mainContainer.ColumnStyles.Clear();
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65)); // Left column takes 65%
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35)); // Right column takes 35%

            // Equal height rows
            mainContainer.RowStyles.Clear();
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50)); // Top row takes 50%
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50)); // Bottom row takes 50%

            // Add fade-in animation
            mainContainer.Visible = false; // Initially hide the container
            Timer fadeTimer = new Timer { Interval = 30 }; // Timer for fade-in animation
            int opacity = 0;
            fadeTimer.Tick += (s, e) =>
            {
                opacity += 10;
                if (opacity >= 100)
                {
                    fadeTimer.Stop();
                    mainContainer.Visible = true;
                    return;
                }
                mainContainer.BackColor = Color.FromArgb(opacity, Color.Black); // Increment opacity
            };
            fadeTimer.Start();

            // Add the main container to the form
            this.Controls.Add(mainContainer);
            mainContainer.BringToFront();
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
                BackColor = Color.Transparent,
                AntiAliasing = AntiAliasingStyles.All,
                TextAntiAliasingQuality = TextAntiAliasingQuality.High
            };

            var chartArea = new ChartArea
            {
                BackColor = Color.Transparent,
                BorderColor = Color.Transparent,
                AxisX =
        {
            LineColor = Color.FromArgb(100, 100, 100),
            MajorGrid = { LineColor = Color.FromArgb(40, 40, 40) }, // Updated lighter grid color
            LabelStyle =
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200),
                Format = "MMM"
            },
            IntervalAutoMode = IntervalAutoMode.VariableCount,
            Interval = 1
        },
                AxisY =
        {
            LineColor = Color.FromArgb(100, 100, 100),
            MajorGrid = { LineColor = Color.FromArgb(40, 40, 40) }, // Updated lighter grid color
            LabelStyle =
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200),
                Format = "${0:#,0}K" // Format large numbers in 'K' for better readability
            },
            Interval = 1000, // Adjusted interval for better scaling
            IntervalAutoMode = IntervalAutoMode.VariableCount,
            IntervalType = DateTimeIntervalType.Number
        }
            };

            chartArea.BackGradientStyle = GradientStyle.TopBottom;
            chartArea.BackSecondaryColor = Color.FromArgb(20, Color.Black);

            // Enable smooth transitions and animations
            chartArea.ShadowColor = Color.FromArgb(60, 60, 60); // Subtle shadow effect
            chartArea.ShadowOffset = 2;

            chart.ChartAreas.Add(chartArea);

            var legend = new Legend
            {
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Docking = Docking.Top,
                Alignment = StringAlignment.Center
            };
            chart.Legends.Add(legend);

            // Customize data point appearance for better visualization
            foreach (var series in chart.Series)
            {
                series["EnableAnimation"] = "True"; // Add smooth animations
                series.BorderWidth = 2;
                series["PixelPointWidth"] = "20";
            }

            return chart;
        }


        private void UpdateLineChartData(List<Expense> expenses, List<Income> incomes)
        {
            if (incomeExpenseChart == null) return;

            incomeExpenseChart.Series.Clear();

            var incomeSeries = new Series("Income")
            {
                ChartType = SeriesChartType.SplineArea,
                Color = Color.FromArgb(150, accentGreen),
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                MarkerColor = accentGreen
            };

            var expenseSeries = new Series("Expenses")
            {
                ChartType = SeriesChartType.SplineArea,
                Color = Color.FromArgb(150, accentRed),
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                MarkerColor = accentRed
            };

            var monthlyData = expenses.Concat<object>(incomes)
                .GroupBy(item =>
                {
                    DateTime date = item is Expense e ? e.Date : ((Income)item).Date;
                    return new DateTime(date.Year, date.Month, 1);
                })
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    Month = g.Key,
                    TotalIncome = g.OfType<Income>().Sum(i => i.Amount),
                    TotalExpenses = g.OfType<Expense>().Sum(e => e.Amount)
                })
                .ToList();

            foreach (var data in monthlyData)
            {
                // Add data point for income
                var incomePoint = new DataPoint
                {
                    XValue = data.Month.ToOADate(),
                    YValues = new[] { (double)data.TotalIncome },
                    ToolTip = $"Income: ${data.TotalIncome:N0}",
                    AxisLabel = data.Month.ToString("MMM")
                };
                incomeSeries.Points.Add(incomePoint);

                // Add data point for expenses
                var expensePoint = new DataPoint
                {
                    XValue = data.Month.ToOADate(),
                    YValues = new[] { (double)data.TotalExpenses },
                    ToolTip = $"Expenses: ${data.TotalExpenses:N0}",
                    AxisLabel = data.Month.ToString("MMM")
                };
                expenseSeries.Points.Add(expensePoint);
            }

            // Add series to the chart
            incomeExpenseChart.Series.Add(incomeSeries);
            incomeExpenseChart.Series.Add(expenseSeries);

            // Enable animations for better visualization
            foreach (var series in incomeExpenseChart.Series)
            {
                series["EnableAnimation"] = "True";
                series["AnimationDuration"] = "1.5";
            }
        }

        private void InitializeTransactionsPanel()
        {
            // Create a rounded panel to host the transactions section
            pnlTransactions = CreateRoundedPanel();

            // Section title
            Label lblTransactions = new Label
            {
                Text = "Transactions",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 15)
            };

            // "View All" button
            Button btnViewAll = new Button
            {
                Text = "View All",
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                ForeColor = accentGreen,
                BackColor = Color.Transparent,
                Size = new Size(80, 30),
                Location = new Point(pnlTransactions.Width - 100, 15),
                Cursor = Cursors.Hand
            };
            btnViewAll.FlatAppearance.BorderSize = 0;
            btnViewAll.Click += (s, e) => ShowAllTransactions();

            // Transactions list container
            transactionsList = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15, 50, 15, 15),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            // Add smooth scrolling behavior
            transactionsList.MouseWheel += (s, e) =>
            {
                transactionsList.VerticalScroll.Value = Math.Max(0,
                    Math.Min(transactionsList.VerticalScroll.Value - e.Delta, transactionsList.VerticalScroll.Maximum));
            };

            // Add hover animation to the "View All" button
            Color originalColor = btnViewAll.ForeColor;
            btnViewAll.MouseEnter += (s, e) =>
            {
                btnViewAll.ForeColor = Color.White;
                btnViewAll.BackColor = accentGreen;
            };
            btnViewAll.MouseLeave += (s, e) =>
            {
                btnViewAll.ForeColor = originalColor;
                btnViewAll.BackColor = Color.Transparent;
            };

            // Add all components to the transactions panel
            pnlTransactions.Controls.Add(lblTransactions);
            pnlTransactions.Controls.Add(btnViewAll);
            pnlTransactions.Controls.Add(transactionsList);

            // Add the transactions panel to the main container
            mainContainer.Controls.Add(pnlTransactions, 0, 1);

            // Add hover effects to the entire panel
            AddPanelHoverEffect(pnlTransactions);
        }


        private void UpdateTransactionsListData(List<Expense> expenses, List<Income> incomes)
        {
            if (transactionsList == null) return;

            // Temporarily suspend layout updates to improve performance
            transactionsList.SuspendLayout();
            transactionsList.Controls.Clear();

            // Combine expenses and incomes into one unified list for sorting
            var allTransactions = expenses
                .Select(e => new
                {
                    Title = e.Category,
                    Date = e.Date,
                    Amount = e.Amount,
                    IsIncome = false // Mark as expense
                })
                .Concat(incomes.Select(i => new
                {
                    Title = i.Source,
                    Date = i.Date,
                    Amount = i.Amount,
                    IsIncome = true // Mark as income
                }))
                .OrderByDescending(t => t.Date) // Sort by date (most recent first)
                .Take(10) // Limit to the 10 most recent transactions
                .ToList();

            // Create transaction panels and add them to the list
            foreach (var transaction in allTransactions)
            {
                var panel = CreateTransactionItem(
                    transaction.Title,
                    transaction.Date,
                    transaction.Amount,
                    transaction.IsIncome
                );
                transactionsList.Controls.Add(panel);
            }

            // Resume layout updates
            transactionsList.ResumeLayout();
        }

        private Panel CreateTransactionItem(string title, DateTime date, decimal amount, bool isIncome)
        {
            Panel panel = new Panel
            {
                Width = transactionsList.Width - 40,
                Height = 70,
                BackColor = darkPanel,
                Margin = new Padding(0, 0, 0, 10),
                Tag = date,
                Padding = new Padding(15)
            };

            // Add icon based on category/type
            PictureBox icon = new PictureBox
            {
                Size = new Size(24, 24),
                Location = new Point(15, 23),
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            // Set icon color based on transaction type
            using (Bitmap bmp = new Bitmap(24, 24))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (Brush brush = new SolidBrush(isIncome ? accentGreen : accentRed))
                {
                    g.FillEllipse(brush, 4, 4, 16, 16);
                }
                icon.Image = bmp;
            }

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 12),
                ForeColor = Color.White,
                Location = new Point(50, 15),
                AutoSize = true
            };

            Label lblDate = new Label
            {
                Text = GetFormattedDate(date),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(50, 40),
                AutoSize = true
            };

            Label lblAmount = new Label
            {
                Text = $"{(isIncome ? "+" : "-")}${Math.Abs(amount):N2}",
                Font = new Font("Segoe UI Semibold", 12),
                ForeColor = isIncome ? accentGreen : accentRed,
                TextAlign = ContentAlignment.MiddleRight,
                AutoSize = true
            };
            lblAmount.Location = new Point(panel.Width - lblAmount.Width - 20, 25);

            // Add hover animation
            Color originalColor = panel.BackColor;
            panel.MouseEnter += (s, e) =>
            {
                panel.BackColor = Color.FromArgb(45, 45, 45);
                panel.Cursor = Cursors.Hand;
            };
            panel.MouseLeave += (s, e) => panel.BackColor = originalColor;

            // Add click effect
            panel.Click += (s, e) => ShowTransactionDetails(title, date, amount, isIncome);

            // Add controls to panel
            panel.Controls.AddRange(new Control[] { icon, lblTitle, lblDate, lblAmount });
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
            var series = new Series("Summary")
            {
                ChartType = SeriesChartType.Doughnut,
                CustomProperties = "DoughnutRadius=85,PieStartAngle=270"
            };

            // Calculate totals
            decimal totalIncome = incomes.Sum(i => i.Amount);
            decimal totalExpenses = expenses.Sum(e => e.Amount);
            decimal total = totalIncome + totalExpenses;

            if (total > 0)
            {
                // Add income data point
                var incomePoint = new DataPoint
                {
                    YValues = new[] { (double)totalIncome },
                    Color = accentGreen,
                    LegendText = $"Income (${totalIncome:N0}) ({(totalIncome / total * 100):N1}%)"
                };
                series.Points.Add(incomePoint);

                // Add expense data point
                var expensePoint = new DataPoint
                {
                    YValues = new[] { (double)totalExpenses },
                    Color = accentRed,
                    LegendText = $"Expenses (${totalExpenses:N0}) ({(totalExpenses / total * 100):N1}%)"
                };
                series.Points.Add(expensePoint);

                // Add center annotation for balance
                var totalBalance = totalIncome - totalExpenses;
                var annotation = new TextAnnotation
                {
                    Text = $"Balance\n${totalBalance:N0}",
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = totalBalance >= 0 ? accentGreen : accentRed,
                    AnchorX = 50,
                    AnchorY = 50,
                    Alignment = ContentAlignment.MiddleCenter
                };

                doughnutChart.Annotations.Clear();
                doughnutChart.Annotations.Add(annotation);
            }
            else
            {
                // Handle empty state with placeholder
                var emptyPoint = new DataPoint
                {
                    YValues = new[] { 1.0 }, // Explicitly cast 1 to double
                    Color = Color.FromArgb(40, 40, 40),
                    LegendText = "No transactions yet"
                };
                series.Points.Add(emptyPoint);
            }
            doughnutChart.Series.Add(series);
        }
        private void UpdateCalendarHighlights(List<Expense> expenses, List<Income> incomes)
        {
            if (calendar == null) return;

            // Collect all transaction dates
            var highlightDates = new HashSet<DateTime>();

            // Add expense dates
            foreach (var expense in expenses)
            {
                highlightDates.Add(expense.Date.Date);
            }

            // Add income dates
            foreach (var income in incomes)
            {
                highlightDates.Add(income.Date.Date);
            }

            // Update calendar highlights
            calendar.HighlightDates(highlightDates);
        }

        private void LoadDashboardData()
        {
            try
            {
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

                UpdateLineChartData(expenses, incomes);
                UpdateDoughnutChartData(expenses, incomes);
                UpdateTransactionsListData(expenses, incomes);
                UpdateCalendarHighlights(expenses, incomes);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in LoadDashboardData: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            AnimateFormLoad();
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
