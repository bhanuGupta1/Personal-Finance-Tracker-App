using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class DashboardForm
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

            // Data Grid View Expenses and Income - Enhanced Styling
            this.dgvExpenses = CreateDataGridView(new Point(30, 450), new Size(450, 200));
            this.dgvIncome = CreateDataGridView(new Point(500, 450), new Size(450, 200));
            this.Controls.Add(this.dgvExpenses);
            this.Controls.Add(this.dgvIncome);

            // Footer Panel with Rounded Buttons
            this.panelFooter.Size = new Size(1000, 70);
            this.panelFooter.Dock = DockStyle.Bottom;
            this.panelFooter.BackColor = Color.Transparent;

            // Add Expense, Add Income, and View Reports Buttons with Hover Effect and Event Handlers
            this.btnAddExpense = CreateButton("Add Expense", new Point(80, 15), Color.Crimson);
            this.btnAddExpense.Click += new EventHandler(this.btnAddExpense_Click);
            this.btnAddIncome = CreateButton("Add Income", new Point(425, 15), Color.LimeGreen);
            this.btnAddIncome.Click += new EventHandler(this.btnAddIncome_Click);
            this.btnViewReports = CreateButton("View Reports", new Point(770, 15), Color.SteelBlue);
            this.btnViewReports.Click += new EventHandler(this.btnViewReports_Click);

            this.panelFooter.Controls.Add(this.btnAddExpense);
            this.panelFooter.Controls.Add(this.btnAddIncome);
            this.panelFooter.Controls.Add(this.btnViewReports);
            this.Controls.Add(this.panelFooter);

            ((System.ComponentModel.ISupportInitialize)(this.chartOverview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncome)).EndInit();
        }

        // Gradient Background for the Form
        private void DashboardForm_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                Color.FromArgb(60, 130, 230), Color.FromArgb(150, 200, 255), 45))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        // Create a rounded Label with Shadow
        private Label CreateLabel(string text, Point location, Color textColor)
        {
            Label label = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = textColor,
                BackColor = Color.FromArgb(70, 255, 255, 255),
                Size = new Size(250, 40),
                Location = location,
                TextAlign = ContentAlignment.MiddleCenter
            };
            label.Paint += (s, e) =>
            {
                using (var path = new GraphicsPath())
                {
                    path.AddRectangle(label.ClientRectangle);
                    using (var brush = new SolidBrush(Color.FromArgb(50, Color.Black)))
                    {
                        e.Graphics.FillPath(brush, path);
                    }
                }
            };
            return label;
        }

        // Create a stylized DataGridView with enhanced visibility
        private DataGridView CreateDataGridView(Point location, Size size)
        {
            DataGridView dgv = new DataGridView
            {
                Location = location,
                Size = size,
                BackgroundColor = Color.FromArgb(45, 45, 65),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.Gray,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    BackColor = Color.FromArgb(60, 60, 85),
                    ForeColor = Color.White,
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9F),
                    BackColor = Color.FromArgb(50, 50, 70),
                    ForeColor = Color.White,
                    SelectionBackColor = Color.FromArgb(100, 100, 180),
                    SelectionForeColor = Color.White
                },
                RowHeadersVisible = false // Hides row headers for a cleaner look
            };
            return dgv;
        }

        // Create a button with color, rounded corners, hover effect, and event handling
        private Button CreateButton(string text, Point location, Color color)
        {
            Button button = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(150, 40),
                Location = location
            };
            button.FlatAppearance.BorderSize = 0;
            button.MouseEnter += (s, e) => button.BackColor = ControlPaint.Light(color, 0.2f);
            button.MouseLeave += (s, e) => button.BackColor = color;
            return button;
        }
    }
}
