using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class DashboardForm
    {
        private Panel mainPanel;
        private Panel panelHeader;
        private Panel panelSummary;
        private Panel panelFooter;
        private Label lblTotalIncome;
        private Label lblTotalExpenses;
        private Label lblBudgetRemaining;
        private DataGridView dgvExpenses;
        private DataGridView dgvIncome;
        private Chart chartOverview;
        private Chart pieChart;
        private Button btnAddExpense;
        private Button btnAddIncome;
        private Button btnViewReports;
        private Button btnToggleTheme;
        private PictureBox backgroundGif;

        private void InitializeComponent()
        {
            // Set up form properties
            this.ClientSize = new Size(1200, 800);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Dashboard";

            // Initialize background GIF
            this.backgroundGif = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.StretchImage,
                Dock = DockStyle.Fill,
                ImageLocation = System.IO.Path.Combine(Application.StartupPath, "Background.gif")
            };
            if (!System.IO.File.Exists(this.backgroundGif.ImageLocation))
            {
                MessageBox.Show("Background GIF file not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                this.Controls.Add(this.backgroundGif);
                this.backgroundGif.SendToBack();
            }

            // Main Panel
            this.mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            this.Controls.Add(this.mainPanel);
            this.mainPanel.BringToFront();

            // Header Panel
            this.panelHeader = new Panel
            {
                Size = new Size(1150, 100),
                Location = new Point(25, 20),
                BackColor = Color.FromArgb(85, 85, 95)
            };
            this.mainPanel.Controls.Add(this.panelHeader);

            // Labels in Header
            this.lblTotalIncome = CreateLabel("Total Income: $0", new Point(30, 35), Color.LimeGreen);
            this.lblTotalExpenses = CreateLabel("Total Expenses: $0", new Point(350, 35), Color.Crimson);
            this.lblBudgetRemaining = CreateLabel("Budget Remaining: $0", new Point(670, 35), Color.Gold);

            this.panelHeader.Controls.Add(this.lblTotalIncome);
            this.panelHeader.Controls.Add(this.lblTotalExpenses);
            this.panelHeader.Controls.Add(this.lblBudgetRemaining);

            // Toggle Theme Button
            this.btnToggleTheme = CreateButton("Toggle Theme", new Point(950, 35), Color.Gray);
            this.btnToggleTheme.Click += new EventHandler(BtnToggleTheme_Click);
            this.panelHeader.Controls.Add(this.btnToggleTheme);

            // Summary Panel
            this.panelSummary = new Panel
            {
                Size = new Size(1150, 100),
                Location = new Point(25, 130),
                BackColor = Color.FromArgb(85, 85, 95)
            };
            this.mainPanel.Controls.Add(this.panelSummary);

            // Chart Overview
            this.chartOverview = new Chart
            {
                Location = new Point(30, 250),
                Size = new Size(560, 300),
                BackColor = Color.FromArgb(80, 80, 90)
            };
            ChartArea chartArea = new ChartArea
            {
                BackColor = Color.Transparent,
                AxisX = { LabelStyle = { ForeColor = Color.LightBlue }, LineColor = Color.LightGray, MajorGrid = { LineColor = Color.Gray } },
                AxisY = { LabelStyle = { ForeColor = Color.LightBlue }, LineColor = Color.LightGray, MajorGrid = { LineColor = Color.Gray } }
            };
            this.chartOverview.ChartAreas.Add(chartArea);
            this.chartOverview.Legends.Add(new Legend
            {
                BackColor = Color.Transparent,
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 10)
            });
            this.mainPanel.Controls.Add(this.chartOverview);

            // Pie Chart for Income vs Expenses
            this.pieChart = new Chart
            {
                Location = new Point(600, 250),
                Size = new Size(560, 300),
                BackColor = Color.FromArgb(80, 80, 90)
            };
            ChartArea pieArea = new ChartArea { BackColor = Color.Transparent };
            this.pieChart.ChartAreas.Add(pieArea);
            Series pieSeries = new Series
            {
                ChartType = SeriesChartType.Pie,
                Name = "IncomeExpenseRatio"
            };
            pieSeries.Points.AddXY("Income", 70); // Sample data
            pieSeries.Points.AddXY("Expenses", 30);
            this.pieChart.Series.Add(pieSeries);
            this.mainPanel.Controls.Add(this.pieChart);

            // Data Grid Views
            this.dgvExpenses = CreateDataGridView(new Point(30, 580), new Size(560, 180), Color.FromArgb(85, 85, 100));
            this.dgvIncome = CreateDataGridView(new Point(600, 580), new Size(560, 180), Color.FromArgb(85, 85, 100));
            this.mainPanel.Controls.Add(this.dgvExpenses);
            this.mainPanel.Controls.Add(this.dgvIncome);

            // Footer Panel
            this.panelFooter = new Panel
            {
                Size = new Size(1150, 70),
                Location = new Point(25, 770),
                BackColor = Color.FromArgb(85, 85, 95),
                Dock = DockStyle.Bottom
            };
            this.mainPanel.Controls.Add(this.panelFooter);

            // Footer Buttons
            this.btnAddExpense = CreateButton("Add Expense", new Point(80, 15), Color.Crimson);
            this.btnAddExpense.Click += new EventHandler(this.btnAddExpense_Click);
            this.btnAddIncome = CreateButton("Add Income", new Point(500, 15), Color.LimeGreen);
            this.btnAddIncome.Click += new EventHandler(this.btnAddIncome_Click);
            this.btnViewReports = CreateButton("View Reports", new Point(920, 15), Color.SteelBlue);
            this.btnViewReports.Click += new EventHandler(this.btnViewReports_Click);

            this.panelFooter.Controls.Add(this.btnAddExpense);
            this.panelFooter.Controls.Add(this.btnAddIncome);
            this.panelFooter.Controls.Add(this.btnViewReports);
        }

        private Label CreateLabel(string text, Point location, Color textColor)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = textColor,
                Location = location,
                AutoSize = true
            };
        }

        private DataGridView CreateDataGridView(Point location, Size size, Color backgroundColor)
        {
            return new DataGridView
            {
                Location = location,
                Size = size,
                BackgroundColor = backgroundColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.Gray,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    BackColor = backgroundColor,
                    ForeColor = Color.White
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9F),
                    BackColor = backgroundColor,
                    ForeColor = Color.White,
                    SelectionBackColor = Color.FromArgb(120, 100, 100, 180)
                },
                RowHeadersVisible = false
            };
        }

        private Button CreateButton(string text, Point location, Color baseColor)
        {
            Button button = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = baseColor,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(150, 40),
                Location = location
            };
            button.FlatAppearance.BorderSize = 0;
            button.MouseEnter += (s, e) => button.BackColor = ControlPaint.Light(baseColor, 0.2f);
            button.MouseLeave += (s, e) => button.BackColor = baseColor;
            return button;
        }
    }
}
