using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class ReportsForm
    {
        private DataGridView dgvExpenses;
        private DataGridView dgvIncomes;
        private Label lblTotalIncome;
        private Label lblTotalExpenses;
        private Label lblNetSavings;
        private Chart chartIncomeExpense;
        private Chart chartDistribution;

        private void InitializeComponent()
        {
            this.dgvExpenses = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(400, 200),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.dgvIncomes = new DataGridView
            {
                Location = new Point(450, 20),
                Size = new Size(400, 200),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.lblTotalIncome = new Label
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
