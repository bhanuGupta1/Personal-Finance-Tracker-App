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
            try
            {
                InitializeModernUI();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in form load: {ex.Message}");
                MessageBox.Show("Error loading dashboard. Please try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SetupAutoRefresh()
        {
            var refreshTimer = new Timer
            {
                Interval = 30000 // 30 seconds
            };

            refreshTimer.Tick += (s, e) =>
            {
                LoadDashboardData();
            };

            refreshTimer.Start();
        }
        private void InitializeModernUI()
        {
            try
            {
                Debug.WriteLine("Starting UI initialization");

                // Basic form setup
                this.WindowState = FormWindowState.Maximized;
                this.FormBorderStyle = FormBorderStyle.None;
                this.BackColor = darkBackground;

                // Create and initialize the main container first
                mainContainer = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 2,
                    BackColor = Color.Transparent,
                    Padding = new Padding(0),
                    Margin = new Padding(0)
                };

                // Add the main container to the form immediately
                this.Controls.Add(mainContainer);

                // Configure rows
                mainContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 100)); // Top panel
                mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Content area

                // Create content container
                var contentContainer = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(20),
                    ColumnCount = 2,
                    RowCount = 2,
                    BackColor = Color.Transparent
                };

                // Configure content layout
                contentContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
                contentContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
                contentContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
                contentContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

                // Background setup
                try
                {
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

                // Initialize all panels
                InitializeTopPanel();
                InitializeActionButtons();

                // Add top panel to main container
                mainContainer.Controls.Add(pnlTop, 0, 0);

                // Initialize other panels
                InitializeChartPanel();
                InitializeTransactionsPanel();
                InitializeCalendarPanel();
                InitializeSummaryPanel();

                // Add panels to content container
                contentContainer.Controls.Add(pnlChart, 0, 0);
                contentContainer.Controls.Add(pnlCalendar, 1, 0);
                contentContainer.Controls.Add(pnlTransactions, 0, 1);
                contentContainer.Controls.Add(pnlSummary, 1, 1);

                // Add content container to main container
                mainContainer.Controls.Add(contentContainer, 0, 1);

                // Bring to front and load data
                mainContainer.BringToFront();
                LoadDashboardData();

                // Animate panels
                AnimatePanels();

                Debug.WriteLine("UI Initialization completed");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in InitializeModernUI: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                MessageBox.Show($"Error initializing UI: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeTopPanel()
        {
            pnlTop = new Panel
            {
                Height = 100,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(20, 0, 0, 0),
                Padding = new Padding(20)
            };

            var welcomeContainer = new Panel
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0)
            };

            lblGreeting = new Label
            {
                Text = $"Good {GetTimeOfDay()}, Bhanu!",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            lblWelcomeBack = new Label
            {
                Text = "Welcome Back",
                Font = new Font("Segoe UI", 16),
                ForeColor = Color.FromArgb(200, 200, 200),
                AutoSize = true,
                Location = new Point(0, lblGreeting.Height)
            };

            welcomeContainer.Controls.AddRange(new Control[] { lblGreeting, lblWelcomeBack });
            welcomeContainer.Location = new Point(40, 10);
            pnlTop.Controls.Add(welcomeContainer);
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

            // Add hover effect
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
            var buttonPanel = new Panel
            {
                Height = 40,
                AutoSize = true,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };

            var buttons = new (string Text, Color Color, Action OnClick)[]
            {
        ("Add Income", accentGreen, () =>
        {
            var form = new IncomeForm();
            form.FormClosed += (s, e) => LoadDashboardData();
            form.ShowDialog();
        }),
        ("Add Expense", accentRed, () =>
        {
            var form = new ExpenseForm();
            form.FormClosed += (s, e) => LoadDashboardData();
            form.ShowDialog();
        }),
        ("View Reports", Color.FromArgb(90, 90, 180), () => new ReportsForm().ShowDialog())
            };

            int currentX = 0;
            foreach (var (text, color, onClick) in buttons)
            {
                var btn = new Button
                {
                    Text = text,
                    BackColor = color,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Size = new Size(120, 35),
                    Location = new Point(currentX, 0),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => onClick();

                // Hover effect
                btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(color);
                btn.MouseLeave += (s, e) => btn.BackColor = color;

                buttonPanel.Controls.Add(btn);
                currentX += btn.Width + 10;
            }

            buttonPanel.Location = new Point(pnlTop.Width - buttonPanel.Width - 20, 30);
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
            pnlChart.Padding = new Padding(20);

            Label lblChartTitle = new Label
            {
                Text = "Income vs Expenses",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            incomeExpenseChart = new Chart
            {
                BackColor = Color.Transparent,
                Location = new Point(0, 40),
                Size = new Size(pnlChart.Width - 40, pnlChart.Height - 60),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            var chartArea = new ChartArea
            {
                BackColor = Color.Transparent,
                BorderColor = Color.Transparent,
                BorderWidth = 0
            };

            // Style axes
            chartArea.AxisX.LineColor = Color.FromArgb(50, 50, 50);
            chartArea.AxisY.LineColor = Color.FromArgb(50, 50, 50);
            chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(35, 35, 35);
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(35, 35, 35);
            chartArea.AxisX.LabelStyle.ForeColor = Color.Gray;
            chartArea.AxisY.LabelStyle.ForeColor = Color.Gray;
            chartArea.AxisX.LabelStyle.Format = "MMM yyyy";
            chartArea.AxisY.LabelStyle.Format = "${0:#,##0}";

            incomeExpenseChart.ChartAreas.Add(chartArea);

            var legend = new Legend
            {
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Docking = Docking.Top,
                Alignment = StringAlignment.Center
            };
            incomeExpenseChart.Legends.Add(legend);

            pnlChart.Controls.Add(lblChartTitle);
            pnlChart.Controls.Add(incomeExpenseChart);
            mainContainer.Controls.Add(pnlChart, 0, 0);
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

            // Chart styling
            chartArea.BackColor = Color.FromArgb(28, 28, 28);
            chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(45, 45, 45);
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(45, 45, 45);
            chartArea.AxisY.LabelStyle.Font = new Font("Segoe UI", 9);
            chartArea.AxisY.LabelStyle.ForeColor = Color.FromArgb(150, 150, 150);
            chartArea.AxisY.LabelStyle.Format = "${0:N0}";

            // Set intervals dynamically
            double maxValue = Math.Max(
                incomes.Sum(i => (double)i.Amount),
                expenses.Sum(e => (double)e.Amount)
            );
            chartArea.AxisY.Interval = maxValue / 5;

            // Create income series with value labels
            var incomeSeries = new Series("Income")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.FromArgb(76, 217, 100),
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                IsValueShownAsLabel = true, // Show values on the chart
                LabelFormat = "${0:N0}", // Format for data point values
                Font = new Font("Segoe UI", 9),
                XValueType = ChartValueType.DateTime
            };

            // Create expense series with value labels
            var expenseSeries = new Series("Expenses")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.FromArgb(255, 59, 48),
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                IsValueShownAsLabel = true, // Show values on the chart
                LabelFormat = "${0:N0}", // Format for data point values
                Font = new Font("Segoe UI", 9),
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

                // Add data points with labels
                incomeSeries.Points.AddXY(date, (double)monthIncome);
                expenseSeries.Points.AddXY(date, (double)monthExpenses);
            }

            // Add the series to the chart
            incomeExpenseChart.Series.Add(incomeSeries);
            incomeExpenseChart.Series.Add(expenseSeries);

            // X-axis formatting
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

            Debug.WriteLine("Line chart data updated successfully.");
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

            // Custom scrollbar styling
            var customScrollbar = new VScrollBar
            {
                Dock = DockStyle.Right,
                Width = 8,
                BackColor = Color.FromArgb(45, 45, 45)
            };

            // Style the scrollbar thumb
            customScrollbar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = new GraphicsPath())
                {
                    var thumbRect = new Rectangle(
                        0,
                        customScrollbar.Value,
                        customScrollbar.Width,
                        (int)((float)customScrollbar.Height * ((float)customScrollbar.LargeChange / customScrollbar.Maximum))
                    );

                    path.AddRectangle(thumbRect);
                    using (var brush = new SolidBrush(Color.FromArgb(70, 70, 70)))
                    {
                        e.Graphics.FillPath(brush, path);
                    }
                }
            };

            transactionsList.Controls.Add(customScrollbar);

            pnlTransactions.Controls.Add(headerPanel);
            pnlTransactions.Controls.Add(transactionsList);
            mainContainer.Controls.Add(pnlTransactions, 0, 1);
        }

        private Panel CreateTransactionHeader(decimal totalIncome, decimal totalExpenses)
        {
            var headerPanel = new RoundedPanel
            {
                Height = 80,
                Width = transactionsList.Width - 40,
                BackColor = Color.FromArgb(38, 38, 38),
                Margin = new Padding(0, 0, 0, 20),
                Radius = 10
            };

            var titleLabel = new Label
            {
                Text = "Total Balance",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(150, 150, 150),
                Location = new Point(20, 15),
                AutoSize = true
            };

            decimal balance = totalIncome - totalExpenses;
            decimal growthRate = totalIncome > 0 ? ((balance) / totalIncome) * 100 : 0;

            var balanceLabel = new Label
            {
                Text = FormatLargeNumber(balance),
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = balance >= 0 ? accentGreen : accentRed,
                Location = new Point(20, 40),
                AutoSize = true
            };

            var growthLabel = new Label
            {
                Text = $"{(growthRate >= 0 ? "+" : "")}{growthRate:N2}%",
                Font = new Font("Segoe UI", 12),
                ForeColor = growthRate >= 0 ? accentGreen : accentRed,
                AutoSize = true
            };
            growthLabel.Location = new Point(headerPanel.Width - growthLabel.Width - 20, 30);

            headerPanel.Controls.AddRange(new Control[] { titleLabel, balanceLabel, growthLabel });
            return headerPanel;
        }
        private void UpdateTransactionsListData(List<Expense> expenses, List<Income> incomes)
        {
            if (transactionsList == null) return;

            transactionsList.SuspendLayout();
            transactionsList.Controls.Clear();

            decimal totalIncome = incomes.Sum(i => i.Amount);
            decimal totalExpenses = expenses.Sum(e => e.Amount);

            // Add the header panel first
            var headerPanel = CreateTransactionHeader(totalIncome, totalExpenses);
            transactionsList.Controls.Add(headerPanel);

            // Add transactions
            var allTransactions = expenses.Select(e => new
            {
                Title = e.Category,
                Date = e.Date,
                Amount = -e.Amount,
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

            foreach (var transaction in allTransactions)
            {
                transactionsList.Controls.Add(CreateTransactionItem(
                    transaction.Title,
                    transaction.Date,
                    transaction.Amount,
                    transaction.IsIncome
                ));
            }

            transactionsList.ResumeLayout();
        }

        private Panel CreateTransactionItem(string title, DateTime date, decimal amount, bool isIncome)
        {
            var panel = new RoundedPanel
            {
                Width = transactionsList.Width - 40,
                Height = 70,
                BackColor = Color.FromArgb(32, 32, 32),
                Margin = new Padding(0, 0, 0, 10)
            };

            // Indicator dot
            var indicator = new Panel
            {
                Size = new Size(8, 8),
                Location = new Point(20, 31),
                BackColor = isIncome ? accentGreen : accentRed
            };
            indicator.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(0, 0, 8, 8);
                    e.Graphics.FillPath(new SolidBrush(indicator.BackColor), path);
                }
            };

            var lblDate = new Label
            {
                Text = date.ToString("MMM dd, yyyy"),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(40, 15),
                AutoSize = true
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 12),
                ForeColor = Color.White,
                Location = new Point(40, 35),
                AutoSize = true
            };

            var lblAmount = new Label
            {
                Text = $"{(isIncome ? "+" : "-")}${Math.Abs(amount):N2}",
                Font = new Font("Segoe UI Semibold", 12),
                ForeColor = isIncome ? accentGreen : accentRed,
                AutoSize = true
            };
            lblAmount.Location = new Point(panel.Width - lblAmount.Width - 20, 25);

            panel.Controls.AddRange(new Control[] { indicator, lblDate, lblTitle, lblAmount });

            // Hover effect
            panel.MouseEnter += (s, e) =>
            {
                panel.BackColor = Color.FromArgb(38, 38, 38);
                panel.Cursor = Cursors.Hand;
            };
            panel.MouseLeave += (s, e) =>
            {
                panel.BackColor = Color.FromArgb(32, 32, 32);
            };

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
            pnlCalendar.Padding = new Padding(20);

            var headerPanel = new Panel
            {
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.Transparent
            };

            var lblTitle = new Label
            {
                Text = "Calendar",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            calendar = new CustomCalendar
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 10, 0, 0),
                BackColor = Color.Transparent
            };

            headerPanel.Controls.Add(lblTitle);
            pnlCalendar.Controls.Add(headerPanel);
            pnlCalendar.Controls.Add(calendar);
            mainContainer.Controls.Add(pnlCalendar, 1, 0);
        }
        private void InitializeSummaryPanel()
        {
            pnlSummary = CreateRoundedPanel();
            pnlSummary.Padding = new Padding(20);

            var lblTitle = new Label
            {
                Text = "Summary",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            doughnutChart = new Chart
            {
                BackColor = Color.Transparent,
                Location = new Point(0, 40),
                Size = new Size(pnlSummary.Width - 40, pnlSummary.Height - 60),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            var chartArea = new ChartArea
            {
                BackColor = Color.Transparent,
                BorderWidth = 0
            };
            doughnutChart.ChartAreas.Add(chartArea);

            var legend = new Legend
            {
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center,
                Font = new Font("Segoe UI", 10)
            };
            doughnutChart.Legends.Add(legend);

            pnlSummary.Controls.Add(lblTitle);
            pnlSummary.Controls.Add(doughnutChart);
            mainContainer.Controls.Add(pnlSummary, 1, 1);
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
            doughnutChart.Series.Clear();
            var series = new Series("Summary")
            {
                ChartType = SeriesChartType.Doughnut,
                CustomProperties = "DoughnutRadius=80,PieStartAngle=270"
            };

            decimal totalIncome = incomes.Sum(i => i.Amount);
            decimal totalExpenses = expenses.Sum(e => e.Amount);
            decimal balance = totalIncome - totalExpenses;

            // Add data points with formatted values
            series.Points.AddXY("Income", (double)totalIncome);
            series.Points.AddXY("Expenses", (double)totalExpenses);

            series.Points[0].Color = accentGreen;
            series.Points[1].Color = accentRed;

            // Format legend text with K/M suffix
            series.Points[0].LegendText = $"Income ({FormatLargeNumber(totalIncome)})";
            series.Points[1].LegendText = $"Expenses ({FormatLargeNumber(totalExpenses)})";

            // Center annotation with formatted balance
            var annotation = new TextAnnotation
            {
                Text = FormatLargeNumber(balance),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = balance >= 0 ? accentGreen : accentRed,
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

                // Ensure JSON files exist
                string[] requiredFiles = { "expenses.json", "incomes.json" };
                foreach (var file in requiredFiles)
                {
                    string filePath = Path.Combine(Application.StartupPath, file);
                    if (!File.Exists(filePath))
                    {
                        File.WriteAllText(filePath, "[]");
                        Debug.WriteLine($"Created file: {file}");
                    }
                }

                // Load data
                var expenses = DataHandler.LoadData<Expense>("expenses.json") ?? new List<Expense>();
                var incomes = DataHandler.LoadData<Income>("incomes.json") ?? new List<Income>();

                Debug.WriteLine($"Loaded Expenses Count: {expenses.Count}");
                Debug.WriteLine($"Loaded Incomes Count: {incomes.Count}");

                // Update UI components
                UpdateLineChartData(expenses, incomes);
                UpdateDoughnutChartData(expenses, incomes);
                UpdateTransactionsListData(expenses, incomes);
                UpdateCalendarHighlights(expenses, incomes);

                Debug.WriteLine("Dashboard data loaded successfully");

                // Force refresh
                this.Invoke((MethodInvoker)delegate {
                    this.Refresh();
                    Debug.WriteLine("Dashboard refreshed");
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading dashboard data: {ex.Message}");
                Debug.WriteLine($"Stack trace: {ex.StackTrace}");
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
        private string FormatLargeNumber(decimal number)
        {
            if (Math.Abs(number) >= 1_000_000)
                return $"${number / 1_000_000:N1}M";
            if (Math.Abs(number) >= 1_000)
                return $"${number / 1_000:N0}K";
            return $"${number:N0}";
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
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            try
            {
                if (mainContainer != null)
                {
                    mainContainer.SuspendLayout();

                    if (pnlTop != null)
                    {
                        var buttonPanel = pnlTop.Controls.OfType<Panel>()
                            .FirstOrDefault(p => p.Tag?.ToString() == "ActionButtons");
                        if (buttonPanel != null)
                        {
                            buttonPanel.Location = new Point(pnlTop.Width - buttonPanel.Width - 20, 30);
                        }
                    }

                    mainContainer.ResumeLayout();
                    this.Refresh();
                    Debug.WriteLine("Form resized and refreshed");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in OnResize: {ex.Message}");
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            // Clean up resources
            if (BackgroundImage != null)
            {
                BackgroundImage.Dispose();
            }

            // Dispose of fonts
            foreach (Control control in Controls)
            {
                try
                {
                    if (control.Font != null && !control.Font.IsSystemFont)
                    {
                        control.Font.Dispose();
                    }
                }
                catch { }
            }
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
