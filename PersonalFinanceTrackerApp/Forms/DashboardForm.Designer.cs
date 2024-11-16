using System;
using System.Drawing;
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
        private PictureBox backgroundGif;

        private void InitializeComponent()
        {
            // Initialize background GIF
            this.backgroundGif = new PictureBox
            {
                ImageLocation = "starfall-night-sky-mountains-aesthetic-gif-preview-desktop-wallpaper.gif",
                SizeMode = PictureBoxSizeMode.StretchImage,
                Dock = DockStyle.Fill
            };
            this.Controls.Add(this.backgroundGif);
            this.backgroundGif.SendToBack();

            // Form Settings
            this.ClientSize = new Size(1000, 750);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Dashboard";

            // Header Panel with a solid color
            this.panelHeader = new Panel
            {
                Size = new Size(1000, 100),
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(60, 60, 85) // Dark solid color
            };

            // Labels in Header
            this.lblTotalIncome = CreateLabel("Total Income: $0", new Point(30, 35), Color.LightGreen);
            this.lblTotalExpenses = CreateLabel("Total Expenses: $0", new Point(350, 35), Color.IndianRed);
            this.lblBudgetRemaining = CreateLabel("Budget Remaining: $0", new Point(670, 35), Color.Khaki);

            this.panelHeader.Controls.Add(this.lblTotalIncome);
            this.panelHeader.Controls.Add(this.lblTotalExpenses);
            this.panelHeader.Controls.Add(this.lblBudgetRemaining);
            this.Controls.Add(this.panelHeader);

            // Chart Overview with a solid background color
            this.chartOverview = new Chart
            {
                Location = new Point(30, 130),
                Size = new Size(920, 300),
                BackColor = Color.FromArgb(70, 70, 90) // Solid color background
            };
            ChartArea chartArea = new ChartArea
            {
                BackColor = Color.Transparent,
                AxisX = { LabelStyle = { ForeColor = Color.LightBlue }, LineColor = Color.LightGray, MajorGrid = { LineColor = Color.Gray } },
                AxisY = { LabelStyle = { ForeColor = Color.LightBlue }, LineColor = Color.LightGray, MajorGrid = { LineColor = Color.Gray } }
            };
            this.chartOverview.ChartAreas.Add(chartArea);
            this.chartOverview.Legends.Add(new Legend
            {
                BackColor = Color.Transparent,
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 10)
            });
            this.Controls.Add(this.chartOverview);

            // Data Grid Views with solid background colors
            this.dgvExpenses = CreateDataGridView(new Point(30, 450), new Size(450, 200), Color.FromArgb(60, 60, 85));
            this.dgvIncome = CreateDataGridView(new Point(500, 450), new Size(450, 200), Color.FromArgb(60, 60, 85));
            this.Controls.Add(this.dgvExpenses);
            this.Controls.Add(this.dgvIncome);

            // Footer Panel
            this.panelFooter = new Panel
            {
                Size = new Size(1000, 70),
                Dock = DockStyle.Bottom,
                BackColor = Color.FromArgb(60, 60, 85)
            };

            // Buttons with cohesive colors
            this.btnAddExpense = CreateButton("Add Expense", new Point(80, 15), Color.IndianRed);
            this.btnAddIncome = CreateButton("Add Income", new Point(425, 15), Color.LightGreen);
            this.btnViewReports = CreateButton("View Reports", new Point(770, 15), Color.SteelBlue);

            this.panelFooter.Controls.Add(this.btnAddExpense);
            this.panelFooter.Controls.Add(this.btnAddIncome);
            this.panelFooter.Controls.Add(this.btnViewReports);
            this.Controls.Add(this.panelFooter);

            // Bring panels and controls to front
            this.panelHeader.BringToFront();
            this.chartOverview.BringToFront();
            this.dgvExpenses.BringToFront();
            this.dgvIncome.BringToFront();
            this.panelFooter.BringToFront();
        }

        // Utility method to create labels with a cohesive color
        private Label CreateLabel(string text, Point location, Color textColor)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = textColor,
                BackColor = Color.Transparent,
                Size = new Size(250, 40),
                Location = location,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(2),
            };
        }

        // Utility method to create DataGridView with solid background color
        private DataGridView CreateDataGridView(Point location, Size size, Color backgroundColor)
        {
            DataGridView dgv = new DataGridView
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
                    BackColor = Color.FromArgb(70, 70, 90),
                    ForeColor = Color.White,
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9F),
                    BackColor = Color.FromArgb(80, 80, 90),
                    ForeColor = Color.White,
                    SelectionBackColor = Color.FromArgb(100, 100, 110),
                    SelectionForeColor = Color.White
                },
                RowHeadersVisible = false
            };
            return dgv;
        }

        // Utility method to create buttons with cohesive colors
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
