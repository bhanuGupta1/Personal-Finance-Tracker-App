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

        private ToolTip toolTip = new ToolTip(); // Declare ToolTip instance

        private void InitializeComponent()
        {
            // Set up form properties
            this.ClientSize = new Size(1200, 800);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Dashboard";

            // Initialize components using helper methods
            InitializeBackgroundGif();
            InitializeMainPanel();
            InitializePanelHeader();
            InitializePanelSummary();
            InitializePanelFooter();
        }

        private void InitializeBackgroundGif()
        {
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
        }

        private void InitializeMainPanel()
        {
            this.mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            this.Controls.Add(this.mainPanel);
            this.mainPanel.BringToFront();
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

            // Pie Chart for Income vs Expenses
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
            this.toolTip.SetToolTip(this.btnAddExpense, "Add a new expense");
            this.btnAddExpense.Click += new EventHandler(this.btnAddExpense_Click);

            this.btnAddIncome = CreateButton("Add Income", new Point(500, 15), Color.LimeGreen);
            this.toolTip.SetToolTip(this.btnAddIncome, "Add a new income");
            this.btnAddIncome.Click += new EventHandler(this.btnAddIncome_Click);

            this.btnViewReports = CreateButton("View Reports", new Point(920, 15), Color.SteelBlue);
            this.toolTip.SetToolTip(this.btnViewReports, "View financial reports");
            this.btnViewReports.Click += new EventHandler(this.btnViewReports_Click);

            this.panelFooter.Controls.Add(this.btnAddExpense);
            this.panelFooter.Controls.Add(this.btnAddIncome);
            this.panelFooter.Controls.Add(this.btnViewReports);
        }
    }
}

