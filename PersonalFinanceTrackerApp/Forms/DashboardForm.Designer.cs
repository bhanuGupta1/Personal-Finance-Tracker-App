namespace PersonalFinanceTrackerApp.Forms
{
    partial class DashboardForm
    {
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTotalIncome;
        private System.Windows.Forms.Label lblTotalExpenses;
        private System.Windows.Forms.Label lblBudgetRemaining;
        private System.Windows.Forms.DataGridView dgvExpenses;
        private System.Windows.Forms.DataGridView dgvIncome;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartOverview;
        private System.Windows.Forms.Button btnAddExpense;
        private System.Windows.Forms.Button btnAddIncome;
        private System.Windows.Forms.Button btnViewReports;
        private System.Windows.Forms.Panel panelFooter;

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTotalIncome = new System.Windows.Forms.Label();
            this.lblTotalExpenses = new System.Windows.Forms.Label();
            this.lblBudgetRemaining = new System.Windows.Forms.Label();
            this.dgvExpenses = new System.Windows.Forms.DataGridView();
            this.dgvIncome = new System.Windows.Forms.DataGridView();
            this.chartOverview = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnAddExpense = new System.Windows.Forms.Button();
            this.btnAddIncome = new System.Windows.Forms.Button();
            this.btnViewReports = new System.Windows.Forms.Button();
            this.panelFooter = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.chartOverview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncome)).BeginInit();

            // Form Styling
            this.BackColor = System.Drawing.Color.FromArgb(45, 45, 65);
            this.ClientSize = new System.Drawing.Size(1000, 750);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Text = "Dashboard";

            // Panel Header
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(60, 60, 90);
            this.panelHeader.Size = new System.Drawing.Size(1000, 100);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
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
