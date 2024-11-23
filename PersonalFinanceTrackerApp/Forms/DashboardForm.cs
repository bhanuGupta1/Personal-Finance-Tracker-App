using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using PersonalFinanceTrackerApp.Data;
using PersonalFinanceTrackerApp.Models;
using System.Linq;
using System.Collections.Generic;
using PersonalFinanceTrackerApp.Controls;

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

            // Add fade-in animation
            mainContainer.Visible = false;
            Timer fadeTimer = new Timer { Interval = 30 };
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
                mainContainer.BackColor = Color.FromArgb(opacity, Color.Black);
            };
            fadeTimer.Start();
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
            MajorGrid = { LineColor = Color.FromArgb(45, 45, 45) },
            LabelStyle =
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200)
            },
            IntervalAutoMode = IntervalAutoMode.VariableCount
        },
                AxisY =
        {
            LineColor = Color.FromArgb(100, 100, 100),
            MajorGrid = { LineColor = Color.FromArgb(45, 45, 45) },
            LabelStyle =
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 200),
                Format = "${0:N0}" // Existing code for formatting numbers
            }
        }
            };

            // Paste these new improvements here
            chartArea.AxisY.LabelStyle.Format = "${0:N0}K"; // Format large numbers as K
            chartArea.AxisY.Interval = 1000000; // Set a better interval for Y-axis
            chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(40, 40, 40); // Lighter grid lines for X-axis
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(40, 40, 40); // Lighter grid lines for Y-axis

            chartArea.BackGradientStyle = GradientStyle.TopBottom;
            chartArea.BackSecondaryColor = Color.FromArgb(20, Color.Black);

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
                BorderColor = accentGreen,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                MarkerColor = accentGreen
            };

            var expenseSeries = new Series("Expenses")
            {
                ChartType = SeriesChartType.SplineArea,
                Color = Color.FromArgb(150, accentRed),
                BorderWidth = 3,
                BorderColor = accentRed,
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
                DataPoint incomePoint = new DataPoint();
                incomePoint.SetValueXY(data.Month, (double)data.TotalIncome);
                incomePoint.ToolTip = $"Income: ${data.TotalIncome:N0}";
                incomePoint.AxisLabel = data.Month.ToString("MMM");
                incomeSeries.Points.Add(incomePoint);

                DataPoint expensePoint = new DataPoint();
                expensePoint.SetValueXY(data.Month, (double)data.TotalExpenses);
                expensePoint.ToolTip = $"Expenses: ${data.TotalExpenses:N0}";
                expensePoint.AxisLabel = data.Month.ToString("MMM");
                expenseSeries.Points.Add(expensePoint);
            }

            incomeExpenseChart.Series.Add(incomeSeries);
            incomeExpenseChart.Series.Add(expenseSeries);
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

            // Add "View All" button
            Button btnViewAll = new Button
            {
                Text = "View All",
                FlatStyle = FlatStyle.Flat,
                ForeColor = accentGreen,
                BackColor = Color.Transparent,
                Location = new Point(pnlTransactions.Width - 100, 20),
                Size = new Size(80, 30)
            };
            btnViewAll.FlatAppearance.BorderSize = 0;
            btnViewAll.Click += (s, e) => ShowAllTransactions();
            pnlTransactions.Controls.Add(btnViewAll); // Add the button to the panel

            transactionsList = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15, 50, 15, 15),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            pnlTransactions.Controls.Add(lblTransactions);
            pnlTransactions.Controls.Add(transactionsList);
            mainContainer.Controls.Add(pnlTransactions, 0, 1);

            AddPanelHoverEffect(pnlTransactions);
        }

        private void UpdateTransactionsListData(List<Expense> expenses, List<Income> incomes)
        {
            if (transactionsList == null) return;

            transactionsList.Controls.Clear();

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
            Panel panel = new Panel
            {
                Width = transactionsList.Width - 40,
                Height = 70,
                BackColor = darkPanel,
                Margin = new Padding(0, 0, 0, 10),
                Tag = date,
                Padding = new Padding(15)
            };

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

            Color originalColor = panel.BackColor;
            panel.MouseEnter += (s, e) =>
            {
                panel.BackColor = ControlPaint.Light(originalColor, 0.1f);
                panel.Cursor = Cursors.Hand;
            };
            panel.MouseLeave += (s, e) => panel.BackColor = originalColor;

            panel.Click += (s, e) => ShowTransactionDetails(title, date, amount, isIncome);

            panel.Controls.AddRange(new Control[] { lblTitle, lblDate, lblAmount });
            return panel;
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

            // Add transaction category icon
            PictureBox icon = new PictureBox
            {
                Size = new Size(24, 24),
                Location = new Point(15, 23),
                Image = GetCategoryIcon(title), // Placeholder for an icon based on the title/category
                SizeMode = PictureBoxSizeMode.Zoom
            };
            panel.Controls.Add(icon);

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

            // Improved hover effect
            Color originalColor = panel.BackColor;
            panel.MouseEnter += (s, e) =>
            {
                panel.BackColor = Color.FromArgb(45, 45, 45); // Slightly brighter on hover
                panel.Cursor = Cursors.Hand;
            };
            panel.MouseLeave += (s, e) => panel.BackColor = originalColor;

            panel.Click += (s, e) => ShowTransactionDetails(title, date, amount, isIncome);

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
            var series = new Series("Summary")
            {
                ChartType = SeriesChartType.Doughnut,
                CustomProperties = "DoughnutRadius=85,PieStartAngle=270" // Updated property
            };

            decimal totalIncome = incomes.Sum(i => i.Amount);
            decimal totalExpenses = expenses.Sum(e => e.Amount);

            DataPoint incomePoint = new DataPoint();
            incomePoint.SetValueY((double)totalIncome);
            incomePoint.Color = accentGreen;
            incomePoint.LegendText = $"Income (${totalIncome:N0})";
            incomePoint["Exploded"] = "false";
            series.Points.Add(incomePoint);

            DataPoint expensePoint = new DataPoint();
            expensePoint.SetValueY((double)totalExpenses);
            expensePoint.Color = accentRed;
            expensePoint.LegendText = $"Expenses (${totalExpenses:N0})";
            expensePoint["Exploded"] = "false";
            series.Points.Add(expensePoint);

            // Add percentage to legend
            foreach (var point in series.Points)
            {
                decimal total = totalIncome + totalExpenses;
                decimal percentage = ((decimal)point.YValues[0] / total) * 100;
                point.LegendText = $"{point.LegendText} ({percentage:N1}%)"; // Add percentage
            }

            // Add total in center
            var centerAnnotation = new TextAnnotation
            {
                Text = $"Total\n${totalIncome - totalExpenses:N0}",
                Font = new Font("Segoe UI Semibold", 12),
                ForeColor = Color.White,
                AnchorX = 50,
                AnchorY = 50
            };
            doughnutChart.Annotations.Clear(); // Ensure no duplicate annotations
            doughnutChart.Annotations.Add(centerAnnotation); // Add center text annotation

            doughnutChart.Series.Add(series);
        }

        private void LoadDashboardData()
        {
            try
            {
                var expenses = DataHandler.LoadData<Expense>("expenses.json");
                var incomes = DataHandler.LoadData<Income>("incomes.json");

                UpdateLineChartData(expenses, incomes);
                UpdateDoughnutChartData(expenses, incomes);
                UpdateTransactionsListData(expenses, incomes);

                if (calendar != null)
                {
                    var transactionDates = new HashSet<DateTime>();
                    foreach (var expense in expenses)
                        transactionDates.Add(expense.Date.Date);
                    foreach (var income in incomes)
                        transactionDates.Add(income.Date.Date);

                    calendar.HighlightDates(transactionDates);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
