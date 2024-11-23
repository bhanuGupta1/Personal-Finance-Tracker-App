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
                Text = "Export to CSV",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.SteelBlue,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(150, 40),
                Location = new Point(1000, 20)
            };
            this.btnExportToCSV.FlatAppearance.BorderSize = 0;
            this.btnExportToCSV.Click += new EventHandler(this.btnExportToCSV_Click);
            this.Controls.Add(this.btnExportToCSV);
        }

        private Label CreateLabel(string text, Point location, Color color)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = color,
                Location = location,
                AutoSize = true
            };
        }

        private DataGridView CreateDataGridView(Point location, Size size)
        {
            return new DataGridView
            {
                Location = location,
                Size = size,
                BackgroundColor = Color.FromArgb(50, 50, 70),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.Gray,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    BackColor = Color.FromArgb(60, 60, 85),
                    ForeColor = Color.White
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9F),
                    BackColor = Color.FromArgb(50, 50, 70),
                    ForeColor = Color.White,
                    SelectionBackColor = Color.FromArgb(100, 100, 180)
                },
                RowHeadersVisible = false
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
