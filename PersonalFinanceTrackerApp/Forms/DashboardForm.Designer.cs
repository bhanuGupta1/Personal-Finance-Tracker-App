namespace PersonalFinanceTrackerApp.Forms
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Initialize ToolTip
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);

            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Name = "DashboardForm";
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.DashboardForm_Load);

            this.mainPanel.Controls.Add(this.chartOverview);

            // Pie Chart for Income vs Expenses
            this.pieChart = new Chart
            {
                Location = new Point(600, 250),
                Size = new Size(560, 300),
                BackColor = Color.FromArgb(80, 80, 90)
            };
            ChartArea pieArea = new ChartArea
            {
                BackColor = Color.Transparent
            };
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
            this.dgvIncome = CreateDataGridView(new Point(590, 580), new Size(560, 180), Color.FromArgb(85, 85, 100));
            this.mainPanel.Controls.Add(this.dgvExpenses);
            this.mainPanel.Controls.Add(this.dgvIncome);

            // Footer Panel
            this.panelFooter = new Panel
            {
                Size = new Size(1150, 60),
                Location = new Point(25, 770),
                BackColor = Color.FromArgb(85, 85, 95),
                Dock = DockStyle.Bottom
            };
            this.mainPanel.Controls.Add(this.panelFooter);

            // Footer Buttons
            this.btnAddExpense = CreateButton("Add Expense", new Point(80, 10), Color.IndianRed);
            this.btnAddExpense.Click += btnAddExpense_Click;
            this.btnAddIncome = CreateButton("Add Income", new Point(500, 10), Color.LightGreen);
            this.btnAddIncome.Click += btnAddIncome_Click;
            this.btnViewReports = CreateButton("View Reports", new Point(920, 10), Color.SteelBlue);
            this.btnViewReports.Click += btnViewReports_Click;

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
