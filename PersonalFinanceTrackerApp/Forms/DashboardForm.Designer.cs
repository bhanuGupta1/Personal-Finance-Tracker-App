using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class DashboardForm : Form
    {
        private Panel panelHeader;
        private Label lblTotalIncome;
        private Label lblTotalExpenses;
        private Label lblBudgetRemaining;
        private DataGridView dgvExpenses;
        private DataGridView dgvIncome;
        private Chart chartOverview;
        private Button btnAddExpense;
        private Button btnAddIncome;
        private Button btnViewReports;
        private Panel panelFooter;

        private void InitializeComponent()
        {
            this.panelHeader = new Panel();
            this.lblTotalIncome = new Label();
            this.lblTotalExpenses = new Label();
            this.lblBudgetRemaining = new Label();
            this.dgvExpenses = new DataGridView();
            this.dgvIncome = new DataGridView();
            this.chartOverview = new Chart();
            this.btnAddExpense = new Button();
            this.btnAddIncome = new Button();
            this.btnViewReports = new Button();
            this.panelFooter = new Panel();

            ((System.ComponentModel.ISupportInitialize)(this.chartOverview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncome)).BeginInit();

            // Form Styling - Gradient Background
            this.Paint += new PaintEventHandler(DashboardForm_Paint);
            this.ClientSize = new Size(1000, 750);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Dashboard";

            // Panel Header
            this.panelHeader.Size = new Size(1000, 100);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.BackColor = Color.Transparent;

            // Labels in Header with Rounded, Shadowed Background
            this.lblTotalIncome = CreateLabel("Total Income: $0", new Point(30, 35), Color.LimeGreen);
            this.lblTotalExpenses = CreateLabel("Total Expenses: $0", new Point(350, 35), Color.Crimson);
            this.lblBudgetRemaining = CreateLabel("Budget Remaining: $0", new Point(670, 35), Color.Gold);

            this.panelHeader.Controls.Add(this.lblTotalIncome);
            this.panelHeader.Controls.Add(this.lblTotalExpenses);
            this.panelHeader.Controls.Add(this.lblBudgetRemaining);
            this.Controls.Add(this.panelHeader);

            // Chart Overview - Transparent Background
            this.chartOverview.Location = new Point(30, 120);
            this.chartOverview.Size = new Size(920, 300);
            this.chartOverview.BackColor = Color.Transparent;
            ChartArea chartArea = new ChartArea
            {
                BackColor = Color.Transparent,
                BorderWidth = 0
            };
            this.chartOverview.ChartAreas.Add(chartArea);
            Legend legend = new Legend
            {
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10)
            };
            this.chartOverview.Legends.Add(legend);
            this.Controls.Add(this.chartOverview);

            // Data Grid View Expenses and Income - Modern Styling
            this.dgvExpenses = CreateDataGridView(new Point(30, 450), new Size(450, 200));
            this.dgvIncome = CreateDataGridView(new Point(500, 450), new Size(450, 200));
            this.Controls.Add(this.dgvExpenses);
            this.Controls.Add(this.dgvIncome);

            // Footer Panel with Rounded Buttons
            this.panelFooter.Size = new Size(1000, 70);
            this.panelFooter.Dock = DockStyle.Bottom;
            this.panelFooter.BackColor = Color.Transparent;

            // Add Expense Button with Hover Effect
            this.btnAddExpense = CreateButton("Add Expense", new Point(80, 15), Color.Crimson);
            this.btnAddIncome = CreateButton("Add Income", new Point(425, 15), Color.LimeGreen);
            this.btnViewReports = CreateButton("View Reports", new Point(770, 15), Color.SteelBlue);

            this.panelFooter.Controls.Add(this.btnAddExpense);
            this.panelFooter.Controls.Add(this.btnAddIncome);
            this.panelFooter.Controls.Add(this.btnViewReports);
            this.Controls.Add(this.panelFooter);

            // Button Add Expense
            this.btnAddExpense.Text = "Add Expense";
            this.btnAddExpense.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddExpense.ForeColor = System.Drawing.Color.White;
            this.btnAddExpense.BackColor = System.Drawing.Color.Crimson;
            this.btnAddExpense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddExpense.Size = new System.Drawing.Size(150, 40);
            this.btnAddExpense.Location = new System.Drawing.Point(80, 15);
            this.btnAddExpense.Click += new System.EventHandler(this.btnAddExpense_Click);

            // Button Add Income
            this.btnAddIncome.Text = "Add Income";
            this.btnAddIncome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddIncome.ForeColor = System.Drawing.Color.White;
            this.btnAddIncome.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAddIncome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddIncome.Size = new System.Drawing.Size(150, 40);
            this.btnAddIncome.Location = new System.Drawing.Point(425, 15);
            this.btnAddIncome.Click += new System.EventHandler(this.btnAddIncome_Click);

            // Button View Reports
            this.btnViewReports.Text = "View Reports";
            this.btnViewReports.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnViewReports.ForeColor = System.Drawing.Color.White;
            this.btnViewReports.BackColor = System.Drawing.Color.SteelBlue;
            this.btnViewReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewReports.Size = new System.Drawing.Size(150, 40);
            this.btnViewReports.Location = new System.Drawing.Point(770, 15);

            // Finalize component setup
            ((System.ComponentModel.ISupportInitialize)(this.chartOverview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncome)).EndInit();
        }
    }
}
