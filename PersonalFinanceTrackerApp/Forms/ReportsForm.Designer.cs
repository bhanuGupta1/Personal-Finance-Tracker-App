using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class ReportsForm
    {
        private Label lblTotalIncome;
        private Label lblTotalExpenses;
        private Label lblNetBalance;
        private DataGridView dgvExpenses;
        private DataGridView dgvIncome;
        private Chart pieChart;
        private Chart lineChart;
        private Button btnExportToCSV;

        private void InitializeComponent()
        {
            this.ClientSize = new Size(1200, 800);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Finance Reports";

            // Summary Labels
            this.lblTotalIncome = CreateLabel("Total Income: $0", new Point(30, 20), Color.LimeGreen);
            this.lblTotalExpenses = CreateLabel("Total Expenses: $0", new Point(300, 20), Color.Crimson);
            this.lblNetBalance = CreateLabel("Net Balance: $0", new Point(600, 20), Color.Gold);

            this.Controls.Add(this.lblTotalIncome);
            this.Controls.Add(this.lblTotalExpenses);
            this.Controls.Add(this.lblNetBalance);

            // Pie Chart for Income vs Expenses
            this.pieChart = new Chart
            {
                Location = new Point(30, 70),
                Size = new Size(500, 300),
                BackColor = Color.Transparent
            };
            ChartArea pieArea = new ChartArea { BackColor = Color.Transparent };
            this.pieChart.ChartAreas.Add(pieArea);
            this.Controls.Add(this.pieChart);

            // Line Chart for trend over time
            this.lineChart = new Chart
            {
                Location = new Point(550, 70),
                Size = new Size(600, 300),
                BackColor = Color.Transparent
            };
            ChartArea lineArea = new ChartArea
            {
                BackColor = Color.Transparent,
                AxisX = { LabelStyle = { ForeColor = Color.Gray }, MajorGrid = { LineColor = Color.LightGray } },
                AxisY = { LabelStyle = { ForeColor = Color.Gray }, MajorGrid = { LineColor = Color.LightGray } }
            };
            this.lineChart.ChartAreas.Add(lineArea);
            this.Controls.Add(this.lineChart);

            // DataGridView for Expenses
            this.dgvExpenses = CreateDataGridView(new Point(30, 400), new Size(500, 300));
            this.Controls.Add(this.dgvExpenses);

            // DataGridView for Income
            this.dgvIncome = CreateDataGridView(new Point(550, 400), new Size(500, 300));
            this.Controls.Add(this.dgvIncome);

            // Export to CSV Button
            this.btnExportToCSV = new Button
            {
                Text = "Total Income: $0",
                Location = new Point(20, 240),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true
            };

            this.lblTotalExpenses = new Label
            {
                Text = "Total Expenses: $0",
                Location = new Point(20, 280),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true
            };

            this.lblNetSavings = new Label
            {
                Text = "Net Savings: $0",
                Location = new Point(20, 320),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true
            };

            this.chartIncomeExpense = new Chart
            {
                Location = new Point(20, 360),
                Size = new Size(400, 300)
            };

            ChartArea lineChartArea = new ChartArea();
            this.chartIncomeExpense.ChartAreas.Add(lineChartArea);

            this.chartDistribution = new Chart
            {
                Location = new Point(450, 360),
                Size = new Size(400, 300)
            };

            ChartArea pieChartArea = new ChartArea();
            this.chartDistribution.ChartAreas.Add(pieChartArea);

            this.Controls.Add(this.dgvExpenses);
            this.Controls.Add(this.dgvIncomes);
            this.Controls.Add(this.lblTotalIncome);
            this.Controls.Add(this.lblTotalExpenses);
            this.Controls.Add(this.lblNetSavings);
            this.Controls.Add(this.chartIncomeExpense);
            this.Controls.Add(this.chartDistribution);

            this.Text = "Reports";
            this.Size = new Size(900, 700);
        }
    }
}
