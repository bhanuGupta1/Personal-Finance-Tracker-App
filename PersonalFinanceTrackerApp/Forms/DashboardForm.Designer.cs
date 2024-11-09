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

            // Label Total Income
            this.lblTotalIncome.Text = "Total Income: $0";
            this.lblTotalIncome.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalIncome.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblTotalIncome.Location = new System.Drawing.Point(30, 35);

            // Label Total Expenses
            this.lblTotalExpenses.Text = "Total Expenses: $0";
            this.lblTotalExpenses.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalExpenses.ForeColor = System.Drawing.Color.Crimson;
            this.lblTotalExpenses.Location = new System.Drawing.Point(350, 35);

            // Label Budget Remaining
            this.lblBudgetRemaining.Text = "Budget Remaining: $0";
            this.lblBudgetRemaining.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBudgetRemaining.ForeColor = System.Drawing.Color.Gold;
            this.lblBudgetRemaining.Location = new System.Drawing.Point(670, 35);

            // Chart Overview
            this.chartOverview.Location = new System.Drawing.Point(30, 120);
            this.chartOverview.Size = new System.Drawing.Size(920, 300);
            this.chartOverview.BackColor = System.Drawing.Color.FromArgb(35, 35, 55);
            this.Controls.Add(this.chartOverview);

            // Data Grid View Expenses
            this.dgvExpenses.Location = new System.Drawing.Point(30, 450);
            this.dgvExpenses.Size = new System.Drawing.Size(450, 200);
            this.dgvExpenses.BackgroundColor = System.Drawing.Color.FromArgb(50, 50, 70);
            this.dgvExpenses.ForeColor = System.Drawing.Color.White;
            this.Controls.Add(this.dgvExpenses);

            // Data Grid View Income
            this.dgvIncome.Location = new System.Drawing.Point(500, 450);
            this.dgvIncome.Size = new System.Drawing.Size(450, 200);
            this.dgvIncome.BackgroundColor = System.Drawing.Color.FromArgb(50, 50, 70);
            this.dgvIncome.ForeColor = System.Drawing.Color.White;
            this.Controls.Add(this.dgvIncome);

            // Panel Footer
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(60, 60, 90);
            this.panelFooter.Size = new System.Drawing.Size(1000, 70);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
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
