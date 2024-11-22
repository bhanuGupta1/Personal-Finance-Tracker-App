using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms;
using System;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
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
        private ToolTip toolTip;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolTip = new ToolTip(this.components);

            // Set form properties
            this.ClientSize = new Size(1200, 800);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.BackColor = Color.FromArgb(45, 45, 65);

            InitializeMainPanel();
            InitializePanelHeader();
            InitializePanelSummary();
            InitializePanelFooter();
            InitializeDataGridViews();
        }

        private void InitializeMainPanel()
        {
            this.mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            this.Controls.Add(this.mainPanel);
        }

        private void InitializePanelHeader()
        {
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
            this.toolTip.SetToolTip(this.btnToggleTheme, "Click to toggle light/dark mode");
            this.btnToggleTheme.Click += new EventHandler(BtnToggleTheme_Click);
            this.panelHeader.Controls.Add(this.btnToggleTheme);
        }

        private void InitializePanelSummary()
        {
            this.panelSummary = new Panel
            {
                Size = new Size(1150, 100),
                Location = new Point(25, 130),
                BackColor = Color.FromArgb(85, 85, 95)
            };
            this.mainPanel.Controls.Add(this.panelSummary);

            // Chart Overview
            this.chartOverview = CreateChart(new Point(30, 250), new Size(560, 300));
            this.mainPanel.Controls.Add(this.chartOverview);

            // Pie Chart
            this.pieChart = CreatePieChart(new Point(600, 250), new Size(560, 300));
            this.mainPanel.Controls.Add(this.pieChart);
        }

        private void InitializePanelFooter()
        {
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
            this.btnAddIncome = CreateButton("Add Income", new Point(500, 15), Color.LimeGreen);
            this.btnViewReports = CreateButton("View Reports", new Point(920, 15), Color.SteelBlue);

            this.toolTip.SetToolTip(this.btnAddExpense, "Add a new expense");
            this.toolTip.SetToolTip(this.btnAddIncome, "Add a new income");
            this.toolTip.SetToolTip(this.btnViewReports, "View financial reports");

            this.btnAddExpense.Click += new EventHandler(this.btnAddExpense_Click);
            this.btnAddIncome.Click += new EventHandler(this.btnAddIncome_Click);
            this.btnViewReports.Click += new EventHandler(this.btnViewReports_Click);

            this.panelFooter.Controls.Add(this.btnAddExpense);
            this.panelFooter.Controls.Add(this.btnAddIncome);
            this.panelFooter.Controls.Add(this.btnViewReports);
        }

        private void InitializeDataGridViews()
        {
            this.dgvExpenses = CreateDataGridView(new Point(30, 580), new Size(560, 180));
            this.dgvIncome = CreateDataGridView(new Point(600, 580), new Size(560, 180));

            this.mainPanel.Controls.Add(this.dgvExpenses);
            this.mainPanel.Controls.Add(this.dgvIncome);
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
            return button;
        }

        private Chart CreateChart(Point location, Size size)
        {
            var chart = new Chart
            {
                Location = location,
                Size = size,
                BackColor = Color.FromArgb(80, 80, 90)
            };

            ChartArea chartArea = new ChartArea
            {
                BackColor = Color.Transparent,
                AxisX = { LabelStyle = { ForeColor = Color.LightBlue }, LineColor = Color.LightGray, MajorGrid = { LineColor = Color.Gray } },
                AxisY = { LabelStyle = { ForeColor = Color.LightBlue }, LineColor = Color.LightGray, MajorGrid = { LineColor = Color.Gray } }
            };
            chart.ChartAreas.Add(chartArea);
            chart.Legends.Add(new Legend
            {
                BackColor = Color.Transparent,
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 10)
            });
            return chart;
        }

        private Chart CreatePieChart(Point location, Size size)
        {
            var pieChart = new Chart
            {
                Location = location,
                Size = size,
                BackColor = Color.FromArgb(80, 80, 90)
            };

            ChartArea pieArea = new ChartArea { BackColor = Color.Transparent };
            pieChart.ChartAreas.Add(pieArea);
            pieChart.Legends.Add(new Legend
            {
                BackColor = Color.Transparent,
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 10)
            });

            return pieChart;
        }

        private DataGridView CreateDataGridView(Point location, Size size)
        {
            return new DataGridView
            {
                Location = location,
                Size = size,
                BackgroundColor = Color.FromArgb(85, 85, 100),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.Gray,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    BackColor = Color.FromArgb(85, 85, 100),
                    ForeColor = Color.White
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9F),
                    BackColor = Color.FromArgb(85, 85, 100),
                    ForeColor = Color.White,
                    SelectionBackColor = Color.FromArgb(120, 100, 100, 180)
                },
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true
            };
        }
    }
}